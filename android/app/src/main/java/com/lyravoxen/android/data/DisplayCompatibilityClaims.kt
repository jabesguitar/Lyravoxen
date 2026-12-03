package com.lyravoxen.android.data

/**
 * Guardrails for compatibility language. Capability reporting must be evidence-based:
 * generic USB host support is never promoted to native video output.
 */
object DisplayCompatibilityClaims {
    const val usbHostWarning =
        "USB Host does not prove DP Alt Mode or DisplayLink video output."

    fun canClaimNativeVideo(usbHost: Boolean, dpAltModeVerified: Boolean): Boolean =
        dpAltModeVerified

    fun canClaimDisplayLink(
        usbHost: Boolean,
        adapterVerified: Boolean,
        driverDisplayDetected: Boolean
    ): Boolean = usbHost && adapterVerified && driverDisplayDetected

    fun canClaimLegacyVideo(exactModelVerified: Boolean): Boolean = exactModelVerified
}
