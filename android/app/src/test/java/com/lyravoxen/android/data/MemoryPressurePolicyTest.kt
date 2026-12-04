package com.lyravoxen.android.data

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
    }

    @Test
    fun unknownTrimLevelsDoNotInventPressure() {
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(0))
        assertFalse(MemoryPressurePolicy.shouldReduceOptionalWork(-1))
        assertFalse(MemoryPressurePolicy.shouldReleaseUiCaches(99))
    }

    @Test
    fun recoveryRequiresHealthyMemoryAndAtLeastThreshold() {
        assertFalse(MemoryPressurePolicy.hasRecovered(true, 2_048))
        assertFalse(MemoryPressurePolicy.hasRecovered(false, 511))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 512))
        assertTrue(MemoryPressurePolicy.hasRecovered(false, 2_048))
    }
}
