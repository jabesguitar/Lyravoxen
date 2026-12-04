package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableSharedFlow
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.SharedFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asSharedFlow
import kotlinx.coroutines.flow.asStateFlow

/**
 * Process-scoped, UI-independent state for the secondary-display Activity.
 * It intentionally stores presentation data only; audio remains owned by LocalAudioService.
 */
object ExternalDesktopSessionStore {
    private val mutableSnapshot = MutableStateFlow(DesktopSnapshot())
    val snapshot: StateFlow<DesktopSnapshot> = mutableSnapshot.asStateFlow()

    private val mutableCloseRequests = MutableSharedFlow<Unit>(extraBufferCapacity = 1)
    val closeRequests: SharedFlow<Unit> = mutableCloseRequests.asSharedFlow()

    @Volatile
    var activeDisplayId: Int? = null
        private set

    @Volatile
    var pendingDisplayId: Int? = null
        private set

    fun update(value: DesktopSnapshot) {
        mutableSnapshot.value = value
    }

    fun markLaunchRequested(displayId: Int) {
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
        clearPendingLaunch(displayId)
    }

    fun requestClose() {
        mutableCloseRequests.tryEmit(Unit)
    }
}
