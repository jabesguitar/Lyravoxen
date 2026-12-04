package com.lyravoxen.android.data

/**
 * Selects the external-display host without assuming that an enumerated display can host
 * an Activity. API 23–25 and devices without the platform feature keep the Presentation path.
 */
enum class ExternalDisplayLaunchMode {
    SECONDARY_ACTIVITY,
    PRESENTATION_FALLBACK
}

data class ExternalDisplayLaunchCapabilities(
    val apiLevel: Int,
    val supportsActivitiesOnSecondaryDisplays: Boolean,
    /**
     * API 29+ preflight result from ActivityManager.isActivityStartAllowedOnDisplay.
     * Null means the platform does not expose that preflight (API 26–28).
     */
    val activityLaunchAllowed: Boolean? = null
)

object ExternalDisplayLaunchPolicy {
    fun resolve(capabilities: ExternalDisplayLaunchCapabilities): ExternalDisplayLaunchMode {
        if (capabilities.apiLevel < 26) {
            return ExternalDisplayLaunchMode.PRESENTATION_FALLBACK
        }
        if (!capabilities.supportsActivitiesOnSecondaryDisplays) {
            return ExternalDisplayLaunchMode.PRESENTATION_FALLBACK
        }
        if (capabilities.apiLevel >= 29 && capabilities.activityLaunchAllowed != true) {
            return ExternalDisplayLaunchMode.PRESENTATION_FALLBACK
        }
        if (capabilities.activityLaunchAllowed == false) {
            return ExternalDisplayLaunchMode.PRESENTATION_FALLBACK
        }
        return ExternalDisplayLaunchMode.SECONDARY_ACTIVITY
    }
}
