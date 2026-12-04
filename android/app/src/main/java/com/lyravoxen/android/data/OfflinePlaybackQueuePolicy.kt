package com.lyravoxen.android.data

/** Stable association between an offline request copy and the one MediaController-owned queue. */
object OfflinePlaybackQueuePolicy {
    fun mediaId(requestId: String): String = "offline:$requestId"

    fun existingIndex(mediaIds: List<String>, requestId: String): Int? {
        val target = mediaId(requestId)
        return mediaIds.indexOf(target).takeIf { it >= 0 }
    }

    fun targetIndex(mediaIds: List<String>, requestId: String): Int =
        existingIndex(mediaIds, requestId) ?: mediaIds.size
}
