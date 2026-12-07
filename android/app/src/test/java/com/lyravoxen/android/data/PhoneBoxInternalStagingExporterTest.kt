package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.InputStream
import java.io.IOException
import java.io.OutputStream
import java.security.MessageDigest

class PhoneBoxInternalStagingExporterTest {
    private val certificate = byteArrayOf(1, 2, 3, 4)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)

    private fun tempDirectory(): File =
        File.createTempFile("phonebox-internal-test-", ".dir").apply {
            assertTrue(delete())
            assertTrue(mkdir())
        }

    private fun sha(bytes: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    private fun grant(
        bytes: ByteArray,
        transferId: String = "tx_internal_1",
        fileName: String = "received.bin"
    ): PhoneBoxTransferGrant {
        val request = PhoneBoxTransferRequest(
            destinationTreeUri = PhoneBoxTransferDestination.INTERNAL_URI,
            finalName = fileName,
            transferId = transferId,
            mimeType = "application/octet-stream",
            expectedBytes = bytes.size.toLong(),
            expectedSha256 = sha(bytes),
            maxBytes = 4096
        )
        return PhoneBoxTransferGrant(request, fingerprint)
    }

    private class FakePeer(
        override val input: InputStream,
        override val peerFingerprint: String,
        override val output: OutputStream = ByteArrayOutputStream()
    ) : PhoneBoxAuthenticatedPeerSession {
        override val protocol = "TLSv1.3"
        var closed = false
        override fun authorizationEvidence(expectedFingerprint: String?) =
            PhoneBoxTransferPeerEvidence(protocol, true, byteArrayOf(1, 2, 3, 4), expectedFingerprint)
        override fun close() { closed = true }
    }

    @Test fun internalProviderCreatesWritesAndPromotesOnlyInsidePrivateRoot() {
        val root = tempDirectory()
        val provider = PhoneBoxInternalDocumentProvider(root)
        val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName("received.bin", "tx_internal_1")!!
        val stagingUri = provider.createDocument(
            PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", stagingName
        )!!
        val output = provider.openOutputStream(stagingUri)!!
        val payload = "private internal PhoneBox".toByteArray()
        output.write(payload)
        output.close()
        assertNull(provider.openOutputStream(stagingUri))
        val finalUri = provider.renameDocument(stagingUri, "received.bin")!!
        assertArrayEquals(payload, File(root, "received.bin").readBytes())
        assertTrue(finalUri.startsWith(root.canonicalFile.toURI().toString()))
        assertNull(provider.renameDocument(finalUri, "another.bin"))
        assertFalse(provider.deleteDocument(finalUri))
        assertTrue(File(root, "received.bin").exists())
        root.deleteRecursively()
    }

    @Test fun internalProviderRejectsTraversalOutsideUrisAndUnsafeNames() {
        val root = tempDirectory()
        val provider = PhoneBoxInternalDocumentProvider(root)
        assertNull(provider.createDocument(
            PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", "../escape.bin"
        ))
        assertNull(provider.createDocument(
            PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", "sub/escape.bin"
        ))
        assertNull(provider.createDocument(
            "file:///tmp", "application/octet-stream", "escape.bin"
        ))
        assertNull(provider.openOutputStream(File(root.parentFile, "outside.bin").toURI().toString()))
        assertNull(provider.renameDocument(File(root.parentFile, "outside.bin").toURI().toString(), "inside.bin"))
        assertEquals(0, root.listFiles()!!.size)
        root.deleteRecursively()
    }

    @Test fun internalExporterPromotesOnlyAfterExpectedHashAndHonorsQuota() {
        val root = tempDirectory()
        val payload = "internal staging payload".toByteArray()
        val provider = PhoneBoxInternalDocumentProvider(root)
        val exporter = PhoneBoxInternalStagingExporter(root, provider) { 4096L }
        val session = exporter.beginAuthorized(grant(payload))
        session.write(payload)
        val outcome = session.finish()
        assertTrue(outcome is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(payload, File(root, "received.bin").readBytes())

        val noSpaceRoot = tempDirectory()
        val noSpaceProvider = PhoneBoxInternalDocumentProvider(noSpaceRoot)
        val noSpaceExporter = PhoneBoxInternalStagingExporter(noSpaceRoot, noSpaceProvider) { 1L }
        assertThrows(IllegalArgumentException::class.java) {
            noSpaceExporter.beginAuthorized(grant(payload, transferId = "tx_no_space", fileName = "no-space.bin"))
        }
        assertEquals(0, noSpaceRoot.listFiles()!!.size)
        root.deleteRecursively()
        noSpaceRoot.deleteRecursively()
    }

    @Test fun internalProviderRefusesDeletionIfTrackedPathWasReplacedBySymlink() {
        val root = tempDirectory()
        val outside = File.createTempFile("phonebox-replaced-target-", ".bin")
        try {
            val provider = PhoneBoxInternalDocumentProvider(root)
            val name = PhoneBoxTransferIntegrityVerifier.stagingName("song.mp3", "tx_symlink")!!
            val uri = provider.createDocument(
                PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", name
            )!!
            provider.openOutputStream(uri)!!.close()
            val stagedFile = File(root, name)
            assertTrue(stagedFile.delete())
            val linked = runCatching { java.nio.file.Files.createSymbolicLink(stagedFile.toPath(), outside.toPath()) }.isSuccess
            if (linked) {
                assertFalse(provider.deleteDocument(uri))
                assertTrue(outside.exists())
            }
        } finally {
            root.deleteRecursively()
            outside.delete()
        }
    }

    @Test fun internalProviderDeletesOnlyItsTrackedStagingUri() {
        val root = tempDirectory()
        val outside = File.createTempFile("phonebox-delete-outside-", ".bin")
        try {
            val provider = PhoneBoxInternalDocumentProvider(root)
            val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName("received.bin", "tx_delete")!!
            val uri = provider.createDocument(
                PhoneBoxTransferDestination.INTERNAL_URI, "application/octet-stream", stagingName
            )!!
            provider.openOutputStream(uri)!!.use { it.write(byteArrayOf(1, 2, 3)) }
            assertFalse(provider.deleteDocument(outside.toURI().toString()))
            assertTrue(provider.deleteDocument(uri))
            assertFalse(File(root, stagingName).exists())
            assertTrue(outside.exists())
        } finally {
            root.deleteRecursively()
            outside.delete()
        }
    }

    @Test fun internalSessionsCleanPartialFilesOnAbortButPreservePromotedFiles() {
        val payload = "clean only failed internal staging".toByteArray()

        fun staged(root: File, id: String, expected: ByteArray = payload): Pair<PhoneBoxStagingSession, String> {
            val provider = PhoneBoxInternalDocumentProvider(root)
            val session = PhoneBoxInternalStagingExporter(root, provider) { 4096L }
                .beginAuthorized(grant(expected, transferId = id, fileName = "$id.bin"))
            val partial = PhoneBoxTransferIntegrityVerifier.stagingName("$id.bin", id)!!
            return session to partial
        }

        val cancelRoot = tempDirectory()
        val (cancelSession, cancelName) = staged(cancelRoot, "tx_cancel")
        cancelSession.write(payload)
        assertTrue(cancelSession.cancel() is PhoneBoxStagingOutcome.Cancelled)
        assertFalse(File(cancelRoot, cancelName).exists())

        val incompleteRoot = tempDirectory()
        val (incompleteSession, incompleteName) = staged(incompleteRoot, "tx_incomplete")
        incompleteSession.write(payload.copyOf(3))
        assertTrue(incompleteSession.rejectIncomplete() is PhoneBoxStagingOutcome.Incomplete)
        assertFalse(File(incompleteRoot, incompleteName).exists())

        val integrityRoot = tempDirectory()
        val provider = PhoneBoxInternalDocumentProvider(integrityRoot)
        val wrongExpected = "expected other bytes".toByteArray()
        val wrongGrant = grant(wrongExpected, transferId = "tx_integrity", fileName = "integrity.bin")
        val integritySession = PhoneBoxInternalStagingExporter(integrityRoot, provider) { 4096L }
            .beginAuthorized(wrongGrant)
        val integrityName = PhoneBoxTransferIntegrityVerifier.stagingName("integrity.bin", "tx_integrity")!!
        integritySession.write("different payload!!".toByteArray().copyOf(wrongExpected.size))
        assertTrue(integritySession.finish() is PhoneBoxStagingOutcome.IntegrityRejected)
        assertFalse(File(integrityRoot, integrityName).exists())

        val closeRoot = tempDirectory()
        val (closeSession, closeName) = staged(closeRoot, "tx_abandoned")
        closeSession.write(payload.copyOf(4))
        closeSession.close()
        assertFalse(File(closeRoot, closeName).exists())

        val renameRoot = tempDirectory()
        File(renameRoot, "tx_rename.bin").writeBytes(byteArrayOf(9))
        val (renameSession, renameName) = staged(renameRoot, "tx_rename")
        renameSession.write(payload)
        assertTrue(renameSession.finish() is PhoneBoxStagingOutcome.RenameUnavailable)
        assertFalse(File(renameRoot, renameName).exists())
        assertArrayEquals(byteArrayOf(9), File(renameRoot, "tx_rename.bin").readBytes())

        listOf(cancelRoot, incompleteRoot, integrityRoot, closeRoot, renameRoot).forEach { it.deleteRecursively() }
    }

    @Test fun internalExporterDeletesCreatedPartialIfOutputStreamCannotBeOpened() {
        val payload = "cannot open".toByteArray()
        class CannotOpenProvider : PhoneBoxDocumentProvider {
            var deleted = false
            override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String) =
                "internal-staging://created/$displayName"
            override fun openOutputStream(documentUri: String): OutputStream? = null
            override fun renameDocument(documentUri: String, newDisplayName: String): String? = null
            override fun deleteDocument(documentUri: String): Boolean {
                deleted = documentUri.startsWith("internal-staging://created/")
                return deleted
            }
        }
        val provider = CannotOpenProvider()
        val root = tempDirectory()
        try {
            assertThrows(IllegalStateException::class.java) {
                PhoneBoxInternalStagingExporter(root, provider) { 4096L }.beginAuthorized(grant(payload))
            }
            assertTrue(provider.deleted)
        } finally {
            root.deleteRecursively()
        }
    }

    @Test fun sessionDeletesInternalStagingWhenOutputWriteThrows() {
        val payload = "write failure".toByteArray()
        class TrackingProvider : PhoneBoxDocumentProvider {
            var deleted = false
            override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String) = "internal://staging"
            override fun openOutputStream(documentUri: String): OutputStream? = null
            override fun renameDocument(documentUri: String, newDisplayName: String): String? = null
            override fun deleteDocument(documentUri: String): Boolean { deleted = true; return true }
        }
        val provider = TrackingProvider()
        val session = PhoneBoxStagingSession(
            provider,
            "internal://staging",
            "write.bin",
            object : OutputStream() {
                override fun write(value: Int) { throw IOException("simulated internal write failure") }
                override fun write(buffer: ByteArray, offset: Int, length: Int) { throw IOException("simulated internal write failure") }
            },
            PhoneBoxTransferIntegrityVerifier(payload.size.toLong(), sha(payload), 4096),
            cleanupOnAbort = true
        )
        assertThrows(IOException::class.java) { session.write(payload) }
        assertTrue(provider.deleted)
    }

    @Test fun internalAbortPathsCleanOnlyTheCurrentPartialDocument() {
        val payload = "abort-path cleanup".toByteArray()

        val writeRoot = tempDirectory()
        val writeProvider = PhoneBoxInternalDocumentProvider(writeRoot)
        val writeSession = PhoneBoxInternalStagingExporter(writeRoot, writeProvider) { 4096L }
            .beginAuthorized(grant(payload, transferId = "tx_write_fail", fileName = "write-fail.bin"))
        val writePartial = PhoneBoxTransferIntegrityVerifier.stagingName("write-fail.bin", "tx_write_fail")!!
        writeSession.write(payload.copyOf(2))
        assertTrue(writeSession.failWrite() is PhoneBoxStagingOutcome.WriteFailed)
        assertFalse(File(writeRoot, writePartial).exists())

        val protocolRoot = tempDirectory()
        val protocolProvider = PhoneBoxInternalDocumentProvider(protocolRoot)
        val protocolSession = PhoneBoxInternalStagingExporter(protocolRoot, protocolProvider) { 4096L }
            .beginAuthorized(grant(payload, transferId = "tx_protocol", fileName = "protocol.bin"))
        val protocolPartial = PhoneBoxTransferIntegrityVerifier.stagingName("protocol.bin", "tx_protocol")!!
        protocolSession.write(payload.copyOf(2))
        assertTrue(protocolSession.rejectProtocol() is PhoneBoxStagingOutcome.ProtocolRejected)
        assertFalse(File(protocolRoot, protocolPartial).exists())

        listOf(writeRoot, protocolRoot).forEach { it.deleteRecursively() }
    }

    @Test fun authorizationAcceptsOnlyExactInternalDestinationMarker() {
        val payload = "authorize internal".toByteArray()
        val request = grant(payload).request
        val peer = PhoneBoxTransferPeerEvidence("TLSv1.3", true, certificate, fingerprint)
        assertTrue(
            PhoneBoxTransferAuthorizationPolicy.authorize(request, peer, true) is
                PhoneBoxTransferAuthorizationResult.Authorized
        )
        val unsafe = request.copy(destinationTreeUri = "file:///data/user/0/other/files")
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(unsafe, peer, true)
        assertEquals(
            PhoneBoxTransferRejection.SAF_TREE_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun receiverCanPromoteIntoPhoneBoxLiteInternalStorageAndReturnsReceipt() {
        val root = tempDirectory()
        val payload = "receiver internal storage".toByteArray()
        val manifest = PhoneBoxTransferManifest(
            "tx_internal_receive", "from-peer.bin", "application/octet-stream",
            payload.size.toLong(), sha(payload)
        )
        val wire = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(manifest, wire)
        wire.write(payload)
        val peerOutput = ByteArrayOutputStream()
        val peer = FakePeer(ByteArrayInputStream(wire.toByteArray()), fingerprint, peerOutput)
        val exporter = PhoneBoxInternalStagingExporter(
            root,
            PhoneBoxInternalDocumentProvider(root)
        ) { 4096L }

        val outcome = PhoneBoxTransferReceiver(exporter).receiveFromPeer(
            peer,
            PhoneBoxTransferDestination.INTERNAL_URI,
            maxBytes = 4096,
            expectedPeerFingerprint = fingerprint,
            userConsented = true
        )
        assertTrue(outcome is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(payload, File(root, "from-peer.bin").readBytes())
        val receipt = PhoneBoxTransferReceiptCodec.decode(
            ByteArrayInputStream(peerOutput.toByteArray()),
            "tx_internal_receive"
        )
        assertTrue(receipt.accepted)
        assertTrue(peer.closed)
        root.deleteRecursively()
    }

    @Test fun liteQuotaPreservesReserveAndCapsInternalImports() {
        val full = PhoneBoxInternalStorageQuotaPolicy.recommendedBytes(
            totalBytes = 4L * 1024L * 1024L * 1024L,
            availableBytes = 4L * 1024L * 1024L * 1024L
        )
        assertEquals(512L * PhoneBoxInternalStorageQuotaPolicy.MIB, full)
        val low = PhoneBoxInternalStorageQuotaPolicy.recommendedBytes(
            totalBytes = 4L * 1024L * 1024L * 1024L,
            availableBytes = 256L * PhoneBoxInternalStorageQuotaPolicy.MIB
        )
        assertEquals(0L, low)
    }
}
