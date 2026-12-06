package com.lyravoxen.android.data

import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.InputStream
import java.io.OutputStream
import java.security.MessageDigest
import org.junit.Assert.*
import org.junit.Test

class PhoneBoxInternalStagingExporterTest {
    private val certificate = byteArrayOf(1, 2, 3, 4)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)

    private fun tempDirectory(): File =
        File.createTempFile("phonebox-internal-test-", ".dir").apply {
            assertTrue(delete())
            assertTrue(mkdir())
        }

    private fun sha(bytes: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(bytes)
            .joinToString("") { "%02x".format(it.toInt() and 0xff) }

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
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            request,
            PhoneBoxTransferPeerEvidence("TLSv1.3", true, certificate, fingerprint),
            true
        )
        return (result as PhoneBoxTransferAuthorizationResult.Authorized).grant
    }

    private class FakeSocket(
        private val data: InputStream,
        private val certificate: ByteArray
    ) : PhoneBoxTlsSocket {
        var closed = false
        override fun connect(host: String, port: Int, timeoutMs: Int) = Unit
        override fun setReadTimeout(timeoutMs: Int) = Unit
        override fun supportedProtocols() = listOf("TLSv1.3", "TLSv1.2")
        override fun enableProtocols(protocols: List<String>) = Unit
        override fun startHandshake() = Unit
        override fun negotiatedProtocol() = "TLSv1.3"
        override fun localClientCertificatePresented() = true
        override fun peerCertificateDer() = certificate
        override fun inputStream(): InputStream = data
        override fun outputStream(): OutputStream = ByteArrayOutputStream()
        override fun close() { closed = true }
    }

    private fun connection(input: InputStream): Pair<PhoneBoxMutualTlsConnection, FakeSocket> {
        val socket = FakeSocket(input, certificate)
        return PhoneBoxMutualTlsConnection(socket, fingerprint, "TLSv1.3", certificate) to socket
    }

    @Test
    fun internalProviderCreatesWritesAndPromotesOnlyInsidePrivateRoot() {
        val root = tempDirectory()
        val provider = PhoneBoxInternalDocumentProvider(root)
        val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName("received.bin", "tx_internal_1")!!
        val stagingUri = provider.createDocument(
            PhoneBoxTransferDestination.INTERNAL_URI,
            "application/octet-stream",
            stagingName
        )!!
        val output = provider.openOutputStream(stagingUri)!!
        val payload = "private internal PhoneBox".toByteArray()
        output.write(payload)
        output.close()

        assertNull("A staging stream must be single-open", provider.openOutputStream(stagingUri))
        val finalUri = provider.renameDocument(stagingUri, "received.bin")!!
        assertArrayEquals(payload, File(root, "received.bin").readBytes())
        assertTrue(finalUri.startsWith(root.canonicalFile.toURI().toString()))
        assertNull(provider.renameDocument(finalUri, "another.bin"))
        root.deleteRecursively()
    }

    @Test
    fun internalProviderRejectsTraversalOutsideUrisAndUnsafeNames() {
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

    @Test
    fun internalExporterPromotesOnlyAfterExpectedHashAndHonorsQuota() {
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

    @Test
    fun internalExporterRejectsHashMismatchWithoutPromotingOrOverwriting() {
        val root = tempDirectory()
        val payload = "verified data".toByteArray()
        val wrong = grant(payload).request.copy(expectedSha256 = "0".repeat(64))
        val exporter = PhoneBoxInternalStagingExporter(root) { 4096L }
        val session = exporter.beginAuthorized(PhoneBoxTransferGrant(wrong, fingerprint))
        session.write(payload)
        assertTrue(session.finish() is PhoneBoxStagingOutcome.IntegrityRejected)
        assertFalse(File(root, "received.bin").exists())
        assertEquals(1, root.listFiles()!!.size)
        root.deleteRecursively()
    }

    @Test
    fun authorizationAcceptsOnlyExactInternalDestinationMarker() {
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

    @Test
    fun receiverStoresAuthenticatedPeerFileInTheSameDirectoryThePhoneBoxBrowserLists() {
        val root = tempDirectory()
        val payload = "receiver internal storage".toByteArray()
        val manifest = PhoneBoxTransferManifest(
            "tx_internal_receive", "from-peer.bin", "application/octet-stream",
            payload.size.toLong(), sha(payload)
        )
        val wire = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(manifest, wire)
        wire.write(payload)
        val (connection, socket) = connection(ByteArrayInputStream(wire.toByteArray()))
        val exporter = PhoneBoxInternalStagingExporter(
            root,
            PhoneBoxInternalDocumentProvider(root)
        ) { 4096L }

        val outcome = PhoneBoxTransferReceiver(exporter).receiveFromPeer(
            connection,
            PhoneBoxTransferDestination.INTERNAL_URI,
            maxBytes = 4096,
            expectedPeerFingerprint = fingerprint,
            userConsented = true
        )

        assertTrue(outcome is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(payload, File(root, "from-peer.bin").readBytes())
        val browserFiles = PhoneBoxInternalStorageCatalog(root).list()
        assertEquals(listOf("from-peer.bin"), browserFiles.map { it.name })
        assertTrue(socket.closed)
        root.deleteRecursively()
    }

    @Test
    fun liteQuotaPreservesReserveAndCapsInternalImports() {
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
