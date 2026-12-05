package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import android.os.Bundle
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import java.io.File
import java.security.MessageDigest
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
    fun purgeOnFreshInstallWithoutOfflineDirectoryIsSuccessfulAndDoesNotCreateCatalog() {
        root.deleteRecursively()

        assertEquals(0, store.purgeExpired())
        assertFalse("Cleanup must not create an empty offline directory on first launch", root.exists())
        assertEquals(emptyList<OfflineRequestCopy>(), store.all())
        assertEquals(null, store.storageWarning())
    }


    @Test
    fun refreshStrictOnFreshInstallDoesNotCreateOfflineCatalog() {
        root.deleteRecursively()

        assertEquals(emptyList<OfflineRequestCopy>(), store.refreshStrict())
        assertFalse("Strict refresh must not create a catalog on a fresh install", root.exists())
        assertEquals(null, store.storageWarning())
    }

    @Test
    fun strictCatalogReadPropagatesCorruptIndexWhileSafeSnapshotReportsWarning() {
        val audio = File(root, "strict-read-preserved.mp3").apply { writeBytes(validMp3()) }
        val primary = privateFile("metadata").apply { writeText("{ invalid strict catalog") }

        assertTrue("Legacy UI snapshot remains non-throwing", store.all().isEmpty())
        assertNotNull("Safe snapshot must expose the catalog warning", store.storageWarning())
        assertTrue("Strict read must fail instead of releasing readiness on an empty snapshot",
            runCatching { store.allStrict() }.isFailure)
        assertTrue("Corrupt metadata must remain available for recovery", primary.isFile)
        assertTrue("Audio must remain untouched after failed strict read", audio.isFile)
    }

    @Test
    fun corruptedPrimaryIndexRecoversLastGoodBackupAndPreservesAudioFile() {
        val audio = File(root, "saved-track.mp3").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText("{ this is not valid JSON")
        privateFile("indexBackup").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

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
        privateFile("metadata").writeText(indexJson(externalFile, expiresAt = 1L))

        val removed = store.purgeExpired(now = 2L)

        assertEquals(1, removed)
        assertTrue("An index path must never authorize deleting files outside offline-requests", externalFile.isFile)
        assertEquals(0, store.all(now = 2L).size)
        externalFile.delete()
    }

    @Test
    fun corruptPrimaryWithoutBackupShowsWarningAndPreservesAudio() {
        val audio = File(root, "orphaned-but-preserved.mp3").apply { writeBytes(validMp3()) }
        val metadata = privateFile("metadata")
        metadata.writeText("{ invalid json")

        val visibleCopies = store.all()

        assertTrue("The broken catalog must not crash the caller or invent entries", visibleCopies.isEmpty())
        assertNotNull("The caller must receive a storage warning instead of a silent empty library", store.storageWarning())
        assertTrue("The audio data must remain on disk for recovery", audio.isFile)
        assertTrue("The damaged index must remain available for diagnosis", metadata.isFile)
        assertTrue(metadata.readText().contains("invalid"))
    }

    @Test
    fun corruptPrimaryAndBackupArePreservedAndReported() {
        val audio = File(root, "preserve-both.mp3").apply { writeBytes(validMp3()) }
        val primary = privateFile("metadata").apply { writeText("{broken-primary") }
        val backup = privateFile("indexBackup").apply { writeText("{broken-backup") }

        assertTrue(store.all().isEmpty())
        assertNotNull(store.storageWarning())
        assertTrue(primary.isFile)
        assertTrue(backup.isFile)
        assertTrue(audio.isFile)
    }

    @Test
    fun indexUpdatesKeepRecoverablePreviousSnapshot() {
        val audio = File(root, "retained-track.mp3").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

        val removed = store.purgeExpired()

        assertEquals(0, removed)
        assertTrue("The previous valid index must be retained as a backup", privateFile("indexBackup").isFile)
        assertEquals(1, store.all().size)
        assertTrue(audio.isFile)
    }

    @Test
    fun purgeIsIdempotentAndNeverDeletesUnexpiredCopies() {
        val active = File(root, "active.mp3").apply { writeBytes(validMp3()) }
        val expired = File(root, "expired.mp3").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText(JSONArray()
            .put(indexObject("active", active, expiresAt = 50_000L))
            .put(indexObject("expired", expired, expiresAt = 10L)).toString())

        assertEquals(1, store.purgeExpired(now = 20L))
        assertTrue(active.isFile)
        assertFalse(expired.exists())
        assertEquals(0, store.purgeExpired(now = 20L))
        assertEquals(listOf("active"), store.all(now = 20L).map { it.requestId })
    }

    @Test
    fun removeIsIdempotentAndDeletesOnlyManagedAudio() {
        val audio = File(root, "remove-me.mp3").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

        assertTrue(store.remove("request-1"))
        assertFalse(audio.exists())
        assertTrue(store.all().isEmpty())
        assertFalse(store.remove("request-1"))
    }

    @Test
    fun removeKeepsAudioWhenCatalogCommitFails() {
        val bytes = validMp3()
        val audio = File(root, "must-survive-index-failure.mp3").apply { writeBytes(bytes) }
        val metadata = privateFile("metadata").apply {
            writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))
        }
        // Force the atomic catalog temp-file creation to fail deterministically.
        val blockedTempPath = File(root, "index.json.tmp")
        assertTrue("Could not create a blocking directory", blockedTempPath.mkdir())

        val result = runCatching { store.remove("request-1") }

        assertTrue("Catalog commit should fail when its temp path is a directory", result.isFailure)
        assertTrue("Audio must not be deleted before the index commit succeeds", audio.isFile)
        assertEquals(bytes.toList(), audio.readBytes().toList())
        assertTrue("The last valid index must remain available for recovery", metadata.isFile)
        assertTrue(metadata.readText().contains("request-1"))
    }

    @Test
    fun purgeKeepsExpiredAudioWhenCatalogCommitFails() {
        val bytes = validMp3()
        val audio = File(root, "expired-must-survive-index-failure.mp3").apply { writeBytes(bytes) }
        val metadata = privateFile("metadata").apply { writeText(indexJson(audio, expiresAt = 1L)) }
        val blockedTempPath = File(root, "index.json.tmp")
        assertTrue("Could not create a blocking directory", blockedTempPath.mkdir())

        val result = runCatching { store.purgeExpired(now = 2L) }

        assertTrue("Catalog commit should fail when its temp path is a directory", result.isFailure)
        assertTrue("Expired audio must not be deleted before the index commit succeeds", audio.isFile)
        assertEquals(bytes.toList(), audio.readBytes().toList())
        assertTrue("The last valid index must remain available for recovery", metadata.isFile)
        assertTrue(metadata.readText().contains("request-1"))
    }

    @Test
    fun reloadReconstructsCatalogAndRetainsAudioBytes() {
        val bytes = validMp3()
        val audio = File(root, "reloaded.mp3").apply { writeBytes(bytes) }
        privateFile("metadata").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

        val item = OfflineRequestStore(context).all().single()

        assertEquals(audio.absolutePath, item.localPath)
        assertEquals(audio.length(), item.sizeBytes)
        assertEquals(sha256(bytes), item.sha256)
        assertTrue(audio.isFile)
    }

    @Test
    fun replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot() {
        val externalFile = File(context.cacheDir, "lyravoxen-old-copy-outside.bin").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText(indexJson(externalFile, expiresAt = System.currentTimeMillis() + DAY_MS))
        val providerContext = InstrumentationRegistry.getInstrumentation().context
        val sourceUri = Uri.parse("content://${providerContext.packageName}.offline-test-audio/replacement.mp3")
        val fixtureResult = providerContext.contentResolver.call(
            sourceUri,
            OfflineTestAudioProvider.METHOD_SET_FIXTURE,
            null,
            Bundle().apply {
                putByteArray(OfflineTestAudioProvider.KEY_FIXTURE_BYTES, validMp3())
            }
        )
        assertTrue(
            "Test provider did not accept audio fixture",
            fixtureResult?.getBoolean(OfflineTestAudioProvider.KEY_OK) == true
        )

        try {
            val result = store.importAudio(
                requestId = "request-1",
                title = "Substituída",
                uri = sourceUri,
                ttlDays = 14
            )

            assertTrue("ContentResolver import should succeed: ${result.exceptionOrNull()?.message}", result.isSuccess)
            assertTrue("An index record must not authorize deletion outside the private store", externalFile.isFile)
            assertEquals(1, store.all().size)
        } finally {
            providerContext.contentResolver.call(
                sourceUri,
                OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE,
                null,
                null
            )
            externalFile.delete()
        }
    }

    @Test
    fun stalePartialFilesAreNotExposedAsSavedCopies() {
        val partial = File(root, "interrupted-download.part").apply { writeBytes(validMp3()) }
        privateFile("metadata").writeText("[]")

        assertTrue(store.all().isEmpty())
        assertTrue("A partial transfer must not be presented as a completed offline copy", partial.isFile)
    }

    @Test
    fun allRejectsTamperedAudioAndPreservesFileAndIndex() {
        val audio = File(root, "tampered.mp3").apply { writeBytes(validMp3()) }
        val index = privateFile("metadata").apply {
            writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))
        }
        audio.appendBytes(byteArrayOf(0x01, 0x02, 0x03))

        assertTrue("Tampered copy must not be exposed as playable", store.all().isEmpty())
        assertNotNull("Integrity failure must be visible to the caller", store.storageWarning())
        assertTrue("Tampered bytes must be preserved for diagnosis", audio.isFile)
        assertTrue("Index must be preserved for recovery", index.isFile)
    }

    @Test
    fun findAnyRejectsSameLengthTamperingAndPreservesAudio() {
        val bytes = validMp3()
        val audio = File(root, "same-size-tampered.mp3").apply { writeBytes(bytes) }
        privateFile("metadata").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))
        val changed = bytes.copyOf().apply { this[lastIndex] = (this[lastIndex].toInt() xor 0x01).toByte() }
        audio.writeBytes(changed)

        assertEquals(null, store.findAny("request-1"))
        assertNotNull(store.storageWarning())
        assertTrue(audio.isFile)
    }

    @Test
    fun allAcceptsIntactAudioAfterIndexBackupRecovery() {
        val bytes = validMp3()
        val audio = File(root, "recovered-intact.mp3").apply { writeBytes(bytes) }
        privateFile("metadata").writeText("{ invalid primary")
        privateFile("indexBackup").writeText(indexJson(audio, expiresAt = System.currentTimeMillis() + DAY_MS))

        val recovered = store.all()

        assertEquals(1, recovered.size)
        assertEquals(sha256(bytes), recovered.single().sha256)
        assertEquals(null, store.storageWarning())
        assertTrue(audio.isFile)
    }

    @Test
    fun purgePreservesExpiredTamperedAudioAndItsIndexForRecovery() {
        val audio = File(root, "expired-tampered.mp3").apply { writeBytes(validMp3()) }
        val index = privateFile("metadata").apply {
            writeText(indexJson(audio, expiresAt = 1L))
        }
        audio.appendBytes(byteArrayOf(0x11, 0x22))

        assertEquals("An expired but corrupted file must not be silently deleted", 0, store.purgeExpired(now = 2L))
        assertTrue("Tampered audio must remain available for recovery", audio.isFile)
        assertTrue("Its index record must remain available for diagnosis", index.readText().contains("request-1"))
        assertTrue("Integrity failure must be visible", store.storageWarning() != null)
        assertTrue("Corrupted/expired audio must not be exposed as playable", store.all(now = 2L).isEmpty())
        assertTrue(audio.isFile)
    }

    @Test
    fun replacingTamperedCopyPreservesPreviousBytesAndAcceptsNewVerifiedCopy() {
        val oldBytes = validMp3()
        val oldAudio = File(root, "old-tampered.mp3").apply { writeBytes(oldBytes) }
        privateFile("metadata").writeText(indexJson(oldAudio, expiresAt = System.currentTimeMillis() + DAY_MS))
        oldAudio.appendBytes(byteArrayOf(0x33, 0x44))
        val preservedBytes = oldAudio.readBytes()

        val providerContext = InstrumentationRegistry.getInstrumentation().context
        val sourceUri = Uri.parse("content://${providerContext.packageName}.offline-test-audio/replacement.mp3")
        val fixtureResult = providerContext.contentResolver.call(
            sourceUri,
            OfflineTestAudioProvider.METHOD_SET_FIXTURE,
            null,
            Bundle().apply { putByteArray(OfflineTestAudioProvider.KEY_FIXTURE_BYTES, validMp3()) }
        )
        assertTrue("Test provider did not accept audio fixture",
            fixtureResult?.getBoolean(OfflineTestAudioProvider.KEY_OK) == true)

        try {
            val result = store.importAudio(
                requestId = "request-1",
                title = "Nova cópia íntegra",
                uri = sourceUri,
                ttlDays = 14
            )

            assertTrue("Replacement import should succeed: ${result.exceptionOrNull()?.message}", result.isSuccess)
            assertTrue("The previous tampered file must be preserved", oldAudio.isFile)
            assertTrue("The previous tampered bytes must remain unchanged", oldAudio.readBytes().contentEquals(preservedBytes))
            assertTrue("The replacement must point to a different file", result.getOrThrow().localPath != oldAudio.absolutePath)
            assertEquals(sha256(validMp3()), result.getOrThrow().sha256)
            assertEquals(1, store.all().size)
            assertTrue("New verified copy must be playable", File(result.getOrThrow().localPath).isFile)
        } finally {
            providerContext.contentResolver.call(sourceUri, OfflineTestAudioProvider.METHOD_CLEAR_FIXTURE, null, null)
        }
    }

    private fun privateFile(fieldName: String): File {
        val field = OfflineRequestStore::class.java.getDeclaredField(fieldName)
        field.isAccessible = true
        return field.get(store) as File
    }

    private fun indexJson(file: File, expiresAt: Long): String =
        JSONArray().put(indexObject("request-1", file, expiresAt)).toString()

    private fun indexObject(requestId: String, file: File, expiresAt: Long): JSONObject =
        JSONObject()
            .put("requestId", requestId)
            .put("title", "Teste de recuperação")
            .put("sourceUrl", "content://instrumented-test/audio")
            .put("localPath", file.absolutePath)
            .put("mimeType", "audio/mpeg")
            .put("sizeBytes", file.length())
            .put("sha256", sha256(file.readBytes()))
            .put("savedAt", 1L)
            .put("expiresAt", expiresAt)
            .put("ttlDays", 14)
            .put("imported", true)

    private fun validMp3(): ByteArray = byteArrayOf(
        0x49, 0x44, 0x33, 0x04, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0xFF.toByte(), 0xFB.toByte(), 0x90.toByte(), 0x64, 0x00, 0x00
    )

    private fun sha256(bytes: ByteArray): String =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(it) }

    companion object {
        private const val DAY_MS = 24L * 60L * 60L * 1000L
    }
}
