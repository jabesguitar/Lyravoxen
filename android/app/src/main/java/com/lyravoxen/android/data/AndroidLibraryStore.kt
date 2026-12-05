package com.lyravoxen.android.data

import android.content.Context
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

data class SavedSong(
    val id: String,
    val title: String,
    val artist: String,
    val url: String,
    val lyrics: String,
    val updatedAt: Long,
    val audioUris: String = "",
    val author: String = "",
    val timingCuesMs: List<Long> = emptyList(),
    val leadOffsetMs: Long = 0L,
    val folder: String = ""
)

/**
 * Backward-compatible JSON library store.
 *
 * All disk-backed SharedPreferences reads, JSON parsing and writes execute on Dispatchers.IO.
 * A single mutex protects read-modify-write operations so concurrent saves/deletes cannot
 * overwrite each other's updates. The existing preference key and JSON schema are preserved.
 */
class AndroidLibraryStore(context: Context) {
    private val prefs = context.applicationContext.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
    private val mutations = Mutex()

    suspend fun all(): List<SavedSong> = withContext(Dispatchers.IO) {
        readAll()
    }

    suspend fun save(song: SavedSong) = withContext(Dispatchers.IO) {
        mutations.withLock {
            val songs = readAll().filterNot { it.id == song.id }.toMutableList()
            songs.add(song.copy(updatedAt = System.currentTimeMillis()))
            writeAll(songs)
        }
    }

    suspend fun delete(id: String) = withContext(Dispatchers.IO) {
        mutations.withLock {
            writeAll(readAll().filterNot { it.id == id })
        }
    }

    private fun readAll(): List<SavedSong> = runCatching {
        val array = JSONArray(prefs.getString("songs", "[]"))
        (0 until array.length()).map { i ->
            val item = array.getJSONObject(i)
            val cues = item.optJSONArray("timingCuesMs")
            val timingCues = if (cues == null) emptyList() else
                (0 until cues.length()).map { index -> cues.optLong(index, -1L).takeIf { it >= 0L } ?: -1L }
            SavedSong(item.optString("id"), item.optString("title"), item.optString("artist"),
                item.optString("url"), item.optString("lyrics"), item.optLong("updatedAt"), item.optString("audioUris"),
                item.optString("author"), timingCues, item.optLong("leadOffsetMs", 0L).coerceIn(0L, 3_000L),
                item.optString("folder"))
        }.sortedByDescending { it.updatedAt }
    }.getOrDefault(emptyList())

    private fun writeAll(songs: List<SavedSong>) {
        val array = JSONArray()
        songs.forEach { song ->
            array.put(JSONObject().put("id", song.id).put("title", song.title).put("artist", song.artist)
                .put("url", song.url).put("lyrics", song.lyrics).put("updatedAt", song.updatedAt)
                .put("audioUris", song.audioUris).put("author", song.author)
                .put("timingCuesMs", JSONArray().apply { song.timingCuesMs.forEach { put(it) } })
                .put("leadOffsetMs", song.leadOffsetMs.coerceIn(0L, 3_000L))
                .put("folder", song.folder))
        }
        // commit() is intentional here: the IO dispatcher and mutex make completion observable
        // before the next read-modify-write operation. This avoids apply() write races.
        check(prefs.edit().putString("songs", array.toString()).commit()) {
            "Não foi possível gravar a biblioteca local."
        }
    }
}
