package com.lyravoxen.android.data

import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock

/** Closed set of commands exposed to the external Android desktop. */
sealed interface RemoteControlAction {
    data object RefreshState : RemoteControlAction
    data object ToggleLive : RemoteControlAction
    data object PreviousLivePhrase : RemoteControlAction
    data object NextLivePhrase : RemoteControlAction
    data object ClearLiveProjection : RemoteControlAction
    data object EndLive : RemoteControlAction
    data object ResumeAutomaticLive : RemoteControlAction
    data class PrepareNext(val query: String) : RemoteControlAction
    data class ReplacePreparedNext(val query: String) : RemoteControlAction
    data object PlayNext : RemoteControlAction
    data object ToggleAutomaticAdvance : RemoteControlAction
    data class AddNextToQueue(val query: String) : RemoteControlAction
    data object SeekBackward : RemoteControlAction
    data object SeekForward : RemoteControlAction
    data object VolumeDown : RemoteControlAction
    data object VolumeUp : RemoteControlAction
    data object ToggleMute : RemoteControlAction
    data class ProjectBibleReference(val reference: String) : RemoteControlAction
    data object ClearBibleProjection : RemoteControlAction
}

data class RemoteControlPayload(val command: String, val argument: String = "")

/** Explicit allowlist: UI never supplies raw server command names or arbitrary payloads. */
object RemoteControlPolicy {
    fun resolve(action: RemoteControlAction): Result<RemoteControlPayload> = runCatching {
        when (action) {
            RemoteControlAction.RefreshState -> RemoteControlPayload("livejson")
            RemoteControlAction.ToggleLive -> RemoteControlPayload("toggle")
            RemoteControlAction.PreviousLivePhrase -> RemoteControlPayload("cueprev")
            RemoteControlAction.NextLivePhrase -> RemoteControlPayload("cuenext")
            RemoteControlAction.ClearLiveProjection -> RemoteControlPayload("clearlive")
            RemoteControlAction.EndLive -> RemoteControlPayload("endlive")
            RemoteControlAction.ResumeAutomaticLive -> RemoteControlPayload("auto")
            is RemoteControlAction.PrepareNext -> RemoteControlPayload("setnext", "0|" + safeText(action.query, 2048))
            is RemoteControlAction.ReplacePreparedNext -> RemoteControlPayload("setnext", "1|" + safeText(action.query, 2048))
            RemoteControlAction.PlayNext -> RemoteControlPayload("playnext")
            RemoteControlAction.ToggleAutomaticAdvance -> RemoteControlPayload("autoadvance")
            is RemoteControlAction.AddNextToQueue -> RemoteControlPayload("qadd", "url|" + safeText(action.query, 2048))
            RemoteControlAction.SeekBackward -> RemoteControlPayload("seek", "-10")
            RemoteControlAction.SeekForward -> RemoteControlPayload("seek", "10")
            RemoteControlAction.VolumeDown -> RemoteControlPayload("vol", "-10")
            RemoteControlAction.VolumeUp -> RemoteControlPayload("vol", "+10")
            RemoteControlAction.ToggleMute -> RemoteControlPayload("vol", "mute")
            is RemoteControlAction.ProjectBibleReference -> RemoteControlPayload("ref", safeText(action.reference, 128))
            RemoteControlAction.ClearBibleProjection -> RemoteControlPayload("clear")
        }
    }

    private fun safeText(value: String, maxLength: Int): String {
        val normalized = value.trim()
        require(normalized.isNotEmpty()) { "O conteúdo do comando não pode ficar vazio." }
        require(normalized.length <= maxLength) { "O conteúdo do comando excede o limite permitido." }
        require(normalized.none { Character.isISOControl(it) || it == '|' }) {
            "O conteúdo do comando contém caracteres não permitidos."
        }
        return normalized
    }
}


data class RemoteLiveState(
    val title: String,
    val playbackState: String,
    val line: String,
    val nextLine: String,
    val manual: Boolean,
    val nextTitle: String,
    val nextVideoId: String,
    val nextPreview: List<String>,
    val autoAdvance: Boolean,
    val requestCount: Int
)

/** Parses the Windows livejson response without leaking credentials into shared UI state. */
object RemoteLiveStateParser {
    fun parse(payload: String): Result<RemoteLiveState> = runCatching {
        val root = org.json.JSONObject(payload)
        val now = root.optJSONObject("now")
            ?: throw IllegalArgumentException("A resposta remota não contém o estado da música atual.")
        val next = root.optJSONObject("next")
        val previewArray = next?.optJSONArray("preview")
        val preview = buildList {
            if (previewArray != null) {
                for (index in 0 until previewArray.length()) {
                    previewArray.optString(index).takeIf(String::isNotBlank)?.let(::add)
                }
            }
        }
        RemoteLiveState(
            title = now.optString("title", ""),
            playbackState = now.optString("state", ""),
            line = now.optString("line", ""),
            nextLine = now.optString("next", ""),
            manual = now.optBoolean("manual", false),
            nextTitle = next?.optString("title", "").orEmpty(),
            nextVideoId = next?.optString("videoId", "").orEmpty()
                .takeIf { it.matches(Regex("^[A-Za-z0-9_-]{11}$")) }.orEmpty(),
            nextPreview = preview,
            autoAdvance = root.optBoolean("autoAdvance", false),
            requestCount = root.optInt("requestCount", 0).coerceAtLeast(0)
        )
    }
}

/** Serializes every request and releases the busy indicator even on failures/cancellation. */
class RemoteControlCommandExecutor {
    private val mutex = Mutex()

    suspend fun execute(
        action: RemoteControlAction,
        sender: suspend (String, String) -> Result<String>,
        onBusyChanged: (Boolean) -> Unit
    ): Result<String> {
        val payload = RemoteControlPolicy.resolve(action).getOrElse { return Result.failure(it) }
        return executePayload(payload, sender, onBusyChanged)
    }

    suspend fun executeRaw(
        command: String,
        argument: String = "",
        sender: suspend (String, String) -> Result<String>,
        onBusyChanged: (Boolean) -> Unit
    ): Result<String> = executePayload(RemoteControlPayload(command, argument), sender, onBusyChanged)

    private suspend fun executePayload(
        payload: RemoteControlPayload,
        sender: suspend (String, String) -> Result<String>,
        onBusyChanged: (Boolean) -> Unit
    ): Result<String> = mutex.withLock {
        try {
            onBusyChanged(true)
            sender(payload.command, payload.argument)
        } catch (cancelled: CancellationException) {
            throw cancelled
        } catch (error: Throwable) {
            Result.failure(error)
        } finally {
            onBusyChanged(false)
        }
    }
}
