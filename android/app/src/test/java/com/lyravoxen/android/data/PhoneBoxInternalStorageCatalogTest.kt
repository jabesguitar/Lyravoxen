package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.File
import java.nio.file.Files

class PhoneBoxInternalStorageCatalogTest {
    private fun tempDirectory(): File =
        File.createTempFile("phonebox-catalog-", ".dir").apply {
            assertTrue(delete())
            assertTrue(mkdir())
        }

    @Test
    fun listsOnlyFinalRegularFilesAndHidesPartialOrHiddenStaging() {
        val root = tempDirectory()
        try {
            File(root, "received-song.mp3").writeBytes(byteArrayOf(1, 2, 3))
            File(root, ".received-song.mp3.tx_1.partial").writeBytes(byteArrayOf(4))
            File(root, ".hidden").writeBytes(byteArrayOf(5))
            File(root, "nested").mkdir()
            val files = PhoneBoxInternalStorageCatalog(root).list()
            assertEquals(listOf("received-song.mp3"), files.map { it.name })
            assertEquals(3L, files.single().sizeBytes)
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun cleanupRemovesOnlyPhoneBoxPartialFilesAndPreservesFinalHiddenAndSymlinkTargets() {
        val root = tempDirectory()
        val outside = File.createTempFile("phonebox-partial-target-", ".bin")
        try {
            File(root, "song.mp3").writeBytes(byteArrayOf(1))
            val abandoned = File(root, ".song.mp3.tx_123.partial").apply { writeBytes(byteArrayOf(2)) }
            val unrelatedHidden = File(root, ".hidden-note").apply { writeBytes(byteArrayOf(3)) }
            val malformed = File(root, ".song.mp3.not-valid!.partial").apply { writeBytes(byteArrayOf(4)) }
            val link = File(root, ".linked.mp3.tx_link.partial")
            val linked = runCatching { Files.createSymbolicLink(link.toPath(), outside.toPath()) }.isSuccess

            val removed = PhoneBoxInternalStorageCatalog(root).cleanupAbandonedPartials()
            assertEquals(1, removed)
            assertFalse(abandoned.exists())
            assertTrue(File(root, "song.mp3").exists())
            assertTrue(unrelatedHidden.exists())
            assertTrue(malformed.exists())
            if (linked) {
                assertTrue(link.exists())
                assertTrue(outside.exists())
            }
        } finally {
            root.deleteRecursively()
            outside.delete()
        }
    }

    @Test
    fun cleanupDoesNotDeleteAnActiveStagingLeaseFromAnotherPanelInstance() {
        val root = tempDirectory()
        try {
            val provider = PhoneBoxInternalDocumentProvider(root)
            val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName("active-song.mp3", "tx_active")!!
            val uri = provider.createDocument(
                PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", stagingName
            )!!
            provider.openOutputStream(uri)!!.use { it.write(byteArrayOf(1, 2, 3)) }

            // A separate catalog represents another panel instance refreshing during the session.
            val refreshedCatalog = PhoneBoxInternalStorageCatalog(root)
            assertEquals(0, refreshedCatalog.cleanupAbandonedPartials())
            assertTrue(File(root, stagingName).exists())

            // Once the owner ends the session, the tracked staging file can be deleted.
            assertTrue(provider.deleteDocument(uri))
            assertFalse(File(root, stagingName).exists())
            assertEquals(0, refreshedCatalog.cleanupAbandonedPartials())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun renameAndDeleteAreLimitedToDirectAppPrivateFiles() {
        val root = tempDirectory()
        try {
            File(root, "received.bin").writeBytes(byteArrayOf(1, 2))
            val catalog = PhoneBoxInternalStorageCatalog(root)
            assertTrue(catalog.rename("received.bin", "renamed.bin"))
            assertTrue(File(root, "renamed.bin").isFile)
            assertTrue(catalog.rename("renamed.bin", "renamed.bin"))
            assertFalse(catalog.rename("renamed.bin", "../outside.bin"))
            assertFalse(catalog.delete("../outside.bin"))
            assertTrue(catalog.delete("renamed.bin"))
            assertFalse(catalog.delete("renamed.bin"))
            assertEquals(0, root.listFiles()!!.size)
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun refusesOverwriteAndNeverListsOrDeletesSymlinkEscape() {
        val root = tempDirectory()
        val outside = File.createTempFile("phonebox-outside-", ".bin")
        try {
            File(root, "source.bin").writeBytes(byteArrayOf(1))
            File(root, "target.bin").writeBytes(byteArrayOf(2))
            val catalog = PhoneBoxInternalStorageCatalog(root)
            assertFalse(catalog.rename("source.bin", "target.bin"))
            val link = File(root, "linked.bin")
            val linked = runCatching { Files.createSymbolicLink(link.toPath(), outside.toPath()) }.isSuccess
            if (linked) {
                assertFalse(catalog.list().any { it.name == "linked.bin" })
                assertFalse(catalog.delete("linked.bin"))
                assertTrue(outside.exists())
            }
            val internalTarget = File(root, "internal-target.bin")
            internalTarget.writeBytes(byteArrayOf(7))
            val internalLink = File(root, "internal-link.bin")
            val internalLinked = runCatching {
                Files.createSymbolicLink(internalLink.toPath(), internalTarget.toPath())
            }.isSuccess
            if (internalLinked) {
                assertFalse(catalog.list().any { it.name == "internal-link.bin" })
                assertFalse(catalog.delete("internal-link.bin"))
                assertTrue(internalTarget.exists())
            }
            assertTrue(File(root, "target.bin").exists())
        } finally {
            root.deleteRecursively()
            outside.delete()
        }
    }

    @Test
    fun appPrivateRootUsesOnlyTheSuppliedFilesDirectory() {
        val files = tempDirectory()
        try {
            assertEquals(File(files, "phonebox").canonicalFile, PhoneBoxInternalStorageCatalog.appPrivateRoot(files))
        } finally {
            files.deleteRecursively()
        }
    }
}
