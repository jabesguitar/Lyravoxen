package com.lyravoxen.android.data

/**
 * App-local workload policy. It never changes Android's global CPU/GPU clocks or thermal limits;
 * it reduces Lyravoxen's own non-essential work when battery or thermal conditions require it.
 */
data class DevicePowerSnapshot(
    val batteryPercent: Int? = null,
    val isCharging: Boolean = false,
    val systemBatterySaver: Boolean = false,
    /** Android PowerManager thermal status: NONE=0, LIGHT=1, MODERATE=2, SEVERE=3, CRITICAL=4+. */
    val thermalStatus: Int = 0,
    /** Optional OEM-threshold interpretation of current/predicted headroom. */
    val thermalPredictionStatus: Int? = null,
    /**
     * When supplied by AndroidPowerMonitor this is the hysteresis-filtered state.
     * Null preserves the direct status interpretation for pure callers and older tests.
     */
    val thermalGuardActive: Boolean? = null,
    /** Process-wide memory-pressure signal from ComponentCallbacks2; cleared after recovery. */
    val memoryPressure: Boolean = false
)

enum class DeviceWorkloadMode { NORMAL, BATTERY_SAVER, MEMORY_PRESSURE, THERMAL_GUARD }

data class DeviceWorkloadPolicy(
    val mode: DeviceWorkloadMode,
    val requestPollIntervalMs: Long,
    val reduceVisualEffects: Boolean,
    val deferNonEssentialWork: Boolean
)

/**
 * Prevents rapid NORMAL/THERMAL_GUARD oscillation around Android's MODERATE boundary.
 *
 * Entry is immediate at MODERATE or above. Exit requires the platform to remain at NONE/LIGHT
 * for the complete cooldown. The caller schedules one delayed re-evaluation when cooling starts;
 * this class itself is deterministic and has no Android dependency.
 */
class ThermalGuardHysteresis(
    private val cooldownMs: Long = DEFAULT_COOLDOWN_MS
) {
    private var active = false
    private var coolSinceMs: Long? = null

    init {
        require(cooldownMs >= 0L) { "cooldownMs must not be negative" }
    }

    fun update(thermalStatus: Int, nowMs: Long): Boolean {
        if (thermalStatus >= ENTER_STATUS) {
            active = true
            coolSinceMs = null
            return true
        }

        // Unknown/unsupported status is not evidence that the device has cooled.
        if (thermalStatus !in EXIT_STATUS_RANGE) {
            coolSinceMs = null
            return active
        }

        if (!active) return false

        val startedAt = coolSinceMs ?: nowMs.also { coolSinceMs = it }
        if (nowMs < startedAt) {
            // A non-monotonic test clock or unexpected clock reset must never shorten cooldown.
            coolSinceMs = nowMs
            return true
        }

        if (nowMs - startedAt >= cooldownMs) {
            active = false
            coolSinceMs = null
        }
        return active
    }

    fun isActive(): Boolean = active

    companion object {
        const val ENTER_STATUS = 2
        val EXIT_STATUS_RANGE = 0..1
        const val DEFAULT_COOLDOWN_MS = 30_000L
    }
}

object DevicePowerPolicy {
    const val LOW_BATTERY_THRESHOLD_PERCENT = 20
    const val NORMAL_POLL_INTERVAL_MS = 20_000L
    const val BATTERY_SAVER_POLL_INTERVAL_MS = 60_000L
    const val MEMORY_PRESSURE_POLL_INTERVAL_MS = 60_000L
    const val THERMAL_GUARD_POLL_INTERVAL_MS = 90_000L

    fun resolve(snapshot: DevicePowerSnapshot): DeviceWorkloadPolicy {
        val effectiveThermalStatus = maxOf(snapshot.thermalStatus, snapshot.thermalPredictionStatus ?: 0)
        val thermalGuard = snapshot.thermalGuardActive ?: (effectiveThermalStatus >= 2)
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
            snapshot.memoryPressure -> DeviceWorkloadPolicy(
                mode = DeviceWorkloadMode.MEMORY_PRESSURE,
                requestPollIntervalMs = MEMORY_PRESSURE_POLL_INTERVAL_MS,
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
