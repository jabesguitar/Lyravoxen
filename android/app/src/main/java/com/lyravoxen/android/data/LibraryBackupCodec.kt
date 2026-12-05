package com.lyravoxen.android.data

import org.json.JSONArray
import org.json.JSONObject

/**
 * Versioned, portable JSON backup for the device-local lyric library.
 *
 * Audio URIs are exported as references only; media bytes and credentials are never embedded.
 * Decode validates the entire document before returning any songs, so callers can avoid partial
 * mutations when a backup is malformed or unsupported.
 */
object LibraryBackupCodec {
    const val SCHEMA = "lyravoxen-library-backup"
    const val CURRENT_VERSION = 1

    fun encode(songs: List<SavedSong>, exportedAt: Long): String {
        require(exportedAt >= 0L) { "Data de exportação inválida." }
        require(songs.map { it.id }.all(String::isNotBlank)) { "A biblioteca contém ID vazio." }
        require(songs.map { it.id }.distinct().size == songs.size) { "A biblioteca contém IDs duplicados." }
        val root = JSONObject()
            .put("schema", SCHEMA)
            .put("version", CURRENT_VERSION)
            .put("exportedAt", exportedAt)
            .put("audioPolicy", "uri-references-only")
        val array = JSONArray()
        songs.forEach { song ->
            require(song.updatedAt >= 0L) { "Data de atualização inválida." }
            require(song.leadOffsetMs in 0L..LyricTimingPolicy.MAX_LEAD_OFFSET_MS) {
                "Antecipação de letra fora do intervalo permitido."
            }
            require(song.timingCuesMs.all { it >= -1L }) { "Marcador temporal inválido." }
            array.put(
                JSONObject()
                    .put("id", song.id)
                    .put("title", song.title)
                    .put("artist", song.artist)
                    .put("author", song.author)
                    .put("url", song.url)
                    .put("lyrics", song.lyrics)
                    .put("updatedAt", song.updatedAt)
                    .put("audioUris", song.audioUris)
                    .put("timingCuesMs", JSONArray().apply { song.timingCuesMs.forEach { cue -> put(cue) } })
                    .put("leadOffsetMs", song.leadOffsetMs)
                    .put("folder", song.folder)
            )
        }
        root.put("songs", array)
        return root.toString()
    }

    fun decode(json: String): List<SavedSong> {
        val root = runCatching { JSONObject(json) }
            .getOrElse { throw IllegalArgumentException("Arquivo de backup JSON inválido.", it) }
        require(root.optString("schema") == SCHEMA) { "Tipo de arquivo não reconhecido." }
        require(root.optInt("version", -1) == CURRENT_VERSION) { "Versão de backup não suportada." }
        require(root.optString("audioPolicy") == "uri-references-only") { "Política de mídia do backup não reconhecida." }
        val array = root.optJSONArray("songs") ?: throw IllegalArgumentException("Lista de músicas ausente.")
        val ids = HashSet<String>()
        return (0 until array.length()).map { index ->
            val item = array.optJSONObject(index)
                ?: throw IllegalArgumentException("Registro de música inválido na posição $index.")
            val id = item.optString("id")
            require(id.isNotBlank()) { "Registro de música sem ID." }
            require(ids.add(id)) { "O backup contém IDs de música duplicados." }
            val cues = item.optJSONArray("timingCuesMs")
                ?: throw IllegalArgumentException("Marcadores temporais ausentes para $id.")
            val cueValues = (0 until cues.length()).map { cueIndex ->
                val cue = cues.optLong(cueIndex, Long.MIN_VALUE)
                require(cue >= -1L) { "Marcador temporal inválido para $id." }
                cue
            }
            val leadOffset = item.optLong("leadOffsetMs", 0L)
            require(leadOffset in 0L..LyricTimingPolicy.MAX_LEAD_OFFSET_MS) {
                "Antecipação inválida para $id."
            }
            val updatedAt = item.optLong("updatedAt", -1L)
            require(updatedAt >= 0L) { "Data de atualização inválida para $id." }
            SavedSong(
                id = id,
                title = item.optString("title"),
                artist = item.optString("artist"),
                url = item.optString("url"),
                lyrics = item.optString("lyrics"),
                updatedAt = updatedAt,
                audioUris = item.optString("audioUris"),
                author = item.optString("author"),
                timingCuesMs = cueValues,
                leadOffsetMs = leadOffset,
                folder = item.optString("folder")
            )
        }
    }

    /**
     * Merge by stable song ID. Existing local data wins ties and newer local timestamps;
     * imported data replaces only an older local record. Inputs are never mutated.
     */
    fun merge(local: List<SavedSong>, imported: List<SavedSong>): List<SavedSong> {
        require(local.map { it.id }.distinct().size == local.size) { "A biblioteca local contém IDs duplicados." }
        require(imported.map { it.id }.distinct().size == imported.size) { "O backup contém IDs duplicados." }
        val merged = local.associateBy { it.id }.toMutableMap()
        imported.forEach { incoming ->
            val current = merged[incoming.id]
            if (current == null || incoming.updatedAt > current.updatedAt) {
                merged[incoming.id] = incoming
            }
        }
        return merged.values.sortedByDescending { it.updatedAt }
    }
}
