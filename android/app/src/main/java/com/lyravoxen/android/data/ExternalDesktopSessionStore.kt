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

    /** Full replacement is retained for deterministic initialization and tests only. */
    fun update(value: DesktopSnapshot) {
        mutableSnapshot.value = value
    }

    /** Atomically patches fields owned by the workspace, preserving audio/session state. */
    fun updateWorkspace(value: DesktopSnapshot) {
        val safeBlocks = value.blocks.toList()
        mutableSnapshot.update { current ->
            current.copy(
                section = value.section,
                title = value.title,
                artist = value.artist,
                author = value.author,
                lyrics = value.lyrics,
                status = value.status,
                blocks = safeBlocks,
                currentBlock = if (safeBlocks.isEmpty()) 0 else value.currentBlock.coerceIn(0, safeBlocks.lastIndex),
                bibleReference = value.bibleReference,
                bibleVersion = value.bibleVersion,
                bibleText = value.bibleText,
                nextQuery = value.nextQuery,
                remoteStatus = value.remoteStatus
            )
        }
    }

    /** Audio fields have a separate owner and must never replace workspace state. */
    fun updateAudioState(
        title: String? = null,
        playing: Boolean? = null,
        queueCount: Int? = null
    ) {
        mutableSnapshot.update { current ->
            current.copy(
                audioTitle = title ?: current.audioTitle,
                audioPlaying = playing ?: current.audioPlaying,
                audioQueueCount = queueCount ?: current.audioQueueCount
            )
        }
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
