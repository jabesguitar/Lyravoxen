package com.lyravoxen.android.data

/**
 * Pure interpretation of Android ComponentCallbacks2 trim signals.
 * These values mirror the public Android constants and keep unit tests independent of a device.
 */
internal object MemoryPressurePolicy {
    const val TRIM_MEMORY_RUNNING_MODERATE = 5
    const val TRIM_MEMORY_RUNNING_LOW = 10
    const val TRIM_MEMORY_RUNNING_CRITICAL = 15
    const val TRIM_MEMORY_UI_HIDDEN = 20
    const val TRIM_MEMORY_BACKGROUND = 40
    const val TRIM_MEMORY_MODERATE = 60
    const val TRIM_MEMORY_COMPLETE = 80

    const val RECOVERY_THRESHOLD_MB = 512

    fun shouldReduceOptionalWork(trimLevel: Int): Boolean = when (trimLevel) {
        TRIM_MEMORY_RUNNING_MODERATE,
        TRIM_MEMORY_RUNNING_LOW,
        TRIM_MEMORY_RUNNING_CRITICAL,
        TRIM_MEMORY_BACKGROUND,
        TRIM_MEMORY_MODERATE,
        TRIM_MEMORY_COMPLETE -> true
        else -> false
    }

    /** UI_HIDDEN requests cache release, but is not itself proof of system memory pressure. */
    fun shouldReleaseUiCaches(trimLevel: Int): Boolean =
        trimLevel == TRIM_MEMORY_UI_HIDDEN || shouldReduceOptionalWork(trimLevel)

    fun hasRecovered(lowMemory: Boolean, availableRamMb: Int): Boolean =
        !lowMemory && availableRamMb >= RECOVERY_THRESHOLD_MB
}
