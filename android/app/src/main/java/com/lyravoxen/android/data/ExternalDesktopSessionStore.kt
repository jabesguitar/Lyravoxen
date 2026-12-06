package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

/**
 * Process-scoped display-session lifecycle. Presentation data lives in DesktopRepository;
 * this facade remains for display ownership and backward-compatible state access.
 */
object ExternalDesktopSessionStore {
    val snapshot: StateFlow<DesktopUiState> = DesktopRepository.state

    private val mutableCloseDisplayId = MutableStateFlow<Int?>(null)
    val closeRequests: StateFlow<Int?> = mutableCloseDisplayId.asStateFlow()

    @Volatile
    private var sessionState = ExternalDisplaySessionState()

    val activeDisplayId: Int? get() = sessionState.activeDisplayId
    val pendingDisplayId: Int? get() = sessionState.pendingDisplayId
    val userDismissed: Boolean get() = sessionState.userDismissed
    val frameMonitoringActive: Boolean get() = sessionState.frameMonitoringActive

    fun reduce(action: ExternalDesktopAction) = DesktopRepository.reduce(action)
    fun update(value: DesktopSnapshot) = DesktopRepository.replace(value)
    fun updateWorkspace(value: DesktopSnapshot) = DesktopRepository.updateWorkspace(value)
    fun updateAudioState(title: String? = null, playing: Boolean? = null, queueCount: Int? = null) =
        DesktopRepository.updateAudioState(title, playing, queueCount)

    @Synchronized
    fun setFrameMonitoringActive(active: Boolean) {
        val displayId = sessionState.activeDisplayId ?: return
        sessionState = ExternalDisplaySessionPolicy.setFrameMonitoring(sessionState, displayId, active)
    }

    @Synchronized
    fun setFrameMonitoringActive(displayId: Int, active: Boolean) {
        sessionState = ExternalDisplaySessionPolicy.setFrameMonitoring(sessionState, displayId, active)
    }

    /** Token-aware frame lease update; stale Activity callbacks cannot clear a reused display ID. */
    @Synchronized
    fun setFrameMonitoringActive(displayId: Int, sessionToken: Long, active: Boolean) {
        sessionState = ExternalDisplaySessionPolicy.setFrameMonitoring(
            sessionState, displayId, active, sessionToken
        )
    }

    @Synchronized
    fun markUserDismissed() {
        sessionState = ExternalDisplaySessionPolicy.userDismiss(sessionState)
    }

    @Synchronized
    fun clearUserDismissed() {
        sessionState = ExternalDisplaySessionPolicy.clearDismissal(sessionState)
    }

    @Synchronized
    fun markLaunchRequested(displayId: Int) {
        val next = ExternalDisplaySessionPolicy.requestLaunch(sessionState, displayId)
        if (next != sessionState) {
            sessionState = next
            mutableCloseDisplayId.value = null
        }
    }

    @Synchronized
    fun clearPendingLaunch(displayId: Int) {
        sessionState = ExternalDisplaySessionPolicy.launchFailed(sessionState, displayId)
    }

    @Synchronized
    fun markActivityOpened(displayId: Int) {
        sessionState = ExternalDisplaySessionPolicy.activityOpened(sessionState, displayId)
    }

    /** Registers the exact Activity owner for a display session. */
    @Synchronized
    fun markActivityOpened(displayId: Int, sessionToken: Long) {
        sessionState = ExternalDisplaySessionPolicy.activityOpened(sessionState, displayId, sessionToken)
    }

    @Synchronized
    fun markActivityClosed(displayId: Int) {
        val previous = sessionState
        sessionState = ExternalDisplaySessionPolicy.activityClosed(sessionState, displayId)
        if (sessionState != previous && mutableCloseDisplayId.value == displayId) {
            mutableCloseDisplayId.value = null
        }
    }

    /** A stale onDestroy callback is ignored unless both display ID and Activity token match. */
    @Synchronized
    fun markActivityClosed(displayId: Int, sessionToken: Long) {
        val previous = sessionState
        sessionState = ExternalDisplaySessionPolicy.activityClosed(sessionState, displayId, sessionToken)
        if (sessionState != previous && mutableCloseDisplayId.value == displayId) {
            mutableCloseDisplayId.value = null
        }
    }

    @Synchronized
    fun requestClose() {
        val displayId = sessionState.activeDisplayId ?: sessionState.pendingDisplayId
        if (displayId != null) mutableCloseDisplayId.value = displayId
    }
}
