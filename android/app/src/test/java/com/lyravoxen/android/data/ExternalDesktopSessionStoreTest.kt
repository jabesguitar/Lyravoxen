package com.lyravoxen.android.data

import kotlinx.coroutines.CoroutineStart
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.flow.drop
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.launch
import kotlinx.coroutines.withTimeout
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Test

class ExternalDesktopSessionStoreTest {
    @Test
    fun workspacePatchPreservesAudioState() {
        ExternalDesktopSessionStore.update(
            DesktopSnapshot(audioTitle = "Canção", audioPlaying = true, audioQueueCount = 4)
        )
        ExternalDesktopSessionStore.updateWorkspace(
            DesktopSnapshot(section = "Bíblia", title = "Lyravoxen", bibleReference = "João 3:16")
        )

        val state = ExternalDesktopSessionStore.snapshot.value
        assertEquals("Bíblia", state.section)
        assertEquals("Canção", state.audioTitle)
        assertEquals(true, state.audioPlaying)
        assertEquals(4, state.audioQueueCount)
        ExternalDesktopSessionStore.update(DesktopSnapshot())
    }

    @Test
    fun audioPatchPreservesWorkspaceState() {
        ExternalDesktopSessionStore.update(
            DesktopSnapshot(section = "Letras", title = "Louvor", lyrics = "Verso", blocks = listOf("Verso"))
        )
        ExternalDesktopSessionStore.updateAudioState(title = "Canção", playing = true, queueCount = 2)

        val state = ExternalDesktopSessionStore.snapshot.value
        assertEquals("Letras", state.section)
        assertEquals("Louvor", state.title)
        assertEquals("Verso", state.lyrics)
        assertEquals("Canção", state.audioTitle)
        assertEquals(true, state.audioPlaying)
        assertEquals(2, state.audioQueueCount)
        ExternalDesktopSessionStore.update(DesktopSnapshot())
    }

    @Test
    fun lateCollectorReceivesLatestProcessScopedStateWithoutUiOwner() = runBlocking {
        ExternalDesktopSessionStore.update(DesktopSnapshot(section = "Ao vivo"))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace("Bíblia"))
        val observed = ExternalDesktopSessionStore.snapshot.value
        assertEquals("Bíblia", observed.section)
    }

    @Test
    fun activeCollectorObservesWorkspaceCommandThroughStateFlow() = runBlocking {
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
    fun extremeBlockDeltasAreClampedWithoutIntegerOverflow() {
        ExternalDesktopSessionStore.update(
            DesktopSnapshot(blocks = listOf("Verso", "Refrão", "Ponte"), currentBlock = 1, lyrics = "Refrão")
        )
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(Int.MAX_VALUE))
        assertEquals(2, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(Int.MIN_VALUE))
        assertEquals(0, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        assertEquals("Verso", ExternalDesktopSessionStore.snapshot.value.lyrics)
    }

    @Test
    fun concurrentBlockStepsAreAppliedAtomically() = runBlocking {
        val blocks = List(201) { "Bloco ${it + 1}" }
        ExternalDesktopSessionStore.update(
            DesktopSnapshot(blocks = blocks, currentBlock = 0, lyrics = blocks.first())
        )
        withTimeout(5_000) {
            coroutineScope {
                repeat(100) {
                    launch(Dispatchers.Default) {
                        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(1))
                    }
                }
            }
        }
        assertEquals(100, ExternalDesktopSessionStore.snapshot.value.currentBlock)
        assertEquals(blocks[100], ExternalDesktopSessionStore.snapshot.value.lyrics)
    }

    @Test
    fun blockStepWithNoBlocksKeepsSnapshotUnchanged() {
        val expected = DesktopSnapshot(currentBlock = 3)
        ExternalDesktopSessionStore.update(expected)
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(Int.MAX_VALUE))
        assertEquals(expected, ExternalDesktopSessionStore.snapshot.value)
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

    @Test
    fun closingMatchingActivityClearsActiveDisplayAndFrameLease() {
        val displayId = 41
        try {
            ExternalDesktopSessionStore.markLaunchRequested(displayId)
            ExternalDesktopSessionStore.markActivityOpened(displayId)
            ExternalDesktopSessionStore.setFrameMonitoringActive(true)

            ExternalDesktopSessionStore.markActivityClosed(displayId)

            assertNull(ExternalDesktopSessionStore.activeDisplayId)
            assertEquals(false, ExternalDesktopSessionStore.frameMonitoringActive)
            assertNull(ExternalDesktopSessionStore.pendingDisplayId)
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { id -> ExternalDesktopSessionStore.markActivityClosed(id) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
        }
    }

    @Test
    fun closingStaleActivityDoesNotClearNewerDisplaySession() {
        try {
            ExternalDesktopSessionStore.markActivityOpened(41)
            ExternalDesktopSessionStore.setFrameMonitoringActive(true)
            ExternalDesktopSessionStore.markActivityOpened(42)
            assertEquals(false, ExternalDesktopSessionStore.frameMonitoringActive)
            ExternalDesktopSessionStore.setFrameMonitoringActive(42, true)

            ExternalDesktopSessionStore.markActivityClosed(41)

            assertEquals(42, ExternalDesktopSessionStore.activeDisplayId)
            assertEquals(true, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
        }
    }


    @Test
    fun staleActivityCannotClearFrameLeaseOwnedByNewerDisplay() {
        try {
            ExternalDesktopSessionStore.markActivityOpened(41)
            ExternalDesktopSessionStore.setFrameMonitoringActive(41, true)
            ExternalDesktopSessionStore.markActivityOpened(42)
            ExternalDesktopSessionStore.setFrameMonitoringActive(42, true)

            ExternalDesktopSessionStore.setFrameMonitoringActive(41, false)

            assertEquals(42, ExternalDesktopSessionStore.activeDisplayId)
            assertEquals(true, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
        }
    }


    @Test
    fun closeRequestIsIdempotentAndStaleCloseDoesNotClearNewDisplay() {
        try {
            ExternalDesktopSessionStore.markActivityOpened(51)
            ExternalDesktopSessionStore.requestClose()
            assertEquals(51, ExternalDesktopSessionStore.closeRequests.value)

            ExternalDesktopSessionStore.markActivityOpened(52)
            ExternalDesktopSessionStore.markActivityClosed(51)

            assertEquals(52, ExternalDesktopSessionStore.activeDisplayId)
            ExternalDesktopSessionStore.setFrameMonitoringActive(52, true)
            ExternalDesktopSessionStore.setFrameMonitoringActive(51, false)
            assertEquals(true, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.closeRequests.value?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
        }
    }

    @Test
    fun closeRequestIsIgnoredWhenNoExternalSessionExists() {
        try {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.requestClose()
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
        } finally {
            ExternalDesktopSessionStore.closeRequests.value?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
        }
    }


    @Test
    fun sessionPolicyStoreDoesNotLoseNewerSessionOnOldCloseRequest() {
        try {
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)

            ExternalDesktopSessionStore.markActivityOpened(61)
            ExternalDesktopSessionStore.setFrameMonitoringActive(61, true)
            ExternalDesktopSessionStore.requestClose()
            assertEquals(61, ExternalDesktopSessionStore.closeRequests.value)

            ExternalDesktopSessionStore.markActivityOpened(62)
            ExternalDesktopSessionStore.markActivityClosed(61)

            assertEquals(62, ExternalDesktopSessionStore.activeDisplayId)
            ExternalDesktopSessionStore.setFrameMonitoringActive(62, true)
            ExternalDesktopSessionStore.setFrameMonitoringActive(61, false)
            assertEquals(true, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.closeRequests.value?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
        }
    }

    @Test
    fun duplicateActivityClosedAndDuplicateCloseRequestsAreIdempotent() {
        try {
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.markLaunchRequested(71)
            ExternalDesktopSessionStore.markLaunchRequested(71)
            assertEquals(71, ExternalDesktopSessionStore.pendingDisplayId)

            ExternalDesktopSessionStore.markActivityOpened(71)
            ExternalDesktopSessionStore.requestClose()
            ExternalDesktopSessionStore.requestClose()
            assertEquals(71, ExternalDesktopSessionStore.closeRequests.value)

            ExternalDesktopSessionStore.markActivityClosed(71)
            ExternalDesktopSessionStore.markActivityClosed(71)
            assertNull(ExternalDesktopSessionStore.activeDisplayId)
            assertNull(ExternalDesktopSessionStore.pendingDisplayId)
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            ExternalDesktopSessionStore.clearUserDismissed()
        }
    }


    @Test
    fun displayIdReuseDoesNotInheritStaleCloseRequestOrFrameLease() {
        try {
            ExternalDesktopSessionStore.markLaunchRequested(73)
            ExternalDesktopSessionStore.markActivityOpened(73)
            ExternalDesktopSessionStore.setFrameMonitoringActive(73, true)
            ExternalDesktopSessionStore.requestClose()
            assertEquals(73, ExternalDesktopSessionStore.closeRequests.value)

            ExternalDesktopSessionStore.markActivityClosed(73)
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
            assertNull(ExternalDesktopSessionStore.activeDisplayId)

            ExternalDesktopSessionStore.markLaunchRequested(73)
            ExternalDesktopSessionStore.markActivityOpened(73)

            assertEquals(73, ExternalDesktopSessionStore.activeDisplayId)
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
            assertEquals(false, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.closeRequests.value?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
        }
    }

    @Test
    fun staleActivityCallbacksCannotClearReusedDisplaySession() {
        val displayId = 83
        try {
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.clearUserDismissed()

            ExternalDesktopSessionStore.markActivityOpened(displayId, 1001L)
            ExternalDesktopSessionStore.setFrameMonitoringActive(displayId, 1001L, true)
            ExternalDesktopSessionStore.markActivityClosed(displayId, 1001L)

            ExternalDesktopSessionStore.markActivityOpened(displayId, 1002L)
            ExternalDesktopSessionStore.setFrameMonitoringActive(displayId, 1002L, true)

            // Late onDestroy/onStop callbacks from the first Activity must be ignored.
            ExternalDesktopSessionStore.markActivityClosed(displayId, 1001L)
            ExternalDesktopSessionStore.setFrameMonitoringActive(displayId, 1001L, false)

            assertEquals(displayId, ExternalDesktopSessionStore.activeDisplayId)
            assertEquals(true, ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.markActivityClosed(displayId, 1002L)
            ExternalDesktopSessionStore.activeDisplayId?.let { displayId -> ExternalDesktopSessionStore.markActivityClosed(displayId) }
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            ExternalDesktopSessionStore.clearUserDismissed()
        }
    }

}
