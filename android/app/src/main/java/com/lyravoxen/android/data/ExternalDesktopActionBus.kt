package com.lyravoxen.android.data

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

/** Unlimited process-scoped buffering prevents request/audio-library actions being lost while MainActivity is stopped. */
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
