package com.lyravoxen.android.data

import java.io.InputStream
import java.util.UUID
import java.util.concurrent.CancellationException

internal enum class PhoneBoxTransferSendPhase {
    STAGING,
    SENDING
}

internal data class PhoneBoxTransferSendProgress(
    val phase: PhoneBoxTransferSendPhase,
    val completedBytes: Long,
    /** Null while SAF staging total length is not yet known. */
    val totalBytes: Long?
)

/**
 * Coordinates the complete SAF → private cache → pinned mTLS sender flow.
 *
 * Consent, endpoint and paired-peer pin are checked before reading the user-selected stream.
 * The SAF source is copied to app-private storage, hashed and size-bounded before networking.
 * The temporary private copy is always deleted after the sender returns.
 */
internal class PhoneBoxTransferSendCoordinator(
    private val sourceStager: PhoneBoxTransferSourceStager,
    private val sender: PhoneBoxTransferSender
) {
    fun sendFromSaf(
        source: InputStream,
        endpoint: PhoneBoxPeerEndpoint,
        expectedPeerFingerprint: String?,
        userConsented: Boolean,
        displayName: String,
        mimeType: String,
        maxBytes: Long,
        isCancelled: () -> Boolean = { false },
        onProgress: (PhoneBoxTransferSendProgress) -> Unit = {}
    ): PhoneBoxTransferSendOutcome {
        if (!userConsented) {
            closeSource(source)
            return PhoneBoxTransferSendOutcome.Rejected("CONSENT_REQUIRED")
        }
        if (expectedPeerFingerprint.isNullOrBlank()) {
            closeSource(source)
            return PhoneBoxTransferSendOutcome.Rejected("PEER_PIN_REQUIRED")
        }
        if (PhoneBoxPeerEndpointPolicy.validate(endpoint) != null) {
            closeSource(source)
            return PhoneBoxTransferSendOutcome.Rejected("ENDPOINT_REJECTED")
        }
        if (maxBytes < 0L) {
            closeSource(source)
            return PhoneBoxTransferSendOutcome.Rejected("TRANSFER_SIZE_LIMIT")
        }

        val prepared = try {
            sourceStager.stage(
                input = source,
                displayName = displayName,
                mimeType = mimeType,
                maxBytes = maxBytes,
                isCancelled = isCancelled,
                onProgress = { copied ->
                    onProgress(PhoneBoxTransferSendProgress(
                        PhoneBoxTransferSendPhase.STAGING,
                        copied,
                        totalBytes = null
                    ))
                }
            )
        } catch (_: CancellationException) {
            return PhoneBoxTransferSendOutcome.Cancelled(0L)
        } catch (error: Exception) {
            return PhoneBoxTransferSendOutcome.Failed(
                error.message?.take(180) ?: error.javaClass.simpleName
            )
        }

        if (isCancelled()) {
            return closePrepared(prepared, PhoneBoxTransferSendOutcome.Cancelled(0L))
        }

        val manifest = PhoneBoxTransferManifest(
            transferId = UUID.randomUUID().toString(),
            fileName = prepared.displayName,
            mimeType = prepared.mimeType,
            expectedBytes = prepared.expectedBytes,
            expectedSha256 = prepared.expectedSha256
        )
        val outcome = sender.send(
            endpoint = endpoint,
            expectedPeerFingerprint = expectedPeerFingerprint,
            userConsented = true,
            manifest = manifest,
            sourceFile = prepared.file,
            maxBytes = maxBytes,
            isCancelled = isCancelled,
            onProgress = { sent, total ->
                onProgress(PhoneBoxTransferSendProgress(
                    PhoneBoxTransferSendPhase.SENDING,
                    sent,
                    totalBytes = total
                ))
            }
        )
        return closePrepared(prepared, outcome)
    }

    private fun closePrepared(
        prepared: PhoneBoxPreparedSource,
        outcome: PhoneBoxTransferSendOutcome
    ): PhoneBoxTransferSendOutcome =
        try {
            prepared.close()
            outcome
        } catch (_: Exception) {
            PhoneBoxTransferSendOutcome.Failed("SOURCE_CACHE_CLEANUP_FAILED")
        }

    private fun closeSource(source: InputStream) {
        runCatching { source.close() }
    }
}
