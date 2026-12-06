package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test

class PhoneBoxTransferAuthorizationPolicyTest {
    private val certificate = byteArrayOf(1, 3, 3, 7, 9, 11)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)
    private val validRequest = PhoneBoxTransferRequest(
        destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
        finalName = "Louvor.mp3",
        transferId = "tx_81",
        mimeType = "audio/mpeg",
        expectedBytes = 1024,
        expectedSha256 = "a".repeat(64),
        maxBytes = 4096
    )
    private fun peer(
        protocol: String = "TLSv1.3",
        clientCertificatePresented: Boolean = true,
        expectedFingerprint: String? = fingerprint
    ) = PhoneBoxTransferPeerEvidence(protocol, clientCertificatePresented, certificate, expectedFingerprint)

    @Test fun grantsOnlyWithConsentPinnedPeerTlsAndBoundedSafRequest() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(validRequest, peer(), true)
        assertTrue(result is PhoneBoxTransferAuthorizationResult.Authorized)
        val grant = (result as PhoneBoxTransferAuthorizationResult.Authorized).grant
        assertEquals(validRequest, grant.request)
        assertEquals(fingerprint, grant.verifiedPeerFingerprint)
    }

    @Test fun rejectsWhenUserHasNotConfirmedTransfer() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(validRequest, peer(), false)
        assertEquals(
            PhoneBoxTransferRejection.CONSENT_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun rejectsTlsBelow12() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(validRequest, peer("TLSv1.1"), true)
        assertEquals(
            PhoneBoxTransferRejection.TLS_12_OR_NEWER_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun rejectsWhenClientCertificateWasNotPresented() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            validRequest, peer(clientCertificatePresented = false), true
        )
        assertEquals(
            PhoneBoxTransferRejection.MUTUAL_TLS_CLIENT_CERT_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun rejectsEmptyPeerCertificateBeforeFingerprintComparison() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            validRequest,
            PhoneBoxTransferPeerEvidence("TLSv1.3", true, byteArrayOf(), PhoneBoxTlsPolicy.sha256Fingerprint(byteArrayOf())),
            true
        )
        assertEquals(
            PhoneBoxTransferRejection.PEER_CERTIFICATE_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun rejectsMissingOrMismatchedPeerFingerprint() {
        for (expected in listOf(null, "0".repeat(64), "not-a-fingerprint")) {
            val result = PhoneBoxTransferAuthorizationPolicy.authorize(
                validRequest, peer(expectedFingerprint = expected), true
            )
            assertEquals(
                PhoneBoxTransferRejection.PEER_FINGERPRINT_MISMATCH,
                (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
            )
        }
    }

    @Test fun rejectsNonSafDestination() {
        val request = validRequest.copy(destinationTreeUri = "file:///sdcard/Download")
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(request, peer(), true)
        assertEquals(
            PhoneBoxTransferRejection.SAF_TREE_REQUIRED,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun rejectsUnsafeFilenameTransferIdAndMimeHeaderInjection() {
        val requests = listOf(
            validRequest.copy(finalName = "../outside.bin"),
            validRequest.copy(transferId = "bad/id"),
            validRequest.copy(mimeType = "audio/mpeg\r\nX-Injected: yes")
        )
        requests.forEach { request ->
            val result = PhoneBoxTransferAuthorizationPolicy.authorize(request, peer(), true)
            assertEquals(
                PhoneBoxTransferRejection.INVALID_FILE_METADATA,
                (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
            )
        }
    }

    @Test fun rejectsNegativeOrOverLimitTransferSizes() {
        for (request in listOf(
            validRequest.copy(expectedBytes = -1),
            validRequest.copy(maxBytes = -1),
            validRequest.copy(expectedBytes = 4097, maxBytes = 4096)
        )) {
            val result = PhoneBoxTransferAuthorizationPolicy.authorize(request, peer(), true)
            assertEquals(
                PhoneBoxTransferRejection.TRANSFER_LIMIT_INVALID,
                (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
            )
        }
    }

    @Test fun rejectsMalformedDigest() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            validRequest.copy(expectedSha256 = "1234"), peer(), true
        )
        assertEquals(
            PhoneBoxTransferRejection.INVALID_SHA256,
            (result as PhoneBoxTransferAuthorizationResult.Rejected).reason
        )
    }

    @Test fun acceptsTls12AsWellAsTls13() {
        for (protocol in listOf("TLSv1.2", "TLSv1.3")) {
            val result = PhoneBoxTransferAuthorizationPolicy.authorize(validRequest, peer(protocol), true)
            assertTrue("Expected authorization for $protocol", result is PhoneBoxTransferAuthorizationResult.Authorized)
        }
    }
}
