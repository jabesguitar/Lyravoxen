package com.lyravoxen.android.data

/** Keeps the stable identity of an edited library entry, including songs without a YouTube URL. */
object SavedSongIdentityPolicy {
    fun resolve(editingId: String?, videoId: String, now: Long): String {
        require(now >= 0L) { "Data de criação inválida." }
        return editingId?.takeIf { it.isNotBlank() }
            ?: videoId.takeIf { it.isNotBlank() }
            ?: "local-$now"
    }
}
