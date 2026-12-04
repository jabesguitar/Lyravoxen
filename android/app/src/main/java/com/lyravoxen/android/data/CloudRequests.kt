package com.lyravoxen.android.data

import android.content.Context
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import kotlinx.coroutines.sync.withLock
import org.json.JSONArray
import org.json.JSONObject
import java.io.ByteArrayOutputStream
import java.net.HttpURLConnection
import java.net.URI
import java.net.URL
import java.net.URLEncoder
import java.util.Locale

data class SongRequest(
    val id: String,
    val cloudId: String,
    val group: String,
    val name: String,
    val url: String,
    val receivedAt: Long,
    val rawText: String = ""
)
data class CloudRequestEnvelope(val id: String, val text: String, val receivedAt: Long)
data class CloudRequestBatch(val version: String, val items: List<CloudRequestEnvelope>)

/** Port of the original Windows request-message parser: #LYRA payload and plain WhatsApp text. */
object RequestMessageParser {
    private val tokenPattern = Regex("#LYRA:([A-Za-z0-9+/=]+)")
    private val linkPattern = Regex("(https?://\\S+|(?:www\\.|youtu\\.be/|youtube\\.com/)\\S+)", RegexOption.IGNORE_CASE)
    private val groupPattern = Regex("^(?:conjunto|grupo|banda|minist[eé]rio)\\s*[:\\-]\\s*(.+)$", RegexOption.IGNORE_CASE)

    fun parse(text: String, cloudId: String, receivedAt: Long): List<SongRequest> {
        if (text.isBlank()) return emptyList()
        val token = tokenPattern.find(text)
        if (token != null) {
            val decoded = decodeBase64(token.groupValues[1])
            if (decoded != null) {
                val parsed = parseJsonPayload(decoded, cloudId, receivedAt, text)
                if (parsed.isNotEmpty()) return parsed
            }
        }
        return parsePlainText(text, cloudId, receivedAt)
    }

    private fun parseJsonPayload(json: String, cloudId: String, receivedAt: Long, raw: String): List<SongRequest> =
        runCatching {
            val root = JSONObject(json)
            val group = clean(root.optString("grupo"), 60)
            val items = root.optJSONArray("itens") ?: JSONArray()
            buildList {
                for (index in 0 until minOf(items.length(), 10)) {
                    val item = items.optJSONObject(index) ?: continue
                    val url = normalizeLink(item.optString("link"))
                    if (url.isBlank()) continue
                    add(SongRequest(cloudId + ":" + index, cloudId, group,
                        clean(item.optString("nome"), 80), url, receivedAt, raw))
                }
            }
        }.getOrDefault(emptyList())

    private fun parsePlainText(text: String, cloudId: String, receivedAt: Long): List<SongRequest> {
        var group = ""
        var sawLinkCandidate = false
        val result = mutableListOf<SongRequest>()
        text.replace("\r", "").lineSequence().forEach { rawLine ->
            val line = rawLine.trim()
            if (line.isBlank()) return@forEach
            val groupMatch = groupPattern.find(line)
            if (groupMatch != null) {
                group = clean(groupMatch.groupValues[1], 60)
                return@forEach
            }
            val link = linkPattern.find(line) ?: return@forEach
            sawLinkCandidate = true
            val url = normalizeLink(link.value.trimEnd(')', ',', '.', ';'))
            if (url.isBlank()) return@forEach
            val name = line.substring(0, link.range.first)
                .replace(Regex("^\\s*(?:(?:\\d{1,2}\\s*[.\\)\\-–—:]\\s+|\\d{1,2}[.\\)](?=\\D)|[•*\\-–—]\\s*)\\s*)+"), "")
                .trim().trim('-', '–', '—', ':', '•', '*')
            result.add(SongRequest(cloudId + ":" + result.size, cloudId, group, clean(name, 80), url, receivedAt, text))
            if (result.size >= 10) return result
        }
        val hasUrlPrefix = Regex("https?://", RegexOption.IGNORE_CASE).containsMatchIn(text)
        if (result.isEmpty() && text.isNotBlank() && !sawLinkCandidate && !hasUrlPrefix) {
            return listOf(SongRequest(cloudId + ":raw", cloudId, "", "Pedido recebido (texto não reconhecido)", "", receivedAt, text))
        }
        return result
    }

    fun normalizeLink(value: String): String {
        var candidate = value.trim().trimEnd(')', ',', '.', ';')
        if (candidate.isBlank()) return ""
        if (!candidate.contains("://")) candidate = "https://" + candidate
        return runCatching {
            val uri = URI(candidate)
            val scheme = uri.scheme?.lowercase(Locale.ROOT)
            val host = uri.host
            if ((scheme != "http" && scheme != "https") || host.isNullOrBlank() || !host.contains('.')) ""
            else uri.toASCIIString()
        }.getOrDefault("")
    }

    private fun clean(value: String, max: Int): String =
        value.filterNot { it.isISOControl() }.trim().replace(Regex("\\s+"), " ").take(max)

    /** Small Base64 decoder keeps the parser usable on API 23 without java.util.Base64. */
    private fun decodeBase64(value: String): String? = runCatching {
        val alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"
        val output = ByteArrayOutputStream()
        var accumulator = 0
        var bits = 0
        value.forEach { char ->
            if (char == '=') return@forEach
            val digit = alphabet.indexOf(char)
            if (digit < 0) throw IllegalArgumentException("Invalid base64")
            accumulator = (accumulator shl 6) or digit
            bits += 6
            if (bits >= 8) {
                bits -= 8
                output.write((accumulator shr bits) and 0xff)
                accumulator = accumulator and ((1 shl bits) - 1)
            }
        }
        String(output.toByteArray(), Charsets.UTF_8)
    }.getOrNull()
}

object RequestSyncPolicy {
    const val POLL_INTERVAL_MS = 20_000L
    const val MAX_RETRY_MS = 300_000L
    fun retryDelayMillis(failures: Int): Long {
        if (failures <= 0) return POLL_INTERVAL_MS
        val exponent = (failures - 1).coerceAtMost(4)
        return (POLL_INTERVAL_MS * (1L shl exponent)).coerceAtMost(MAX_RETRY_MS)
    }
}

/** Android port of CloudRequestClient. All network operations run on Dispatchers.IO. */
class CloudRequestsClient {
    companion object {
        const val DEFAULT_BASE_URL = "https://lyravoxen-pedidos.ferkt319.workers.dev"
        fun normalizeBaseUrl(value: String): String {
            var candidate = value.trim()
            if (candidate.isBlank()) return ""
            if (!candidate.contains("://")) candidate = "https://" + candidate
            return runCatching {
                val uri = URI(candidate)
                if (uri.scheme != "https" || uri.host.isNullOrBlank() || !uri.host.contains('.')) ""
                else "https://" + uri.host + if (uri.port > 0 && uri.port != 443) ":" + uri.port else ""
            }.getOrDefault("")
        }
        fun safeToken(value: String): String =
            value.filter { it in 'A'..'Z' || it in 'a'..'z' || it in '0'..'9' || it == '-' || it == '_' }.take(64)
    }

    suspend fun ping(baseUrl: String, token: String): Result<String> = withContext(Dispatchers.IO) {
        runCatching {
            val response = request(baseUrl, token, "/ping")
            when (response.first) {
                200 -> "Conectado."
                401 -> error("Senha incorreta. Confira o ADMIN_TOKEN configurado no serviço.")
                404 -> error("O endereço não parece ser o serviço de pedidos.")
                else -> error("O serviço respondeu HTTP " + response.first + ".")
            }
        }
    }

    suspend fun fetch(baseUrl: String, token: String, version: String): Result<CloudRequestBatch> =
        withContext(Dispatchers.IO) {
            runCatching {
                val query = "?v=" + URLEncoder.encode(version, "UTF-8")
                val response = request(baseUrl, token, "/pedidos" + query)
                if (response.first == 401) error("Senha incorreta (HTTP 401).")
                if (response.first !in 200..299) error("Erro HTTP " + response.first + " ao buscar pedidos.")
                val root = JSONObject(response.second)
                val items = root.optJSONArray("pedidos") ?: JSONArray()
                val result = mutableListOf<CloudRequestEnvelope>()
                for (index in 0 until items.length()) {
                    val item = items.optJSONObject(index) ?: continue
                    val id = item.optString("id")
                    if (id.isBlank()) continue
                    result.add(CloudRequestEnvelope(id, item.optString("text"), parseTimestamp(item.optString("at"))))
                }
                CloudRequestBatch(root.optString("v"), result)
            }
        }

    private fun request(baseUrl: String, token: String, path: String): Pair<Int, String> {
        val normalized = normalizeBaseUrl(baseUrl)
        require(normalized.isNotBlank()) { "Informe um endereço HTTPS válido do serviço de pedidos." }
        require(safeToken(token).length >= 12) { "Informe a senha do serviço (mínimo de 12 caracteres)." }
        val connection = (URL(normalized + path).openConnection() as HttpURLConnection).apply {
            requestMethod = "GET"
            connectTimeout = 6_000
            readTimeout = 12_000
            useCaches = false
            setRequestProperty("Authorization", "Bearer " + safeToken(token))
            setRequestProperty("Accept", "application/json")
            setRequestProperty("Cache-Control", "no-store")
        }
        return try {
            val code = connection.responseCode
            val stream = if (code in 200..299) connection.inputStream else connection.errorStream
            code to (stream?.bufferedReader(Charsets.UTF_8)?.use { it.readText() } ?: "")
        } finally {
            connection.disconnect()
        }
    }

    private fun parseTimestamp(value: String): Long {
        if (value.isBlank()) return System.currentTimeMillis()
        return runCatching {
            val format = java.text.SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'", Locale.US)
            format.timeZone = java.util.TimeZone.getTimeZone("UTC")
            format.parse(value)?.time ?: System.currentTimeMillis()
        }.getOrDefault(System.currentTimeMillis())
    }
}

/** Persistent local inbox. Requests remain visible and actionable while the network is unavailable. */
class CloudRequestStore(context: Context) {
    private val prefs = context.applicationContext.getSharedPreferences("lyravoxen_cloud_requests", Context.MODE_PRIVATE)
    private val mutations = kotlinx.coroutines.sync.Mutex()

    suspend fun all(): List<SongRequest> = withContext(Dispatchers.IO) {
        readAll()
    }

    suspend fun cloudVersion(): String = withContext(Dispatchers.IO) {
        prefs.getString("cloud_version", "") ?: ""
    }

    suspend fun setCloudVersion(value: String) = withContext(Dispatchers.IO) {
        mutations.withLock {
            check(prefs.edit().putString("cloud_version", value).commit()) {
                "Não foi possível atualizar a versão da caixa de pedidos."
            }
        }
    }

    suspend fun merge(batch: CloudRequestBatch): Int = withContext(Dispatchers.IO) {
        mutations.withLock {
            val pending = readAll().toMutableList()
            val seenIds = prefs.getStringSet("seen_cloud_ids", emptySet()).orEmpty().toMutableSet()
            val seenUrls = readSeenUrls()
            val now = System.currentTimeMillis()
            val added = mutableListOf<SongRequest>()
            batch.items.forEach { envelope ->
                if (!seenIds.add(envelope.id)) return@forEach
                RequestMessageParser.parse(envelope.text, envelope.id, envelope.receivedAt).forEach { request ->
                    if (request.url.isBlank()) {
                        added.add(request)
                    } else {
                        val key = request.url.lowercase(Locale.ROOT)
                        if (!seenUrls.containsKey(key)) {
                            seenUrls[key] = now
                            added.add(request)
                        }
                    }
                }
            }
            val seenArray = JSONArray()
            seenUrls.entries.sortedBy { it.value }.takeLast(1000)
                .forEach { entry -> seenArray.put(JSONObject().put("url", entry.key).put("at", entry.value)) }
            val pendingArray = JSONArray()
            (pending + added).forEach { item ->
                pendingArray.put(item.toJson())
            }
            val saved = prefs.edit()
                .putString("pending", pendingArray.toString())
                .putStringSet("seen_cloud_ids", seenIds.toList().takeLast(1000).toSet())
                .putString("seen_urls", seenArray.toString())
                .commit()
            check(saved) { "Não foi possível salvar os pedidos recebidos." }
            added.size
        }
    }

    suspend fun remove(id: String) = withContext(Dispatchers.IO) {
        mutations.withLock {
            val pendingArray = JSONArray()
            readAll().filterNot { it.id == id }.forEach { pendingArray.put(it.toJson()) }
            check(prefs.edit().putString("pending", pendingArray.toString()).commit()) {
                "Não foi possível remover o pedido local."
            }
        }
    }

    /** Corrupt inbox metadata must fail closed; never reinterpret it as an empty inbox. */
    private fun readAll(): List<SongRequest> {
        val array = JSONArray(prefs.getString("pending", "[]") ?: "[]")
        return (0 until array.length()).map { index ->
            val item = array.optJSONObject(index)
                ?: throw IllegalStateException("O índice local de pedidos contém um registro inválido.")
            val id = item.optString("id")
            require(id.isNotBlank()) { "O índice local de pedidos contém um identificador vazio." }
            SongRequest(id, item.optString("cloudId"), item.optString("group"),
                item.optString("name"), item.optString("url"), item.optLong("receivedAt"), item.optString("rawText"))
        }.sortedBy { it.receivedAt }
    }

    /** A corrupt deduplication index is also a storage failure, not an empty history. */
    private fun readSeenUrls(): MutableMap<String, Long> {
        val limit = System.currentTimeMillis() - 2L * 24L * 60L * 60L * 1000L
        val array = JSONArray(prefs.getString("seen_urls", "[]") ?: "[]")
        return buildMap {
            for (index in 0 until array.length()) {
                val item = array.optJSONObject(index)
                    ?: throw IllegalStateException("O índice de links já recebidos contém um registro inválido.")
                val url = item.optString("url")
                require(url.isNotBlank()) { "O índice de links já recebidos contém um link vazio." }
                val at = item.optLong("at", Long.MIN_VALUE)
                require(at > 0L) { "O índice de links já recebidos contém uma data inválida." }
                if (at >= limit) put(url, at)
            }
        }.toMutableMap()
    }

    private fun SongRequest.toJson(): JSONObject = JSONObject()
        .put("id", id).put("cloudId", cloudId).put("group", group).put("name", name)
        .put("url", url).put("receivedAt", receivedAt).put("rawText", rawText)
}
