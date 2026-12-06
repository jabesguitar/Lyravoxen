package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.security.MessageDigest

class PhoneBoxTransferIntegrityVerifierTest {
    private fun sha256(value: ByteArray): String =
        MessageDigest.getInstance("SHA-256").digest(value).joinToString("") {
            "%02x".format(it.toInt() and 0xff)
        }

    @Test fun verifiesChunkedTransferByExactSizeAndSha256() {
        val data = "PhoneBox staging payload".toByteArray()
        val verifier = PhoneBoxTransferIntegrityVerifier(data.size.toLong(), sha256(data), 1024)
        verifier.update(data, 0, 8)
        verifier.update(data, 8, data.size - 8)
        assertEquals(data.size.toLong(), verifier.bytesReceived)
        assertTrue(verifier.finish())
    }

    @Test fun rejectsPayloadLargerThanDeclaredSizeAndLocksVerifier() {
        val data = "long".toByteArray()
        val verifier = PhoneBoxTransferIntegrityVerifier(2, sha256("ok".toByteArray()), 10)
        try {
            verifier.update(data)
            fail("Expected declared-size limit rejection")
        } catch (_: IllegalArgumentException) {
            assertFalse(verifier.finish())
            try {
                verifier.update(byteArrayOf(1))
                fail("Failed verifier must remain locked")
            } catch (_: IllegalStateException) {
                // expected
            }
        }
    }

    @Test fun rejectsShortPayloadAndHashMismatch() {
        val data = "payload".toByteArray()
        val short = PhoneBoxTransferIntegrityVerifier(data.size.toLong(), sha256(data), 100)
        short.update(data, 0, data.size - 1)
        assertFalse(short.finish())

        val tampered = PhoneBoxTransferIntegrityVerifier(data.size.toLong(), sha256(data), 100)
        tampered.update("payloae".toByteArray())
        assertFalse(tampered.finish())
    }

    @Test(expected = IllegalArgumentException::class)
    fun rejectsExpectedTransferAboveConfiguredLimit() {
        PhoneBoxTransferIntegrityVerifier(101, "0".repeat(64), 100)
    }

    @Test fun stagingNamePreservesFinalNameAndRejectsTraversal() {
        assertEquals(".Louvor final.mp3.tx_123.partial", PhoneBoxTransferIntegrityVerifier.stagingName("Louvor final.mp3", "tx_123"))
        assertNull(PhoneBoxTransferIntegrityVerifier.stagingName("../original.mp3", "tx_123"))
        assertNull(PhoneBoxTransferIntegrityVerifier.stagingName("original.mp3", "../tx"))
        assertNull(PhoneBoxTransferIntegrityVerifier.stagingName("bad\u0000name.mp3", "tx_123"))
    }
}
