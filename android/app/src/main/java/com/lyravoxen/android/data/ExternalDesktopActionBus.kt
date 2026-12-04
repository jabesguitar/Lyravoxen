package com.lyravoxen.android.data

import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.flow.receiveAsFlow

/**
 * Typed, process-scoped UI intents emitted by either desktop surface.
 * Events carry values only; they never retain an Activity, Context or Composable lambda.
 */
sealed interface ExternalDesktopAction {
    data class SelectWorkspace(val section: String) : ExternalDesktopAction
    data class StepLyricsBlock(val delta: Int) : ExternalDesktopAction
}

object ExternalDesktopActionBus {
    private val channel = Channel<ExternalDesktopAction>(Channel.BUFFERED)
    val actions = channel.receiveAsFlow()

    fun dispatch(action: ExternalDesktopAction): Boolean {
        // Apply state immediately so commands remain effective while MainActivity is STOPPED.
        ExternalDesktopSessionStore.reduce(action)
        return channel.trySend(action).isSuccess
    }
}
