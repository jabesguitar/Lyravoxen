package com.lyravoxen.android.data

/**
 * Evidence captured from an already-established TLS session. The transport layer must only
 * construct this after the handshake; this policy itself never opens sockets or listeners.
 */
/** Exact internal destination marker; never accepts arbitrary file:// or app-private paths. */
internal object PhoneBoxTransferDestination {
    const val INTERNAL_URI = "lyravoxen://phonebox/internal"
}

internal data class PhoneBoxTransferPeerEvidence(
    val negotiatedProtocol: String,
    val clientCertificatePresented: Boolean,
    val peerCertificateDer: ByteArray,
    val expectedPeerFingerprint: String?
)

internal data class PhoneBoxTransferRequest(
    val destinationTreeUri: String,
    val finalName: String,
    val transferId: String,
    val mimeType: String,
    val expectedBytes: Long,
    val expectedSha256: String,
    val maxBytes: Long
)

internal class PhoneBoxTransferGrant internal constructor(
    val request: PhoneBoxTransferRequest,
    val verifiedPeerFingerprint: String
)

internal enum class PhoneBoxTransferRejection {
    CONSENT_REQUIRED,
    TLS_12_OR_NEWER_REQUIRED,
    MUTUAL_TLS_CLIENT_CERT_REQUIRED,
    PEER_CERTIFICATE_REQUIRED,
    PEER_FINGERPRINT_MISMATCH,
    SAF_TREE_REQUIRED,
    INVALID_FILE_METADATA,
    TRANSFER_LIMIT_INVALID,
    INVALID_SHA256
}

internal sealed class PhoneBoxTransferAuthorizationResult {
    data class Authorized(val grant: PhoneBoxTransferGrant) : PhoneBoxTransferAuthorizationResult()
    data class Rejected(val reason: PhoneBoxTransferRejection) : PhoneBoxTransferAuthorizationResult()
}

/**
 * Fail-closed gate before a PhoneBox staging write. A grant is issued only after explicit user
 * consent, TLS 1.2+, client-certificate evidence, pinned peer identity and bounded SAF metadata.
 */
internal object PhoneBoxTransferAuthorizationPolicy {
    fun authorize(
        request: PhoneBoxTransferRequest,
        peer: PhoneBoxTransferPeerEvidence,
        userConsented: Boolean
    ): PhoneBoxTransferAuthorizationResult {
        if (!userConsented) return reject(PhoneBoxTransferRejection.CONSENT_REQUIRED)

        if (PhoneBoxTlsPolicy.enabledProtocols(listOf(peer.negotiatedProtocol)).isEmpty()) {
            return reject(PhoneBoxTransferRejection.TLS_12_OR_NEWER_REQUIRED)
        }

        if (!peer.clientCertificatePresented) {
            return reject(PhoneBoxTransferRejection.MUTUAL_TLS_CLIENT_CERT_REQUIRED)
        }

        if (peer.peerCertificateDer.isEmpty()) {
            return reject(PhoneBoxTransferRejection.PEER_CERTIFICATE_REQUIRED)
        }

        if (!PhoneBoxTlsPolicy.matchesFingerprint(peer.peerCertificateDer, peer.expectedPeerFingerprint)) {
            return reject(PhoneBoxTransferRejection.PEER_FINGERPRINT_MISMATCH)
        }

        val isInternalDestination =
            request.destinationTreeUri == PhoneBoxTransferDestination.INTERNAL_URI
        val isUserSelectedSafTree =
            request.destinationTreeUri.startsWith("content://") &&
                request.destinationTreeUri.contains("/tree/")
        if (!isInternalDestination && !isUserSelectedSafTree) {
            return reject(PhoneBoxTransferRejection.SAF_TREE_REQUIRED)
        }

        if (PhoneBoxTransferIntegrityVerifier.stagingName(request.finalName, request.transferId) == null ||
            request.mimeType.isBlank() ||
            request.mimeType.any { it == '\r' || it == '\n' }
        ) return reject(PhoneBoxTransferRejection.INVALID_FILE_METADATA)

        if (request.expectedBytes < 0L || request.maxBytes < 0L ||
            request.expectedBytes > request.maxBytes
        ) return reject(PhoneBoxTransferRejection.TRANSFER_LIMIT_INVALID)

        if (!request.expectedSha256.replace(":", "").trim().matches(Regex("^[0-9a-fA-F]{64}$"))) {
            return reject(PhoneBoxTransferRejection.INVALID_SHA256)
        }

        return PhoneBoxTransferAuthorizationResult.Authorized(
            PhoneBoxTransferGrant(
                request = request,
                verifiedPeerFingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(peer.peerCertificateDer)
            )
        )
    }

    private fun reject(reason: PhoneBoxTransferRejection) =
        PhoneBoxTransferAuthorizationResult.Rejected(reason)
}
