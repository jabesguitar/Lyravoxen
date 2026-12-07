package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.InputStream
import java.io.OutputStream
import java.security.MessageDigest

class PhoneBoxTransferSenderTest {
    private val certificate = byteArrayOf(9, 8, 7, 6)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)
    private val endpoint = PhoneBoxPeerEndpoint("192.168.1.20", 45678)

    private class FakeSession(
        override val peerFingerprint: String,
        override val protocol: String,
        override val input: InputStream
    ) : PhoneBoxAuthenticatedPeerSession {
        override val output = ByteArrayOutputStream()
        var closed = false
        override fun authorizationEvidence(expectedFingerprint: String?) =
            PhoneBoxTransferPeerEvidence(protocol, true, byteArrayOf(9, 8, 7, 6), expectedFingerprint)
        override fun close() { closed = true }
    }

    private class FakeConnector(private val session: FakeSession) : PhoneBoxPeerConnector {
        var calls = 0
        override fun connect(
            endpoint: PhoneBoxPeerEndpoint,
            expectedPeerFingerprint: String?,
            userConsented: Boolean
        ): PhoneBoxAuthenticatedPeerSession {
            calls++
            return session
        }
    }

    private fun sha(bytes: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    private fun manifest(bytes: ByteArray, id: String = "tx_sender_1") = PhoneBoxTransferManifest(
        transferId = id,
        fileName = "sent.bin",
        mimeType = "application/octet-stream",
        expectedBytes = bytes.size.toLong(),
        expectedSha256 = sha(bytes)
    )

    private fun source(bytes: ByteArray): File =
        File.createTempFile("phonebox-sender-", ".bin").apply { writeBytes(bytes); deleteOnExit() }

    private fun receipt(transferId: String, accepted: Boolean, reason: String = ""): ByteArray =
        ByteArrayOutputStream().also {
            PhoneBoxTransferReceiptCodec.encode(PhoneBoxTransferReceipt(transferId, accepted, reason), it)
        }.toByteArray()

    @Test fun sendsManifestAndPayloadAndRequiresMatchingAcceptedReceipt() {
        val payload = "PhoneBox sender payload".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(receipt("tx_sender_1", true)))
        val connector = FakeConnector(session)
        val progress = mutableListOf<Pair<Long, Long>>()
        val outcome = PhoneBoxTransferSender(connector, bufferSize = 5).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 4096,
            onProgress = { sent, total -> progress += sent to total }
        )
        assertEquals(PhoneBoxTransferSendOutcome.Delivered(payload.size.toLong(), "TLSv1.3"), outcome)
        assertTrue(session.closed)
        assertEquals(payload.size.toLong(), progress.last().first)
        val wire = ByteArrayInputStream(session.output.toByteArray())
        assertEquals(manifest(payload), PhoneBoxTransferManifestCodec.decode(wire, 4096))
        assertArrayEquals(payload, wire.readBytes())
    }

    @Test fun reportsReceiverRejectionInsteadOfClaimingDelivery() {
        val payload = "rejected".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.2", ByteArrayInputStream(receipt("tx_sender_1", false, "INTEGRITY_REJECTED")))
        val outcome = PhoneBoxTransferSender(FakeConnector(session)).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 4096
        )
        assertEquals(PhoneBoxTransferSendOutcome.Rejected("INTEGRITY_REJECTED"), outcome)
        assertTrue(session.closed)
    }

    @Test fun refusesOversizedAndWrongLengthSourceBeforeConnecting() {
        val payload = "length".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(receipt("tx_sender_1", true)))
        val connector = FakeConnector(session)
        val tooLarge = PhoneBoxTransferSender(connector).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 2
        )
        assertEquals(PhoneBoxTransferSendOutcome.Rejected("TRANSFER_SIZE_LIMIT"), tooLarge)
        val wrongLength = PhoneBoxTransferSender(connector).send(
            endpoint, fingerprint, true, manifest(payload).copy(expectedBytes = 1), source(payload), 4096
        )
        assertTrue(wrongLength is PhoneBoxTransferSendOutcome.SourceLengthMismatch)
        assertEquals(0, connector.calls)
    }

    @Test fun refusesIncorrectSourceHashBeforeConnecting() {
        val payload = "hash mismatch".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(receipt("tx_sender_1", true)))
        val connector = FakeConnector(session)
        val invalid = manifest(payload).copy(expectedSha256 = "0".repeat(64))
        val outcome = PhoneBoxTransferSender(connector).send(
            endpoint, fingerprint, true, invalid, source(payload), 4096
        )
        assertTrue(outcome is PhoneBoxTransferSendOutcome.IntegrityMismatch)
        assertEquals(0, connector.calls)
    }

    @Test fun cancellationClosesPeerAndDoesNotReportDelivery() {
        val payload = "cancel this".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(receipt("tx_sender_1", true)))
        val outcome = PhoneBoxTransferSender(FakeConnector(session), bufferSize = 2).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 4096,
            isCancelled = { true }
        )
        assertEquals(PhoneBoxTransferSendOutcome.Cancelled(0), outcome)
        assertTrue(session.closed)
    }

    @Test fun rejectsUntrustedPeerAndMissingConsentBeforeWritingPayload() {
        val payload = "do not send".toByteArray()
        val session = FakeSession("0".repeat(64), "TLSv1.3", ByteArrayInputStream(receipt("tx_sender_1", true)))
        val connector = FakeConnector(session)
        val mismatch = PhoneBoxTransferSender(connector).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 4096
        )
        assertEquals(PhoneBoxTransferSendOutcome.Rejected("PEER_PIN_MISMATCH"), mismatch)
        assertTrue(session.output.size() == 0)
        val noConsent = PhoneBoxTransferSender(connector).send(
            endpoint, fingerprint, false, manifest(payload), source(payload), 4096
        )
        assertEquals(PhoneBoxTransferSendOutcome.Rejected("CONSENT_REQUIRED"), noConsent)
        assertEquals(1, connector.calls)
    }

    @Test fun rejectsReceiptForAnotherTransferId() {
        val payload = "wrong receipt".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(receipt("tx_other", true)))
        val outcome = PhoneBoxTransferSender(FakeConnector(session)).send(
            endpoint, fingerprint, true, manifest(payload), source(payload), 4096
        )
        assertTrue(outcome is PhoneBoxTransferSendOutcome.Failed)
        assertTrue(session.closed)
    }
    private class TrackingInput(bytes: ByteArray) : ByteArrayInputStream(bytes) {
        var wasClosed = false
        override fun close() {
            wasClosed = true
            super.close()
        }
    }

    private fun receiptForManifest(
        sessionRef: () -> FakeSession,
        accepted: Boolean
    ): InputStream = object : InputStream() {
        private var delegate: ByteArrayInputStream? = null
        private fun stream(): ByteArrayInputStream {
            if (delegate == null) {
                val wire = ByteArrayInputStream(sessionRef().output.toByteArray())
                val sentManifest = PhoneBoxTransferManifestCodec.decode(wire, 4096)
                delegate = ByteArrayInputStream(receipt(sentManifest.transferId, accepted,
                    if (accepted) "" else "INTEGRITY_REJECTED"))
            }
            return delegate!!
        }
        override fun read(): Int = stream().read()
        override fun read(buffer: ByteArray, offset: Int, length: Int): Int =
            stream().read(buffer, offset, length)
    }

    private fun tempDirectory(): File =
        File.createTempFile("phonebox-send-coordinator-", ".dir").apply {
            delete()
            mkdirs()
        }

    @Test fun coordinatesSafStagingPinnedSendAndPrivateCacheCleanup() {
        val payload = "SAF source to pinned PhoneBox peer".toByteArray()
        lateinit var session: FakeSession
        val receiptStream = receiptForManifest({ session }, accepted = true)
        session = FakeSession(fingerprint, "TLSv1.3", receiptStream)
        val connector = FakeConnector(session)
        val directory = tempDirectory()
        val input = TrackingInput(payload)
        val phases = mutableListOf<PhoneBoxTransferSendPhase>()
        val outcome = PhoneBoxTransferSendCoordinator(
            PhoneBoxTransferSourceStager(directory, bufferSize = 3),
            PhoneBoxTransferSender(connector, bufferSize = 5)
        ).sendFromSaf(
            source = input,
            endpoint = endpoint,
            expectedPeerFingerprint = fingerprint,
            userConsented = true,
            displayName = "shared.bin",
            mimeType = "application/octet-stream",
            maxBytes = 4096,
            onProgress = { phases += it.phase }
        )

        assertTrue(outcome is PhoneBoxTransferSendOutcome.Delivered)
        assertTrue(input.wasClosed)
        assertTrue(session.closed)
        assertEquals(1, connector.calls)
        assertEquals(listOf(PhoneBoxTransferSendPhase.STAGING, PhoneBoxTransferSendPhase.SENDING), phases.distinct())
        assertTrue("Temporary private source copy must be removed after sender completes",
            directory.listFiles().isNullOrEmpty())
        val wire = ByteArrayInputStream(session.output.toByteArray())
        val sentManifest = PhoneBoxTransferManifestCodec.decode(wire, 4096)
        assertEquals("shared.bin", sentManifest.fileName)
        assertArrayEquals(payload, wire.readBytes())
        directory.delete()
    }

    @Test fun refusesMissingConsentBeforeReadingSafSourceOrConnecting() {
        val payload = "consent required".toByteArray()
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(ByteArray(0)))
        val connector = FakeConnector(session)
        val directory = tempDirectory()
        val input = TrackingInput(payload)
        val outcome = PhoneBoxTransferSendCoordinator(
            PhoneBoxTransferSourceStager(directory),
            PhoneBoxTransferSender(connector)
        ).sendFromSaf(
            input, endpoint, fingerprint, userConsented = false,
            displayName = "private.bin", mimeType = "application/octet-stream", maxBytes = 4096
        )

        assertEquals(PhoneBoxTransferSendOutcome.Rejected("CONSENT_REQUIRED"), outcome)
        assertTrue("Rejected SAF stream must be closed", input.wasClosed)
        assertEquals(0, connector.calls)
        assertTrue(directory.listFiles().isNullOrEmpty())
        directory.delete()
    }

    @Test fun cancellationDuringSafStagingLeavesNoPrivateOrNetworkArtifacts() {
        val session = FakeSession(fingerprint, "TLSv1.3", ByteArrayInputStream(ByteArray(0)))
        val connector = FakeConnector(session)
        val directory = tempDirectory()
        val input = TrackingInput("cancel before copy".toByteArray())
        val outcome = PhoneBoxTransferSendCoordinator(
            PhoneBoxTransferSourceStager(directory, bufferSize = 2),
            PhoneBoxTransferSender(connector)
        ).sendFromSaf(
            input, endpoint, fingerprint, userConsented = true,
            displayName = "cancel.bin", mimeType = "application/octet-stream", maxBytes = 4096,
            isCancelled = { true }
        )

        assertEquals(PhoneBoxTransferSendOutcome.Cancelled(0L), outcome)
        assertTrue(input.wasClosed)
        assertEquals(0, connector.calls)
        assertTrue(directory.listFiles().isNullOrEmpty())
        directory.delete()
    }

}
