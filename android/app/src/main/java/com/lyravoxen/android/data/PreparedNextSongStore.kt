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

    suspend fun all(): List<PreparedNextSong> = withContext(Dispatchers.IO) { readAll() }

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
                transform(readAll()).also(::writeAll)
            }
        }

    private fun readAll(): List<PreparedNextSong> = runCatching {
        val array = JSONArray(prefs.getString(KEY, "[]"))
        (0 until array.length()).mapNotNull { index ->
            val item = array.optJSONObject(index) ?: return@mapNotNull null
            val id = item.optString("id")
            val url = item.optString("url")
            if (id.isBlank() || url.isBlank()) return@mapNotNull null
            PreparedNextSong(
                id = id,
                title = item.optString("title"),
                artist = item.optString("artist"),
                url = url,
                createdAt = item.optLong("createdAt", 0L)
            )
        }
    }.getOrDefault(emptyList())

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
