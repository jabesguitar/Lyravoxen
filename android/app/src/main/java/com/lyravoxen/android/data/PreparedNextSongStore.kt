package com.lyravoxen.android.data

import android.content.Context
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

data class PreparedNextSong(
    val id: String,
    val title: String,
    val artist: String,
    val url: String,
    val createdAt: Long
)

object PreparedNextSongQueuePolicy {
    fun enqueue(items: List<PreparedNextSong>, song: PreparedNextSong): List<PreparedNextSong> {
        val index = items.indexOfFirst { it.id == song.id }
        if (index < 0) return items + song
        return items.toMutableList().apply { this[index] = song }
    }

    fun remove(items: List<PreparedNextSong>, id: String): List<PreparedNextSong> =
        items.filterNot { it.id == id }

    fun move(items: List<PreparedNextSong>, fromIndex: Int, toIndex: Int): List<PreparedNextSong> {
        if (fromIndex !in items.indices || toIndex !in items.indices || fromIndex == toIndex) return items
        return items.toMutableList().apply {
            val item = removeAt(fromIndex)
            add(toIndex, item)
        }
    }
}

/** Persistent, device-local queue of manually curated YouTube references; it never owns playback. */
class PreparedNextSongStore(context: Context) {
    private val prefs = context.applicationContext.getSharedPreferences(PREFERENCES, Context.MODE_PRIVATE)
    private val mutex = Mutex()

    suspend fun all(): List<PreparedNextSong> = withContext(Dispatchers.IO) { mutex.withLock { readAllStrict() } }

    suspend fun enqueue(song: PreparedNextSong): List<PreparedNextSong> = mutate {
        PreparedNextSongQueuePolicy.enqueue(it, song)
    }

    suspend fun remove(id: String): List<PreparedNextSong> = mutate {
        PreparedNextSongQueuePolicy.remove(it, id)
    }

    suspend fun move(fromIndex: Int, toIndex: Int): List<PreparedNextSong> = mutate {
        PreparedNextSongQueuePolicy.move(it, fromIndex, toIndex)
    }

    private suspend fun mutate(transform: (List<PreparedNextSong>) -> List<PreparedNextSong>): List<PreparedNextSong> =
        withContext(Dispatchers.IO) {
            mutex.withLock {
                transform(readAllStrict()).also(::writeAll)
            }
        }

    private fun readAllStrict(): List<PreparedNextSong> {
        val raw = prefs.getString(KEY, "[]") ?: "[]"
        val array = try {
            JSONArray(raw)
        } catch (error: Exception) {
            throw IllegalArgumentException("A fila local de próximas músicas contém JSON inválido; os dados foram preservados.", error)
        }
        val ids = HashSet<String>()
        return (0 until array.length()).map { index ->
            val item = array.optJSONObject(index)
                ?: throw IllegalArgumentException("Registro inválido na posição $index; a fila não foi alterada.")
            val id = item.get("id") as? String
                ?: throw IllegalArgumentException("ID inválido na posição $index.")
            val url = item.get("url") as? String
                ?: throw IllegalArgumentException("URL inválida para $id.")
            require(id.isNotBlank() && url.isNotBlank()) { "ID ou URL vazios na fila local." }
            require(ids.add(id)) { "A fila local contém IDs duplicados: $id." }
            val title = optionalString(item, "title")
            val artist = optionalString(item, "artist")
            val createdAt = if (!item.has("createdAt") || item.isNull("createdAt")) {
                0L // Legacy queue records predate the creation timestamp.
            } else {
                val createdAtValue = item.get("createdAt") as? Number
                    ?: throw IllegalArgumentException("Data de criação inválida para $id.")
                val value = createdAtValue.toLong()
                require(createdAtValue.toDouble() == value.toDouble() && value >= 0L) {
                    "Data de criação fora do formato permitido para $id."
                }
                value
            }
            PreparedNextSong(id, title, artist, url, createdAt)
        }
    }

    private fun optionalString(item: JSONObject, key: String): String {
        if (!item.has(key) || item.isNull(key)) return ""
        return item.get(key) as? String ?: throw IllegalArgumentException("Campo '$key' inválido.")
    }

    private fun writeAll(items: List<PreparedNextSong>) {
        val array = JSONArray()
        items.forEach { song ->
            array.put(
                JSONObject()
                    .put("id", song.id)
                    .put("title", song.title)
                    .put("artist", song.artist)
                    .put("url", song.url)
                    .put("createdAt", song.createdAt)
            )
        }
        check(prefs.edit().putString(KEY, array.toString()).commit()) {
            "Não foi possível persistir a fila local de próximas músicas."
        }
    }

    private companion object {
        const val PREFERENCES = "lyravoxen_prepared_next_queue"
        const val KEY = "songs"
    }
}
