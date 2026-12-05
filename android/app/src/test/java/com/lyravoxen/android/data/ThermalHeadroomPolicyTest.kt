package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Assert.assertNull
import org.junit.Test

class ThermalHeadroomPolicyTest {
    private val oemThresholds = mapOf(1 to 0.45f, 2 to 0.70f, 3 to 0.92f)

    @Test
    fun usesOemThresholdsAtTheirExactBoundaries() {
        assertNull(ThermalHeadroomPolicy.classify(0.44f, oemThresholds))
        assertEquals(1, ThermalHeadroomPolicy.classify(0.45f, oemThresholds))
        assertEquals(1, ThermalHeadroomPolicy.classify(0.69f, oemThresholds))
        assertEquals(2, ThermalHeadroomPolicy.classify(0.70f, oemThresholds))
        assertEquals(3, ThermalHeadroomPolicy.classify(0.92f, oemThresholds))
    }

    @Test
    fun usesDefaultSevereBoundaryWhenNoUsableOemSevereThresholdExists() {
        assertNull(ThermalHeadroomPolicy.classify(0.99f, emptyMap()))
        assertEquals(3, ThermalHeadroomPolicy.classify(1.0f, emptyMap()))
        assertEquals(3, ThermalHeadroomPolicy.classify(1.2f, mapOf(0 to 0.1f, 7 to 0.2f)))
    }

    @Test
    fun partialOemThresholdsRetainDocumentedSevereFallback() {
        val partial = mapOf(1 to 0.4f, 2 to 0.7f)
        assertEquals(2, ThermalHeadroomPolicy.classify(0.95f, partial))
        assertEquals(3, ThermalHeadroomPolicy.classify(1.0f, partial))
        assertEquals(3, ThermalHeadroomPolicy.classify(1.0f, mapOf(4 to 1.4f)))
    }

    @Test
    fun predictionEntersImmediatelyAndUsesExistingCooldownToRecover() {
        val guard = ThermalGuardHysteresis(cooldownMs = 100L)
        val thresholds = mapOf(1 to 0.4f, 2 to 0.7f, 3 to 0.9f)
        val hotPrediction = ThermalHeadroomPolicy.classify(0.75f, thresholds) ?: 0
        val coolPrediction = ThermalHeadroomPolicy.classify(0.3f, thresholds) ?: 0

        assertEquals(2, hotPrediction)
        assertEquals(0, coolPrediction)
        assertTrue(guard.update(hotPrediction, 0L))
        assertTrue(guard.update(coolPrediction, 50L))
        assertTrue(guard.update(coolPrediction, 149L))
        assertFalse(guard.update(coolPrediction, 150L))
    }

    @Test
    fun invalidHeadroomNeverCreatesThermalPressure() {
        listOf<Float?>(null, Float.NaN, Float.POSITIVE_INFINITY, Float.NEGATIVE_INFINITY, -0.01f)
            .forEach { assertNull(ThermalHeadroomPolicy.classify(it, oemThresholds)) }
    }

    @Test
    fun invalidOemThresholdsAreIgnoredWithoutLosingValidThresholds() {
        val mixed = mapOf(0 to 0.01f, 1 to Float.NaN, 2 to 0.75f, 3 to Float.POSITIVE_INFINITY, 7 to 0.2f)
        assertNull(ThermalHeadroomPolicy.classify(0.74f, mixed))
        assertEquals(2, ThermalHeadroomPolicy.classify(0.75f, mixed))
    }

    @Test
    fun policyUsesPredictedStatusWithoutOverwritingPlatformStatus() {
        val policy = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(thermalStatus = 0, thermalPredictionStatus = 2)
        )
        assertEquals(DeviceWorkloadMode.THERMAL_GUARD, policy.mode)
    }
}
