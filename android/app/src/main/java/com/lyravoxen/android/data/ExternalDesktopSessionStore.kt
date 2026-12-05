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
    var activeDisplayId: Int? = null
        private set

    @Volatile
    var pendingDisplayId: Int? = null
        private set

    @Volatile
    var userDismissed: Boolean = false
        private set

    @Volatile
    var frameMonitoringActive: Boolean = false
        private set

    fun reduce(action: ExternalDesktopAction) = DesktopRepository.reduce(action)
    fun update(value: DesktopSnapshot) = DesktopRepository.replace(value)
    fun updateWorkspace(value: DesktopSnapshot) = DesktopRepository.updateWorkspace(value)
    fun updateAudioState(title: String? = null, playing: Boolean? = null, queueCount: Int? = null) =
        DesktopRepository.updateAudioState(title, playing, queueCount)

    fun setFrameMonitoringActive(active: Boolean) {
        frameMonitoringActive = active
    }

    fun setFrameMonitoringActive(displayId: Int, active: Boolean) {
        if (activeDisplayId == displayId) frameMonitoringActive = active
    }

    fun markUserDismissed() {
        userDismissed = true
    }

    fun clearUserDismissed() {
        userDismissed = false
    }

    fun markLaunchRequested(displayId: Int) {
        mutableCloseDisplayId.value = null
        pendingDisplayId = displayId
    }

    fun clearPendingLaunch(displayId: Int) {
        if (pendingDisplayId == displayId) pendingDisplayId = null
    }

    fun markActivityOpened(displayId: Int) {
        pendingDisplayId = null
        activeDisplayId = displayId
        frameMonitoringActive = false
    }

    fun markActivityClosed(displayId: Int) {
        if (activeDisplayId == displayId) {
            activeDisplayId = null
            frameMonitoringActive = false
        }
        if (mutableCloseDisplayId.value == displayId) mutableCloseDisplayId.value = null
        clearPendingLaunch(displayId)
    }

    fun requestClose() {
        mutableCloseDisplayId.value = activeDisplayId ?: pendingDisplayId
    }
}
