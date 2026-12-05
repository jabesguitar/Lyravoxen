package com.lyravoxen.android.data

import kotlinx.coroutines.CoroutineStart
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.Job
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.cancel
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.delay
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopCommandCoordinatorTest {
    @Test
    fun commandRemainsClaimedUntilUiOperationCompletes() = runBlocking {
        val initialCount = ExternalDesktopActionBus.pendingCountForTest()
        val readiness = ExternalDesktopCommandReadiness().apply {
            markRequestsReady()
            markOfflineReady()
            markRemoteReady()
        }
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Unconfined)
        val coordinator = DesktopCommandCoordinator(readiness, scope)
        val delivered = CompletableDeferred<PendingDesktopCommand>()
        val collector = scope.launch(start = CoroutineStart.UNDISPATCHED) {
            coordinator.pendingCommands.collect {
                if (!delivered.isCompleted) delivered.complete(it)
            }
        }
        coordinator.start()

        try {
            ExternalDesktopActionBus.dispatch(ExternalDesktopCommand.OpenRequest("coordinator-test"))
            val pending = withTimeout(2_000L) { delivered.await() }
            assertEquals(ExternalDesktopCommand.OpenRequest("coordinator-test"), pending.command)
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

            val operation = Job()
            assertTrue(pending.respond(operation))
            delay(25L)
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

            operation.complete()
            withTimeout(2_000L) {
                while (ExternalDesktopActionBus.pendingCountForTest() != initialCount) delay(10L)
            }
        } finally {
            collector.cancel()
            scope.cancel()
        }
    }
}
