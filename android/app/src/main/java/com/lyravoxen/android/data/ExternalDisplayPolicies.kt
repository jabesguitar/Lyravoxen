package com.lyravoxen.android.data

/** Minimal facts used to select an Android presentation display in system-provided order. */
internal data class PresentationDisplayCandidate(
    val displayId: Int,
    val isValid: Boolean,
    val isOn: Boolean,
    val isHostDisplay: Boolean = false,
    val isPresentation: Boolean = true,
    val isPrivate: Boolean = false
)

/** Pure policy: preserve Android's preferred order and skip unusable displays. */
internal object PresentationDisplayPolicy {
    fun selectPreferred(candidates: List<PresentationDisplayCandidate>): Int? =
        candidates.firstOrNull {
            it.isValid && it.isOn && !it.isHostDisplay && it.isPresentation && !it.isPrivate
        }?.displayId
}

/** Pure lifecycle policy used when Android stops a Presentation without user intent. */
internal object PresentationRecoveryPolicy {
    fun shouldReopen(
        started: Boolean,
        manuallyHidden: Boolean,
        hostIsActive: Boolean = true
    ): Boolean = started && !manuallyHidden && hostIsActive
}


/**
 * A Presentation is retained only while its display remains the preferred, live target.
 * Keeping this decision pure makes hot-plug and display-topology transitions regression-testable.
 */
internal object PresentationConnectionPolicy {
    fun shouldKeep(
        currentDisplayId: Int?,
        liveDisplayValid: Boolean,
        liveDisplayOn: Boolean,
        preferredDisplayId: Int?
    ): Boolean = currentDisplayId != null &&
        currentDisplayId == preferredDisplayId &&
        liveDisplayValid &&
        liveDisplayOn
}
