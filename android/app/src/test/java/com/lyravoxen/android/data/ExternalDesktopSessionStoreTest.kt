package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class ExternalDesktopSessionStoreTest {
    @Test
    fun manualDismissalPreventsAutomaticReopenUntilUserTogglesAgain() {
        ExternalDesktopSessionStore.markUserDismissed()
        assertEquals(true, ExternalDesktopSessionStore.userDismissed)

        ExternalDesktopSessionStore.clearUserDismissed()
        assertEquals(false, ExternalDesktopSessionStore.userDismissed)
    }

    @Test
    fun snapshotUpdatesAreVisibleToIndependentDesktopObservers() {
        val expected = DesktopSnapshot(
            section = "Letras",
            title = "Canção de teste",
            artist = "Intérprete",
            lyrics = "Primeiro verso",
            blocks = listOf("Primeiro verso", "Refrão"),
            currentBlock = 0
        )

        ExternalDesktopSessionStore.update(expected)

        assertEquals(expected, ExternalDesktopSessionStore.snapshot.value)
        ExternalDesktopSessionStore.update(DesktopSnapshot())
    }

    @Test
    fun activityLifecycleClearsActiveAndPendingDisplayOwnership() {
        val displayId = 9876

        ExternalDesktopSessionStore.markLaunchRequested(displayId)
        assertEquals(displayId, ExternalDesktopSessionStore.pendingDisplayId)

        ExternalDesktopSessionStore.markActivityOpened(displayId)
        assertEquals(displayId, ExternalDesktopSessionStore.activeDisplayId)
        assertNull(ExternalDesktopSessionStore.pendingDisplayId)

        ExternalDesktopSessionStore.requestClose()
        assertEquals(displayId, ExternalDesktopSessionStore.closeRequests.value)

        ExternalDesktopSessionStore.markActivityClosed(displayId)
        assertNull(ExternalDesktopSessionStore.activeDisplayId)
        assertNull(ExternalDesktopSessionStore.pendingDisplayId)
        assertNull(ExternalDesktopSessionStore.closeRequests.value)
    }
}
