package com.lyravoxen.android.data

import android.content.Context
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import androidx.work.ListenableWorker
import androidx.work.testing.TestListenableWorkerBuilder
import com.lyravoxen.android.LyravoxenApplication
import java.io.File
import kotlinx.coroutines.runBlocking
import org.json.JSONArray
import org.json.JSONObject
import org.junit.Assert.assertFalse
import org.junit.Assert.assertEquals
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class OfflineRequestCleanupWorkerInstrumentedTest {

    @Test
    fun workerSucceedsOnFreshInstallWithoutCreatingOfflineCatalog() = runBlocking {
        val context: Context = InstrumentationRegistry.getInstrumentation().targetContext
        val root = File(context.filesDir, "offline-requests")
        root.deleteRecursively()

        try {
            val worker = TestListenableWorkerBuilder<OfflineRequestCleanupWorker>(context).build()
            val result = worker.doWork()

            assertTrue("Cleanup worker must succeed when there is no offline catalog yet",
                result is ListenableWorker.Result.Success)
            assertEquals(0, (result as ListenableWorker.Result.Success).outputData.getInt(OfflineRequestCleanupWorker.KEY_REMOVED_COUNT, -1))
            val graph = (context.applicationContext as LyravoxenApplication).graph
            assertNotNull("Worker must publish through the Application-owned refresh service",
                graph.offlineLibraryRefreshService.snapshots.value.refreshedAtMillis)
            assertFalse("A no-op cleanup must not create an empty offline directory", root.exists())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun workerRetriesCorruptCatalogAndPreservesRecoverableAudioBytes() {
        runBlocking {
            val context: Context = InstrumentationRegistry.getInstrumentation().targetContext
            val root = File(context.filesDir, "offline-requests")
            root.deleteRecursively()
            assertTrue(root.mkdirs())
            val originalBytes = byteArrayOf(7, 8, 9, 10)
            val recoverableAudio = File(root, "recoverable-worker-test.mp3").apply { writeBytes(originalBytes) }
            File(root, "index.json").writeText("{ corrupt catalog")

            try {
                val worker = TestListenableWorkerBuilder<OfflineRequestCleanupWorker>(context).build()
                val result = worker.doWork()

                assertTrue("Corrupt catalog must ask WorkManager to retry",
                    result is ListenableWorker.Result.Retry)
                assertArrayEquals("Worker must preserve audio bytes when catalog cannot be read",
                    originalBytes, recoverableAudio.readBytes())
                assertTrue("Corrupt catalog must be preserved for recovery", File(root, "index.json").isFile)
            } finally {
                root.deleteRecursively()
            }
        }
    }

    @Test
    fun workerRemovesExpiredCopyWithoutNetworkOrUi() = runBlocking {
        val context: Context = InstrumentationRegistry.getInstrumentation().targetContext
        val root = File(context.filesDir, "offline-requests")
        root.deleteRecursively()
        assertTrue(root.mkdirs())
        val expiredAudio = File(root, "expired-worker-test.mp3").apply { writeBytes(byteArrayOf(1, 2, 3)) }
        val metadata = JSONArray().put(
            JSONObject()
                .put("requestId", "expired-worker-test")
                .put("title", "Expirado")
                .put("sourceUrl", "content://worker-test/audio")
                .put("localPath", expiredAudio.absolutePath)
                .put("mimeType", "audio/mpeg")
                .put("sizeBytes", expiredAudio.length())
                .put("sha256", java.security.MessageDigest.getInstance("SHA-256")
                    .digest(expiredAudio.readBytes()).joinToString("") { "%02x".format(it) })
                .put("savedAt", 1L)
                .put("expiresAt", 1L)
                .put("ttlDays", 7)
                .put("imported", true)
        )
        File(root, "index.json").writeText(metadata.toString())

        try {
            val worker = TestListenableWorkerBuilder<OfflineRequestCleanupWorker>(context).build()
            val result = worker.doWork()

            assertTrue("Cleanup worker should finish successfully", result is ListenableWorker.Result.Success)
            assertEquals(1, (result as ListenableWorker.Result.Success).outputData.getInt(OfflineRequestCleanupWorker.KEY_REMOVED_COUNT, -1))
            val graph = (context.applicationContext as LyravoxenApplication).graph
            assertTrue("The Application-owned snapshot must reflect the completed cleanup",
                graph.offlineLibraryRefreshService.snapshots.value.copies.none { it.requestId == "expired-worker-test" })
            assertFalse("Expired private audio should be removed", expiredAudio.exists())
            assertTrue("Expired metadata should be removed from the catalog",
                File(root, "index.json").readText() == "[]")
        } finally {
            root.deleteRecursively()
        }
    }
}
