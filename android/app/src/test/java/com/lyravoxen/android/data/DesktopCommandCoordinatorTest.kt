package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.Job
import kotlinx.coroutines.launch
import kotlinx.coroutines.test.UnconfinedTestDispatcher
import kotlinx.coroutines.test.advanceUntilIdle
import kotlinx.coroutines.test.runCurrent
import kotlinx.coroutines.test.runTest
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopCommandCoordinatorTest {
    @Test
    fun commandRemainsClaimedUntilUiOperationCompletes() = runTest {
        val initialCount = ExternalDesktopActionBus.pendingCountForTest()
        val readiness = ExternalDesktopCommandReadiness().apply {
            markRequestsReady()
            markOfflineReady()
            markRemoteReady()
        }
        val coordinator = DesktopCommandCoordinator(readiness, backgroundScope)
        val delivered = CompletableDeferred<PendingDesktopCommand>()
        val collector = backgroundScope.launch(UnconfinedTestDispatcher(testScheduler)) {
            coordinator.pendingCommands.collect { delivered.complete(it) }
        }
        coordinator.start()

        ExternalDesktopActionBus.dispatch(ExternalDesktopCommand.OpenRequest("coordinator-test"))
        runCurrent()

        val pending = delivered.await()
        assertEquals(ExternalDesktopCommand.OpenRequest("coordinator-test"), pending.command)
        assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

        val operation = Job()
        assertTrue(pending.respond(operation))
        runCurrent()
        assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

        operation.complete()
        advanceUntilIdle()
        assertEquals(initialCount, ExternalDesktopActionBus.pendingCountForTest())
        collector.cancel()
    }
}
