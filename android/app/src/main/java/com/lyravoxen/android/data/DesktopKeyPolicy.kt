package com.lyravoxen.android.data

import android.view.KeyEvent

internal enum class DesktopKeyAction {
    PREVIOUS_BLOCK,
    NEXT_BLOCK,
    LIVE,
    LYRICS,
    NEXT,
    BIBLE,
    HELP,
    REQUESTS,
    AUDIO_TOGGLE,
    AUDIO_PREVIOUS,
    AUDIO_NEXT
}

/** Pure mapping so desktop keyboard shortcuts can be regression-tested without a display. */
internal object DesktopKeyPolicy {
    fun shouldIgnoreRepeat(keyCode: Int, repeatCount: Int, ctrlPressed: Boolean): Boolean {
        if (repeatCount <= 0) return false
        val functionShortcut = keyCode in setOf(
            KeyEvent.KEYCODE_F1, KeyEvent.KEYCODE_F2, KeyEvent.KEYCODE_F3,
            KeyEvent.KEYCODE_F4, KeyEvent.KEYCODE_F5, KeyEvent.KEYCODE_F6
        )
        val ctrlNumberShortcut = ctrlPressed && keyCode in setOf(
            KeyEvent.KEYCODE_1, KeyEvent.KEYCODE_2, KeyEvent.KEYCODE_3,
            KeyEvent.KEYCODE_4, KeyEvent.KEYCODE_5, KeyEvent.KEYCODE_6
        )
        val mediaToggle = keyCode == KeyEvent.KEYCODE_MEDIA_PLAY_PAUSE ||
            keyCode == KeyEvent.KEYCODE_MEDIA_PREVIOUS ||
            keyCode == KeyEvent.KEYCODE_MEDIA_NEXT
        return functionShortcut || ctrlNumberShortcut || mediaToggle
    }

    fun resolve(keyCode: Int, ctrlPressed: Boolean, section: String? = null): DesktopKeyAction? = when (keyCode) {
        KeyEvent.KEYCODE_PAGE_UP -> if (section == null || section == "Letras") DesktopKeyAction.PREVIOUS_BLOCK else null
        KeyEvent.KEYCODE_PAGE_DOWN -> if (section == null || section == "Letras") DesktopKeyAction.NEXT_BLOCK else null
        KeyEvent.KEYCODE_DPAD_LEFT -> if (ctrlPressed) DesktopKeyAction.PREVIOUS_BLOCK else null
        KeyEvent.KEYCODE_DPAD_RIGHT -> if (ctrlPressed) DesktopKeyAction.NEXT_BLOCK else null
        KeyEvent.KEYCODE_1 -> if (ctrlPressed) DesktopKeyAction.LIVE else null
        KeyEvent.KEYCODE_2 -> if (ctrlPressed) DesktopKeyAction.LYRICS else null
        KeyEvent.KEYCODE_3 -> if (ctrlPressed) DesktopKeyAction.NEXT else null
        KeyEvent.KEYCODE_4 -> if (ctrlPressed) DesktopKeyAction.BIBLE else null
        KeyEvent.KEYCODE_5 -> if (ctrlPressed) DesktopKeyAction.HELP else null
        KeyEvent.KEYCODE_6 -> if (ctrlPressed) DesktopKeyAction.REQUESTS else null
        KeyEvent.KEYCODE_F1 -> DesktopKeyAction.LIVE
        KeyEvent.KEYCODE_F2 -> DesktopKeyAction.LYRICS
        KeyEvent.KEYCODE_F3 -> DesktopKeyAction.NEXT
        KeyEvent.KEYCODE_F4 -> DesktopKeyAction.BIBLE
        KeyEvent.KEYCODE_F5 -> DesktopKeyAction.HELP
        KeyEvent.KEYCODE_F6 -> DesktopKeyAction.REQUESTS
        KeyEvent.KEYCODE_MEDIA_PLAY_PAUSE -> DesktopKeyAction.AUDIO_TOGGLE
        KeyEvent.KEYCODE_MEDIA_PREVIOUS -> DesktopKeyAction.AUDIO_PREVIOUS
        KeyEvent.KEYCODE_MEDIA_NEXT -> DesktopKeyAction.AUDIO_NEXT
        else -> null
    }
}
