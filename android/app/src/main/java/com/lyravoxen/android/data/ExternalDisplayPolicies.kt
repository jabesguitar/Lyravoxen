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


/** Process-local state model for one external desktop session. */
internal data class ExternalDisplaySessionState(
    val pendingDisplayId: Int? = null,
    val activeDisplayId: Int? = null,
    val userDismissed: Boolean = false,
    val frameMonitoringActive: Boolean = false,
    val activeSessionToken: Long? = null
)

/** Idempotent session transitions; a stale callback cannot close a different active display. */
internal object ExternalDisplaySessionPolicy {
    fun requestLaunch(state: ExternalDisplaySessionState, displayId: Int): ExternalDisplaySessionState {
        if (displayId < 0 || state.userDismissed) return state
        if (state.activeDisplayId == displayId || state.pendingDisplayId == displayId) return state
        return state.copy(pendingDisplayId = displayId, frameMonitoringActive = false)
    }

    fun launchFailed(state: ExternalDisplaySessionState, displayId: Int): ExternalDisplaySessionState =
        if (state.pendingDisplayId == displayId) state.copy(pendingDisplayId = null) else state

    fun activityOpened(
        state: ExternalDisplaySessionState,
        displayId: Int,
        sessionToken: Long? = null
    ): ExternalDisplaySessionState {
        if (displayId < 0 || state.userDismissed) return state
        return state.copy(
            pendingDisplayId = null,
            activeDisplayId = displayId,
            frameMonitoringActive = false,
            activeSessionToken = sessionToken
        )
    }

    fun activityClosed(
        state: ExternalDisplaySessionState,
        displayId: Int,
        sessionToken: Long? = null
    ): ExternalDisplaySessionState {
        // Token-aware Activity callbacks must match both display ID and the exact Activity
        // instance. A late onDestroy from an old Activity must not close a new Activity that
        // has already reused the same Android display ID.
        val tokenMatches = if (sessionToken == null) {
            state.activeSessionToken == null
        } else {
            state.activeSessionToken == sessionToken
        }
        val closeActive = state.activeDisplayId == displayId && tokenMatches
        // Only legacy, tokenless callers may clear a pending launch directly.
        val closePending = sessionToken == null && state.pendingDisplayId == displayId
        if (!closeActive && !closePending) return state
        return state.copy(
            activeDisplayId = if (closeActive) null else state.activeDisplayId,
            pendingDisplayId = if (closePending) null else state.pendingDisplayId,
            frameMonitoringActive = if (closeActive) false else state.frameMonitoringActive,
            activeSessionToken = if (closeActive) null else state.activeSessionToken
        )
    }

    fun requestClose(state: ExternalDisplaySessionState): ExternalDisplaySessionState =
        state.copy(frameMonitoringActive = false)

    fun setFrameMonitoring(
        state: ExternalDisplaySessionState,
        displayId: Int,
        active: Boolean,
        sessionToken: Long? = null
    ): ExternalDisplaySessionState {
        val tokenMatches = if (sessionToken == null) {
            state.activeSessionToken == null
        } else {
            state.activeSessionToken == sessionToken
        }
        return if (state.activeDisplayId == displayId && tokenMatches) {
            state.copy(frameMonitoringActive = active)
        } else state
    }

    fun userDismiss(state: ExternalDisplaySessionState): ExternalDisplaySessionState =
        state.copy(userDismissed = true, frameMonitoringActive = false)

    fun clearDismissal(state: ExternalDisplaySessionState): ExternalDisplaySessionState =
        state.copy(userDismissed = false)
}
