package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.async
import kotlinx.coroutines.cancelAndJoin
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import kotlinx.coroutines.yield
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDesktopActionBusTest {
    @Test
    fun releaseRedeliversPendingCommandAfterActivityRecreation() = runBlocking {
        val command = ExternalDesktopCommand.RefreshOfflineLibrary
        assertTrue(ExternalDesktopActionBus.dispatch(command))
        val first = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        assertEquals(command, first.command)
        assertTrue(ExternalDesktopActionBus.release(first))
        val recreated = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        assertEquals(first.id, recreated.id)
        assertEquals(command, recreated.command)
        assertTrue(ExternalDesktopActionBus.complete(recreated))
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }

    @Test
    fun claimedCommandIsNotDeliveredConcurrently() = runBlocking {
        val command = ExternalDesktopCommand.OpenRequest("claim-test")
        assertTrue(ExternalDesktopActionBus.dispatch(command))
        val first = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        val waiting = async { ExternalDesktopActionBus.receive() }
        assertFalse(waiting.isCompleted)
        assertTrue(ExternalDesktopActionBus.complete(first))
        val nextCommand = ExternalDesktopCommand.RefreshOfflineLibrary
        assertTrue(ExternalDesktopActionBus.dispatch(nextCommand))
        val next = withTimeout(2_000) { waiting.await() }
        assertEquals(nextCommand, next.command)
        assertTrue(ExternalDesktopActionBus.complete(next))
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }

    @Test
    fun acknowledgementWaitsUntilHandlerJobCompletes() = runBlocking {
        val command = ExternalDesktopCommand.RefreshOfflineLibrary
        assertTrue(ExternalDesktopActionBus.dispatch(command))
        val envelope = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        val handler = CompletableDeferred<Unit>()
        val acknowledgement = async { ExternalDesktopActionBus.acknowledgeAfter(envelope, handler) }
        yield()
        assertFalse("Command must remain pending while its handler is active", acknowledgement.isCompleted)
        assertEquals(1, ExternalDesktopActionBus.pendingCountForTest())
        handler.complete(Unit)
        assertTrue(acknowledgement.await())
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }

    @Test
    fun failedHandlerJobIsNotAcknowledgedAndCanBeRetried() = runBlocking {
        val command = ExternalDesktopCommand.RefreshOfflineLibrary
        assertTrue(ExternalDesktopActionBus.dispatch(command))
        val envelope = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        val failedHandler = CompletableDeferred<Unit>().apply {
            cancel(kotlinx.coroutines.CancellationException("simulated handler failure"))
        }
        assertFalse(ExternalDesktopActionBus.acknowledgeAfter(envelope, failedHandler))
        assertEquals(1, ExternalDesktopActionBus.pendingCountForTest())
        assertTrue(ExternalDesktopActionBus.release(envelope))
        val retry = withTimeout(2_000) { ExternalDesktopActionBus.receive() }
        assertEquals(envelope.id, retry.id)
        assertTrue(ExternalDesktopActionBus.complete(retry))
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }

    @Test
    fun cancelledActivityConsumerReleasesCommandForRecreatedConsumer() = runBlocking {
        val command = ExternalDesktopCommand.RefreshOfflineLibrary
        val readiness = ExternalDesktopCommandReadiness().apply { markOfflineReady() }
        assertTrue(ExternalDesktopActionBus.dispatch(command))
        val consumer = ExternalDesktopCommandConsumer(readiness)
        val started = CompletableDeferred<Unit>()
        val blockedHandler = CompletableDeferred<Unit>()
        val first = launch {
            consumer.consumeNext {
                assertEquals(command, it)
                started.complete(Unit)
                blockedHandler
            }
        }
        withTimeout(2_000) { started.await() }
        first.cancelAndJoin()
        assertEquals(1, ExternalDesktopActionBus.pendingCountForTest())

        val recreated = launch {
            consumer.consumeNext {
                assertEquals(command, it)
                CompletableDeferred(Unit).apply { complete(Unit) }
            }
        }
        withTimeout(2_000) { recreated.join() }
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }
}
