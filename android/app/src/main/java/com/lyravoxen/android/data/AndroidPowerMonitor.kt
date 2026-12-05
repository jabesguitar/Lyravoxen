package com.lyravoxen.android.data

import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.content.IntentFilter
import android.os.BatteryManager
import android.os.Build
import android.os.Handler
import android.os.Looper
import android.os.PowerManager
import android.os.SystemClock
import kotlin.math.max

/**
 * Lifecycle-bound observer for battery saver, charge state and Android thermal status.
 * API 23-28 retain battery/saver monitoring; thermal callbacks are enabled from API 29.
 */
class AndroidPowerMonitor(context: Context) {
    private val appContext = context.applicationContext
    private val powerManager = appContext.getSystemService(Context.POWER_SERVICE) as PowerManager
    private val mainHandler = Handler(Looper.getMainLooper())
    private val thermalHysteresis = ThermalGuardHysteresis()
    private val thermalCooldownRunnable = Runnable { publish() }
    private var callback: ((DevicePowerSnapshot) -> Unit)? = null
    private var batteryPercent: Int? = null
    private var charging = false
    private var thermalStatus = 0
    private var thermalPredictionStatus: Int? = null
    private var thermalThresholds: Map<Int, Float> = emptyMap()
    private var thermalHeadroomRegistration: ThermalHeadroomRegistration? = null
    private var thermalGuardActive = false
    private var started = false

    private val receiver = object : BroadcastReceiver() {
        override fun onReceive(context: Context?, intent: Intent?) {
            intent ?: return
            if (intent.action == Intent.ACTION_BATTERY_CHANGED) {
                readBattery(intent)
            }
            publish()
        }
    }

    private val thermalListener = PowerManager.OnThermalStatusChangedListener { status ->
        thermalStatus = status
        updateThermalGuardAndCooldown()
        publish()
    }

    fun start(onUpdate: (DevicePowerSnapshot) -> Unit) {
        callback = onUpdate
        if (started) {
            publish()
            return
        }

        var receiverRegistrationAttempted = false
        var thermalRegistrationAttempted = false
        var headroomRegistrationAttempted = false
        try {
            val batteryFilter = IntentFilter().apply {
                addAction(Intent.ACTION_BATTERY_CHANGED)
                addAction(PowerManager.ACTION_POWER_SAVE_MODE_CHANGED)
            }
            val sticky = appContext.registerReceiver(null, IntentFilter(Intent.ACTION_BATTERY_CHANGED))
            if (sticky != null) readBattery(sticky)

            // Mark attempts before invoking Android so rollback also covers partial registration.
            receiverRegistrationAttempted = true
            if (Build.VERSION.SDK_INT >= 33) {
                appContext.registerReceiver(receiver, batteryFilter, Context.RECEIVER_NOT_EXPORTED)
            } else {
                @Suppress("DEPRECATION")
                appContext.registerReceiver(receiver, batteryFilter)
            }

            if (Build.VERSION.SDK_INT >= 29) {
                thermalStatus = powerManager.currentThermalStatus
                if (Build.VERSION.SDK_INT >= 35) {
                    thermalThresholds = runCatching { powerManager.thermalHeadroomThresholds.toMap() }
                        .getOrDefault(emptyMap())
                }
                if (Build.VERSION.SDK_INT >= 30) {
                    val initialHeadroom = runCatching { powerManager.getThermalHeadroom(0) }.getOrNull()
                    thermalPredictionStatus = ThermalHeadroomPolicy.classify(initialHeadroom, thermalThresholds)
                }
                updateThermalGuardAndCooldown()

                thermalRegistrationAttempted = true
                powerManager.addThermalStatusListener(appContext.mainExecutor, thermalListener)

                if (Build.VERSION.SDK_INT >= 36) {
                    headroomRegistrationAttempted = true
                    val registration = ThermalHeadroomRegistration(
                        powerManager = powerManager,
                        executor = appContext.mainExecutor
                    ) { headroom, forecastHeadroom, thresholds ->
                        thermalThresholds = thresholds
                        val currentStatus = ThermalHeadroomPolicy.classify(headroom, thermalThresholds)
                        val forecastStatus = ThermalHeadroomPolicy.classify(forecastHeadroom, thermalThresholds)
                        thermalPredictionStatus = listOfNotNull(currentStatus, forecastStatus).maxOrNull()
                        updateThermalGuardAndCooldown()
                        publish()
                    }
                    thermalHeadroomRegistration = registration
                    try {
                        registration.register()
                    } catch (_: Exception) {
                        // Headroom is an optional API/OEM capability. Keep battery and
                        // thermal-status monitoring alive when the platform service rejects it.
                        runCatching { registration.close() }
                        thermalHeadroomRegistration = null
                    }
                }
            }

            // Publish the started state only after every platform listener is registered.
            started = true
        } catch (failure: Throwable) {
            mainHandler.removeCallbacks(thermalCooldownRunnable)
            if (headroomRegistrationAttempted && Build.VERSION.SDK_INT >= 36) {
                runCatching { thermalHeadroomRegistration?.close() }
                thermalHeadroomRegistration = null
            }
            if (thermalRegistrationAttempted && Build.VERSION.SDK_INT >= 29) {
                runCatching { powerManager.removeThermalStatusListener(thermalListener) }
            }
            if (receiverRegistrationAttempted) {
                runCatching { appContext.unregisterReceiver(receiver) }
            }
            callback = null
            started = false
            throw failure
        }

        publish()
    }

    fun stop() {
        if (!started) {
            callback = null
            mainHandler.removeCallbacks(thermalCooldownRunnable)
            return
        }
        started = false
        mainHandler.removeCallbacks(thermalCooldownRunnable)
        runCatching { appContext.unregisterReceiver(receiver) }
        if (Build.VERSION.SDK_INT >= 36) {
            runCatching { thermalHeadroomRegistration?.close() }
            thermalHeadroomRegistration = null
        }
        if (Build.VERSION.SDK_INT >= 29) {
            runCatching { powerManager.removeThermalStatusListener(thermalListener) }
        }
        callback = null
    }

    private fun readBattery(intent: Intent) {
        val level = intent.getIntExtra(BatteryManager.EXTRA_LEVEL, -1)
        val scale = intent.getIntExtra(BatteryManager.EXTRA_SCALE, -1)
        batteryPercent = if (level >= 0 && scale > 0) {
            (level * 100 / scale).coerceIn(0, 100)
        } else {
            null
        }
        val status = intent.getIntExtra(BatteryManager.EXTRA_STATUS, -1)
        charging = status == BatteryManager.BATTERY_STATUS_CHARGING ||
            status == BatteryManager.BATTERY_STATUS_FULL
    }

    private fun updateThermalGuardAndCooldown() {
        val effectiveStatus = max(thermalStatus, thermalPredictionStatus ?: 0)
        thermalGuardActive = thermalHysteresis.update(effectiveStatus, SystemClock.elapsedRealtime())
        mainHandler.removeCallbacks(thermalCooldownRunnable)
        if (thermalGuardActive && effectiveStatus in ThermalGuardHysteresis.EXIT_STATUS_RANGE) {
            // One delayed re-evaluation after the existing hysteresis window; no sensor polling.
            mainHandler.postDelayed(
                thermalCooldownRunnable,
                ThermalGuardHysteresis.DEFAULT_COOLDOWN_MS
            )
        }
    }

    private fun publish() {
        thermalGuardActive = thermalHysteresis.update(
            max(thermalStatus, thermalPredictionStatus ?: 0),
            SystemClock.elapsedRealtime()
        )
        callback?.invoke(
            DevicePowerSnapshot(
                batteryPercent = batteryPercent,
                isCharging = charging,
                systemBatterySaver = powerManager.isPowerSaveMode,
                thermalStatus = thermalStatus,
                thermalPredictionStatus = thermalPredictionStatus,
                thermalGuardActive = thermalGuardActive
            )
        )
    }
}
