package com.lyravoxen.android.data

import android.content.Context
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import java.io.File
import org.json.JSONArray
import org.json.JSONObject
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class OfflineRequestStoreInstrumentedTest {
    private lateinit var context: Context
    private lateinit var root: File
    private lateinit var store: OfflineRequestStore

    @Before
    fun setUp() {
        context = InstrumentationRegistry.getInstrumentation().targetContext
        root = File(context.filesDir, "offline-requests")
        root.deleteRecursively()
        assertTrue("Could not create isolated offline test directory", root.mkdirs())
        store = OfflineRequestStore(context)
    }

    @After
    fun tearDown() {
        root.deleteRecursively()
    }

    @Test
    fun corruptedPrimaryIndexRecoversLastGoodBackupAndPreservesAudioFile() {
        val audio = File(root, "saved-track.mp3").apply { writeBytes(byteArrayOf(1, 2, 3, 4)) }
        val metadata = privateFile("metadata")
        val backup = privateFile("indexBackup")
        backup.writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))
        metadata.writeText("{ this is not valid JSON")

        val recovered = store.all()

        assertEquals(1, recovered.size)
        assertEquals("request-1", recovered.single().requestId)
        assertTrue("The saved audio file must not be deleted during index recovery", audio.isFile)
        assertTrue("The corrupt primary index should be preserved for diagnosis",
            root.listFiles().orEmpty().any { it.name.startsWith("index.json.corrupt-") })
        assertEquals(1, store.all().size)
    }

    @Test
    fun purgeNeverDeletesAFileOutsideThePrivateOfflineDirectory() {
        val externalFile = File(context.cacheDir, "lyravoxen-outside-offline-test.bin")
            .apply { writeText("must survive") }
        val metadata = privateFile("metadata")
        metadata.writeText(indexJson(externalFile, expiresAt = 1L))

        val removed = store.purgeExpired(now = 2L)

        assertEquals(1, removed)
        assertTrue("An index path must never authorize deleting files outside offline-requests",
            externalFile.isFile)
        assertEquals(0, store.all(now = 2L).size)
        externalFile.delete()
    }

    @Test
    fun corruptPrimaryWithoutBackupShowsWarningAndPreservesAudio() {
        val audio = File(root, "orphaned-but-preserved.mp3").apply { writeBytes(byteArrayOf(7, 6, 5, 4)) }
        val metadata = privateFile("metadata")
        metadata.writeText("{ invalid json")

        val visibleCopies = store.all()

        assertTrue("The broken catalog must not crash the caller or invent entries", visibleCopies.isEmpty())
        assertNotNull("The caller must receive a storage warning instead of a silent empty library",
            store.storageWarning())
        assertTrue("The audio data must remain on disk for recovery", audio.isFile)
        assertTrue("The damaged index must remain available for diagnosis", metadata.isFile)
        assertTrue(metadata.readText().contains("invalid"))
    }

    @Test
    fun indexUpdatesKeepRecoverablePreviousSnapshot() {
        val audio = File(root, "retained-track.mp3").apply { writeBytes(byteArrayOf(4, 3, 2, 1)) }
        privateFile("metadata").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

        val removed = store.purgeExpired()

        assertEquals(0, removed)
        assertTrue("The previous valid index must be retained as a backup", privateFile("indexBackup").isFile)
        assertEquals(1, store.all().size)
        assertTrue(audio.isFile)
    }

    private fun privateFile(fieldName: String): File {
        val field = OfflineRequestStore::class.java.getDeclaredField(fieldName)
        field.isAccessible = true
        return field.get(store) as File
    }

    private fun indexJson(file: File, expiresAt: Long): String {
        val item = JSONObject()
            .put("requestId", "request-1")
            .put("title", "Teste de recuperação")
            .put("sourceUrl", "content://instrumented-test/audio")
            .put("localPath", file.absolutePath)
            .put("mimeType", "audio/mpeg")
            .put("sizeBytes", file.length())
            .put("sha256", "test-digest")
            .put("savedAt", 1L)
            .put("expiresAt", expiresAt)
            .put("ttlDays", 14)
            .put("imported", true)
        return JSONArray().put(item).toString()
    }

    companion object {
        private const val DAY_MS = 24L * 60L * 60L * 1000L
    }
}
