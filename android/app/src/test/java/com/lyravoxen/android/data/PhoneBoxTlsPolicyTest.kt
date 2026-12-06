package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test

class PhoneBoxTlsPolicyTest {
    @Test fun prefersTls13AndRetainsTls12ForApi23Compatibility() {
        assertEquals(
            listOf("TLSv1.3", "TLSv1.2"),
            PhoneBoxTlsPolicy.enabledProtocols(listOf("TLSv1.1", "TLSv1.2", "TLSv1.3"))
        )
        assertEquals(listOf("TLSv1.2"), PhoneBoxTlsPolicy.requireEnabledProtocols(listOf("TLSv1.2")))
    }

    @Test(expected = IllegalStateException::class)
    fun rejectsConnectionsWithoutTls12OrNewer() {
        PhoneBoxTlsPolicy.requireEnabledProtocols(listOf("TLSv1.0", "TLSv1.1"))
    }

    @Test fun fingerprintsAreSha256AndRequireExactCertificateMatch() {
        val certificate = "phonebox-test-certificate-der".toByteArray()
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)
        assertEquals(64, fingerprint.length)
        assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(certificate, fingerprint))
        assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(certificate, fingerprint.chunked(2).joinToString(":")))
        assertFalse(PhoneBoxTlsPolicy.matchesFingerprint("different-certificate".toByteArray(), fingerprint))
        assertFalse(PhoneBoxTlsPolicy.matchesFingerprint(certificate, "not-a-fingerprint"))
        assertFalse(PhoneBoxTlsPolicy.matchesFingerprint(certificate, null))
    }

    @Test fun phoneBoxRequiresMutualAuthenticationAndNeverAllowsCleartext() {
        assertTrue(PhoneBoxTlsPolicy.requiresMutualAuthentication())
        assertFalse(PhoneBoxTlsPolicy.allowsCleartextTransport())
    }
}
