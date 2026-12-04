package com.lyravoxen.android.data

import kotlinx.coroutines.CoroutineStart
import kotlinx.coroutines.async
import kotlinx.coroutines.flow.drop
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.withTimeout
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class ExternalDesktopSessionStoreTest {
    @Test
    fun lateCollectorReceivesLatestProcessScopedStateWithoutUiOwner() = runBlocking {
        ExternalDesktopSessionStore.update(DesktopSnapshot(section = "Ao vivo"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace("Bíblia"))
        val observed = ExternalDesktopSessionStore.snapshot.value
        assertEquals("Bíblia", observed.section)
    }

    @Test
    fun activeCollectorObservesWorkspaceCommandThroughStateFlow() = runBlocking {
        // Establish a known distinct value so this test is independent of execution order.
        ExternalDesktopSessionStore.update(DesktopSnapshot(section = "Ao vivo"))
        val received = async(start = CoroutineStart.UNDISPATCHED) {
            ExternalDesktopSessionStore.snapshot.drop(1).first()
        }
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace("Bíblia"))
        assertEquals("Bíblia", withTimeout(2_000) { received.await() }.section)
    }

    @Test
    fun reducerStepsLyricsBlocksWithoutMainActivityCollector() {
        ExternalDesktopSessionStore.update(DesktopSnapshot(blocks = listOf("Verso", "Refrão"), currentBlock = 0, lyrics = "Verso"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(1))
        assertEquals(1, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        assertEquals("Refrão", ExternalDesktopSessionStore.snapshot.value.lyrics)
    }

    @Test
    fun blockStepIsClampedAtBothEnds() {
        ExternalDesktopSessionStore.update(DesktopSnapshot(blocks = listOf("Verso", "Refrão"), currentBlock = 1, lyrics = "Refrão"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(1))
        assertEquals(1, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(-5))
        assertEquals(0, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        assertEquals("Verso", ExternalDesktopSessionStore.snapshot.value.lyrics)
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
