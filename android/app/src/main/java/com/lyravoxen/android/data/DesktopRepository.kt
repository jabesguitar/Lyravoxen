package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

/** Typed process-scoped UI state shared by the phone workspace and external desktop surface. */
typealias DesktopUiState = DesktopSnapshot

/**
 * Single source of truth for external desktop presentation state.
 * Workspace and audio are separate update domains; neither patch can overwrite the other.
 * The audio engine and MediaSession remain owned exclusively by LocalAudioService.
 */
object DesktopRepository {
    private val mutableState = MutableStateFlow<DesktopUiState>(DesktopUiState())
    val state: StateFlow<DesktopUiState> = mutableState.asStateFlow()

    /** Full replacement is reserved for deterministic initialization and tests. */
    fun replace(value: DesktopUiState) {
        mutableState.value = value
    }

    fun reduce(action: ExternalDesktopAction) {
        mutableState.update { current ->
            when (action) {
                is ExternalDesktopAction.SelectWorkspace -> current.copy(section = action.section)
                is ExternalDesktopAction.StepLyricsBlock -> {
                    if (current.blocks.isEmpty()) current
                    else {
                        val index = (current.currentBlock.toLong() + action.delta.toLong())
                            .coerceIn(0L, current.blocks.lastIndex.toLong()).toInt()
                        current.copy(currentBlock = index, lyrics = current.blocks[index])
                    }
                }
            }
        }
    }

    fun updateWorkspace(value: DesktopUiState) {
        val blocks = value.blocks.toList()
        mutableState.update { current ->
            current.copy(
                section = value.section,
                title = value.title,
                artist = value.artist,
                author = value.author,
                lyrics = value.lyrics,
                status = value.status,
                blocks = blocks,
                currentBlock = if (blocks.isEmpty()) 0 else value.currentBlock.coerceIn(0, blocks.lastIndex),
                bibleReference = value.bibleReference,
                bibleVersion = value.bibleVersion,
                bibleText = value.bibleText,
                nextQuery = value.nextQuery,
                remoteStatus = value.remoteStatus,
                requests = value.requests.toList(),
                offlineCopies = value.offlineCopies.toList(),
                requestStatus = value.requestStatus,
                offlineWarning = value.offlineWarning,
                offlineTtlDays = value.offlineTtlDays,
                requestBusy = value.requestBusy,
                offlineBusyId = value.offlineBusyId,
                offlineUnavailableIds = value.offlineUnavailableIds.toSet()
            )
        }
    }

    fun updateAudioState(title: String? = null, playing: Boolean? = null, queueCount: Int? = null) {
        mutableState.update { current ->
            current.copy(
                audioTitle = title ?: current.audioTitle,
                audioPlaying = playing ?: current.audioPlaying,
                audioQueueCount = queueCount ?: current.audioQueueCount
            )
        }
    }
}
