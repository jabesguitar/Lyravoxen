package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import org.json.JSONArray
import org.json.JSONObject
import java.io.File
import java.io.FileOutputStream
import java.io.InputStream
import java.net.HttpURLConnection
import java.net.URI
import java.net.URL
import java.security.MessageDigest
import java.util.Locale
import java.util.UUID

/** Pure policy and metadata for temporary offline copies of song requests. */
object OfflineRequestPolicy {
    const val DEFAULT_TTL_DAYS = 14
    val allowedTtlDays = setOf(7, 14, 30)

    fun expiresAt(savedAt: Long, ttlDays: Int): Long {
        require(ttlDays in allowedTtlDays) { "Validade deve ser 7, 14 ou 30 dias." }
        return savedAt + ttlDays.toLong() * 24L * 60L * 60L * 1000L
    }

    fun isExpired(expiresAt: Long, now: Long): Boolean = expiresAt <= now

    /** Only direct HTTP(S) files are candidates. YouTube and known streaming pages are rejected. */
    fun validateDirectDownloadUrl(value: String): String {
        val uri = runCatching { URI(value.trim()) }.getOrNull() ?: return ""
        val scheme = uri.scheme?.lowercase(Locale.ROOT)
        val host = uri.host?.lowercase(Locale.ROOT).orEmpty()
        if (scheme != "https") return ""
        if (host.isBlank() || !host.contains(".")) return ""
        if (host == "youtube.com" || host.endsWith(".youtube.com") || host == "youtu.be" ||
            host.endsWith(".youtu.be") || host == "googlevideo.com" || host.endsWith(".googlevideo.com")) return ""
        if (uri.userInfo != null) return ""
        return uri.toASCIIString()
    }

    fun safeFileName(value: String): String {
        val cleaned = value.replace(Regex("[\\\\/:*?\"<>|\\p{Cntrl}]"), "_").trim().trim('.').take(100)
        return cleaned.ifBlank { "pedido-audio" }
    }

    fun isAudioMime(mime: String): Boolean {
        val normalized = mime.substringBefore(';').trim().lowercase(Locale.ROOT)
        return normalized.startsWith("audio/") || normalized in setOf("application/octet-stream", "binary/octet-stream")
    }
}

data class OfflineRequestCopy(
    val requestId: String, val title: String, val sourceUrl: String, val localPath: String,
    val mimeType: String, val sizeBytes: Long, val sha256: String, val savedAt: Long,
    val expiresAt: Long, val ttlDays: Int, val imported: Boolean = false
)

data class OfflineRequestRefreshResult(
    val copies: List<OfflineRequestCopy>,
    val expiredRemovedCount: Int
)

/** App-private storage. Inbox entries are deliberately kept in CloudRequestStore. */
class OfflineRequestStore(context: Context) {
    private val appContext = context.applicationContext
    // Keep construction side-effect free: directory creation happens inside IO save operations.
    private val root = File(appContext.filesDir, "offline-requests")
    private val metadata = File(root, "index.json")
    private val indexBackup = File(root, "index.json.bak")
    private val lock = Any()
    @Volatile private var storageErrorMessage: String? = null

    /** Non-null when the catalog could not be read safely; stored audio files are left untouched. */
    fun storageWarning(): String? = storageErrorMessage

    /** Safe UI snapshot: keeps the legacy non-throwing contract and exposes failures via storageWarning(). */
    fun all(now: Long = System.currentTimeMillis()): List<OfflineRequestCopy> = try {
        allStrict(now)
    } catch (error: Exception) {
        storageErrorMessage = error.message ?: "O índice da biblioteca offline não pôde ser lido."
        emptyList()
    }

    /**
     * Strict catalog read for readiness gates and mutations. A corrupt/unreadable index must
     * propagate so callers do not mistake a storage failure for a successfully loaded empty library.
     * Individual audio files that fail integrity checks remain hidden but are preserved and warned.
     */
    fun allStrict(now: Long = System.currentTimeMillis()): List<OfflineRequestCopy> = synchronized(lock) {
        val records = readRecords()
        val verified = records.filter(::hasVerifiedAudio)
        val invalidCount = records.size - verified.size
        storageErrorMessage = invalidCount.takeIf { it > 0 }?.let {
            "$it arquivo(s) offline falharam na verificação de integridade (tamanho/SHA-256). Os arquivos foram preservados para recuperação."
        }
        verified.filter { !OfflineRequestPolicy.isExpired(it.expiresAt, now) }
            .sortedByDescending { it.savedAt }
    }

    fun find(requestId: String): OfflineRequestCopy? = all().firstOrNull { it.requestId == requestId }

    /** Returns an existing copy only after its stored size and SHA-256 have been revalidated. */
    fun findAny(requestId: String): OfflineRequestCopy? = synchronized(lock) {
        try {
            val records = readRecords()
            val candidate = records.firstOrNull { it.requestId == requestId } ?: return@synchronized null
            if (hasVerifiedAudio(candidate)) {
                storageErrorMessage = null
                candidate
            } else {
                storageErrorMessage = "A cópia offline de $requestId falhou na verificação de integridade (tamanho/SHA-256). O arquivo foi preservado."
                null
            }
        } catch (error: Exception) {
            storageErrorMessage = error.message ?: "O índice da biblioteca offline não pôde ser lido."
            null
        }
    }

    fun saveDirectAudio(requestId: String, title: String, sourceUrl: String, ttlDays: Int = OfflineRequestPolicy.DEFAULT_TTL_DAYS,
                       maxBytes: Long = DEFAULT_MAX_BYTES): Result<OfflineRequestCopy> = runCatching {
        require(requestId.isNotBlank()) { "Pedido sem identificador." }
        require(ttlDays in OfflineRequestPolicy.allowedTtlDays) { "Validade deve ser 7, 14 ou 30 dias." }
        require(maxBytes in 1..DEFAULT_MAX_BYTES) { "Limite de download inválido." }
        findAny(requestId)?.let { existing ->
            if (!OfflineRequestPolicy.isExpired(existing.expiresAt, System.currentTimeMillis())) return@runCatching existing
        }
        val safeUrl = OfflineRequestPolicy.validateDirectDownloadUrl(sourceUrl)
        require(safeUrl.isNotBlank()) { "Este link não é um arquivo direto permitido. Links do YouTube não são baixados." }
        val connection = openConnection(safeUrl)
        try {
            val code = connection.responseCode
            require(code in 200..299) { "Download respondeu HTTP $code." }
            require(OfflineRequestPolicy.isAudioMime(connection.contentType.orEmpty())) { "O endereço não retornou um arquivo de áudio." }
            require(!connection.contentType.orEmpty().substringBefore(";").equals("application/octet-stream", true) ||
                safeUrl.substringBefore("?").substringAfterLast("/", "").contains(".")) {
                "O servidor não informou que o conteúdo é áudio; o pedido original foi preservado."
            }
            val declaredLength = connection.contentLengthLong
            require(declaredLength <= 0L || declaredLength <= maxBytes) { "Arquivo excede o limite permitido de ${maxBytes / (1024 * 1024)} MB." }
            val extension = extensionFor(connection.contentType.orEmpty(), safeUrl)
            connection.inputStream.use { input -> writeCompletedCopy(requestId, title, safeUrl, input, connection.contentType.orEmpty(), ttlDays, maxBytes, extension, false) }
        } finally { connection.disconnect() }
    }

    fun importAudio(requestId: String, title: String, uri: Uri, ttlDays: Int = OfflineRequestPolicy.DEFAULT_TTL_DAYS,
                    maxBytes: Long = DEFAULT_MAX_BYTES): Result<OfflineRequestCopy> = runCatching {
        require(requestId.isNotBlank()) { "Pedido sem identificador." }
        require(ttlDays in OfflineRequestPolicy.allowedTtlDays) { "Validade deve ser 7, 14 ou 30 dias." }
        require(maxBytes in 1..DEFAULT_MAX_BYTES) { "Limite de importação inválido." }
        val mime = appContext.contentResolver.getType(uri).orEmpty()
        val displayName = queryDisplayName(uri).orEmpty()
        val extension = displayName.substringAfterLast('.', "").lowercase(Locale.ROOT)
        require(mime.startsWith("audio/") || extension in setOf("mp3", "wav", "m4a", "aac", "ogg", "flac")) {
            "Selecione um arquivo de áudio MP3, WAV ou outro formato compatível."
        }
        val input = appContext.contentResolver.openInputStream(uri) ?: error("Não foi possível ler o arquivo selecionado.")
        input.use { writeCompletedCopy(requestId, title.ifBlank { displayName }, uri.toString(), it, mime, ttlDays, maxBytes,
            extension.takeIf { ext -> ext.matches(Regex("[a-z0-9]{2,5}")) } ?: extensionFor(mime, displayName), true) }
    }

    /**
     * Atomic strict refresh: cleanup and verified read share the same store lock so saves/imports
     * cannot interleave between expiry cleanup and snapshot creation.
     */
    fun refreshResult(now: Long = System.currentTimeMillis()): OfflineRequestRefreshResult = synchronized(lock) {
        val removed = purgeExpired(now)
        val copies = allStrict(now)
        OfflineRequestRefreshResult(copies, removed)
    }

    fun refreshStrict(now: Long = System.currentTimeMillis()): List<OfflineRequestCopy> =
        refreshResult(now).copies

    /** Deletes expired copies only; it never removes inbox requests. */
    fun purgeExpired(now: Long = System.currentTimeMillis()): Int = synchronized(lock) {
        if (!root.exists()) {
            storageErrorMessage = null
            return@synchronized 0
        }

        val records = readRecords()
        val kept = mutableListOf<OfflineRequestCopy>()
        val expiredToRemove = mutableListOf<OfflineRequestCopy>()
        records.forEach { record ->
            val localFile = managedFile(record.localPath)
            if (OfflineRequestPolicy.isExpired(record.expiresAt, now)) {
                if (localFile?.isFile == true && !hasVerifiedAudio(record)) {
                    storageErrorMessage = "Uma cópia offline expirada falhou na verificação de integridade e foi preservada para recuperação."
                    kept += record
                } else {
                    expiredToRemove += record
                }
            } else if (localFile?.isFile == true) {
                kept += record
            }
        }

        // Persist and read back the catalog before deleting any audio. If either step fails,
        // every expired file remains on disk and can still be recovered from the old index/backup.
        writeRecords(kept)
        val committedIds = readRecords().mapTo(mutableSetOf()) { it.requestId }
        check(expiredToRemove.none { it.requestId in committedIds }) {
            "A limpeza de cópias expiradas não foi confirmada pela leitura do catálogo offline."
        }

        expiredToRemove.forEach { record -> managedFile(record.localPath)?.delete() }
        expiredToRemove.size
    }

    fun remove(requestId: String): Boolean = synchronized(lock) {
        val records = readRecords()
        val target = records.firstOrNull { it.requestId == requestId } ?: return@synchronized false
        // Commit and read back the catalog before deleting audio. Any write/readback failure
        // leaves the source bytes intact so the user can recover the copy.
        writeRecords(records.filterNot { it.requestId == requestId })
        check(readRecords().none { it.requestId == requestId }) {
            "A remoção não foi confirmada pela leitura do catálogo offline."
        }
        managedFile(target.localPath)?.delete()
        true
    }

    private fun writeCompletedCopy(requestId: String, title: String, source: String, input: InputStream, mime: String,
                                   ttlDays: Int, maxBytes: Long, extension: String, imported: Boolean): OfflineRequestCopy {
        if (!root.exists() && !root.mkdirs()) error("Não foi possível criar a biblioteca offline.")
        val id = UUID.randomUUID().toString()
        val safeTitle = OfflineRequestPolicy.safeFileName(title)
        val finalFile = File(root, "$safeTitle-$id.$extension")
        val partialFile = File(root, "$id.part")
        val digest = MessageDigest.getInstance("SHA-256")
        var total = 0L
        try {
            FileOutputStream(partialFile).use { output ->
                val buffer = ByteArray(DEFAULT_BUFFER_SIZE)
                while (true) {
                    val count = input.read(buffer)
                    if (count < 0) break
                    total += count
                    require(total <= maxBytes) { "Arquivo excede o limite permitido." }
                    digest.update(buffer, 0, count)
                    output.write(buffer, 0, count)
                }
                output.fd.sync()
            }
            require(total > 0L) { "O arquivo recebido está vazio." }
            val detectedMime = sniffAudioMime(partialFile, mime, extension)
            require(detectedMime.isNotBlank()) { "O conteúdo recebido não parece ser um áudio válido." }
            if (!partialFile.renameTo(finalFile)) error("Não foi possível concluir a gravação do arquivo.")
            val now = System.currentTimeMillis()
            val record = OfflineRequestCopy(requestId, title.ifBlank { safeTitle }, source, finalFile.absolutePath, detectedMime,
                total, digest.digest().joinToString("") { "%02x".format(it) }, now,
                OfflineRequestPolicy.expiresAt(now, ttlDays), ttlDays, imported)
            synchronized(lock) {
                val records = readRecords()
                val old = records.firstOrNull { it.requestId == requestId }
                writeRecords(records.filterNot { it.requestId == requestId } + record)
                old?.let { previous ->
                    val previousFile = managedFile(previous.localPath)
                    if (previousFile?.isFile == true && !hasVerifiedAudio(previous)) {
                        storageErrorMessage = "A cópia offline anterior de $requestId falhou na verificação de integridade e foi preservada para recuperação."
                    } else {
                        previousFile?.delete()
                    }
                }
            }
            return record
        } catch (error: Throwable) {
            partialFile.delete(); finalFile.delete(); throw error
        }
    }


    private fun sniffAudioMime(file: File, declaredMime: String, extension: String): String {
        val header = ByteArray(16)
        val count = file.inputStream().use { it.read(header) }
        val bytes = header.copyOf(count.coerceAtLeast(0))
        val ext = extension.lowercase(Locale.ROOT)
        val valid = when (ext) {
            "mp3" -> bytes.size >= 3 && (
                (bytes[0] == 0x49.toByte() && bytes[1] == 0x44.toByte() && bytes[2] == 0x33.toByte()) ||
                (bytes[0] == 0xFF.toByte() && (bytes[1].toInt() and 0xE0) == 0xE0)
            )
            "wav" -> bytes.size >= 12 && String(bytes, 0, 4, Charsets.US_ASCII) == "RIFF" &&
                String(bytes, 8, 4, Charsets.US_ASCII) == "WAVE"
            "m4a", "mp4" -> bytes.size >= 8 && String(bytes, 4, 4, Charsets.US_ASCII) == "ftyp"
            "ogg" -> bytes.size >= 4 && String(bytes, 0, 4, Charsets.US_ASCII) == "OggS"
            "flac" -> bytes.size >= 4 && String(bytes, 0, 4, Charsets.US_ASCII) == "fLaC"
            "aac" -> bytes.size >= 2 && bytes[0] == 0xFF.toByte() && (bytes[1].toInt() and 0xF6) == 0xF0
            else -> declaredMime.substringBefore(';').startsWith("audio/") && bytes.isNotEmpty()
        }
        if (!valid) return ""
        return when (ext) {
            "mp3" -> "audio/mpeg"
            "wav" -> "audio/wav"
            "m4a", "mp4" -> "audio/mp4"
            "ogg" -> "audio/ogg"
            "flac" -> "audio/flac"
            "aac" -> "audio/aac"
            else -> declaredMime.substringBefore(';').ifBlank { "audio/*" }
        }
    }

    private fun openConnection(url: String): HttpURLConnection {
        var current = url
        repeat(MAX_REDIRECTS + 1) { attempt ->
            val connection = (URL(current).openConnection() as HttpURLConnection).apply {
                requestMethod = "GET"; connectTimeout = CONNECT_TIMEOUT_MS; readTimeout = READ_TIMEOUT_MS
                instanceFollowRedirects = false; useCaches = false
                setRequestProperty("Accept", "audio/*,application/octet-stream;q=0.8")
                setRequestProperty("User-Agent", "Lyravoxen-Android")
            }
            val code = connection.responseCode
            if (code in 300..399) {
                val location = connection.getHeaderField("Location"); connection.disconnect()
                require(attempt < MAX_REDIRECTS && !location.isNullOrBlank()) { "Redirecionamento excessivo ou inválido." }
                val target = URL(URL(current), location).toString()
                current = OfflineRequestPolicy.validateDirectDownloadUrl(target)
                require(current.isNotBlank()) { "Redirecionamento para destino não permitido." }
            } else return connection
        }
        error("Não foi possível abrir o download.")
    }

    private fun queryDisplayName(uri: Uri): String? = appContext.contentResolver.query(uri,
        arrayOf(android.provider.OpenableColumns.DISPLAY_NAME), null, null, null)?.use { cursor ->
        if (cursor.moveToFirst()) cursor.getString(0) else null
    }

    private fun extensionFor(mime: String, source: String): String {
        val fromMime = android.webkit.MimeTypeMap.getSingleton().getExtensionFromMimeType(mime.substringBefore(';').trim())
        val fromPath = runCatching { URI(source).path.substringAfterLast('.', "") }.getOrDefault("")
        val candidate = (fromMime ?: fromPath).lowercase(Locale.ROOT)
        return candidate.takeIf { it.matches(Regex("[a-z0-9]{2,5}")) } ?: "audio"
    }

    private fun managedFile(path: String): File? = runCatching {
        val rootPath = root.canonicalFile
        val candidate = File(path).canonicalFile
        candidate.takeIf { it.path.startsWith(rootPath.path + File.separator) }
    }.getOrNull()

    /**
     * Revalidates metadata against the actual file using a fixed-size buffer.
     * A failed check never deletes or rewrites the audio: callers simply do not expose it
     * as a playable offline copy and retain the index for diagnosis/recovery.
     */
    private fun hasVerifiedAudio(record: OfflineRequestCopy): Boolean {
        val file = managedFile(record.localPath) ?: return false
        if (!file.isFile || record.sizeBytes <= 0L || file.length() != record.sizeBytes) return false
        val expected = record.sha256.lowercase(Locale.ROOT)
        if (!expected.matches(Regex("[0-9a-f]{64}"))) return false

        val digest = MessageDigest.getInstance("SHA-256")
        return runCatching {
            file.inputStream().buffered(64 * 1024).use { input ->
                val buffer = ByteArray(64 * 1024)
                while (true) {
                    val count = input.read(buffer)
                    if (count < 0) break
                    digest.update(buffer, 0, count)
                }
            }
            val actual = digest.digest().joinToString("") { "%02x".format(it) }
            MessageDigest.isEqual(
                actual.toByteArray(Charsets.US_ASCII),
                expected.toByteArray(Charsets.US_ASCII)
            )
        }.getOrDefault(false)
    }

    private fun decodeRecords(file: File): List<OfflineRequestCopy> {
        val array = JSONArray(file.readText())
        return (0 until array.length()).mapNotNull { index ->
            val item = array.optJSONObject(index) ?: return@mapNotNull null
            val requestId = item.optString("requestId")
            val localPath = item.optString("localPath")
            if (requestId.isBlank() || localPath.isBlank()) return@mapNotNull null
            OfflineRequestCopy(requestId, item.optString("title"), item.optString("sourceUrl"),
                localPath, item.optString("mimeType"), item.optLong("sizeBytes"), item.optString("sha256"),
                item.optLong("savedAt"), item.optLong("expiresAt"), item.optInt("ttlDays", OfflineRequestPolicy.DEFAULT_TTL_DAYS),
                item.optBoolean("imported"))
        }
    }

    private fun readRecords(): List<OfflineRequestCopy> {
        if (!metadata.isFile) {
            if (!indexBackup.isFile) return emptyList()
            val recovered = decodeRecords(indexBackup)
            indexBackup.copyTo(metadata, overwrite = true)
            return recovered
        }

        return try {
            decodeRecords(metadata)
        } catch (primaryError: Throwable) {
            if (!indexBackup.isFile) {
                throw IllegalStateException(
                    "O índice offline está corrompido. Os arquivos foram preservados; não foi criada uma biblioteca vazia.",
                    primaryError
                )
            }
            val recovered = try {
                decodeRecords(indexBackup)
            } catch (backupError: Throwable) {
                throw IllegalStateException(
                    "O índice offline principal e sua cópia de segurança estão inválidos. Os arquivos foram preservados.",
                    backupError
                )
            }
            val damaged = File(root, "index.json.corrupt-${System.currentTimeMillis()}")
            if (!metadata.renameTo(damaged)) metadata.copyTo(damaged, overwrite = false)
            indexBackup.copyTo(metadata, overwrite = true)
            recovered
        }
    }

    private fun writeRecords(records: List<OfflineRequestCopy>) {
        val temp = File(root, "index.json.tmp")
        val array = JSONArray()
        records.forEach { record -> array.put(JSONObject().put("requestId", record.requestId).put("title", record.title)
            .put("sourceUrl", record.sourceUrl).put("localPath", record.localPath).put("mimeType", record.mimeType)
            .put("sizeBytes", record.sizeBytes).put("sha256", record.sha256).put("savedAt", record.savedAt)
            .put("expiresAt", record.expiresAt).put("ttlDays", record.ttlDays).put("imported", record.imported)) }
        FileOutputStream(temp).use { output ->
            output.write(array.toString().toByteArray(Charsets.UTF_8))
            output.fd.sync()
        }

        if (metadata.isFile) {
            if (indexBackup.exists() && !indexBackup.delete()) {
                temp.delete()
                error("Não foi possível preparar a cópia de segurança da biblioteca offline.")
            }
            if (!metadata.renameTo(indexBackup)) {
                temp.delete()
                error("Não foi possível preservar o índice atual da biblioteca offline.")
            }
        }
        if (!temp.renameTo(metadata)) {
            if (indexBackup.isFile && !metadata.exists()) indexBackup.renameTo(metadata)
            temp.delete()
            error("Não foi possível concluir a atualização segura do índice offline.")
        }
    }

    companion object {
        const val DEFAULT_MAX_BYTES = 100L * 1024L * 1024L
        private const val CONNECT_TIMEOUT_MS = 10_000
        private const val READ_TIMEOUT_MS = 30_000
        private const val MAX_REDIRECTS = 5
    }
}