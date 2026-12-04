package com.lyravoxen.android.data

import kotlinx.coroutines.async
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertEquals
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
        assertTrue(!waiting.isCompleted)
        assertTrue(ExternalDesktopActionBus.complete(first))
        val next = withTimeout(2_000) { waiting.await() }
        assertTrue(ExternalDesktopActionBus.complete(next))
        assertEquals(0, ExternalDesktopActionBus.pendingCountForTest())
    }
}
