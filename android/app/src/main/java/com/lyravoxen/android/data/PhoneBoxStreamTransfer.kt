package com.lyravoxen.android.data

import java.io.IOException
import java.io.InputStream
import java.io.OutputStream
import java.security.MessageDigest
import java.util.concurrent.CancellationException

data class PhoneBoxTransferResult(
    val bytesCopied: Long,
    val sha256: String
)

/**
 * Bounded-memory streaming copy core for PhoneBox.
 *
 * Callers must write to an app-owned temporary destination and publish/rename it only after
 * success. A failed/cancelled copy may leave a partial target and must never replace the source.
 */
object PhoneBoxStreamTransfer {
    const val BUFFER_BYTES: Int = 64 * 1024

    fun copy(
        input: InputStream,
        output: OutputStream,
        maxBytes: Long = Long.MAX_VALUE,
        isCancelled: () -> Boolean = { false }
    ): PhoneBoxTransferResult {
        require(maxBytes >= 0L) { "maxBytes must not be negative" }
        val digest = MessageDigest.getInstance("SHA-256")
        val buffer = ByteArray(BUFFER_BYTES)
        var copied = 0L

        while (true) {
            if (isCancelled()) throw CancellationException("PhoneBox transfer cancelled")
            val count = input.read(buffer)
            if (count < 0) break
            if (count == 0) continue
            if (copied > maxBytes - count.toLong()) {
                throw IOException("PhoneBox transfer exceeds the allowed byte limit")
            }
            output.write(buffer, 0, count)
            digest.update(buffer, 0, count)
            copied += count.toLong()
        }
        output.flush()
        return PhoneBoxTransferResult(copied, digest.digest().toLowerHex())
    }

    fun copyAndVerify(
        input: InputStream,
        output: OutputStream,
        expectedSha256: String,
        maxBytes: Long = Long.MAX_VALUE,
        isCancelled: () -> Boolean = { false }
    ): PhoneBoxTransferResult {
        require(expectedSha256.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "expectedSha256 must be a 64-character SHA-256 hex digest"
        }
        val result = copy(input, output, maxBytes, isCancelled)
        if (!result.sha256.equals(expectedSha256, ignoreCase = true)) {
            throw IOException("PhoneBox transfer integrity check failed")
        }
        return result
    }

    private fun ByteArray.toLowerHex(): String =
        joinToString(separator = "") { byte -> "%02x".format(byte) }
}
