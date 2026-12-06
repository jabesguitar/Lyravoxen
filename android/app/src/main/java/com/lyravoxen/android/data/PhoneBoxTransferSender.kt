package com.lyravoxen.android.data

import java.io.IOException
import java.io.InputStream
import java.security.MessageDigest

internal sealed class PhoneBoxTransferSendOutcome {
    data class Delivered(val bytesSent: Long, val protocol: String) : PhoneBoxTransferSendOutcome()
    data class Rejected(val reason: String) : PhoneBoxTransferSendOutcome()
    data class SourceIncomplete(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class SourceTooLong(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class IntegrityMismatch(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class Cancelled(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class Failed(val reason: String) : PhoneBoxTransferSendOutcome()
}

/**
 * Sends one bounded manifest + payload over an already pinned mutual-TLS client connection.
 * "Delivered" requires a matching receiver receipt; writing bytes to the socket alone is not success.
 * The caller owns the source stream. The peer session is always closed by this sender.
 */
internal class PhoneBoxTransferSender(
    private val connector: PhoneBoxPeerConnector,
    private val bufferSize: Int = 32 * 1024
) {
    init {
        require(bufferSize in 1..256 * 1024)
    }

    fun send(
        endpoint: PhoneBoxPeerEndpoint,
        expectedPeerFingerprint: String?,
        userConsented: Boolean,
        manifest: PhoneBoxTransferManifest,
        source: InputStream,
        maxBytes: Long,
        isCancelled: () -> Boolean = { false },
        onProgress: (sentBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxTransferSendOutcome {
        if (!userConsented) return PhoneBoxTransferSendOutcome.Rejected("CONSENT_REQUIRED")
        if (maxBytes < 0L || manifest.expectedBytes < 0L || manifest.expectedBytes > maxBytes) {
            return PhoneBoxTransferSendOutcome.Rejected("TRANSFER_SIZE_LIMIT")
        }
        if (PhoneBoxPeerEndpointPolicy.validate(endpoint) != null) {
            return PhoneBoxTransferSendOutcome.Rejected("ENDPOINT_REJECTED")
        }
        if (expectedPeerFingerprint.isNullOrBlank()) {
            return PhoneBoxTransferSendOutcome.Rejected("PEER_PIN_REQUIRED")
        }

        var connection: PhoneBoxAuthenticatedPeerSession? = null
        var sent = 0L
        return try {
            val connected = connector.connect(endpoint, expectedPeerFingerprint, userConsented = true)
            connection = connected
            if (connected.protocol !in listOf("TLSv1.2", "TLSv1.3")) {
                return PhoneBoxTransferSendOutcome.Rejected("UNSUPPORTED_TLS_PROTOCOL")
            }
            val evidence = connected.authorizationEvidence(expectedPeerFingerprint)
            if (!connected.peerFingerprint.equals(expectedPeerFingerprint.replace(":", "").trim(), ignoreCase = true) ||
                !PhoneBoxTlsPolicy.matchesFingerprint(evidence.peerCertificateDer, expectedPeerFingerprint)
            ) {
                return PhoneBoxTransferSendOutcome.Rejected("PEER_PIN_MISMATCH")
            }

            PhoneBoxTransferManifestCodec.encode(manifest, connected.output)
            val digest = MessageDigest.getInstance("SHA-256")
            val buffer = ByteArray(bufferSize)
            while (sent < manifest.expectedBytes) {
                if (isCancelled()) return PhoneBoxTransferSendOutcome.Cancelled(sent)
                val requested = minOf(buffer.size.toLong(), manifest.expectedBytes - sent).toInt()
                val count = source.read(buffer, 0, requested)
                if (count < 0) return PhoneBoxTransferSendOutcome.SourceIncomplete(sent)
                if (count == 0) throw IOException("PhoneBox source stream made no progress")
                digest.update(buffer, 0, count)
                connected.output.write(buffer, 0, count)
                sent += count
                onProgress(sent, manifest.expectedBytes)
            }
            if (source.read() >= 0) return PhoneBoxTransferSendOutcome.SourceTooLong(sent)
            connected.output.flush()

            val localDigest = digest.digest().joinToString("") { "%02x".format(it.toInt() and 0xff) }
            val expectedDigest = manifest.expectedSha256.replace(":", "").trim()
            val localIntegrityValid = MessageDigest.isEqual(
                localDigest.lowercase().toByteArray(Charsets.US_ASCII),
                expectedDigest.lowercase().toByteArray(Charsets.US_ASCII)
            )
            val receipt = PhoneBoxTransferReceiptCodec.decode(connected.input, manifest.transferId)
            when {
                !localIntegrityValid -> PhoneBoxTransferSendOutcome.IntegrityMismatch(sent)
                receipt.accepted -> PhoneBoxTransferSendOutcome.Delivered(sent, connected.protocol)
                else -> PhoneBoxTransferSendOutcome.Rejected(receipt.reason)
            }
        } catch (error: Exception) {
            PhoneBoxTransferSendOutcome.Failed(error.message?.take(180) ?: error.javaClass.simpleName)
        } finally {
            runCatching { connection?.close() }
        }
    }
}
