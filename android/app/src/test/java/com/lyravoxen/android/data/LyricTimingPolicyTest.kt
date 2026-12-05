package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class LyricTimingPolicyTest {
    @Test
    fun normalizesCueCountAndInvalidTimestamps() {
        assertEquals(listOf(0L, -1L, 2_000L), LyricTimingPolicy.normalize(listOf(0L, -8L, 2_000L, 9_000L), 3))
        assertEquals(emptyList<Long>(), LyricTimingPolicy.normalize(listOf(1L), 0))
    }

    @Test
    fun selectsLatestCueAtOrBeforeAudioPosition() {
        val cues = listOf(0L, 1_000L, 2_000L)
        assertEquals(0, LyricTimingPolicy.activeBlock(cues, 999L, 3))
        assertEquals(1, LyricTimingPolicy.activeBlock(cues, 1_000L, 3))
        assertEquals(2, LyricTimingPolicy.activeBlock(cues, 8_000L, 3))
    }

    @Test
    fun rewindingBeforeFirstRecordedCueReturnsFirstBlock() {
        assertEquals(0, LyricTimingPolicy.activeBlock(listOf(1_000L, 2_000L, 3_000L), 0L, 3))
        assertEquals(0, LyricTimingPolicy.activeBlock(listOf(-1L, 2_000L, 3_000L), 1_000L, 3))
        assertNull(LyricTimingPolicy.activeBlock(listOf(-1L, -1L, -1L), 0L, 3))
    }

    @Test
    fun leadOffsetAdvancesDisplayWithoutChangingSavedCueTimes() {
        val cues = listOf(0L, 1_000L, 2_000L)
        assertEquals(0, LyricTimingPolicy.activeBlock(cues, 499L, 3, 500L))
        assertEquals(1, LyricTimingPolicy.activeBlock(cues, 500L, 3, 500L))
        assertEquals(2, LyricTimingPolicy.activeBlock(cues, 1_500L, 3, 500L))
        assertEquals(cues, LyricTimingPolicy.normalize(cues, 3))
    }

    @Test
    fun clampsLeadOffsetAndFormatsPosition() {
        assertEquals(3_000L, LyricTimingPolicy.normalizeLeadOffset(8_000L))
        assertEquals(0L, LyricTimingPolicy.normalizeLeadOffset(-100L))
        assertEquals("02:05", LyricTimingPolicy.formatTimestamp(125_000L))
        assertNull(LyricTimingPolicy.activeBlock(emptyList(), -1L, 3))
    }
}
