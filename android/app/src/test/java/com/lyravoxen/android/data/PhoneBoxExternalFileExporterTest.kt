package com.lyravoxen.android.data

import java.io.ByteArrayOutputStream
import java.io.File
import java.io.OutputStream
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Rule
import org.junit.Test
import org.junit.rules.TemporaryFolder

class PhoneBoxExternalFileExporterTest {
    @get:Rule
    val temporaryFolder = TemporaryFolder()

    private class MemoryDocumentProvider : PhoneBoxDocumentProvider {
        var createdName: String? = null
        var promotedName: String? = null
        var destinationTree: String? = null
        var rejectCreate = false
        val output = ByteArrayOutputStream()

        override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String? {
            destinationTree = parentTreeUri
            createdName = displayName
            return if (rejectCreate) null else "memory://staging"
        }

        override fun openOutputStream(documentUri: String): OutputStream? =
            if (documentUri == "memory://staging") output else null

        override fun renameDocument(documentUri: String, newDisplayName: String): String? {
            if (documentUri != "memory://staging") return null
            promotedName = newDisplayName
            return "memory://final"
        }
    }

    private fun exporter(root: File, provider: MemoryDocumentProvider, maxBytes: Long = 200_000L) =
        PhoneBoxExternalFileExporter(
            catalog = PhoneBoxInternalStorageCatalog(root),
            stagingExporter = PhoneBoxSafStagingExporter(provider),
            maxBytes = maxBytes,
            mimeTypeForName = { if (it.endsWith(".mp3")) "audio/mpeg" else "application/octet-stream" }
        )

    @Test
    fun exportCopiesManagedFileWithShaVerificationAndPreservesInternalSource() {
        val root = temporaryFolder.newFolder("phonebox")
        val payload = ByteArray(96 * 1024) { (it % 251).toByte() }
        val source = File(root, "worship.mp3").apply { writeBytes(payload) }
        val provider = MemoryDocumentProvider()
        val progress = mutableListOf<Pair<Long, Long>>()

        val result = exporter(root, provider).exportManagedFile(
            sourceName = source.name,
            destinationTreeUri = "content://selected/tree",
            onProgress = { copied, total -> progress += copied to total }
        )

        assertEquals(PhoneBoxStagingOutcome.Promoted("memory://final"), result)
        assertEquals("content://selected/tree", provider.destinationTree)
        assertTrue(provider.createdName?.endsWith(".partial") == true)
        assertEquals(source.name, provider.promotedName)
        assertArrayEquals(payload, provider.output.toByteArray())
        assertArrayEquals(payload, source.readBytes())
        assertTrue(progress.isNotEmpty())
        assertEquals(payload.size.toLong(), progress.last().first)
        assertEquals(payload.size.toLong(), progress.last().second)
    }

    @Test
    fun cancelledExportLeavesHiddenPartialAndNeverDeletesSource() {
        val root = temporaryFolder.newFolder("phonebox-cancel")
        val payload = ByteArray(96 * 1024) { (it % 239).toByte() }
        val source = File(root, "large-audio.bin").apply { writeBytes(payload) }
        val provider = MemoryDocumentProvider()
        var cancellationChecks = 0

        val result = exporter(root, provider, maxBytes = 200_000L).exportManagedFile(
            sourceName = source.name,
            destinationTreeUri = "content://selected/tree",
            isCancelled = { ++cancellationChecks > 7 }
        )

        assertTrue(result is PhoneBoxStagingOutcome.Cancelled)
        assertTrue(provider.createdName?.endsWith(".partial") == true)
        assertNull(provider.promotedName)
        assertEquals(32 * 1024, provider.output.size())
        assertArrayEquals(payload, source.readBytes())
    }

    @Test
    fun cancellationAfterEndOfStreamStillPreventsSafPromotion() {
        val root = temporaryFolder.newFolder("phonebox-finalize-cancel")
        val payload = ByteArray(1024) { (it % 227).toByte() }
        val source = File(root, "finalize-cancel.bin").apply { writeBytes(payload) }
        val provider = MemoryDocumentProvider()
        var cancellationChecks = 0

        val result = exporter(root, provider).exportManagedFile(
            sourceName = source.name,
            destinationTreeUri = "content://selected/tree",
            isCancelled = { ++cancellationChecks >= 7 }
        )

        assertEquals(PhoneBoxStagingOutcome.Cancelled("memory://staging"), result)
        assertNull("Cancellation at the promotion boundary must not publish a final document", provider.promotedName)
        assertArrayEquals(payload, source.readBytes())
    }

    @Test
    fun cancelledDuringPreflightHashDoesNotCreateSafStagingDocument() {
        val root = temporaryFolder.newFolder("phonebox-preflight-cancel")
        val payload = ByteArray(96 * 1024) { (it % 233).toByte() }
        val source = File(root, "large-audio.bin").apply { writeBytes(payload) }
        val provider = MemoryDocumentProvider()
        var cancellationChecks = 0

        val result = exporter(root, provider).exportManagedFile(
            sourceName = source.name,
            destinationTreeUri = "content://selected/tree",
            isCancelled = { ++cancellationChecks > 1 }
        )

        assertEquals(PhoneBoxStagingOutcome.PreflightCancelled, result)
        assertNull("No SAF staging document should exist when preflight is cancelled", provider.createdName)
        assertNull(provider.promotedName)
        assertEquals(0, provider.output.size())
        assertArrayEquals(payload, source.readBytes())
    }

    @Test
    fun rejectsTraversalAndOversizedFilesBeforeCreatingSafDocument() {
        val root = temporaryFolder.newFolder("phonebox-limits")
        val outside = File(temporaryFolder.root, "outside.txt").apply { writeText("outside") }
        val oversized = File(root, "too-large.bin").apply { writeBytes(byteArrayOf(1, 2, 3, 4, 5)) }
        val provider = MemoryDocumentProvider()
        val service = exporter(root, provider, maxBytes = 4L)

        val traversal = service.exportManagedFile("../outside.txt", "content://selected/tree")
        assertEquals(PhoneBoxStagingOutcome.PeerRejected("SOURCE_NOT_MANAGED"), traversal)
        assertNull(provider.createdName)

        val tooLarge = service.exportManagedFile(oversized.name, "content://selected/tree")
        assertEquals(
            PhoneBoxStagingOutcome.PeerRejected("FILE_EXCEEDS_PHONEBOX_LITE_EXPORT_LIMIT"),
            tooLarge
        )
        assertNull(provider.createdName)
        assertTrue(outside.exists())
        assertTrue(oversized.exists())
    }

    @Test
    fun sourceMutationDuringStreamingIsRejectedBeforeSafPromotion() {
        val root = temporaryFolder.newFolder("phonebox-source-mutation")
        val original = ByteArray(96 * 1024) { (it % 241).toByte() }
        val source = File(root, "mutable-audio.bin").apply { writeBytes(original) }
        val provider = MemoryDocumentProvider()
        var changed = false

        val result = exporter(root, provider).exportManagedFile(
            sourceName = source.name,
            destinationTreeUri = "content://selected/tree",
            onProgress = { copied, _ ->
                if (!changed && copied >= 32 * 1024L) {
                    changed = true
                    source.writeBytes(original.copyOf().also { it[it.lastIndex] = (it.last() + 1).toByte() })
                }
            }
        )

        assertTrue(changed)
        assertTrue(result is PhoneBoxStagingOutcome.IntegrityRejected)
        assertTrue(provider.createdName?.endsWith(".partial") == true)
        assertNull("A source changed after the preflight hash must never be promoted", provider.promotedName)
        assertTrue(source.exists())
        assertEquals(original.size, source.length().toInt())
    }

    @Test
    fun unavailableSafDestinationDoesNotMutateInternalSource() {
        val root = temporaryFolder.newFolder("phonebox-no-destination")
        val source = File(root, "document.txt").apply { writeText("keep me") }
        val provider = MemoryDocumentProvider().apply { rejectCreate = true }

        val result = exporter(root, provider).exportManagedFile(
            source.name,
            "content://selected/tree"
        )

        assertEquals(PhoneBoxStagingOutcome.PeerRejected("DESTINATION_UNAVAILABLE"), result)
        assertEquals("keep me", source.readText())
        assertTrue(source.exists())
    }
}
