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

data class LibraryBackupMergeResult(
    val added: Int,
    val updated: Int,
    val unchanged: Int,
    val songs: List<SavedSong>
)

/**
 * Backward-compatible JSON library store.
 *
 * All disk-backed SharedPreferences reads, JSON parsing and writes execute on Dispatchers.IO.
 * A single mutex protects read-modify-write operations. Reads are strict: malformed local data
 * is never interpreted as an empty library, so a save/delete/import cannot overwrite corruption.
 */
class AndroidLibraryStore(context: Context) {
    private val prefs = context.applicationContext.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
    private val mutations = Mutex()

    suspend fun all(): List<SavedSong> = withContext(Dispatchers.IO) {
        mutations.withLock { readAllStrict() }
    }

    suspend fun save(song: SavedSong) = withContext(Dispatchers.IO) {
        mutations.withLock {
            val songs = readAllStrict().filterNot { it.id == song.id }.toMutableList()
            songs.add(song.copy(updatedAt = System.currentTimeMillis()))
            writeAll(songs)
        }
    }

    suspend fun delete(id: String) = withContext(Dispatchers.IO) {
        mutations.withLock {
            writeAll(readAllStrict().filterNot { it.id == id })
        }
    }

    suspend fun exportBackup(): String = withContext(Dispatchers.IO) {
        mutations.withLock {
            LibraryBackupCodec.encode(readAllStrict(), System.currentTimeMillis())
        }
    }

    suspend fun mergeBackup(json: String): LibraryBackupMergeResult = withContext(Dispatchers.IO) {
        mutations.withLock {
            // Decode the complete external document and read the complete local library before
            // constructing or committing a replacement. Any validation error leaves local bytes untouched.
            val imported = LibraryBackupCodec.decode(json)
            val local = readAllStrict()
            val localById = local.associateBy { it.id }
            var added = 0
            var updated = 0
            var unchanged = 0
            imported.forEach { incoming ->
                val current = localById[incoming.id]
                when {
                    current == null -> added++
                    incoming.updatedAt > current.updatedAt -> updated++
                    else -> unchanged++
                }
            }
            val merged = LibraryBackupCodec.merge(local, imported)
            if (added > 0 || updated > 0) writeAll(merged)
            LibraryBackupMergeResult(added, updated, unchanged, merged)
        }
    }

    private fun readAllStrict(): List<SavedSong> {
        val raw = prefs.getString("songs", "[]") ?: "[]"
        val array = try {
            JSONArray(raw)
        } catch (error: Exception) {
            throw IllegalArgumentException("A biblioteca local contém JSON inválido; os dados originais foram preservados.", error)
        }
        val ids = HashSet<String>()
        val songs = (0 until array.length()).map { index ->
            val item = array.optJSONObject(index)
                ?: throw IllegalArgumentException("Registro inválido na posição $index; a biblioteca não foi alterada.")
            val id = item.requiredString("id")
            require(id.isNotBlank()) { "Registro sem ID na posição $index." }
            require(ids.add(id)) { "A biblioteca local contém IDs duplicados: $id." }
            val updatedAt = item.requiredLong("updatedAt")
            require(updatedAt >= 0L) { "Data de atualização inválida para $id." }
            val cues = if (!item.has("timingCuesMs") || item.isNull("timingCuesMs")) {
                emptyList()
            } else {
                val cueArray = item.optJSONArray("timingCuesMs")
                    ?: throw IllegalArgumentException("Marcadores temporais inválidos para $id.")
                (0 until cueArray.length()).map { cueIndex ->
                    val cue = cueArray.get(cueIndex) as? Number
                        ?: throw IllegalArgumentException("Marcador temporal inválido para $id.")
                    val value = cue.toLong()
                    require(cue.toDouble() == value.toDouble() && value >= -1L) {
                        "Marcador temporal fora do formato permitido para $id."
                    }
                    value
                }
            }
            val leadOffset = if (item.has("leadOffsetMs") && !item.isNull("leadOffsetMs")) {
                item.requiredLong("leadOffsetMs")
            } else 0L
            require(leadOffset in 0L..LyricTimingPolicy.MAX_LEAD_OFFSET_MS) {
                "Antecipação inválida para $id."
            }
            SavedSong(
                id = id,
                title = item.optionalString("title"),
                artist = item.optionalString("artist"),
                url = item.optionalString("url"),
                lyrics = item.optionalString("lyrics"),
                updatedAt = updatedAt,
                audioUris = item.optionalString("audioUris"),
                author = item.optionalString("author"),
                timingCuesMs = cues,
                leadOffsetMs = leadOffset,
                folder = item.optionalString("folder")
            )
        }
        return songs.sortedByDescending { it.updatedAt }
    }

    private fun JSONObject.requiredString(key: String): String =
        get(key) as? String ?: throw IllegalArgumentException("Campo '$key' inválido.")

    private fun JSONObject.optionalString(key: String): String {
        if (!has(key) || isNull(key)) return ""
        return get(key) as? String ?: throw IllegalArgumentException("Campo '$key' inválido.")
    }

    private fun JSONObject.requiredLong(key: String): Long {
        val value = get(key) as? Number ?: throw IllegalArgumentException("Campo '$key' inválido.")
        val result = value.toLong()
        require(value.toDouble() == result.toDouble()) { "Campo '$key' deve ser inteiro." }
        return result
    }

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
        check(prefs.edit().putString("songs", array.toString()).commit()) {
            "Não foi possível gravar a biblioteca local."
        }
    }
}
