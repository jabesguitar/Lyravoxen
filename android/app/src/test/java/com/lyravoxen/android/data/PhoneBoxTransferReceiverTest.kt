package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.IOException
import java.io.OutputStream
import java.io.InputStream
import java.security.MessageDigest

class PhoneBoxTransferReceiverTest {
    private class FakeProvider : PhoneBoxDocumentProvider {
        val output = ByteArrayOutputStream()
        var createdName: String? = null
        var renamedTo: String? = null
        override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String {
            createdName = displayName
            return "content://provider/document/$displayName"
        }
        override fun openOutputStream(documentUri: String): OutputStream = output
        override fun renameDocument(documentUri: String, newDisplayName: String): String? {
            renamedTo = newDisplayName
            return "content://provider/document/$newDisplayName"
        }
    }

    private class FakeSocket(
        private val data: InputStream,
        private val fingerprint: String
    ) : PhoneBoxTlsSocket {
        var closed = false
        val written = ByteArrayOutputStream()
        override fun connect(host: String, port: Int, timeoutMs: Int) = Unit
        override fun setReadTimeout(timeoutMs: Int) = Unit
        override fun supportedProtocols() = listOf("TLSv1.3", "TLSv1.2")
        override fun enableProtocols(protocols: List<String>) = Unit
        override fun startHandshake() = Unit
        override fun negotiatedProtocol() = "TLSv1.3"
        override fun localClientCertificatePresented() = true
        override fun peerCertificateDer() = byteArrayOf(1, 2, 3)
        override fun inputStream(): InputStream = data
        override fun outputStream(): OutputStream = written
        override fun close() { closed = true }
    }

    private val certificate = byteArrayOf(1, 2, 3)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)
    private fun sha(data: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(data).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    private fun grant(data: ByteArray): PhoneBoxTransferGrant {
        val request = PhoneBoxTransferRequest(
            destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
            finalName = "received.bin",
            transferId = "tx_receive",
            mimeType = "application/octet-stream",
            expectedBytes = data.size.toLong(),
            expectedSha256 = sha(data),
            maxBytes = 4096
        )
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            request,
            PhoneBoxTransferPeerEvidence("TLSv1.3", true, certificate, fingerprint),
            true
        )
        return (result as PhoneBoxTransferAuthorizationResult.Authorized).grant
    }

    private fun connection(input: InputStream, peerFingerprint: String = fingerprint): PhoneBoxMutualTlsConnection {
        val socket = FakeSocket(input, peerFingerprint)
        return PhoneBoxMutualTlsConnection(socket, peerFingerprint, "TLSv1.3", certificate)
    }

    @Test fun receivesBoundedStreamVerifiesAndPromotesToSaf() {
        val provider = FakeProvider()
        val data = "streamed PhoneBox payload".toByteArray()
        val progress = mutableListOf<Pair<Long, Long>>()
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider), PhoneBoxTransferStreamPump(5))
            .receive(connection(ByteArrayInputStream(data)), grant(data)) { received, total ->
                progress += received to total
            }
        assertTrue(result is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(data, provider.output.toByteArray())
        assertEquals("received.bin", provider.renamedTo)
        assertEquals(data.size.toLong(), progress.last().first)
    }

    @Test fun earlyEofLeavesPartialStagingWithoutPromotionOrDeletion() {
        val provider = FakeProvider()
        val data = "complete".toByteArray()
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider))
            .receive(connection(ByteArrayInputStream("short".toByteArray())), grant(data))
        assertTrue(result is PhoneBoxStagingOutcome.Incomplete)
        assertNull(provider.renamedTo)
        assertEquals("short", provider.output.toString(Charsets.UTF_8.name()))
    }

    @Test fun declaredLengthBoundsStagedPayloadAndReceiverDoesNotWaitForPeerEof() {
        val provider = FakeProvider()
        val data = "exact".toByteArray()
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider))
            .receive(connection(ByteArrayInputStream("exact-extra".toByteArray())), grant(data))
        assertTrue(result is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(data, provider.output.toByteArray())
        assertEquals("received.bin", provider.renamedTo)
    }

    @Test fun cancellationPreservesStagingDocumentAndNeverPromotes() {
        val provider = FakeProvider()
        val data = "longer payload".toByteArray()
        var checks = 0
        val result = PhoneBoxTransferReceiver(
            PhoneBoxSafStagingExporter(provider),
            PhoneBoxTransferStreamPump(4)
        ).receive(connection(ByteArrayInputStream(data)), grant(data), isCancelled = {
            checks++
            checks >= 2
        })
        assertTrue(result is PhoneBoxStagingOutcome.Cancelled)
        assertNull(provider.renamedTo)
        assertTrue(provider.createdName!!.endsWith(".partial"))
    }

    @Test fun peerMismatchRejectsBeforeCreatingSafStagingDocument() {
        val provider = FakeProvider()
        val data = "no write".toByteArray()
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider))
            .receive(connection(ByteArrayInputStream(data), "0".repeat(64)), grant(data))
        assertTrue(result is PhoneBoxStagingOutcome.PeerRejected)
        assertNull(provider.createdName)
        assertNull(provider.renamedTo)
    }

    @Test fun ioFailureClosesAndLeavesStagingWithoutPromotion() {
        val provider = FakeProvider()
        val data = "payload".toByteArray()
        val broken = object : InputStream() {
            override fun read(): Int = throw IOException("broken stream")
            override fun read(buffer: ByteArray, offset: Int, length: Int): Int = throw IOException("broken stream")
        }
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider))
            .receive(connection(broken), grant(data))
        assertTrue(result is PhoneBoxStagingOutcome.WriteFailed)
        assertNull(provider.renamedTo)
        assertTrue(provider.createdName!!.endsWith(".partial"))
    }

    @Test fun receivesVersionedManifestThenPayloadOnlyAfterConsentAndPinnedPeerCheck() {
        val provider = FakeProvider()
        val payload = "manifest driven PhoneBox payload".toByteArray()
        val manifest = PhoneBoxTransferManifest(
            transferId = "tx_wire_1",
            fileName = "manifest.bin",
            mimeType = "application/octet-stream",
            expectedBytes = payload.size.toLong(),
            expectedSha256 = sha(payload)
        )
        val wire = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(manifest, wire)
        wire.write(payload)

        val socket = FakeSocket(ByteArrayInputStream(wire.toByteArray()), fingerprint)
        val peer = PhoneBoxMutualTlsConnection(socket, fingerprint, "TLSv1.3", certificate)
        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider))
            .receiveFromPeer(
                peer,
                destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
                maxBytes = 4096,
                expectedPeerFingerprint = fingerprint,
                userConsented = true
            )
        assertTrue(result is PhoneBoxStagingOutcome.Promoted)
        assertArrayEquals(payload, provider.output.toByteArray())
        assertEquals("manifest.bin", provider.renamedTo)
        val receipt = PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(socket.written.toByteArray()), "tx_wire_1")
        assertTrue(receipt.accepted)
        assertTrue(socket.closed)
    }

    @Test fun manifestTransferConsentAndFingerprintAreCheckedBeforeCreatingStaging() {
        val payload = "no staging before authorization".toByteArray()
        val manifest = PhoneBoxTransferManifest(
            "tx_wire_2", "blocked.bin", "application/octet-stream",
            payload.size.toLong(), sha(payload)
        )
        val wire = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(manifest, wire)

        val noConsentProvider = FakeProvider()
        val noConsent = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(noConsentProvider))
            .receiveFromPeer(
                connection(ByteArrayInputStream(wire.toByteArray())),
                "content://com.example.documents/tree/primary%3ADownload",
                4096, fingerprint, userConsented = false
            )
        assertEquals(
            PhoneBoxTransferRejection.CONSENT_REQUIRED.name,
            (noConsent as PhoneBoxStagingOutcome.PeerRejected).reason
        )
        assertNull(noConsentProvider.createdName)

        val mismatchProvider = FakeProvider()
        val mismatch = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(mismatchProvider))
            .receiveFromPeer(
                connection(ByteArrayInputStream(wire.toByteArray()), "0".repeat(64)),
                "content://com.example.documents/tree/primary%3ADownload",
                4096, fingerprint, userConsented = true
            )
        assertTrue(mismatch is PhoneBoxStagingOutcome.PeerRejected)
        assertNull(mismatchProvider.createdName)
    }


    @Test fun rejectedManifestAuthorizationReturnsNegativeReceipt() {
        val payload = "requires consent".toByteArray()
        val manifest = PhoneBoxTransferManifest(
            "tx_receipt_reject", "blocked.bin", "application/octet-stream",
            payload.size.toLong(), sha(payload)
        )
        val wire = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(manifest, wire)
        wire.write(payload)
        val provider = FakeProvider()
        val socket = FakeSocket(ByteArrayInputStream(wire.toByteArray()), fingerprint)
        val peer = PhoneBoxMutualTlsConnection(socket, fingerprint, "TLSv1.3", certificate)

        val result = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(provider)).receiveFromPeer(
            peer,
            "content://com.example.documents/tree/primary%3ADownload",
            4096,
            fingerprint,
            userConsented = false
        )
        assertEquals(
            PhoneBoxTransferRejection.CONSENT_REQUIRED.name,
            (result as PhoneBoxStagingOutcome.PeerRejected).reason
        )
        assertNull(provider.createdName)
        val receipt = PhoneBoxTransferReceiptCodec.decode(
            ByteArrayInputStream(socket.written.toByteArray()),
            "tx_receipt_reject"
        )
        assertFalse(receipt.accepted)
        assertEquals(PhoneBoxTransferRejection.CONSENT_REQUIRED.name, receipt.reason)
        assertTrue(socket.closed)
    }

}
