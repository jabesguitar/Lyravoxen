package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class AudioQueueRestorePolicyTest {
    @Test
    fun restoresSavedTrackPositionAndPlayingState() {
        val plan = AudioQueueRestorePolicy.resolve(
            listOf("content://a", "content://b", "content://c"),
            "content://b",
            12_500L,
            true
        )
        assertEquals(listOf("content://a", "content://b", "content://c"), plan?.mediaUris)
        assertEquals(1, plan?.startIndex)
        assertEquals(12_500L, plan?.startPositionMs)
        assertTrue(plan?.resumePlayback == true)
    }

    @Test
    fun missingCurrentTrackStartsAtFirstItemWithoutResuming() {
        val plan = AudioQueueRestorePolicy.resolve(
            listOf("content://a", "content://b"),
            "content://removed",
            99_000L,
            true
        )
        assertEquals(0, plan?.startIndex)
        assertEquals(0L, plan?.startPositionMs)
        assertFalse(plan?.resumePlayback == true)
    }

    @Test
    fun emptyQueueHasNoRestorePlanAndNegativePositionIsClamped() {
        assertNull(AudioQueueRestorePolicy.resolve(emptyList(), "", 0L, true))
        val plan = AudioQueueRestorePolicy.resolve(listOf("content://a"), "content://a", -9L, false)
        assertEquals(0L, plan?.startPositionMs)
        assertFalse(plan?.resumePlayback == true)
    }
}
