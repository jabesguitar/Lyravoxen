package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopPerformanceProfileTest {
    @Test
    fun tierNamesKeepSingleApkRuntimeModel() {
        assertEquals(3, DesktopPerformanceTier.values().size)
        assertEquals(DesktopPerformanceTier.LITE, DesktopPerformanceTier.valueOf("LITE"))
        assertEquals(DesktopPerformanceTier.BALANCED, DesktopPerformanceTier.valueOf("BALANCED"))
        assertEquals(DesktopPerformanceTier.PREMIUM, DesktopPerformanceTier.valueOf("PREMIUM"))
    }

    @Test
    fun liteProfileHasBoundedWorkAndNoIconPreload() {
        val profile = DesktopPerformanceProfile(
            tier = DesktopPerformanceTier.LITE,
            lowRamDevice = true,
            memoryClassMb = 96,
            largeMemoryClassMb = 192,
            apiLevel = 23,
            supportsWideGamut = false,
            reduceVisualEffects = true,
            preloadAppIcons = false,
            maxVisibleAppIcons = 24
        )
        assertEquals(true, profile.reduceVisualEffects)
        assertEquals(false, profile.preloadAppIcons)
        assertEquals(24, profile.maxVisibleAppIcons)
    }

    @Test
    fun premiumProfileAllowsMoreConcurrentUiResources() {
        val profile = DesktopPerformanceProfile(
            tier = DesktopPerformanceTier.PREMIUM,
            lowRamDevice = false,
            memoryClassMb = 256,
            largeMemoryClassMb = 512,
            apiLevel = 35,
            supportsWideGamut = true,
            reduceVisualEffects = false,
            preloadAppIcons = true,
            maxVisibleAppIcons = 96
        )
        assertEquals(false, profile.reduceVisualEffects)
        assertEquals(true, profile.preloadAppIcons)
        assertEquals(96, profile.maxVisibleAppIcons)
    }
}
