package com.lyravoxen.android.data

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL
import java.net.URLEncoder

data class BibleBookItem(val name: String, val slug: String, val chapters: Int)
data class BibleChapterData(val version: String, val book: String, val chapter: Int, val verses: List<String>, val copyright: String)

class BibleRepository(context: android.content.Context) {
    private val cache = context.getSharedPreferences("lyravoxen_bible_cache", android.content.Context.MODE_PRIVATE)
    private val versions = listOf(
        "alm1911" to "Almeida 1911 histórica (domínio público)",
        "almeida-livre" to "Bíblia Livre — Almeida 1819 (CC BY)",
        "bpm" to "Bíblia Portuguesa Mundial (domínio público)",
        "blpt" to "Bíblia Livre Para Todos (CC BY-SA 4.0)"
    )
    fun availableVersions() = versions

    suspend fun books(): Result<List<BibleBookItem>> = withContext(Dispatchers.IO) {
        runCatching {
            val cached = cache.getString("books", null)
            val root = JSONObject(cached ?: get("https://api.midvash.com/v1/books").also { cache.edit().putString("books", it).apply() })
            val data = root.getJSONArray("data")
            (0 until data.length()).mapNotNull { i ->
                val item = data.getJSONObject(i)
                fun localized(key: String): String {
                    val value = item.opt(key)
                    if (value is String) return value
                    if (value is JSONObject) return value.optString("pt-br", value.optString("pt", value.optString("en")))
                    return ""
                }
                val name = localized("name")
                val slug = localized("slug")
                val chapters = item.optInt("chapters")
                if (name.isNotBlank() && slug.isNotBlank() && chapters > 0) BibleBookItem(name, slug, chapters) else null
            }
        }
    }

    suspend fun chapter(version: String, book: BibleBookItem, chapter: Int): Result<BibleChapterData> = withContext(Dispatchers.IO) {
        runCatching {
            require(chapter in 1..book.chapters) { "Capítulo fora do intervalo." }
            val url = "https://api.midvash.com/v1/${enc(version)}/${enc(book.slug)}/$chapter"
            val cacheKey = "$version:${book.slug}:$chapter"
            val body = cache.getString(cacheKey, null) ?: get(url).also { cache.edit().putString(cacheKey, it).apply() }
            val root = JSONObject(body)
            if (root.has("error")) error(root.optJSONObject("error")?.optString("message") ?: "A fonte bíblica recusou a referência.")
            val data = root.getJSONObject("data")
            val versesJson = data.getJSONArray("verses")
            val verses = (0 until versesJson.length()).map { versesJson.optString(it) }
            val meta = root.optJSONObject("meta")
            BibleChapterData(data.optString("version", version), data.optString("bookName", book.name),
                chapter, verses, meta?.optString("copyright").orEmpty())
        }
    }

    suspend fun parseReference(text: String): Result<String?> = withContext(Dispatchers.IO) {
        runCatching {
            val root = JSONObject(get("https://api.midvash.com/v1/parse?q=${enc(text)}"))
            val data = root.optJSONObject("data") ?: return@runCatching null
            val slug = data.optString("book_slug")
            val chapter = data.optInt("chapter")
            if (slug.isBlank() || chapter < 1) return@runCatching null
            val start = data.optInt("verse_start", 0)
            val end = data.optInt("verse_end", 0)
            slug.replace('-', ' ') + " " + chapter +
                if (start > 0) ":$start" + if (end > start) "-$end" else "" else ""
        }
    }

    private fun get(address: String): String {
        val connection = URL(address).openConnection() as HttpURLConnection
        connection.connectTimeout = 15000
        connection.readTimeout = 20000
        connection.setRequestProperty("Accept", "application/json")
        return try {
            val code = connection.responseCode
            val stream = if (code in 200..299) connection.inputStream else connection.errorStream
            val body = stream.bufferedReader().use { it.readText() }
            if (code !in 200..299) error("HTTP $code: $body")
            body
        } finally { connection.disconnect() }
    }
    private fun enc(value: String) = URLEncoder.encode(value, "UTF-8")
}
