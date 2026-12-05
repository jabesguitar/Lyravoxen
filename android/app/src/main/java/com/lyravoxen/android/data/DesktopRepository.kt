package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

/** Typed process-scoped UI state shared by the phone workspace and external desktop surface. */
/** Typed immutable state shared by the phone workspace and external desktop surface. */
data class DesktopUiState(
    val section: String = "Ao vivo",
    val title: String = "Lyravoxen",
    val artist: String = "Área de trabalho Android",
    val author: String = "",
    val lyrics: String = "Conecte um monitor compatível para abrir a área de trabalho Lyravoxen.",
    val status: String = "Modo independente",
    val blocks: List<String> = emptyList(),
    val currentBlock: Int = 0,
    val audioTitle: String = "",
    val audioPlaying: Boolean = false,
    val audioQueueCount: Int = 0,
    val bibleReference: String = "",
    val bibleVersion: String = "",
    val bibleText: String = "",
    val bibleBooks: List<DesktopBibleBook> = emptyList(),
    val bibleBookIndex: Int = -1,
    val bibleChapterNumber: Int = 1,
    val bibleStatus: String = "",
    val bibleBusy: Boolean = false,
    val bibleVersions: List<DesktopBibleVersion> = emptyList(),
    val nextQuery: String = "",
    val remoteStatus: String = "",
    val remoteBusy: Boolean = false,
    val remoteLiveTitle: String = "",
    val remoteLiveState: String = "",
    val remoteLiveManual: Boolean = false,
    val remoteProjectionLine: String = "",
    val remoteNextLine: String = "",
    val remoteNextTitle: String = "",
    val remoteNextVideoId: String = "",
    val remoteNextPreview: List<String> = emptyList(),
    val remoteAutoAdvance: Boolean = false,
    val remoteRequestCount: Int = 0,
    val requests: List<DesktopRequestItem> = emptyList(),
    val offlineCopies: List<DesktopOfflineItem> = emptyList(),
    val requestStatus: String = "",
    val offlineWarning: String = "",
    val offlineTtlDays: Int = 14,
    val requestBusy: Boolean = false,
    val offlineBusyId: String = "",
    val offlineUnavailableIds: Set<String> = emptySet(),
    val phonePointerX: Float = 0.5f,
    val phonePointerY: Float = 0.5f,
    val phonePointerVisible: Boolean = false,
    val phonePointerClickSequence: Long = 0L
)

typealias DesktopSnapshot = DesktopUiState

data class DesktopRequestItem(val id: String, val name: String, val url: String, val receivedAt: Long)

data class DesktopOfflineItem(
    val requestId: String, val title: String, val localPath: String, val sizeBytes: Long,
    val expiresAt: Long, val ttlDays: Int, val imported: Boolean = false
)

data class DesktopBibleBook(val name: String, val slug: String, val chapters: Int)
data class DesktopBibleVersion(val id: String, val label: String)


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
        mutableState.value = value.copy(
            blocks = value.blocks.toList(),
            bibleBooks = value.bibleBooks.toList(),
            bibleVersions = value.bibleVersions.toList(),
            remoteNextPreview = value.remoteNextPreview.toList(),
            requests = value.requests.toList(),
            offlineCopies = value.offlineCopies.toList(),
            offlineUnavailableIds = value.offlineUnavailableIds.toSet()
        )
    }

    fun reduce(action: ExternalDesktopAction) {
        mutableState.update { current ->
            when (action) {
                is ExternalDesktopAction.SelectWorkspace -> current.copy(section = action.section)
                is ExternalDesktopAction.SetNextQuery -> current.copy(nextQuery = action.value.take(240))
                is ExternalDesktopAction.MovePhonePointer -> current.copy(phonePointerX = (current.phonePointerX + action.deltaX).coerceIn(0.01f, 0.99f), phonePointerY = (current.phonePointerY + action.deltaY).coerceIn(0.01f, 0.99f), phonePointerVisible = true)
                is ExternalDesktopAction.ClickPhonePointer -> current.copy(phonePointerVisible = true, phonePointerClickSequence = current.phonePointerClickSequence + 1L)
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
                bibleBooks = value.bibleBooks.toList(),
                bibleBookIndex = value.bibleBookIndex.takeIf { it in value.bibleBooks.indices } ?: -1,
                bibleChapterNumber = value.bibleChapterNumber.coerceAtLeast(1),
                bibleStatus = value.bibleStatus,
                bibleBusy = value.bibleBusy,
                bibleVersions = value.bibleVersions.toList(),
                nextQuery = value.nextQuery,
                remoteStatus = value.remoteStatus,
                remoteBusy = value.remoteBusy,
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

    fun updateRemoteLiveState(value: RemoteLiveState) {
        mutableState.update { current ->
            current.copy(
                remoteLiveTitle = value.title,
                remoteLiveState = value.playbackState,
                remoteLiveManual = value.manual,
                remoteProjectionLine = value.line,
                remoteNextLine = value.nextLine,
                remoteNextTitle = value.nextTitle,
                remoteNextVideoId = value.nextVideoId,
                remoteNextPreview = value.nextPreview.toList(),
                remoteAutoAdvance = value.autoAdvance,
                remoteRequestCount = value.requestCount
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
