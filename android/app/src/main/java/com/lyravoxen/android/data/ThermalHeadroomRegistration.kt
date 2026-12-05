package com.lyravoxen.android.data

import android.os.PowerManager
import androidx.annotation.RequiresApi
import java.util.concurrent.Executor

/**
 * Isolates API 36 symbols so constructing AndroidPowerMonitor remains safe on minSdk 23.
 */
@RequiresApi(36)
internal class ThermalHeadroomRegistration(
    private val powerManager: PowerManager,
    private val executor: Executor,
    private val onChanged: (headroom: Float, forecastHeadroom: Float, thresholds: Map<Int, Float>) -> Unit
) {
    private val listener = PowerManager.OnThermalHeadroomChangedListener {
            headroom, forecastHeadroom, _, thresholds ->
        onChanged(headroom, forecastHeadroom, thresholds.toMap())
    }

    fun register() {
        powerManager.addThermalHeadroomListener(executor, listener)
    }

    fun close() {
        powerManager.removeThermalHeadroomListener(listener)
    }
}
