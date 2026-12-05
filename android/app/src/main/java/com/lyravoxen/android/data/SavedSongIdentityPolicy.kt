package com.lyravoxen.android.data

/** Keeps the stable identity of an edited library entry, including songs without a YouTube URL. */
object SavedSongIdentityPolicy {
    fun resolve(editingId: String?, videoId: String, now: Long): String {
        require(now >= 0L) { "Data de criação inválida." }
        return editingId?.takeIf { it.isNotBlank() }
            ?: videoId.takeIf { it.isNotBlank() }
            ?: "local-$now"
    }

    /** A prepared queue entry starts a new draft, never an edit of the previously loaded song. */
    fun afterPreparedNextSongLoaded(): String? = null

    /** A save completion may update the active draft only if the user has not switched drafts. */
    fun shouldApplySaveCompletion(startGeneration: Int, currentGeneration: Int): Boolean =
        startGeneration == currentGeneration

    /** Deleting the active library entry ends that edit; deleting another entry does not. */
    fun afterSongDeleted(editingId: String?, deletedSongId: String): String? =
        editingId?.takeUnless { it == deletedSongId }
}


/** Immutable values captured from the active Compose draft before asynchronous persistence. */
data class SavedSongDraftSnapshot(
    val id: String,
    val title: String,
    val artist: String,
    val url: String,
    val lyrics: String,
    val updatedAt: Long,
    val audioUris: String,
    val author: String,
    val timingCuesMs: List<Long>,
    val leadOffsetMs: Long,
    val folder: String
) {
    fun toSavedSong(): SavedSong = SavedSong(
        id = id,
        title = title,
        artist = artist,
        url = url,
        lyrics = lyrics,
        updatedAt = updatedAt,
        audioUris = audioUris,
        author = author,
        timingCuesMs = timingCuesMs.toList(),
        leadOffsetMs = leadOffsetMs,
        folder = folder
    )
}
