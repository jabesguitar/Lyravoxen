package com.lyravoxen.android.data

data class AudioQueueRestorePlan(
    val mediaUris: List<String>,
    val startIndex: Int,
    val startPositionMs: Long,
    val resumePlayback: Boolean
)

object AudioQueueRestorePolicy {
    fun resolve(
        queueUris: List<String>,
        currentUri: String,
        positionMs: Long,
        wasPlaying: Boolean
    ): AudioQueueRestorePlan? {
        val normalized = AudioQueueStore.decode(AudioQueueStore.encode(queueUris))
        if (normalized.isEmpty()) return null
        val savedIndex = normalized.indexOf(currentUri)
        val hasSavedTrack = savedIndex >= 0
        return AudioQueueRestorePlan(
            mediaUris = normalized,
            startIndex = savedIndex.takeIf { hasSavedTrack } ?: 0,
            startPositionMs = positionMs.coerceAtLeast(0L).takeIf { hasSavedTrack } ?: 0L,
            resumePlayback = wasPlaying && hasSavedTrack
        )
    }
}
