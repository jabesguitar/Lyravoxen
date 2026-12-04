package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.flow.receiveAsFlow

/** Navigation and lyric-step actions continue to reduce the shared workspace snapshot. */
sealed interface ExternalDesktopAction {
    data class SelectWorkspace(val section: String) : ExternalDesktopAction
    data class StepLyricsBlock(val delta: Int) : ExternalDesktopAction
}

/** Commands from the external desktop to the phone-owned Requests and Offline flows. */
sealed interface ExternalDesktopCommand {
    data class OpenRequest(val requestId: String) : ExternalDesktopCommand
    data class PrepareRequestAsNext(val requestId: String) : ExternalDesktopCommand
    data class AddRequestToQueue(val requestId: String) : ExternalDesktopCommand
    data class SaveRequestOffline(val requestId: String) : ExternalDesktopCommand
    data class PlayOfflineCopy(val requestId: String) : ExternalDesktopCommand
    data class RemoveOfflineCopy(val requestId: String) : ExternalDesktopCommand
    data object RefreshOfflineLibrary : ExternalDesktopCommand
}

/**
 * Process-scoped command queue. Commands may be posted while MainActivity is STOPPED.
 * The queue is intentionally bounded only by process lifetime; an unlimited Channel avoids
 * dropping user actions under a short-lived collector restart. Consumers must collect once
 * from the Activity's composition and process each command without blocking the UI thread.
 */
object ExternalDesktopActionBus {
    private val channel = Channel<ExternalDesktopCommand>(Channel.UNLIMITED)
    val commands = channel.receiveAsFlow()

    fun dispatch(action: ExternalDesktopAction): Boolean {
        ExternalDesktopSessionStore.reduce(action)
        return true
    }

    fun dispatch(command: ExternalDesktopCommand): Boolean =
        channel.trySend(command).isSuccess
}


/**
 * Keeps process-queued commands behind the initial domain snapshot load.
 * Each Activity instance completes the gates after loading its local stores; commands remain
 * buffered in ExternalDesktopActionBus until the matching domain is ready.
 */
class ExternalDesktopCommandReadiness {
    private val requestsReady = CompletableDeferred<Unit>()
    private val offlineReady = CompletableDeferred<Unit>()

    fun markRequestsReady() {
        requestsReady.complete(Unit)
    }

    fun markOfflineReady() {
        offlineReady.complete(Unit)
    }

    suspend fun await(command: ExternalDesktopCommand) {
        when (command) {
            is ExternalDesktopCommand.OpenRequest,
            is ExternalDesktopCommand.PrepareRequestAsNext,
            is ExternalDesktopCommand.AddRequestToQueue,
            is ExternalDesktopCommand.SaveRequestOffline -> requestsReady.await()

            is ExternalDesktopCommand.PlayOfflineCopy,
            is ExternalDesktopCommand.RemoveOfflineCopy,
            ExternalDesktopCommand.RefreshOfflineLibrary -> offlineReady.await()
        }
    }
}
