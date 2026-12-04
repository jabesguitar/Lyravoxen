package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

/**
 * Process-scoped, UI-independent state for the secondary-display Activity.
 * It intentionally stores presentation data only; audio remains owned by LocalAudioService.
 */
object ExternalDesktopSessionStore {
    private val mutableSnapshot = MutableStateFlow(DesktopSnapshot())
    val snapshot: StateFlow<DesktopSnapshot> = mutableSnapshot.asStateFlow()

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

    /** Atomic process-scoped reducer for commands from either display surface. */
    fun reduce(action: ExternalDesktopAction) {
        mutableSnapshot.update { current ->
            when (action) {
                is ExternalDesktopAction.SelectWorkspace -> current.copy(section = action.section)
                is ExternalDesktopAction.StepLyricsBlock -> {
                    if (current.blocks.isEmpty()) current
                    else {
                        val index = (current.currentBlock.toLong() + action.delta.toLong())
                            .coerceIn(0L, current.blocks.lastIndex.toLong())
                            .toInt()
                        current.copy(currentBlock = index, lyrics = current.blocks[index])
                    }
                }
            }
        }
    }

    fun update(value: DesktopSnapshot) {
        mutableSnapshot.value = value
    }

    fun setFrameMonitoringActive(active: Boolean) {
        frameMonitoringActive = active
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
    }

    fun markActivityClosed(displayId: Int) {
        if (activeDisplayId == displayId) activeDisplayId = null
        if (mutableCloseDisplayId.value == displayId) mutableCloseDisplayId.value = null
        clearPendingLaunch(displayId)
    }

    fun requestClose() {
        mutableCloseDisplayId.value = activeDisplayId ?: pendingDisplayId
    }
}
