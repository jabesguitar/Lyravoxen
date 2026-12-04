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
        thermalGuardActive = thermalHysteresis.update(status, SystemClock.elapsedRealtime())
        mainHandler.removeCallbacks(thermalCooldownRunnable)
        if (thermalGuardActive && status in ThermalGuardHysteresis.EXIT_STATUS_RANGE) {
            // Re-evaluate once after the cooldown; no polling loop and no sub-second sensor reads.
            mainHandler.postDelayed(
                thermalCooldownRunnable,
                ThermalGuardHysteresis.DEFAULT_COOLDOWN_MS
            )
        }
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
                thermalGuardActive = thermalHysteresis.update(
                    thermalStatus,
                    SystemClock.elapsedRealtime()
                )
                if (thermalGuardActive && thermalStatus in ThermalGuardHysteresis.EXIT_STATUS_RANGE) {
                    // A monitor restart must not strand an active guard without its cooldown check.
                    mainHandler.postDelayed(
                        thermalCooldownRunnable,
                        ThermalGuardHysteresis.DEFAULT_COOLDOWN_MS
                    )
                }
                thermalRegistrationAttempted = true
                powerManager.addThermalStatusListener(appContext.mainExecutor, thermalListener)
            }

            // Publish the started state only after every platform listener is registered.
            started = true
        } catch (failure: Throwable) {
            mainHandler.removeCallbacks(thermalCooldownRunnable)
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

    private fun publish() {
        thermalGuardActive = thermalHysteresis.update(
            thermalStatus,
            SystemClock.elapsedRealtime()
        )
        callback?.invoke(
            DevicePowerSnapshot(
                batteryPercent = batteryPercent,
                isCharging = charging,
                systemBatterySaver = powerManager.isPowerSaveMode,
                thermalStatus = thermalStatus,
                thermalGuardActive = thermalGuardActive
            )
        )
    }
}
