package com.lyravoxen.android.data

import android.view.Window
import androidx.metrics.performance.JankStats
import java.util.concurrent.atomic.AtomicLong

/**
 * Low-overhead, in-memory frame counters. The per-frame callback performs only atomic updates:
 * no logging, file I/O, allocations, network work, or retention of JankStats FrameData.
 */
data class FrameHealthSnapshot(
    val totalFrames: Long,
    val jankFrames: Long,
    val frozenFrames: Long,
    val maxFrameDurationNanos: Long
) {
    fun toDebugSummary(): String =
        "frames=$totalFrames jank=$jankFrames frozen>=700ms=$frozenFrames maxFrameMs=${maxFrameDurationNanos / 1_000_000.0}"
}

class FrameHealthCounters {
    private val totalFrames = AtomicLong()
    private val jankFrames = AtomicLong()
    private val frozenFrames = AtomicLong()
    private val maxFrameDurationNanos = AtomicLong()

    fun recordFrame(isJank: Boolean, durationNanos: Long) {
        totalFrames.incrementAndGet()
        if (isJank) jankFrames.incrementAndGet()
        if (durationNanos >= FROZEN_FRAME_THRESHOLD_NANOS) frozenFrames.incrementAndGet()
        updateMaximum(durationNanos.coerceAtLeast(0L))
    }

    fun snapshot(): FrameHealthSnapshot = FrameHealthSnapshot(
        totalFrames = totalFrames.get(),
        jankFrames = jankFrames.get(),
        frozenFrames = frozenFrames.get(),
        maxFrameDurationNanos = maxFrameDurationNanos.get()
    )

    fun reset() {
        totalFrames.set(0L)
        jankFrames.set(0L)
        frozenFrames.set(0L)
        maxFrameDurationNanos.set(0L)
    }

    private fun updateMaximum(candidate: Long) {
        while (true) {
            val current = maxFrameDurationNanos.get()
            if (candidate <= current) return
            if (maxFrameDurationNanos.compareAndSet(current, candidate)) return
        }
    }

    companion object {
        const val FROZEN_FRAME_THRESHOLD_NANOS = 700_000_000L
    }
}

/** One tracker per Activity Window; tracking pauses when the phone Activity stops. */
class FrameHealthMonitor(
    private val counters: FrameHealthCounters = FrameHealthCounters()
) {
    private var jankStats: JankStats? = null

    fun start(window: Window): Boolean {
        if (jankStats == null) {
            jankStats = runCatching {
                JankStats.createAndTrack(window) { frame ->
                    // FrameData is reused by JankStats; read primitive fields and never retain it.
                    counters.recordFrame(frame.isJank, frame.frameDurationUiNanos)
                }
            }.getOrNull()
        }
        val tracker = jankStats ?: return false
        tracker.isTrackingEnabled = true
        return true
    }

    fun stop(): FrameHealthSnapshot? {
        val tracker = jankStats ?: return null
        tracker.isTrackingEnabled = false
        return counters.snapshot()
    }

    fun close() {
        jankStats?.isTrackingEnabled = false
        jankStats = null
    }
}
