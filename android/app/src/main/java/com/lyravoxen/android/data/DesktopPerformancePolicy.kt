package com.lyravoxen.android.data

/** Immutable, Android-independent inputs used to select the desktop resource budget. */
data class DesktopHardwareSignals(
    val totalRamMb: Int,
    val lowRamDevice: Boolean,
    val memoryClassMb: Int,
    val availableRamMb: Int,
    val lowMemory: Boolean,
    val apiLevel: Int,
    /** Android PowerManager thermal status: NONE=0, LIGHT=1, MODERATE=2, SEVERE=3, CRITICAL=4+. */
    val thermalStatus: Int? = null,
    /** Optional API 30+ thermal headroom; values >= 1.0 indicate severe throttling territory. */
    val thermalHeadroom: Float? = null,
    /** Memory pressure signalled by ComponentCallbacks2 since the last recovery check. */
    val memoryTrimPressure: Boolean = false,
    /** Hysteresis-filtered process thermal guard from the shared power monitor. */
    val thermalGuardActive: Boolean = false
)

data class DesktopResourceBudget(
    val maxVisibleAppIcons: Int,
    val maxPreloadedAppIcons: Int,
    val iconCacheEntries: Int,
    val maxConcurrentVisualTasks: Int,
    val preloadAppIcons: Boolean,
    val reduceVisualEffects: Boolean,
    val deferNonEssentialWork: Boolean
)

data class DesktopPerformanceDecision(
    val tier: DesktopPerformanceTier,
    val budget: DesktopResourceBudget,
    val memoryPressure: Boolean,
    val thermalPressure: Boolean
)

/**
 * Pure device-performance classifier. RAM bands are deliberately provisional and must be
 * calibrated against physical devices. Display size/density is not an input: window geometry
 * belongs to DesktopLayoutProfile and stays independent from this resource budget.
 */
object DesktopPerformancePolicy {
    const val LITE_UPPER_RAM_MB = 3 * 1024
    const val PREMIUM_LOWER_RAM_MB = 6 * 1024
    const val MIN_AVAILABLE_RAM_FOR_NORMAL_MB = 512

    fun resolve(signals: DesktopHardwareSignals): DesktopPerformanceDecision {
        val totalRam = signals.totalRamMb.coerceAtLeast(0)
        val effectiveApiLevel = signals.apiLevel.coerceAtLeast(0)
        val memoryPressure = signals.memoryTrimPressure || signals.lowMemory ||
            signals.availableRamMb < MIN_AVAILABLE_RAM_FOR_NORMAL_MB
        val thermalPressure = signals.thermalGuardActive ||
            (signals.thermalStatus ?: 0) >= 2 ||
            (signals.thermalHeadroom?.isFinite() == true && signals.thermalHeadroom >= 1.0f)

        val baseTier = when {
            signals.lowRamDevice -> DesktopPerformanceTier.LITE
            totalRam in 1 until LITE_UPPER_RAM_MB -> DesktopPerformanceTier.LITE
            totalRam >= PREMIUM_LOWER_RAM_MB && signals.memoryClassMb >= 192 &&
                effectiveApiLevel >= 23 -> DesktopPerformanceTier.PREMIUM
            else -> DesktopPerformanceTier.BALANCED
        }

        // Tier describes sustained device capability, not a transient system snapshot.
        // Memory and thermal pressure only tighten the temporary workload budget below.
        // Short memory spikes or thermal events must not misclassify capable hardware.
        val tier = if (signals.lowRamDevice || totalRam == 0) {
            DesktopPerformanceTier.LITE
        } else {
            baseTier
        }
        val baseBudget = when (tier) {
            DesktopPerformanceTier.LITE -> DesktopResourceBudget(
                maxVisibleAppIcons = 24,
                maxPreloadedAppIcons = 0,
                iconCacheEntries = 32,
                maxConcurrentVisualTasks = 1,
                preloadAppIcons = false,
                reduceVisualEffects = true,
                deferNonEssentialWork = true
            )
            DesktopPerformanceTier.BALANCED -> DesktopResourceBudget(
                maxVisibleAppIcons = 48,
                maxPreloadedAppIcons = 0,
                iconCacheEntries = 96,
                maxConcurrentVisualTasks = 2,
                preloadAppIcons = false,
                reduceVisualEffects = false,
                deferNonEssentialWork = false
            )
            DesktopPerformanceTier.PREMIUM -> DesktopResourceBudget(
                maxVisibleAppIcons = 96,
                // Preload only a small first page; remaining icons stay lazy/on-demand.
                maxPreloadedAppIcons = 12,
                iconCacheEntries = 192,
                maxConcurrentVisualTasks = 3,
                preloadAppIcons = true,
                reduceVisualEffects = false,
                deferNonEssentialWork = false
            )
        }
        // Pressure trims optional work immediately without shrinking the desktop canvas or
        // changing readable typography. Keep the classified tier for diagnostics and apply a
        // tighter temporary budget until the process-scoped thermal/memory state recovers.
        val budget = if (memoryPressure || thermalPressure) {
            baseBudget.copy(
                iconCacheEntries = (baseBudget.iconCacheEntries / 2).coerceAtLeast(16),
                maxConcurrentVisualTasks = (baseBudget.maxConcurrentVisualTasks - 1).coerceAtLeast(1),
                preloadAppIcons = false,
                maxPreloadedAppIcons = 0,
                reduceVisualEffects = true,
                deferNonEssentialWork = true
            )
        } else {
            baseBudget
        }
        return DesktopPerformanceDecision(tier, budget, memoryPressure, thermalPressure)
    }
}
