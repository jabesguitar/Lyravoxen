package com.lyravoxen.android.data

/**
 * Pure interpretation of Android ComponentCallbacks2 trim signals.
 * These values mirror the public Android constants and keep unit tests independent of a device.
 */
internal enum class MemoryPressureSeverity { NONE, MODERATE, CRITICAL }

internal object MemoryPressurePolicy {
    const val TRIM_MEMORY_RUNNING_MODERATE = 5
    const val TRIM_MEMORY_RUNNING_LOW = 10
    const val TRIM_MEMORY_RUNNING_CRITICAL = 15
    const val TRIM_MEMORY_UI_HIDDEN = 20
    const val TRIM_MEMORY_BACKGROUND = 40
    const val TRIM_MEMORY_MODERATE = 60
    const val TRIM_MEMORY_COMPLETE = 80

    const val RECOVERY_THRESHOLD_MB = 512

    /**
     * Trim levels form an ordered severity scale. Interpret intermediate values conservatively.
     * UI_HIDDEN (20) is a cache-release hint, not process-wide memory pressure.
     */
    fun severityForTrimLevel(trimLevel: Int): MemoryPressureSeverity = when {
        trimLevel <= 0 || trimLevel == TRIM_MEMORY_UI_HIDDEN -> MemoryPressureSeverity.NONE
        trimLevel in 1..9 -> MemoryPressureSeverity.MODERATE
        trimLevel in 10..19 -> MemoryPressureSeverity.CRITICAL
        trimLevel in 21..59 -> MemoryPressureSeverity.MODERATE
        else -> MemoryPressureSeverity.CRITICAL
    }

    fun shouldReduceOptionalWork(trimLevel: Int): Boolean =
        severityForTrimLevel(trimLevel) != MemoryPressureSeverity.NONE

    /** UI_HIDDEN and critical-or-higher signals release reconstructible UI caches. */
    fun shouldReleaseUiCaches(trimLevel: Int): Boolean =
        trimLevel == TRIM_MEMORY_UI_HIDDEN || trimLevel >= TRIM_MEMORY_MODERATE

    fun targetIconCacheEntries(trimLevel: Int, maxEntries: Int): Int {
        val safeMax = maxEntries.coerceAtLeast(0)
        return when {
            shouldReleaseUiCaches(trimLevel) -> 0
            severityForTrimLevel(trimLevel) == MemoryPressureSeverity.MODERATE -> safeMax / 2
            severityForTrimLevel(trimLevel) == MemoryPressureSeverity.CRITICAL -> safeMax / 4
            else -> safeMax
        }
    }

    fun hasRecovered(lowMemory: Boolean, availableRamMb: Int): Boolean =
        !lowMemory && availableRamMb >= RECOVERY_THRESHOLD_MB
}
