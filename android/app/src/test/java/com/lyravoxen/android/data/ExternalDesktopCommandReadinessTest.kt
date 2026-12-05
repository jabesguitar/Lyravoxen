package com.lyravoxen.android.data

import kotlinx.coroutines.async
import kotlinx.coroutines.test.runCurrent
import kotlinx.coroutines.test.runTest
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDesktopCommandReadinessTest {
    @Test
    fun newActivitySessionInvalidatesOldCompletedReadinessAndWaitsForFreshStores() = runTest {
        val readiness = ExternalDesktopCommandReadiness()
        readiness.markRequestsReady()
        readiness.await(ExternalDesktopCommand.OpenRequest("first-session"))

        readiness.beginActivitySession()
        val waiting = async { readiness.await(ExternalDesktopCommand.OpenRequest("second-session")) }
        runCurrent()
        assertFalse(waiting.isCompleted)

        readiness.markRequestsReady()
        runCurrent()
        assertTrue(waiting.isCompleted)
    }

    @Test
    fun sessionChangeWhileAwaitingOldGateMovesWaiterToNewGate() = runTest {
        val readiness = ExternalDesktopCommandReadiness()
        readiness.beginActivitySession()
        val waiting = async { readiness.await(ExternalDesktopCommand.SaveRequestOffline("session-reset")) }
        runCurrent()
        assertFalse(waiting.isCompleted)

        readiness.beginActivitySession()
        runCurrent()
        assertFalse(waiting.isCompleted)

        readiness.markRequestsReady()
        runCurrent()
        assertTrue(waiting.isCompleted)
    }
}
