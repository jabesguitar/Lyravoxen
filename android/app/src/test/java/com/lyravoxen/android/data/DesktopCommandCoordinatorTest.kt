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
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopCommandCoordinatorTest {
    @Test
    fun commandIsRetainedUntilAnActivityCollectorReturns() = runBlocking {
        val initialCount = ExternalDesktopActionBus.pendingCountForTest()
        val readiness = ExternalDesktopCommandReadiness().apply {
            markRequestsReady()
            markOfflineReady()
            markRemoteReady()
        }
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Unconfined)
        val coordinator = DesktopCommandCoordinator(readiness, scope)
        coordinator.start()

        try {
            ExternalDesktopActionBus.dispatch(ExternalDesktopCommand.OpenRequest("wait-for-activity"))
            withTimeout(2_000L) {
                while (coordinator.pendingCommands.replayCache.isEmpty()) delay(10L)
            }
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

            val pending = withTimeout(2_000L) { coordinator.pendingCommands.first() }
            assertEquals(ExternalDesktopCommand.OpenRequest("wait-for-activity"), pending.command)
            assertTrue(pending.respond(null))
            withTimeout(2_000L) {
                while (ExternalDesktopActionBus.pendingCountForTest() != initialCount) delay(10L)
            }
        } finally {
            scope.cancel()
        }
    }

    @Test
    fun cancelledUiOperationReleasesCommandForNextActivityCollector() = runBlocking {
        val initialCount = ExternalDesktopActionBus.pendingCountForTest()
        val readiness = ExternalDesktopCommandReadiness().apply {
            markRequestsReady()
            markOfflineReady()
            markRemoteReady()
        }
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Unconfined)
        val coordinator = DesktopCommandCoordinator(readiness, scope)
        val firstDelivery = CompletableDeferred<PendingDesktopCommand>()
        val retryDelivery = CompletableDeferred<PendingDesktopCommand>()
        var deliveryCount = 0
        val collector = scope.launch(start = CoroutineStart.UNDISPATCHED) {
            coordinator.pendingCommands.collect { pending ->
                deliveryCount += 1
                if (deliveryCount == 1) firstDelivery.complete(pending)
                else if (!retryDelivery.isCompleted) retryDelivery.complete(pending)
            }
        }
        coordinator.start()
        coordinator.start() // Repeated startup must not create a second bus consumer.

        try {
            ExternalDesktopActionBus.dispatch(ExternalDesktopCommand.OpenRequest("retry-after-activity-recreate"))
            val first = withTimeout(2_000L) { firstDelivery.await() }
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())

            val cancelledOperation = Job()
            assertTrue(first.respond(cancelledOperation))
            cancelledOperation.cancel()

            val retried = withTimeout(3_000L) { retryDelivery.await() }
            assertEquals(first.command, retried.command)
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())
            assertTrue(retried.respond(null))

            withTimeout(2_000L) {
                while (ExternalDesktopActionBus.pendingCountForTest() != initialCount) delay(10L)
            }
        } finally {
            collector.cancel()
            scope.cancel()
        }
    }

    @Test
    fun failedUiOperationIsReleasedAndDeliveredAgain() = runBlocking {
        val initialCount = ExternalDesktopActionBus.pendingCountForTest()
        val readiness = ExternalDesktopCommandReadiness().apply {
            markRequestsReady()
            markOfflineReady()
            markRemoteReady()
        }
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Unconfined)
        val coordinator = DesktopCommandCoordinator(readiness, scope)
        val deliveries = ArrayList<PendingDesktopCommand>()
        val collector = scope.launch(start = CoroutineStart.UNDISPATCHED) {
            coordinator.pendingCommands.collect { pending ->
                if (deliveries.size < 2) deliveries.add(pending)
            }
        }
        coordinator.start()

        try {
            ExternalDesktopActionBus.dispatch(ExternalDesktopCommand.OpenRequest("retry-after-handler-failure"))
            withTimeout(2_000L) {
                while (deliveries.isEmpty()) delay(10L)
            }
            val first = deliveries.first()
            val failedOperation = Job()
            failedOperation.completeExceptionally(IllegalStateException("handler failed"))
            assertTrue(first.respond(failedOperation))

            withTimeout(3_000L) {
                while (deliveries.size < 2) delay(10L)
            }
            val retry = deliveries[1]
            assertEquals(first.command, retry.command)
            assertEquals(initialCount + 1, ExternalDesktopActionBus.pendingCountForTest())
            assertTrue(retry.respond(null))

            withTimeout(2_000L) {
                while (ExternalDesktopActionBus.pendingCountForTest() != initialCount) delay(10L)
            }
        } finally {
            collector.cancel()
            scope.cancel()
        }
    }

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
