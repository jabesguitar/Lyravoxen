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
    fun unknownBatteryLevelDoesNotAssumeLowBattery() {
        val policy = DevicePowerPolicy.resolve(DevicePowerSnapshot(batteryPercent = null))
        assertEquals(DeviceWorkloadMode.NORMAL, policy.mode)
    }
}
