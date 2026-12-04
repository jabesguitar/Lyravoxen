package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopPerformanceProfileTest {
    private fun signals(
        ramMb: Int,
        lowRam: Boolean = false,
        memoryClassMb: Int = 192,
        availableMb: Int = 2_048,
        lowMemory: Boolean = false,
        api: Int = 23,
        thermalStatus: Int? = 0,
        headroom: Float? = null,
        memoryTrimPressure: Boolean = false,
        thermalGuardActive: Boolean = false
    ) = DesktopHardwareSignals(
        totalRamMb = ramMb,
        lowRamDevice = lowRam,
        memoryClassMb = memoryClassMb,
        availableRamMb = availableMb,
        lowMemory = lowMemory,
        apiLevel = api,
        thermalStatus = thermalStatus,
        thermalHeadroom = headroom,
        memoryTrimPressure = memoryTrimPressure,
        thermalGuardActive = thermalGuardActive
    )

    @Test
    fun tierNamesKeepSingleApkRuntimeModel() {
        assertEquals(3, DesktopPerformanceTier.values().size)
        assertEquals(DesktopPerformanceTier.LITE, DesktopPerformanceTier.valueOf("LITE"))
        assertEquals(DesktopPerformanceTier.BALANCED, DesktopPerformanceTier.valueOf("BALANCED"))
        assertEquals(DesktopPerformanceTier.PREMIUM, DesktopPerformanceTier.valueOf("PREMIUM"))
    }

    @Test
    fun liteProfileHasBoundedWorkAndNoIconPreload() {
        val budget = DesktopPerformancePolicy.resolve(signals(2_048)).budget
        assertTrue(budget.reduceVisualEffects)
        assertFalse(budget.preloadAppIcons)
        assertEquals(24, budget.maxVisibleAppIcons)
        assertEquals(0, budget.maxPreloadedAppIcons)
        assertEquals(32, budget.iconCacheEntries)
        assertEquals(1, budget.maxConcurrentVisualTasks)
    }

    @Test
    fun balancedBudgetLoadsVisibleIconsLazilyWithoutPreloading() {
        val budget = DesktopPerformancePolicy.resolve(signals(4_096)).budget
        assertEquals(DesktopPerformanceTier.BALANCED, DesktopPerformancePolicy.resolve(signals(4_096)).tier)
        assertEquals(48, budget.maxVisibleAppIcons)
        assertEquals(0, budget.maxPreloadedAppIcons)
        assertFalse(budget.preloadAppIcons)
    }

    @Test
    fun physicalRamControlsBaseTierAtProvisionalBoundaries() {
        assertEquals(DesktopPerformanceTier.LITE, DesktopPerformancePolicy.resolve(signals(3_071)).tier)
        assertEquals(DesktopPerformanceTier.BALANCED, DesktopPerformancePolicy.resolve(signals(3_072)).tier)
        assertEquals(DesktopPerformanceTier.BALANCED, DesktopPerformancePolicy.resolve(signals(6_143)).tier)
        assertEquals(DesktopPerformanceTier.PREMIUM, DesktopPerformancePolicy.resolve(signals(6_144)).tier)
    }

    @Test
    fun lowRamDeviceOverridesLargePhysicalRam() {
        assertEquals(DesktopPerformanceTier.LITE, DesktopPerformancePolicy.resolve(signals(12_288, lowRam = true)).tier)
    }

    @Test
    fun lowMemoryPressureKeepsHardwareTierAndDefersOptionalWork() {
        val decision = DesktopPerformancePolicy.resolve(signals(12_288, lowMemory = true))
        assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
        assertTrue(decision.memoryPressure)
        assertTrue(decision.budget.deferNonEssentialWork)
        assertTrue(decision.budget.reduceVisualEffects)
        assertFalse(decision.budget.preloadAppIcons)
        assertEquals(0, decision.budget.maxPreloadedAppIcons)
        assertEquals(2, decision.budget.maxConcurrentVisualTasks)
        assertEquals(96, decision.budget.iconCacheEntries)
    }

    @Test
    fun availableMemoryPressureChangesBudgetButNotHardwareTier() {
        val pressured = DesktopPerformancePolicy.resolve(signals(8_192, availableMb = 511))
        assertEquals(DesktopPerformanceTier.PREMIUM, pressured.tier)
        assertTrue(pressured.memoryPressure)
        assertTrue(pressured.budget.deferNonEssentialWork)
        assertEquals(2, pressured.budget.maxConcurrentVisualTasks)
        assertEquals(96, pressured.budget.iconCacheEntries)
        assertEquals(
            DesktopPerformanceTier.PREMIUM,
            DesktopPerformancePolicy.resolve(signals(8_192, availableMb = 512)).tier
        )
    }

    @Test
    fun appMemoryClassCanPreventPremiumButCannotPromoteLowRamDevice() {
        assertEquals(
            DesktopPerformanceTier.BALANCED,
            DesktopPerformancePolicy.resolve(signals(8_192, memoryClassMb = 160)).tier
        )
        assertEquals(
            DesktopPerformanceTier.LITE,
            DesktopPerformancePolicy.resolve(signals(2_048, memoryClassMb = 512)).tier
        )
    }

    @Test
    fun thermalStatusAndHeadroomKeepHardwareTierAndReduceOptionalBudget() {
        val byStatus = DesktopPerformancePolicy.resolve(signals(8_192, thermalStatus = 2))
        val byHeadroom = DesktopPerformancePolicy.resolve(signals(8_192, thermalStatus = 0, headroom = 1.0f))
        listOf(byStatus, byHeadroom).forEach { decision ->
            assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
            assertTrue(decision.thermalPressure)
            assertTrue(decision.budget.reduceVisualEffects)
            assertTrue(decision.budget.deferNonEssentialWork)
            assertFalse(decision.budget.preloadAppIcons)
        assertEquals(0, decision.budget.maxPreloadedAppIcons)
            assertEquals(2, decision.budget.maxConcurrentVisualTasks)
            assertEquals(96, decision.budget.iconCacheEntries)
        }
    }

    @Test
    fun filteredThermalGuardTightensOnlyTheOptionalBudget() {
        val decision = DesktopPerformancePolicy.resolve(
            signals(8_192, thermalGuardActive = true)
        )
        assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
        assertFalse(decision.memoryPressure)
        assertTrue(decision.thermalPressure)
        assertTrue(decision.budget.deferNonEssentialWork)
        assertFalse(decision.budget.preloadAppIcons)
        assertEquals(0, decision.budget.maxPreloadedAppIcons)
        assertEquals(2, decision.budget.maxConcurrentVisualTasks)
    }

    @Test
    fun trimMemorySignalTightensBudgetWithoutChangingHardwareTier() {
        val decision = DesktopPerformancePolicy.resolve(
            signals(8_192, memoryTrimPressure = true)
        )
        assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
        assertTrue(decision.memoryPressure)
        assertTrue(decision.budget.deferNonEssentialWork)
        assertTrue(decision.budget.reduceVisualEffects)
        assertFalse(decision.budget.preloadAppIcons)
        assertEquals(0, decision.budget.maxPreloadedAppIcons)
        assertEquals(2, decision.budget.maxConcurrentVisualTasks)
    }

    @Test
    fun unsupportedThermalSignalsAreAValidFallback() {
        val decision = DesktopPerformancePolicy.resolve(
            signals(8_192, api = 23, thermalStatus = null, headroom = null)
        )
        assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
        assertFalse(decision.thermalPressure)
    }

    @Test
    fun invalidThermalHeadroomDoesNotDowngrade() {
        val decision = DesktopPerformancePolicy.resolve(signals(8_192, headroom = Float.NaN))
        assertEquals(DesktopPerformanceTier.PREMIUM, decision.tier)
    }

    @Test
    fun premiumBudgetAllowsSelectivePreloadWithoutChangingLayoutGeometry() {
        val budget = DesktopPerformancePolicy.resolve(signals(8_192)).budget
        assertEquals(96, budget.maxVisibleAppIcons)
        assertEquals(12, budget.maxPreloadedAppIcons)
        assertEquals(192, budget.iconCacheEntries)
        assertEquals(3, budget.maxConcurrentVisualTasks)
        assertTrue(budget.preloadAppIcons)
        assertFalse(budget.reduceVisualEffects)
        assertFalse(budget.deferNonEssentialWork)
    }

    @Test
    fun zeroOrInvalidRamNeverSelectsPremium() {
        assertEquals(
            DesktopPerformanceTier.LITE,
            DesktopPerformancePolicy.resolve(signals(0)).tier
        )
        assertEquals(
            DesktopPerformanceTier.LITE,
            DesktopPerformancePolicy.resolve(signals(-1)).tier
        )
    }

    @Test
    fun memoryPressureOnLiteDoesNotIncreaseItsBudget() {
        val baseline = DesktopPerformancePolicy.resolve(signals(2_048)).budget
        val pressured = DesktopPerformancePolicy.resolve(
            signals(2_048, availableMb = 128, lowMemory = true)
        ).budget
        assertEquals(1, pressured.maxConcurrentVisualTasks)
        assertFalse(pressured.preloadAppIcons)
        assertTrue(pressured.reduceVisualEffects)
        assertTrue(pressured.deferNonEssentialWork)
        assertTrue(pressured.iconCacheEntries <= baseline.iconCacheEntries)
    }
}
