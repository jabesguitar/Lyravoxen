package com.lyravoxen.android.data

/**
 * Privacy-preserving, local-only capability summary. UNKNOWN is deliberately different from
 * UNSUPPORTED: public APIs do not expose every OEM desktop-windowing decision.
 */
enum class CapabilityStatus {
    SUPPORTED,
    UNSUPPORTED,
    BLOCKED,
    UNKNOWN
}

enum class DesktopBackend {
    NATIVE_DESKTOP_WINDOWING,
    SECONDARY_HOME,
    SECONDARY_ACTIVITY,
    PRESENTATION,
    PHONE_ONLY
}

data class DesktopCapabilityReport(
    val apiLevel: Int,
    val manufacturer: String,
    val model: String,
    val secondaryActivities: CapabilityStatus,
    val secondaryActivityLaunch: CapabilityStatus,
    val secondaryHomeManifestEntry: CapabilityStatus,
    val secondaryHomeResolution: CapabilityStatus,
    val eligibleExternalDisplays: Int,
    val physicalKeyboardCount: Int,
    val physicalMouseCount: Int,
    val physicalTouchpadCount: Int,
    val physicalGamepadCount: Int,
    val physicalStylusCount: Int,
    val externalityUnknownDeviceCount: Int,
    val selectedBackend: DesktopBackend,
    val fallbackReason: String
) {
    init {
        require(apiLevel >= 23)
        require(eligibleExternalDisplays >= 0)
        require(physicalKeyboardCount >= 0)
        require(physicalMouseCount >= 0)
        require(physicalTouchpadCount >= 0)
        require(physicalGamepadCount >= 0)
        require(physicalStylusCount >= 0)
        require(externalityUnknownDeviceCount >= 0)
    }

    /** Deliberately excludes build fingerprint, serial, MAC, IP, account and advertising IDs. */
    fun toSafeSummary(): Map<String, String> = linkedMapOf(
        "apiLevel" to apiLevel.toString(),
        "manufacturer" to manufacturer,
        "model" to model,
        "secondaryActivities" to secondaryActivities.name,
        "secondaryActivityLaunch" to secondaryActivityLaunch.name,
        "secondaryHomeManifestEntry" to secondaryHomeManifestEntry.name,
        "secondaryHomeResolution" to secondaryHomeResolution.name,
        "eligibleExternalDisplays" to eligibleExternalDisplays.toString(),
        "physicalKeyboardCount" to physicalKeyboardCount.toString(),
        "physicalMouseCount" to physicalMouseCount.toString(),
        "physicalTouchpadCount" to physicalTouchpadCount.toString(),
        "physicalGamepadCount" to physicalGamepadCount.toString(),
        "physicalStylusCount" to physicalStylusCount.toString(),
        "externalityUnknownDeviceCount" to externalityUnknownDeviceCount.toString(),
        "selectedBackend" to selectedBackend.name,
        "fallbackReason" to fallbackReason
    )
}

data class DesktopCapabilityInputs(
    val apiLevel: Int,
    val supportsSecondaryActivities: Boolean,
    val launchAllowed: Boolean?,
    val hasResolvedSecondaryHome: Boolean,
    val hasEligibleExternalDisplay: Boolean,
    val canShowPresentation: Boolean
)

object DesktopCapabilityPolicy {
    fun selectBackend(input: DesktopCapabilityInputs): Pair<DesktopBackend, String> {
        if (input.hasResolvedSecondaryHome && input.hasEligibleExternalDisplay) {
            return DesktopBackend.SECONDARY_HOME to "Android resolveu o launcher HOME secundário neste display."
        }
        if (input.apiLevel >= 26 && input.supportsSecondaryActivities &&
            (input.apiLevel < 29 || input.launchAllowed == true) &&
            input.hasEligibleExternalDisplay
        ) {
            return DesktopBackend.SECONDARY_ACTIVITY to "Atividades secundárias permitidas pelo Android."
        }
        if (input.canShowPresentation && input.hasEligibleExternalDisplay) {
            val reason = when {
                input.apiLevel < 26 -> "API anterior a 26: usando Presentation."
                !input.supportsSecondaryActivities -> "O aparelho não anuncia suporte a Activities em displays secundários."
                input.launchAllowed == false -> "Android bloqueou a Activity neste display."
                input.launchAllowed == null && input.apiLevel >= 29 ->
                    "Pré-verificação indisponível: usando Presentation por segurança."
                else -> "Activity externa indisponível; mantendo superfície Presentation."
            }
            return DesktopBackend.PRESENTATION to reason
        }
        return DesktopBackend.PHONE_ONLY to
            "Nenhum display externo elegível para uma superfície desktop foi detectado."
    }

    fun statusForLaunch(apiLevel: Int, feature: Boolean, allowed: Boolean?): CapabilityStatus =
        when {
            apiLevel < 26 || !feature -> CapabilityStatus.UNSUPPORTED
            apiLevel >= 29 && allowed == false -> CapabilityStatus.BLOCKED
            apiLevel >= 29 && allowed == null -> CapabilityStatus.UNKNOWN
            else -> CapabilityStatus.SUPPORTED
        }

    fun statusForSecondaryHome(resolved: Boolean?): CapabilityStatus =
        when (resolved) {
            true -> CapabilityStatus.SUPPORTED
            false -> CapabilityStatus.UNSUPPORTED
            null -> CapabilityStatus.UNKNOWN
        }
}
