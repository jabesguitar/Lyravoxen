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

            // The connection is dedicated to one declared-length transfer and is closed
            // by the receiver after this method. Do not block waiting for peer EOF.
            session.finish()
        } catch (_: Exception) {
            session.failWrite()
        }
    }
}

/**
 * Pulls one bounded transfer from a verified mTLS peer into user-selected SAF staging.
 * The peer pin must match the grant; the connection is always closed when the receive ends.
 */
internal class PhoneBoxTransferReceiver(
    private val exporter: PhoneBoxSafStagingExporter,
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
        return try {
            val manifest = PhoneBoxTransferManifestCodec.decode(connection.input, maxBytes)
            val request = PhoneBoxTransferRequest(
                destinationTreeUri = destinationTreeUri,
                finalName = manifest.fileName,
                transferId = manifest.transferId,
                mimeType = manifest.mimeType,
                expectedBytes = manifest.expectedBytes,
                expectedSha256 = manifest.expectedSha256,
                maxBytes = maxBytes
            )
            when (val authorization = PhoneBoxTransferAuthorizationPolicy.authorize(
                request,
                connection.authorizationEvidence(expectedPeerFingerprint),
                userConsented
            )) {
                is PhoneBoxTransferAuthorizationResult.Authorized ->
                    receive(connection, authorization.grant, isCancelled, onProgress)
                is PhoneBoxTransferAuthorizationResult.Rejected ->
                    PhoneBoxStagingOutcome.PeerRejected(authorization.reason.name)
            }
        } catch (_: Exception) {
            PhoneBoxStagingOutcome.PeerRejected("INVALID_TRANSFER_MANIFEST")
        } finally {
            runCatching { connection.close() }
        }
    }

    fun receive(
        connection: PhoneBoxAuthenticatedPeerSession,
        grant: PhoneBoxTransferGrant,
        isCancelled: () -> Boolean = { false },
        onProgress: (receivedBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxStagingOutcome {
        return try {
            if (connection.protocol !in listOf("TLSv1.2", "TLSv1.3")) {
                return PhoneBoxStagingOutcome.PeerRejected("Unsupported TLS protocol")
            }
            if (!connection.peerFingerprint.equals(grant.verifiedPeerFingerprint, ignoreCase = true)) {
                return PhoneBoxStagingOutcome.PeerRejected("Connected peer does not match the authorized transfer grant")
            }
            val session = exporter.beginAuthorized(grant)
            pump.receive(
                input = connection.input,
                session = session,
                expectedBytes = grant.request.expectedBytes,
                isCancelled = isCancelled,
                onProgress = onProgress
            )
        } finally {
            runCatching { connection.close() }
        }
    }
}
