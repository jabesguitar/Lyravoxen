package com.lyravoxen.android.data

import kotlinx.coroutines.CoroutineStart
import kotlinx.coroutines.async
import kotlinx.coroutines.flow.first
import com.lyravoxen.android.data.ExternalDesktopAction
import com.lyravoxen.android.data.ExternalDesktopActionBus
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class ExternalDesktopSessionStoreTest {
    @Test
    fun typedDesktopActionsAreDeliveredWithoutRetainingUiOwners() = runBlocking {
        val expected = ExternalDesktopAction.SelectWorkspace("Bíblia")
        val received = async(start = CoroutineStart.UNDISPATCHED) {
            ExternalDesktopActionBus.actions.first()
        }

        assertEquals(true, ExternalDesktopActionBus.dispatch(expected))
        assertEquals(expected, received.await())
    }

    @Test
    fun reducerKeepsExternalWorkspaceSelectionWithoutMainActivityCollector() {
        ExternalDesktopSessionStore.update(DesktopSnapshot(section = "Ao vivo"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace("Bíblia"))
        assertEquals("Bíblia", ExternalDesktopSessionStore.snapshot.value.section)
    }

    @Test
    fun reducerStepsLyricsBlocksWithoutMainActivityCollector() {
        ExternalDesktopSessionStore.update(DesktopSnapshot(blocks = listOf("Verso", "Refrão"), currentBlock = 0, lyrics = "Verso"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(1))
        assertEquals(1, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        assertEquals("Refrão", ExternalDesktopSessionStore.snapshot.value.lyrics)
    }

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
