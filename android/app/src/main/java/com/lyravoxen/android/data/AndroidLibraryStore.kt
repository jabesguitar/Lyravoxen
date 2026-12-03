package com.lyravoxen.android.data

import android.content.Context
import org.json.JSONArray
import org.json.JSONObject

data class SavedSong(
    val id: String,
    val title: String,
    val artist: String,
    val url: String,
    val lyrics: String,
    val updatedAt: Long,
    val audioUris: String = ""
)

class AndroidLibraryStore(context: Context) {
    private val prefs = context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)

    fun all(): List<SavedSong> = runCatching {
        val array = JSONArray(prefs.getString("songs", "[]"))
        (0 until array.length()).map { i ->
            val item = array.getJSONObject(i)
            SavedSong(item.optString("id"), item.optString("title"), item.optString("artist"),
                item.optString("url"), item.optString("lyrics"), item.optLong("updatedAt"), item.optString("audioUris"))
        }.sortedByDescending { it.updatedAt }
    }.getOrDefault(emptyList())

    fun save(song: SavedSong) {
        val songs = all().filterNot { it.id == song.id }.toMutableList()
        songs.add(song.copy(updatedAt = System.currentTimeMillis()))
        val array = JSONArray()
        songs.forEach { s ->
            array.put(JSONObject().put("id", s.id).put("title", s.title).put("artist", s.artist)
                .put("url", s.url).put("lyrics", s.lyrics).put("updatedAt", s.updatedAt).put("audioUris", s.audioUris))
        }
        prefs.edit().putString("songs", array.toString()).apply()
    }

    fun delete(id: String) {
        val array = JSONArray()
        all().filterNot { it.id == id }.forEach { s ->
            array.put(JSONObject().put("id", s.id).put("title", s.title).put("artist", s.artist)
                .put("url", s.url).put("lyrics", s.lyrics).put("updatedAt", s.updatedAt).put("audioUris", s.audioUris))
        }
        prefs.edit().putString("songs", array.toString()).apply()
    }
}
