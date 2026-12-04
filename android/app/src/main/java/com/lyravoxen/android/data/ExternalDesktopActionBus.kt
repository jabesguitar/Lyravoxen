package com.lyravoxen.android.data

/**
 * Typed, process-scoped commands from either desktop surface.
 *
 * StateFlow is the delivery mechanism: it is conflated, durable for late collectors and does not
 * depend on MainActivity being STARTED. Commands carry values only and never retain UI owners.
 */
sealed interface ExternalDesktopAction {
    data class SelectWorkspace(val section: String) : ExternalDesktopAction
    data class StepLyricsBlock(val delta: Int) : ExternalDesktopAction
}

object ExternalDesktopActionBus {
    fun dispatch(action: ExternalDesktopAction): Boolean {
        ExternalDesktopSessionStore.reduce(action)
        return true
    }
}
