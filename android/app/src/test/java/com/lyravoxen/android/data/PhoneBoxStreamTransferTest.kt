package com.lyravoxen.android.data

import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.IOException
import java.util.concurrent.CancellationException
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Assert.fail
import org.junit.Test

class PhoneBoxStreamTransferTest {
    @Test
    fun copiesBytesWithBoundedBufferAndReturnsSha256() {
        val source = "PhoneBox streaming data".toByteArray()
        val target = ByteArrayOutputStream()
        val result = PhoneBoxStreamTransfer.copy(ByteArrayInputStream(source), target)
        assertEquals(source.size.toLong(), result.bytesCopied)
        assertEquals("PhoneBox streaming data", target.toString("UTF-8"))
        assertEquals(64, result.sha256.length)
    }

    @Test
    fun emptyStreamReturnsStandardEmptySha256() {
        val result = PhoneBoxStreamTransfer.copy(ByteArrayInputStream(ByteArray(0)), ByteArrayOutputStream())
        assertEquals(0L, result.bytesCopied)
        assertEquals("e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", result.sha256)
    }

    @Test
    fun enforcesMaximumBytesBeforeWritingTheOverflowingChunk() {
        val target = ByteArrayOutputStream()
        try {
            PhoneBoxStreamTransfer.copy(ByteArrayInputStream(ByteArray(128)), target, maxBytes = 64L)
            fail("Expected size limit failure")
        } catch (expected: IOException) {
            assertTrue(expected.message.orEmpty().contains("limit"))
            assertTrue(target.size() <= 64)
        }
    }

    @Test
    fun cancellationStopsCopyAndDoesNotReportSuccess() {
        var checks = 0
        try {
            PhoneBoxStreamTransfer.copy(
                ByteArrayInputStream(ByteArray(PhoneBoxStreamTransfer.BUFFER_BYTES * 3)),
                ByteArrayOutputStream()
            ) {
                checks += 1
                checks > 1
            }
            fail("Expected cancellation")
        } catch (_: CancellationException) {
            assertTrue(checks > 1)
        }
    }

    @Test
    fun verifiesExpectedSha256AndRejectsMismatch() {
        val source = "integrity".toByteArray()
        val target = ByteArrayOutputStream()
        val good = "f9e2b7fca9d0f2f7c8a7b1d3f0d0c0f5e0e8f9f0f8f2d4c5b6a7988776655443"
        // Use a deterministic digest produced by the same standard SHA-256 primitive.
        val expected = java.security.MessageDigest.getInstance("SHA-256")
            .digest(source).joinToString("") { "%02x".format(it) }
        val result = PhoneBoxStreamTransfer.copyAndVerify(ByteArrayInputStream(source), target, expected)
        assertEquals(source.size.toLong(), result.bytesCopied)
        try {
            PhoneBoxStreamTransfer.copyAndVerify(ByteArrayInputStream(source), ByteArrayOutputStream(), good)
            fail("Expected integrity mismatch")
        } catch (expectedFailure: IOException) {
            assertTrue(expectedFailure.message.orEmpty().contains("integrity"))
        }
    }
}
