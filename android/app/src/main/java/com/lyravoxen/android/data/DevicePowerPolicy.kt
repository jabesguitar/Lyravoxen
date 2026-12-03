package com.lyravoxen.android.data

/**
 * App-local workload policy. It never changes Android's global CPU/GPU clocks or thermal limits;
 * it reduces Lyravoxen's own non-essential work when battery or thermal conditions require it.
 */
data class DevicePowerSnapshot(
    val batteryPercent: Int? = null,
    val isCharging: Boolean = false,
    val systemBatterySaver: Boolean = false,
    /** Android PowerManager thermal status: NONE=0, LIGHT=1, MODERATE=2, SEVERE=3, CRITICAL=4. */
    val thermalStatus: Int = 0
)

enum class DeviceWorkloadMode { NORMAL, BATTERY_SAVER, THERMAL_GUARD }

data class DeviceWorkloadPolicy(
    val mode: DeviceWorkloadMode,
    val requestPollIntervalMs: Long,
    val reduceVisualEffects: Boolean,
    val deferNonEssentialWork: Boolean
)

object DevicePowerPolicy {
    const val LOW_BATTERY_THRESHOLD_PERCENT = 20
    const val NORMAL_POLL_INTERVAL_MS = 20_000L
    const val BATTERY_SAVER_POLL_INTERVAL_MS = 60_000L
    const val THERMAL_GUARD_POLL_INTERVAL_MS = 90_000L

    fun resolve(snapshot: DevicePowerSnapshot): DeviceWorkloadPolicy {
        val thermalGuard = snapshot.thermalStatus >= 2
        val lowBattery = !snapshot.isCharging &&
            snapshot.batteryPercent != null &&
            snapshot.batteryPercent <= LOW_BATTERY_THRESHOLD_PERCENT
        val saver = snapshot.systemBatterySaver || lowBattery

        return when {
            thermalGuard -> DeviceWorkloadPolicy(
                mode = DeviceWorkloadMode.THERMAL_GUARD,
                requestPollIntervalMs = THERMAL_GUARD_POLL_INTERVAL_MS,
                reduceVisualEffects = true,
                deferNonEssentialWork = true
            )
            saver -> DeviceWorkloadPolicy(
                mode = DeviceWorkloadMode.BATTERY_SAVER,
                requestPollIntervalMs = BATTERY_SAVER_POLL_INTERVAL_MS,
                reduceVisualEffects = true,
                deferNonEssentialWork = true
            )
            else -> DeviceWorkloadPolicy(
                mode = DeviceWorkloadMode.NORMAL,
                requestPollIntervalMs = NORMAL_POLL_INTERVAL_MS,
                reduceVisualEffects = false,
                deferNonEssentialWork = false
            )
        }
    }
}
