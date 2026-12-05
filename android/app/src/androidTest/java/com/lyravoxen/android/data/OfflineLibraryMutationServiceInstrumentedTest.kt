package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import android.os.Bundle
import android.os.Looper
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import java.io.File
import java.util.concurrent.CountDownLatch
import java.util.concurrent.TimeUnit
import java.util.concurrent.atomic.AtomicBoolean
import kotlinx.coroutines.CoroutineDispatcher
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.cancel
import kotlinx.coroutines.cancelAndJoin
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class OfflineLibraryMutationServiceInstrumentedTest {
    private val targetContext: Context
        get() = InstrumentationRegistry.getInstrumentation().targetContext

    private val providerContext: Context
        get() = InstrumentationRegistry.getInstrumentation().context

    private fun validMp3(): ByteArray = byteArrayOf(
        0x49, 0x44, 0x33, 0x04, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0xFF.toByte(), 0xFB.toByte(), 0x90.toByte(), 0x64, 0x00, 0x00
    )

    private fun fixtureUri(): Uri {
        val uri = Uri.parse("content://${providerContext.packageName}.offline-test-audio/replacement.mp3")
        val result = providerContext.contentResolver.call(
            uri,
            OfflineTestAudioProvider.METHOD_SET_FIXTURE,
            null,
            Bundle().apply { putByteArray(OfflineTestAudioProvider.KEY_FIXTURE_BYTES, validMp3()) }
        )
        assertTrue("Test provider did not accept audio fixture",
            result?.getBoolean(OfflineTestAudioProvider.KEY_OK) == true)
        return uri
    }

    @Test
    fun importCommitsAndPublishesOnlyAfterStrictReadback() = runBlocking {
        val root = File(targetContext.filesDir, "offline-requests")
        root.deleteRecursively()
        val uri = fixtureUri()
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(targetContext), processScope)

        try {
            val result = service.importAudio("service-import-1", "Importação de teste", uri, 14)
            assertTrue("Import should return Saved, got $result", result is OfflineMutationResult.Saved)
            val saved = result as OfflineMutationResult.Saved
            assertEquals("service-import-1", saved.copy.requestId)
            assertEquals(1, saved.snapshot.copies.size)
            assertEquals(saved.copy.sha256, saved.snapshot.copies.single().sha256)
            assertEquals(saved.snapshot, service.snapshots.value)
            assertTrue(File(saved.copy.localPath).isFile)
        } finally {
            processScope.cancel()
            providerContext.contentResolver.call(uri, OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE, null, null)
            root.deleteRecursively()
        }
    }

    @Test
    fun rejectedYoutubeSaveDoesNotPublishOfflineCopy() = runBlocking {
        val root = File(targetContext.filesDir, "offline-requests")
        root.deleteRecursively()
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(targetContext), processScope)
        try {
            val result = service.saveDirectAudio(
                "youtube-request",
                "YouTube não é arquivo direto",
                "https://www.youtube.com/watch?v=abcdefghijk",
                14
            )
            assertTrue("YouTube page must be rejected, got $result", result is OfflineMutationResult.Failed)
            assertTrue(service.snapshots.value.copies.isEmpty())
            assertFalse(root.exists())
        } finally {
            processScope.cancel()
            root.deleteRecursively()
        }
    }

    @Test
    fun concurrentImportsForSameRequestAreSerializedAndRemainSingleCatalogEntry() = runBlocking {
        val root = File(targetContext.filesDir, "offline-requests")
        root.deleteRecursively()
        val uri = fixtureUri()
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(targetContext), processScope)
        try {
            val first = launch { service.importAudio("same-request", "Primeira cópia", uri, 14) }
            val second = launch { service.importAudio("same-request", "Segunda cópia", uri, 14) }
            first.join()
            second.join()
            val snapshot = service.refresh()
            assertEquals(1, snapshot.copies.size)
            assertEquals("same-request", snapshot.copies.single().requestId)
            assertTrue(File(snapshot.copies.single().localPath).isFile)
        } finally {
            processScope.cancel()
            providerContext.contentResolver.call(uri, OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE, null, null)
            root.deleteRecursively()
        }
    }

    @Test
    fun catalogReadbackFailureAfterCommitReturnsRecoveryRequiredAndPreservesAudio() = runBlocking {
        val root = File(targetContext.filesDir, "offline-requests")
        root.deleteRecursively()
        val uri = fixtureUri()
        val dispatchCount = java.util.concurrent.atomic.AtomicInteger()
        val corruptBeforeReadbackDispatcher = object : CoroutineDispatcher() {
            override fun dispatch(context: kotlin.coroutines.CoroutineContext, block: Runnable) {
                Thread({
                    if (dispatchCount.incrementAndGet() == 2) {
                        // First IO dispatch commits the audio and index. Corrupt only the primary
                        // catalog immediately before the service's strict readback dispatch.
                        File(root, "index.json").writeText("{ injected readback failure")
                    }
                    block.run()
                }, "offline-readback-failure-test-io").apply {
                    isDaemon = true
                    start()
                }
            }
        }
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(
            OfflineRequestStore(targetContext),
            processScope,
            corruptBeforeReadbackDispatcher
        )
        try {
            val result = service.importAudio("readback-failure", "Bytes preservados", uri, 14)
            assertTrue("A committed copy with failed readback must require recovery, got $result",
                result is OfflineMutationResult.RecoveryRequired)
            val audioFiles = root.listFiles().orEmpty().filter { it.isFile && !it.name.endsWith(".json") && !it.name.endsWith(".bak") && !it.name.endsWith(".part") }
            assertEquals("Committed audio bytes must remain on disk", 1, audioFiles.size)
            assertTrue(audioFiles.single().length() > 0L)
            assertTrue("No unverified copy may be published as successful", service.snapshots.value.copies.isEmpty())
        } finally {
            processScope.cancel()
            providerContext.contentResolver.call(uri, OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE, null, null)
            root.deleteRecursively()
        }
    }

    @Test
    fun cancellingActivityWaiterDoesNotCancelProcessOwnedImport() = runBlocking {
        val root = File(targetContext.filesDir, "offline-requests")
        root.deleteRecursively()
        val uri = fixtureUri()
        val enteredIo = CountDownLatch(1)
        val releaseIo = CountDownLatch(1)
        val ioRanOnMainThread = AtomicBoolean(true)
        val blockingDispatcher = object : CoroutineDispatcher() {
            override fun dispatch(context: kotlin.coroutines.CoroutineContext, block: Runnable) {
                Thread({
                    ioRanOnMainThread.set(Thread.currentThread() === Looper.getMainLooper().thread)
                    enteredIo.countDown()
                    check(releaseIo.await(5, TimeUnit.SECONDS)) { "Timed out waiting to release import I/O" }
                    block.run()
                }, "offline-import-test-io").apply {
                    isDaemon = true
                    start()
                }
            }
        }
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val activityScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(targetContext), processScope, blockingDispatcher)

        try {
            val waiter = activityScope.launch {
                service.importAudio("service-import-cancel-1", "Importação resiliente", uri, 14)
            }
            assertTrue("Import did not reach the I/O dispatcher", enteredIo.await(5, TimeUnit.SECONDS))
            waiter.cancelAndJoin()
            releaseIo.countDown()

            val snapshot = withTimeout(10_000) {
                service.snapshots.first { it.copies.any { copy -> copy.requestId == "service-import-cancel-1" } }
            }
            assertEquals(1, snapshot.copies.size)
            assertFalse("Import I/O must never run on Android main", ioRanOnMainThread.get())
            assertTrue(File(snapshot.copies.single().localPath).isFile)
        } finally {
            releaseIo.countDown()
            activityScope.cancel()
            processScope.cancel()
            providerContext.contentResolver.call(uri, OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE, null, null)
            root.deleteRecursively()
        }
    }
}
