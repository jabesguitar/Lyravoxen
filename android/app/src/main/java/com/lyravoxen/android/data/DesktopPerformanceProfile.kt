package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.os.Build
import android.os.PowerManager

/**
 * Runtime-selected UI/performance tier. The app remains one APK: display geometry and
 * hardware resource budget are independent decisions.
 */
enum class DesktopPerformanceTier {
    LITE,
    BALANCED,
    PREMIUM
}

data class DesktopPerformanceProfile(
    val tier: DesktopPerformanceTier,
    val lowRamDevice: Boolean,
    val totalRamMb: Int,
    val availableRamMb: Int,
    val lowMemory: Boolean,
    val memoryClassMb: Int,
    val largeMemoryClassMb: Int,
    val apiLevel: Int,
    val supportsWideGamut: Boolean,
    val reduceVisualEffects: Boolean,
    val preloadAppIcons: Boolean,
    val maxVisibleAppIcons: Int,
    val maxPreloadedAppIcons: Int,
    val iconCacheEntries: Int,
    val maxConcurrentVisualTasks: Int,
    val deferNonEssentialWork: Boolean,
    val thermalPressure: Boolean,
    val memoryPressure: Boolean
) {
    companion object {
        fun detect(
            context: Context,
            memoryTrimPressure: Boolean = false,
            thermalGuardActive: Boolean = false
        ): DesktopPerformanceProfile {
            val appContext = context.applicationContext
            val manager = appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
            val memoryInfo = ActivityManager.MemoryInfo()
            manager.getMemoryInfo(memoryInfo)

            val lowRam = manager.isLowRamDevice
            val memoryClass = manager.memoryClass
            // Diagnostic only: largeMemoryClass is an app heap allowance, not physical RAM.
            val largeMemoryClass = manager.largeMemoryClass
            val apiLevel = Build.VERSION.SDK_INT
            val signals = DesktopHardwareSignals(
                totalRamMb = memoryInfo.totalMem.toMebibytes(),
                lowRamDevice = lowRam,
                memoryClassMb = memoryClass,
                availableRamMb = memoryInfo.availMem.toMebibytes(),
                lowMemory = memoryInfo.lowMemory,
                apiLevel = apiLevel,
                thermalStatus = readThermalStatus(appContext, apiLevel),
                thermalHeadroom = readThermalHeadroom(appContext, apiLevel),
                memoryTrimPressure = memoryTrimPressure,
                thermalGuardActive = thermalGuardActive
            )
            val decision = DesktopPerformancePolicy.resolve(signals)

            return DesktopPerformanceProfile(
                tier = decision.tier,
                lowRamDevice = lowRam,
                totalRamMb = signals.totalRamMb,
                availableRamMb = signals.availableRamMb,
                lowMemory = memoryInfo.lowMemory,
                memoryClassMb = memoryClass,
                largeMemoryClassMb = largeMemoryClass,
                apiLevel = apiLevel,
                supportsWideGamut = apiLevel >= Build.VERSION_CODES.O &&
                    appContext.resources.configuration.isScreenWideColorGamut,
                reduceVisualEffects = decision.budget.reduceVisualEffects,
                preloadAppIcons = decision.budget.preloadAppIcons,
                maxVisibleAppIcons = decision.budget.maxVisibleAppIcons,
                maxPreloadedAppIcons = decision.budget.maxPreloadedAppIcons,
                iconCacheEntries = decision.budget.iconCacheEntries,
                maxConcurrentVisualTasks = decision.budget.maxConcurrentVisualTasks,
                deferNonEssentialWork = decision.budget.deferNonEssentialWork,
                thermalPressure = decision.thermalPressure,
                memoryPressure = decision.memoryPressure
            )
        }

        private fun Long.toMebibytes(): Int =
            (this.coerceAtLeast(0L) / MEBIBYTE)
                .coerceAtMost(Int.MAX_VALUE.toLong())
                .toInt()

        private fun readThermalStatus(context: Context, apiLevel: Int): Int? {
            if (apiLevel < Build.VERSION_CODES.Q) return null
            return runCatching {
                val powerManager = context.getSystemService(Context.POWER_SERVICE) as PowerManager
                powerManager.currentThermalStatus
            }.getOrNull()
        }

        private fun readThermalHeadroom(context: Context, apiLevel: Int): Float? {
            if (apiLevel < Build.VERSION_CODES.R) return null
            return runCatching {
                // One detection-time snapshot only. Runtime thermal updates come from the
                // process-scoped PowerManager status listener; never poll headroom in a loop.
                val powerManager = context.getSystemService(Context.POWER_SERVICE) as PowerManager
                powerManager.getThermalHeadroom(0).takeIf { it.isFinite() && it >= 0f }
            }.getOrNull()
        }

        private const val MEBIBYTE = 1024L * 1024L
    }
}
