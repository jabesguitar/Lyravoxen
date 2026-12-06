package com.lyravoxen.android.data

import java.io.File
import java.io.FileInputStream
import java.io.ByteArrayOutputStream
import java.io.IOException
import java.security.MessageDigest

internal sealed class PhoneBoxTransferSendOutcome {
    data class Delivered(val bytesSent: Long, val protocol: String) : PhoneBoxTransferSendOutcome()
    data class Rejected(val reason: String) : PhoneBoxTransferSendOutcome()
    data class SourceIncomplete(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class SourceLengthMismatch(val actualBytes: Long, val expectedBytes: Long) : PhoneBoxTransferSendOutcome()
    data class IntegrityMismatch(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class Cancelled(val bytesSent: Long) : PhoneBoxTransferSendOutcome()
    data class Failed(val reason: String) : PhoneBoxTransferSendOutcome()
}

/**
 * Sends one bounded manifest + payload over an already pinned mutual-TLS client connection.
 * The file is size/hash preflighted before opening the network connection. "Delivered" requires
 * a matching receiver receipt; writing bytes to the socket alone is not success.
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
        sourceFile: File,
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
        if (!sourceFile.isFile || !sourceFile.canRead()) {
            return PhoneBoxTransferSendOutcome.Rejected("SOURCE_UNREADABLE")
        }
        val actualBytes = sourceFile.length()
        if (actualBytes != manifest.expectedBytes) {
            return PhoneBoxTransferSendOutcome.SourceLengthMismatch(actualBytes, manifest.expectedBytes)
        }
        if (actualBytes > maxBytes) return PhoneBoxTransferSendOutcome.Rejected("TRANSFER_SIZE_LIMIT")
        try {
            PhoneBoxTransferManifestCodec.encode(manifest, ByteArrayOutputStream())
        } catch (_: Exception) {
            return PhoneBoxTransferSendOutcome.Rejected("INVALID_MANIFEST")
        }

        val expectedDigest = manifest.expectedSha256.replace(":", "").trim().lowercase()
        val preflightDigest = try {
            digestFile(sourceFile, maxBytes)
        } catch (error: Exception) {
            return PhoneBoxTransferSendOutcome.Failed(error.message?.take(180) ?: error.javaClass.simpleName)
        }
        if (!preflightDigest.equals(expectedDigest, ignoreCase = true)) {
            return PhoneBoxTransferSendOutcome.IntegrityMismatch(0L)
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
            FileInputStream(sourceFile).use { source ->
                while (sent < manifest.expectedBytes) {
                    if (isCancelled()) return PhoneBoxTransferSendOutcome.Cancelled(sent)
                    val requested = minOf(buffer.size.toLong(), manifest.expectedBytes - sent).toInt()
                    val count = source.read(buffer, 0, requested)
                    if (count < 0) return PhoneBoxTransferSendOutcome.SourceIncomplete(sent)
                    if (count == 0) throw IOException("PhoneBox source file made no progress")
                    digest.update(buffer, 0, count)
                    connected.output.write(buffer, 0, count)
                    sent += count
                    onProgress(sent, manifest.expectedBytes)
                }
            }
            connected.output.flush()

            val localDigest = digest.digest().joinToString("") { "%02x".format(it.toInt() and 0xff) }
            val localIntegrityValid = MessageDigest.isEqual(
                localDigest.toByteArray(Charsets.US_ASCII),
                expectedDigest.toByteArray(Charsets.US_ASCII)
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

    private fun digestFile(file: File, maxBytes: Long): String {
        val digest = MessageDigest.getInstance("SHA-256")
        val buffer = ByteArray(bufferSize)
        var total = 0L
        FileInputStream(file).use { input ->
            while (true) {
                val count = input.read(buffer)
                if (count < 0) break
                if (count == 0) throw IOException("PhoneBox source file made no progress")
                total += count
                if (total > maxBytes) throw IOException("PhoneBox source exceeds configured transfer limit")
                digest.update(buffer, 0, count)
            }
        }
        if (total != file.length()) throw IOException("PhoneBox source changed during preflight")
        return digest.digest().joinToString("") { "%02x".format(it.toInt() and 0xff) }
    }
}
