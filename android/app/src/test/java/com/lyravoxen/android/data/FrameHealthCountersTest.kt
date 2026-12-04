package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class FrameHealthCountersTest {
    @Test
    fun aggregatesFramesJankFrozenAndMaximumDuration() {
        val counters = FrameHealthCounters()

        counters.recordFrame(isJank = false, durationNanos = 8_000_000L)
        counters.recordFrame(isJank = true, durationNanos = 40_000_000L)
        counters.recordFrame(isJank = true, durationNanos = 750_000_000L)

        assertEquals(
            FrameHealthSnapshot(
                totalFrames = 3,
                jankFrames = 2,
                frozenFrames = 1,
                maxFrameDurationNanos = 750_000_000L
            ),
            counters.snapshot()
        )
    }

    @Test
    fun negativeDurationsDoNotLowerOrCorruptMaximum() {
        val counters = FrameHealthCounters()
        counters.recordFrame(isJank = false, durationNanos = -1L)

        assertEquals(1L, counters.snapshot().totalFrames)
        assertEquals(0L, counters.snapshot().maxFrameDurationNanos)
        assertEquals(0L, counters.snapshot().frozenFrames)
    }

    @Test
    fun resetClearsAllAggregatedCounters() {
        val counters = FrameHealthCounters()
        counters.recordFrame(isJank = true, durationNanos = 800_000_000L)
        counters.reset()

        assertEquals(FrameHealthSnapshot(0, 0, 0, 0), counters.snapshot())
    }
}
