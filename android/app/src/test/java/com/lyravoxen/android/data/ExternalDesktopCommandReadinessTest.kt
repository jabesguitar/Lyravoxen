package com.lyravoxen.android.data

import kotlinx.coroutines.async
import kotlinx.coroutines.delay
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDesktopCommandReadinessTest {
    @Test
    fun newActivitySessionInvalidatesOldCompletedReadinessAndWaitsForFreshStores() = runBlocking {
        val readiness = ExternalDesktopCommandReadiness()
        readiness.markRequestsReady()
        readiness.await(ExternalDesktopCommand.OpenRequest("first-session"))

        readiness.beginActivitySession()
        val waiting = async { readiness.await(ExternalDesktopCommand.OpenRequest("second-session")) }
        delay(25L)
        assertFalse(waiting.isCompleted)

        readiness.markRequestsReady()
        withTimeout(2_000L) { waiting.await() }
        assertTrue(waiting.isCompleted)
    }

    @Test
    fun sessionChangeWhileAwaitingOldGateMovesWaiterToNewGate() = runBlocking {
        val readiness = ExternalDesktopCommandReadiness()
        readiness.beginActivitySession()
        val waiting = async { readiness.await(ExternalDesktopCommand.SaveRequestOffline("session-reset")) }
        delay(25L)
        assertFalse(waiting.isCompleted)

        readiness.beginActivitySession()
        delay(25L)
        assertFalse(waiting.isCompleted)

        readiness.markRequestsReady()
        withTimeout(2_000L) { waiting.await() }
        assertTrue(waiting.isCompleted)
    }
}
