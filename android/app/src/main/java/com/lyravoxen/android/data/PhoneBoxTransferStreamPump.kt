package com.lyravoxen.android.data

import java.io.IOException
import java.io.InputStream

/** Bounded raw-byte pump. The TLS connection supplies an already authenticated byte stream. */
internal class PhoneBoxTransferStreamPump(
    private val bufferSize: Int = 32 * 1024
) {
    init {
        require(bufferSize in 1..256 * 1024)
    }

    fun receive(
        input: InputStream,
        session: PhoneBoxStagingSession,
        expectedBytes: Long,
        isCancelled: () -> Boolean = { false },
        onProgress: (receivedBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxStagingOutcome {
        if (expectedBytes < 0L) return session.rejectProtocol()
        val buffer = ByteArray(bufferSize)
        var received = 0L
        return try {
            while (received < expectedBytes) {
                if (isCancelled()) return session.cancel()
                val requested = minOf(buffer.size.toLong(), expectedBytes - received).toInt()
                val count = input.read(buffer, 0, requested)
                if (count < 0) return session.rejectIncomplete()
                if (count == 0) throw IOException("PhoneBox stream made no progress")
                session.write(buffer, 0, count)
                received += count
                onProgress(received, expectedBytes)
            }

            // The connection is dedicated to one declared-length transfer. The receiver writes
            // a bounded receipt after integrity verification; it does not wait for peer EOF.
            session.finish()
        } catch (_: Exception) {
            session.failWrite()
        }
    }
}

/**
 * Pulls one bounded transfer from a verified mTLS peer into user-selected SAF staging.
 * A matching receipt is emitted only after the receive outcome is known. The connection is
 * always closed after the receipt attempt.
 */
internal class PhoneBoxTransferReceiver(
    private val exporter: PhoneBoxTransferStagingExporter,
    private val pump: PhoneBoxTransferStreamPump = PhoneBoxTransferStreamPump()
) {
    fun receiveFromPeer(
        connection: PhoneBoxAuthenticatedPeerSession,
        destinationTreeUri: String,
        maxBytes: Long,
        expectedPeerFingerprint: String?,
        userConsented: Boolean,
        isCancelled: () -> Boolean = { false },
        onProgress: (receivedBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxStagingOutcome {
        var transferId: String? = null
        var outcome: PhoneBoxStagingOutcome =
            PhoneBoxStagingOutcome.PeerRejected("INVALID_TRANSFER_MANIFEST")
        try {
            val manifest = PhoneBoxTransferManifestCodec.decode(connection.input, maxBytes)
            transferId = manifest.transferId
            val request = PhoneBoxTransferRequest(
                destinationTreeUri = destinationTreeUri,
                finalName = manifest.fileName,
                transferId = manifest.transferId,
                mimeType = manifest.mimeType,
                expectedBytes = manifest.expectedBytes,
                expectedSha256 = manifest.expectedSha256,
                maxBytes = maxBytes
            )
            outcome = when (val authorization = PhoneBoxTransferAuthorizationPolicy.authorize(
                request,
                connection.authorizationEvidence(expectedPeerFingerprint),
                userConsented
            )) {
                is PhoneBoxTransferAuthorizationResult.Authorized ->
                    receiveAuthorized(connection, authorization.grant, isCancelled, onProgress)
                is PhoneBoxTransferAuthorizationResult.Rejected ->
                    PhoneBoxStagingOutcome.PeerRejected(authorization.reason.name)
            }
        } catch (_: Exception) {
            outcome = if (isCancelled()) {
                PhoneBoxStagingOutcome.PreflightCancelled
            } else {
                PhoneBoxStagingOutcome.PeerRejected("INVALID_TRANSFER_MANIFEST")
            }
        } finally {
            transferId?.let { id ->
                runCatching {
                    PhoneBoxTransferReceiptCodec.encode(
                        receiptFor(id, outcome),
                        connection.output
                    )
                }
            }
            runCatching { connection.close() }
        }
        return outcome
    }

    fun receive(
        connection: PhoneBoxAuthenticatedPeerSession,
        grant: PhoneBoxTransferGrant,
        isCancelled: () -> Boolean = { false },
        onProgress: (receivedBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxStagingOutcome {
        return try {
            receiveAuthorized(connection, grant, isCancelled, onProgress)
        } finally {
            runCatching { connection.close() }
        }
    }

    private fun receiveAuthorized(
        connection: PhoneBoxAuthenticatedPeerSession,
        grant: PhoneBoxTransferGrant,
        isCancelled: () -> Boolean,
        onProgress: (receivedBytes: Long, expectedBytes: Long) -> Unit
    ): PhoneBoxStagingOutcome {
        if (connection.protocol !in listOf("TLSv1.2", "TLSv1.3")) {
            return PhoneBoxStagingOutcome.PeerRejected("UNSUPPORTED_TLS_PROTOCOL")
        }
        if (!connection.peerFingerprint.equals(grant.verifiedPeerFingerprint, ignoreCase = true)) {
            return PhoneBoxStagingOutcome.PeerRejected("PEER_PIN_MISMATCH")
        }
        val session = exporter.beginAuthorized(grant)
        return pump.receive(
            input = connection.input,
            session = session,
            expectedBytes = grant.request.expectedBytes,
            isCancelled = isCancelled,
            onProgress = onProgress
        )
    }

    private fun receiptFor(transferId: String, outcome: PhoneBoxStagingOutcome): PhoneBoxTransferReceipt =
        when (outcome) {
            is PhoneBoxStagingOutcome.Promoted ->
                PhoneBoxTransferReceipt(transferId, accepted = true)
            is PhoneBoxStagingOutcome.PeerRejected ->
                PhoneBoxTransferReceipt(transferId, accepted = false, reason = safeReason(outcome.reason))
            is PhoneBoxStagingOutcome.IntegrityRejected ->
                PhoneBoxTransferReceipt(transferId, false, "INTEGRITY_REJECTED")
            is PhoneBoxStagingOutcome.RenameUnavailable ->
                PhoneBoxTransferReceipt(transferId, false, "PROMOTION_UNAVAILABLE")
            is PhoneBoxStagingOutcome.WriteFailed ->
                PhoneBoxTransferReceipt(transferId, false, "WRITE_FAILED")
            is PhoneBoxStagingOutcome.Incomplete ->
                PhoneBoxTransferReceipt(transferId, false, "INCOMPLETE_PAYLOAD")
            is PhoneBoxStagingOutcome.ProtocolRejected ->
                PhoneBoxTransferReceipt(transferId, false, "PROTOCOL_REJECTED")
            is PhoneBoxStagingOutcome.Cancelled ->
                PhoneBoxTransferReceipt(transferId, false, "CANCELLED")
            PhoneBoxStagingOutcome.PreflightCancelled ->
                PhoneBoxTransferReceipt(transferId, false, "CANCELLED")
        }

    private fun safeReason(value: String): String =
        value.replace(Regex("[^A-Za-z0-9_.-]"), "_")
            .take(96)
            .ifBlank { "PEER_REJECTED" }
}
