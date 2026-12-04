package com.lyravoxen.android.data

import android.hardware.display.DeviceProductInfo
import android.os.Build
import android.view.Display

/** Public platform facts only; this never guesses USB-C DP Alt Mode or HDMI protocol support. */
enum class ExternalDisplayConnectionPath {
    BUILT_IN,
    DIRECT,
    TRANSITIVE,
    UNKNOWN
}

data class ExternalDisplayCapabilities(
    val displayId: Int,
    val isValid: Boolean,
    val isOn: Boolean,
    val isPresentation: Boolean,
    val isPrivate: Boolean,
    val widthPx: Int,
    val heightPx: Int,
    val refreshRateHz: Float,
    val supportedModeCount: Int,
    val connectionPath: ExternalDisplayConnectionPath,
    val productInfoAvailable: Boolean
)

object ExternalDisplayCapabilitiesReader {
    fun read(display: Display): ExternalDisplayCapabilities {
        val currentMode = runCatching { display.mode }.getOrNull()
        val supportedModes = runCatching { display.supportedModes }.getOrNull()
        val flags = runCatching { display.flags }.getOrDefault(0)
        val productInfo = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
            runCatching { display.deviceProductInfo }.getOrNull()
        } else null
        val connectionPath = when {
            display.displayId == Display.DEFAULT_DISPLAY -> ExternalDisplayConnectionPath.BUILT_IN
            productInfo == null -> ExternalDisplayConnectionPath.UNKNOWN
            productInfo.connectionToSinkType == DeviceProductInfo.CONNECTION_TO_SINK_DIRECT ->
                ExternalDisplayConnectionPath.DIRECT
            productInfo.connectionToSinkType == DeviceProductInfo.CONNECTION_TO_SINK_TRANSITIVE ->
                ExternalDisplayConnectionPath.TRANSITIVE
            productInfo.connectionToSinkType == DeviceProductInfo.CONNECTION_TO_SINK_BUILT_IN ->
                ExternalDisplayConnectionPath.BUILT_IN
            else -> ExternalDisplayConnectionPath.UNKNOWN
        }

        return ExternalDisplayCapabilities(
            displayId = display.displayId,
            isValid = display.isValid,
            isOn = display.state == Display.STATE_ON,
            isPresentation = flags and Display.FLAG_PRESENTATION != 0,
            isPrivate = flags and Display.FLAG_PRIVATE != 0,
            widthPx = currentMode?.physicalWidth ?: 0,
            heightPx = currentMode?.physicalHeight ?: 0,
            refreshRateHz = currentMode?.refreshRate ?: 0f,
            supportedModeCount = supportedModes?.size ?: 0,
            connectionPath = connectionPath,
            productInfoAvailable = productInfo != null
        )
    }
}

internal object ExternalDisplayCapabilityPolicy {
    fun isEligible(capabilities: ExternalDisplayCapabilities): Boolean =
        capabilities.displayId != Display.DEFAULT_DISPLAY &&
            capabilities.isValid &&
            capabilities.isOn &&
            capabilities.isPresentation &&
            !capabilities.isPrivate
}
