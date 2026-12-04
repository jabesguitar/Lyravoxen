package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import kotlinx.coroutines.yield
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDesktopCommandReadinessTest {
    @Test
    fun requestCommandWaitsUntilInboxSnapshotHasLoaded() = runBlocking {
        val gate = ExternalDesktopCommandReadiness()
        val completed = CompletableDeferred<Unit>()
        val job = launch {
            gate.await(ExternalDesktopCommand.SaveRequestOffline("request-1"))
            completed.complete(Unit)
        }

        yield()
        assertFalse("Request command must not race the initial inbox load", completed.isCompleted)
        gate.markRequestsReady()
        withTimeout(1_000) { completed.await() }
        assertTrue(completed.isCompleted)
        job.cancel()
    }

    @Test
    fun remoteControlWaitsUntilSettingsAndPinAreReady() = runBlocking {
        val gate = ExternalDesktopCommandReadiness()
        val completed = CompletableDeferred<Unit>()
        val job = launch {
            gate.await(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleLive))
            completed.complete(Unit)
        }
        yield()
        assertFalse("Remote control must wait for settings and Keystore PIN readiness", completed.isCompleted)
        gate.markRemoteReady()
        withTimeout(1_000) { completed.await() }
        assertTrue(completed.isCompleted)
        job.cancel()
    }

    @Test
    fun offlineCommandWaitsForOfflineCatalogWithoutBlockingRequestGate() = runBlocking {
        val gate = ExternalDesktopCommandReadiness()
        val offlineCompleted = CompletableDeferred<Unit>()
        val requestCompleted = CompletableDeferred<Unit>()
        val offlineJob = launch {
            gate.await(ExternalDesktopCommand.PlayOfflineCopy("request-1"))
            offlineCompleted.complete(Unit)
        }
        val requestJob = launch {
            gate.await(ExternalDesktopCommand.OpenRequest("request-1"))
            requestCompleted.complete(Unit)
        }

        yield()
        assertFalse(offlineCompleted.isCompleted)
        assertFalse(requestCompleted.isCompleted)
        gate.markRequestsReady()
        withTimeout(1_000) { requestCompleted.await() }
        assertFalse("Offline command remains queued until offline catalog is ready", offlineCompleted.isCompleted)
        gate.markOfflineReady()
        withTimeout(1_000) { offlineCompleted.await() }
        assertTrue(offlineCompleted.isCompleted)
        offlineJob.cancel()
        requestJob.cancel()
    }
}
