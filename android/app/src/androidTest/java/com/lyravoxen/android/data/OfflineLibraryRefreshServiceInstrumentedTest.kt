package com.lyravoxen.android.data

import android.content.Context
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
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class OfflineLibraryRefreshServiceInstrumentedTest {
    private val context: Context
        get() = InstrumentationRegistry.getInstrumentation().targetContext

    @Test
    fun cancellingActivityWaiterDoesNotCancelProcessOwnedRefresh() {
        runBlocking {
        val root = File(context.filesDir, "offline-requests")
        root.deleteRecursively()
        val enteredIo = CountDownLatch(1)
        val releaseIo = CountDownLatch(1)
        val ioRanOnMainThread = AtomicBoolean(true)
        val blockingDispatcher = object : CoroutineDispatcher() {
            override fun dispatch(
                context: kotlin.coroutines.CoroutineContext,
                block: Runnable
            ) {
                Thread({
                    ioRanOnMainThread.set(Thread.currentThread() === Looper.getMainLooper().thread)
                    enteredIo.countDown()
                    check(releaseIo.await(5, TimeUnit.SECONDS)) { "Timed out waiting to release test I/O" }
                    block.run()
                }, "offline-refresh-test-io").apply {
                    isDaemon = true
                    start()
                }
            }
        }
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val activityScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(context), processScope, blockingDispatcher)

        try {
            val waiter = activityScope.launch { service.refresh() }
            assertTrue("Refresh did not reach the I/O dispatcher", enteredIo.await(5, TimeUnit.SECONDS))
            waiter.cancelAndJoin()

            // Releasing I/O after the Activity waiter is gone must still publish a process snapshot.
            releaseIo.countDown()
            val snapshot = withTimeout(10_000) {
                service.snapshots.first { it.refreshedAtMillis != null }
            }
            assertNotNull(snapshot.refreshedAtMillis)
            assertFalse("Catalog I/O must never run on the Android main thread", ioRanOnMainThread.get())
            assertTrue("Fresh install should yield a valid empty snapshot", snapshot.copies.isEmpty())
        } finally {
            releaseIo.countDown()
            activityScope.cancel()
            processScope.cancel()
            root.deleteRecursively()
        }
        }
    }

    @Test
    fun failedCatalogRefreshPreservesLastKnownGoodSnapshotAndPublishesWarning() {
        runBlocking {
        val root = File(context.filesDir, "offline-requests")
        root.deleteRecursively()
        val processScope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val service = OfflineLibraryRefreshService(OfflineRequestStore(context), processScope)

        try {
            val first = service.refresh()
            assertNotNull(first.refreshedAtMillis)
            assertTrue(first.copies.isEmpty())

            assertTrue(root.mkdirs())
            File(root, "index.json").writeText("{ corrupt catalog")

            val failed = runCatching { service.refresh() }
            assertTrue("Corrupt catalog must fail instead of publishing an empty success", failed.isFailure)
            assertTrue("The last known-good refresh timestamp must remain unchanged",
                service.snapshots.value.refreshedAtMillis == first.refreshedAtMillis)
            assertNotNull("The failed refresh must expose a storage warning",
                service.snapshots.value.storageWarning)
            assertTrue("The service must preserve the prior snapshot", service.snapshots.value.copies.isEmpty())
        } finally {
            processScope.cancel()
            root.deleteRecursively()
        }
        }
    }
}
