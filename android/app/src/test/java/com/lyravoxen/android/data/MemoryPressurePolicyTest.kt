package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class MemoryPressurePolicyTest {
    @Test
    fun runningTrimLevelsSignalOptionalWorkReduction() {
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_MODERATE))
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW))
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_CRITICAL))
    }

    @Test
    fun backgroundTrimLevelsSignalOptionalWorkReduction() {
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_BACKGROUND))
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_MODERATE))
        assertTrue(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_COMPLETE))
    }

    @Test
    fun uiHiddenRequestsCacheReleaseButIsNotMemoryPressure() {
        assertTrue(MemoryPressurePolicy.shouldReleaseUiCaches(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN))
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN))
        assertFalse(MemoryPressurePolicy.shouldReleaseUiCaches(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW))
    }

    @Test
    fun zeroAndNegativeTrimLevelsDoNotInventPressure() {
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(0))
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(-1))
        assertFalse(MemoryPressurePolicy.shouldReleaseUiCaches(0))
    }

    @Test
    fun intermediateTrimLevelsFollowOrderedSeverityRanges() {
        assertEquals(MemoryPressureSeverity.MODERATE, MemoryPressurePolicy.severityForTrimLevel(7))
        assertEquals(MemoryPressureSeverity.CRITICAL, MemoryPressurePolicy.severityForTrimLevel(12))
        assertEquals(MemoryPressureSeverity.MODERATE, MemoryPressurePolicy.severityForTrimLevel(25))
        assertEquals(MemoryPressureSeverity.MODERATE, MemoryPressurePolicy.severityForTrimLevel(45))
        assertEquals(MemoryPressureSeverity.CRITICAL, MemoryPressurePolicy.severityForTrimLevel(65))
        assertEquals(MemoryPressureSeverity.CRITICAL, MemoryPressurePolicy.severityForTrimLevel(99))
        assertTrue(MemoryPressurePolicy.shouldReleaseUiCaches(65))
        assertTrue(MemoryPressurePolicy.shouldReleaseUiCaches(99))
    }

    @Test
    fun iconCacheBudgetShrinksBySeverityAndUiHiddenEvictsAll() {
        assertEquals(64, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_MODERATE, 128))
        assertEquals(32, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW, 128))
        assertEquals(0, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN, 128))
        assertEquals(0, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_COMPLETE, 128))
        assertEquals(128, MemoryPressurePolicy.targetIconCacheEntries(0, 128))
        assertEquals(64, MemoryPressurePolicy.targetIconCacheEntries(7, 128))
        assertEquals(32, MemoryPressurePolicy.targetIconCacheEntries(12, 128))
        assertEquals(64, MemoryPressurePolicy.targetIconCacheEntries(25, 128))
        assertEquals(0, MemoryPressurePolicy.targetIconCacheEntries(65, 128))
    }

    @Test
    fun recoveryRequiresHealthyMemoryAndAtLeastThreshold() {
        assertFalse(MemoryPressurePolicy.hasRecovered(true, 2_048))
        assertFalse(MemoryPressurePolicy.hasRecovered(false, 511))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 512))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 2_048))
    }
}
