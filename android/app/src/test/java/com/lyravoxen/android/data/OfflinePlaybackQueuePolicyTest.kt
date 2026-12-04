package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class OfflinePlaybackQueuePolicyTest {
    @Test
    fun existingRequestReusesTheSameMediaItemInsteadOfAddingDuplicate() {
        val ids = listOf("youtube:abc", OfflinePlaybackQueuePolicy.mediaId("request-7"), "youtube:def")
        assertEquals(1, OfflinePlaybackQueuePolicy.existingIndex(ids, "request-7"))
        assertEquals(1, OfflinePlaybackQueuePolicy.targetIndex(ids, "request-7"))
    }

    @Test
    fun newRequestIsAppendedAfterExistingQueueItems() {
        val ids = listOf("youtube:abc", "offline:request-1")
        assertNull(OfflinePlaybackQueuePolicy.existingIndex(ids, "request-2"))
        assertEquals(2, OfflinePlaybackQueuePolicy.targetIndex(ids, "request-2"))
    }

    @Test
    fun mediaIdIsStableAndNamespacedByRequestId() {
        assertEquals("offline:request-9", OfflinePlaybackQueuePolicy.mediaId("request-9"))
        assertEquals("offline:request-10", OfflinePlaybackQueuePolicy.mediaId("request-10"))
    }
}
