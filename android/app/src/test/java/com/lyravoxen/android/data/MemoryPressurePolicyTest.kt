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
    fun unknownTrimLevelsDoNotInventPressure() {
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(0))
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(-1))
        assertFalse(MemoryPressurePolicy.shouldReleaseUiCaches(99))
    }

    @Test
    fun iconCacheBudgetShrinksBySeverityAndUiHiddenEvictsAll() {
        assertEquals(64, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_MODERATE, 128))
        assertEquals(32, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW, 128))
        assertEquals(0, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN, 128))
        assertEquals(0, MemoryPressurePolicy.targetIconCacheEntries(MemoryPressurePolicy.TRIM_MEMORY_COMPLETE, 128))
        assertEquals(128, MemoryPressurePolicy.targetIconCacheEntries(0, 128))
    }

    @Test
    fun recoveryRequiresHealthyMemoryAndAtLeastThreshold() {
        assertFalse(MemoryPressurePolicy.hasRecovered(true, 2_048))
        assertFalse(MemoryPressurePolicy.hasRecovered(false, 511))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 512))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 2_048))
    }
}
