package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.os.Build

/**
 * Runtime-selected UI/performance tier. The application remains one APK:
 * capability detection chooses resource/animation behavior at runtime.
 */
enum class DesktopPerformanceTier {
    LITE,
    BALANCED,
    PREMIUM
}

data class DesktopPerformanceProfile(
    val tier: DesktopPerformanceTier,
    val lowRamDevice: Boolean,
    val memoryClassMb: Int,
    val largeMemoryClassMb: Int,
    val apiLevel: Int,
    val supportsWideGamut: Boolean,
    val reduceVisualEffects: Boolean,
    val preloadAppIcons: Boolean,
    val maxVisibleAppIcons: Int
) {
    companion object {
        fun detect(context: Context): DesktopPerformanceProfile {
            val appContext = context.applicationContext
            val manager = appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
            val lowRam = manager.isLowRamDevice
            val memoryClass = manager.memoryClass
            val largeMemoryClass = manager.largeMemoryClass
            val tier = when {
                lowRam || memoryClass < 128 -> DesktopPerformanceTier.LITE
                Build.VERSION.SDK_INT >= Build.VERSION_CODES.S &&
                    !lowRam && largeMemoryClass >= 256 -> DesktopPerformanceTier.PREMIUM
                else -> DesktopPerformanceTier.BALANCED
            }
            return DesktopPerformanceProfile(
                tier = tier,
                lowRamDevice = lowRam,
                memoryClassMb = memoryClass,
                largeMemoryClassMb = largeMemoryClass,
                apiLevel = Build.VERSION.SDK_INT,
                supportsWideGamut = Build.VERSION.SDK_INT >= Build.VERSION_CODES.O &&
                    appContext.resources.configuration.isScreenWideColorGamut,
                reduceVisualEffects = tier == DesktopPerformanceTier.LITE,
                preloadAppIcons = tier != DesktopPerformanceTier.LITE,
                maxVisibleAppIcons = when (tier) {
                    DesktopPerformanceTier.LITE -> 24
                    DesktopPerformanceTier.BALANCED -> 48
                    DesktopPerformanceTier.PREMIUM -> 96
                }
            )
        }
    }
}
