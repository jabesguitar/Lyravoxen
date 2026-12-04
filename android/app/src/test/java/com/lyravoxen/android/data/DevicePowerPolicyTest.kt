package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DevicePowerPolicyTest {
    @Test
    fun normalWorkloadWhenBatteryIsHealthyAndThermalIsNormal() {
        val policy = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(batteryPercent = 80, isCharging = false)
        )

        assertEquals(DeviceWorkloadMode.NORMAL, policy.mode)
        assertEquals(DevicePowerPolicy.NORMAL_POLL_INTERVAL_MS, policy.requestPollIntervalMs)
        assertFalse(policy.reduceVisualEffects)
        assertFalse(policy.deferNonEssentialWork)
    }

    @Test
    fun lowBatteryEnablesSaverOnlyWhenNotCharging() {
        val low = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(batteryPercent = 15, isCharging = false)
        )
        val charging = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(batteryPercent = 15, isCharging = true)
        )

        assertEquals(DeviceWorkloadMode.BATTERY_SAVER, low.mode)
        assertEquals(DevicePowerPolicy.BATTERY_SAVER_POLL_INTERVAL_MS, low.requestPollIntervalMs)
        assertTrue(low.reduceVisualEffects)
        assertTrue(low.deferNonEssentialWork)
        assertEquals(DeviceWorkloadMode.NORMAL, charging.mode)
    }

    @Test
    fun systemBatterySaverEnablesAppSaver() {
        val policy = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(batteryPercent = 75, systemBatterySaver = true)
        )

        assertEquals(DeviceWorkloadMode.BATTERY_SAVER, policy.mode)
    }

    @Test
    fun thermalGuardTakesPriorityOverBatterySaver() {
        val policy = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(
                batteryPercent = 10,
                systemBatterySaver = true,
                thermalStatus = 2
            )
        )

        assertEquals(DeviceWorkloadMode.THERMAL_GUARD, policy.mode)
        assertEquals(DevicePowerPolicy.THERMAL_GUARD_POLL_INTERVAL_MS, policy.requestPollIntervalMs)
        assertTrue(policy.reduceVisualEffects)
        assertTrue(policy.deferNonEssentialWork)
    }

    @Test
    fun memoryPressureDefersOptionalWorkWithoutOverridingThermalPriority() {
        val memory = DevicePowerPolicy.resolve(DevicePowerSnapshot(memoryPressure = true))
        val thermal = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(memoryPressure = true, thermalStatus = 2)
        )

        assertEquals(DeviceWorkloadMode.MEMORY_PRESSURE, memory.mode)
        assertEquals(DevicePowerPolicy.MEMORY_PRESSURE_POLL_INTERVAL_MS, memory.requestPollIntervalMs)
        assertTrue(memory.reduceVisualEffects)
        assertTrue(memory.deferNonEssentialWork)
        assertEquals(DeviceWorkloadMode.THERMAL_GUARD, thermal.mode)
    }

    @Test
    fun unknownBatteryLevelDoesNotAssumeLowBattery() {
        val policy = DevicePowerPolicy.resolve(DevicePowerSnapshot(batteryPercent = null))
        assertEquals(DeviceWorkloadMode.NORMAL, policy.mode)
    }

    @Test
    fun explicitHysteresisStateOverridesRawStatusForPolicy() {
        val cooling = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(thermalStatus = 1, thermalGuardActive = true)
        )
        val recovered = DevicePowerPolicy.resolve(
            DevicePowerSnapshot(thermalStatus = 2, thermalGuardActive = false)
        )

        assertEquals(DeviceWorkloadMode.THERMAL_GUARD, cooling.mode)
        assertEquals(DeviceWorkloadMode.NORMAL, recovered.mode)
    }
}

class ThermalGuardHysteresisTest {
    @Test
    fun entersImmediatelyAndExitsOnlyAfterFullCooldown() {
        val guard = ThermalGuardHysteresis()

        assertTrue(guard.update(2, 1_000L))
        assertTrue(guard.update(1, 1_001L))
        assertTrue(guard.update(1, 30_999L))
        assertFalse(guard.update(1, 31_001L))
    }

    @Test
    fun renewedHeatRestartsCooldown() {
        val guard = ThermalGuardHysteresis()

        assertTrue(guard.update(3, 0L))
        assertTrue(guard.update(1, 1_000L))
        assertTrue(guard.update(2, 20_000L))
        assertTrue(guard.update(1, 20_001L))
        assertTrue(guard.update(1, 49_999L))
        assertFalse(guard.update(1, 50_001L))
    }

    @Test
    fun unknownThermalStatusNeverClearsAnActiveGuard() {
        val guard = ThermalGuardHysteresis()

        assertTrue(guard.update(2, 0L))
        assertTrue(guard.update(-1, 40_000L))
        assertTrue(guard.isActive())
    }

    @Test
    fun zeroCooldownCanExitOnFirstCoolObservation() {
        val guard = ThermalGuardHysteresis(cooldownMs = 0L)

        assertTrue(guard.update(2, 0L))
        assertFalse(guard.update(1, 1L))
    }

    @Test
    fun nonMonotonicClockRestartsCooldownInsteadOfShorteningIt() {
        val guard = ThermalGuardHysteresis()

        assertTrue(guard.update(2, 10_000L))
        assertTrue(guard.update(1, 11_000L))
        assertTrue(guard.update(1, 5_000L))
        assertTrue(guard.update(1, 34_999L))
        assertFalse(guard.update(1, 35_000L))
    }
}
