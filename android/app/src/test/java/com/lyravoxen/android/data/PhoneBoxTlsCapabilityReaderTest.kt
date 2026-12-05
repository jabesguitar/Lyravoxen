package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxTlsCapabilityReaderTest {
    @Test fun detectsTls13OnlyWhenProtocolAndModernCipherAreBothAvailable() {
        val result = PhoneBoxTlsCapabilityReader.fromSupported(
            listOf("TLSv1.2", "TLSv1.3"),
            listOf("TLS_AES_128_GCM_SHA256")
        )
        assertTrue(result.supportsTls13)
        assertTrue(result.supportsTls12)
    }

    @Test fun doesNotTreatTls12WithCbcAsModernFallback() {
        val result = PhoneBoxTlsCapabilityReader.fromSupported(
            listOf("TLSv1.2"),
            listOf("TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256")
        )
        assertTrue(result.supportsTls12)
        assertFalse(result.supportsModernTls12)
        assertFalse(result.supportsTls13)
    }

    @Test fun detectsStrongTls12OnlyWhenAnAllowListedSuiteExists() {
        val result = PhoneBoxTlsCapabilityReader.fromSupported(
            listOf("TLSv1.2"),
            listOf("TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384")
        )
        assertTrue(result.supportsModernTls12)
    }

    @Test fun rejectsProtocolsWithoutMatchingStrongCipherSuites() {
        val result = PhoneBoxTlsCapabilityReader.fromSupported(
            listOf("TLSv1.1"),
            listOf("TLS_AES_128_GCM_SHA256")
        )
        assertFalse(result.supportsTls13)
        assertFalse(result.supportsTls12)
        assertFalse(result.supportsModernTls12)
    }
}
