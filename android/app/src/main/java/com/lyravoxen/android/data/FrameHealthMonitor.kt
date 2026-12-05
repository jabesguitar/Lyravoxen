package com.lyravoxen.android.data

import android.os.Build
import android.os.Handler
import android.os.Looper
import android.view.Choreographer
import android.view.FrameMetrics
import android.view.Window
import androidx.metrics.performance.JankStats
import java.util.concurrent.atomic.AtomicLong

/**
 * Low-overhead, in-memory frame counters. The callback performs only primitive reads and atomic
 * updates; it never retains FrameMetrics/JankStats objects or performs I/O/network work.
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

/**
 * One monitor per visible Window. Prefer JankStats; use Window FrameMetrics on API24+ when
 * JankStats cannot attach. Choreographer is reserved for API23 so modern phones do not wake the
 * UI thread on every vsync merely to collect fallback metrics.
 */
class FrameHealthMonitor(
    private val counters: FrameHealthCounters = FrameHealthCounters()
) {
    private var jankStats: JankStats? = null
    private var frameMetricsWindow: Window? = null
    private val frameMetricsHandler = Handler(Looper.getMainLooper())
    private var choreographer: Choreographer? = null
    private var fallbackTracking = false
    private var previousFrameNanos = 0L

    private val frameMetricsListener = Window.OnFrameMetricsAvailableListener { _, metrics, _ ->
        val duration = metrics.getMetric(FrameMetrics.TOTAL_DURATION).coerceAtLeast(0L)
        if (duration > 0L) counters.recordFrame(duration > 32_000_000L, duration)
    }

    private val fallbackCallback = object : Choreographer.FrameCallback {
        override fun doFrame(frameTimeNanos: Long) {
            if (!fallbackTracking) return
            val previous = previousFrameNanos
            if (previous > 0L) {
                val duration = (frameTimeNanos - previous).coerceAtLeast(0L)
                counters.recordFrame(duration > 32_000_000L, duration)
            }
            previousFrameNanos = frameTimeNanos
            choreographer?.postFrameCallback(this)
        }
    }

    fun start(window: Window): Boolean {
        if (jankStats == null && frameMetricsWindow == null && choreographer == null) {
            jankStats = runCatching {
                JankStats.createAndTrack(window) { frame ->
                    counters.recordFrame(frame.isJank, frame.frameDurationUiNanos)
                }
            }.getOrNull()
        }
        jankStats?.let { tracker ->
            tracker.isTrackingEnabled = true
            return true
        }

        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.N) {
            if (frameMetricsWindow === window) return true
            runCatching {
                frameMetricsWindow?.removeOnFrameMetricsAvailableListener(frameMetricsListener)
                frameMetricsWindow = null
                window.addOnFrameMetricsAvailableListener(frameMetricsListener, frameMetricsHandler)
                frameMetricsWindow = window
            }.onSuccess { return true }
        }

        val scheduler = choreographer ?: runCatching { Choreographer.getInstance() }.getOrNull()
            ?: return false
        choreographer = scheduler
        if (!fallbackTracking) {
            fallbackTracking = true
            previousFrameNanos = 0L
            scheduler.postFrameCallback(fallbackCallback)
        }
        return true
    }

    fun snapshot(): FrameHealthSnapshot = counters.snapshot()

    fun stop(): FrameHealthSnapshot? {
        val wasActive = jankStats != null || frameMetricsWindow != null || choreographer != null
        jankStats?.isTrackingEnabled = false
        frameMetricsWindow?.removeOnFrameMetricsAvailableListener(frameMetricsListener)
        frameMetricsWindow = null
        if (fallbackTracking) {
            fallbackTracking = false
            choreographer?.removeFrameCallback(fallbackCallback)
            previousFrameNanos = 0L
        }
        return if (wasActive) counters.snapshot() else null
    }

    fun close() {
        stop()
        jankStats = null
        choreographer = null
    }
}
