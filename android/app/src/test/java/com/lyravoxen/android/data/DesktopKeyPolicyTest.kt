package com.lyravoxen.android.data

import android.view.KeyEvent
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class DesktopKeyPolicyTest {
    @Test
    fun mapsFunctionKeysToWorkspaceSections() {
        assertEquals(DesktopKeyAction.LIVE, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F1, false))
        assertEquals(DesktopKeyAction.LYRICS, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F2, false))
        assertEquals(DesktopKeyAction.NEXT, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F3, false))
        assertEquals(DesktopKeyAction.BIBLE, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F4, false))
        assertEquals(DesktopKeyAction.HELP, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F5, false))
        assertEquals(DesktopKeyAction.REQUESTS, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_F6, false))
    }

    @Test
    fun mapsCtrlNumberKeysToWorkspaceSectionsWithoutStealingNormalTyping() {
        assertEquals(DesktopKeyAction.LIVE, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_1, true))
        assertEquals(DesktopKeyAction.LYRICS, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_2, true))
        assertEquals(DesktopKeyAction.NEXT, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_3, true))
        assertEquals(DesktopKeyAction.BIBLE, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_4, true))
        assertEquals(DesktopKeyAction.HELP, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_5, true))
        assertEquals(DesktopKeyAction.REQUESTS, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_6, true))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_1, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_5, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_6, false))
    }

    @Test
    fun mapsPageKeysAndCtrlArrowsToBlockNavigation() {
        assertEquals(DesktopKeyAction.PREVIOUS_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_UP, false))
        assertEquals(DesktopKeyAction.NEXT_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_DOWN, false))
        assertEquals(DesktopKeyAction.PREVIOUS_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_LEFT, true))
        assertEquals(DesktopKeyAction.NEXT_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_RIGHT, true))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_LEFT, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_RIGHT, false))
    }

    @Test
    fun pageNavigationShortcutsAreScopedToLyricsSoOtherWorkspacesCanScroll() {
        assertEquals(DesktopKeyAction.PREVIOUS_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_UP, false, "Letras"))
        assertEquals(DesktopKeyAction.NEXT_BLOCK, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_DOWN, false, "Letras"))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_UP, false, "Ao vivo"))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_PAGE_DOWN, false, "Bíblia"))
    }

    @Test
    fun leavesComposeFocusTraversalAndActivationKeysAlone() {
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_TAB, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_ENTER, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_UP, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_DOWN, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_LEFT, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_DPAD_RIGHT, false))
    }

    @Test
    fun ignoresRepeatedFunctionAndMediaShortcutsButKeepsNormalKeyRepeats() {
        listOf(
            KeyEvent.KEYCODE_F1, KeyEvent.KEYCODE_F2, KeyEvent.KEYCODE_F3,
            KeyEvent.KEYCODE_F4, KeyEvent.KEYCODE_F5, KeyEvent.KEYCODE_F6,
            KeyEvent.KEYCODE_MEDIA_PLAY_PAUSE, KeyEvent.KEYCODE_MEDIA_PREVIOUS,
            KeyEvent.KEYCODE_MEDIA_NEXT
        ).forEach { key ->
            assertEquals(true, DesktopKeyPolicy.shouldIgnoreRepeat(key, 1, false))
            assertEquals(false, DesktopKeyPolicy.shouldIgnoreRepeat(key, 0, false))
        }
        assertEquals(true, DesktopKeyPolicy.shouldIgnoreRepeat(KeyEvent.KEYCODE_1, 2, true))
        assertEquals(false, DesktopKeyPolicy.shouldIgnoreRepeat(KeyEvent.KEYCODE_1, 2, false))
        assertEquals(false, DesktopKeyPolicy.shouldIgnoreRepeat(KeyEvent.KEYCODE_PAGE_DOWN, 2, false))
        assertEquals(false, DesktopKeyPolicy.shouldIgnoreRepeat(KeyEvent.KEYCODE_DPAD_RIGHT, 2, true))
    }

    @Test
    fun mapsMediaKeysAndLeavesOtherKeysAlone() {
        assertEquals(DesktopKeyAction.AUDIO_TOGGLE, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_MEDIA_PLAY_PAUSE, false))
        assertEquals(DesktopKeyAction.AUDIO_PREVIOUS, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_MEDIA_PREVIOUS, false))
        assertEquals(DesktopKeyAction.AUDIO_NEXT, DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_MEDIA_NEXT, false))
        assertNull(DesktopKeyPolicy.resolve(KeyEvent.KEYCODE_ESCAPE, false))
    }
}
