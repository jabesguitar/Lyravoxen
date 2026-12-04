package com.lyravoxen.android.data

import kotlinx.coroutines.flow.MutableSharedFlow
import kotlinx.coroutines.flow.asSharedFlow

/**
 * Typed, process-scoped UI intents emitted by either desktop surface.
 * Events carry values only; they never retain an Activity, Context or Composable lambda.
 */
sealed interface ExternalDesktopAction {
    data class SelectWorkspace(val section: String) : ExternalDesktopAction
    data class StepLyricsBlock(val delta: Int) : ExternalDesktopAction
}

object ExternalDesktopActionBus {
    private val mutableActions = MutableSharedFlow<ExternalDesktopAction>(extraBufferCapacity = 32)
    val actions = mutableActions.asSharedFlow()

    fun dispatch(action: ExternalDesktopAction): Boolean = mutableActions.tryEmit(action)
}
