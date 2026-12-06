package com.lyravoxen.android.data

import java.security.MessageDigest

/** Streaming integrity gate for PhoneBox staging. It never opens, renames or deletes user files. */
internal class PhoneBoxTransferIntegrityVerifier(
    private val expectedBytes: Long,
    expectedSha256: String,
    private val maxBytes: Long
) {
    private val expectedDigest: ByteArray
    private val digest = MessageDigest.getInstance("SHA-256")
    private var receivedBytes = 0L
    private var finished = false
    private var failed = false

    val bytesReceived: Long get() = receivedBytes

    init {
        require(expectedBytes >= 0L) { "Expected size cannot be negative" }
        require(maxBytes >= 0L && expectedBytes <= maxBytes) { "Transfer exceeds configured limit" }
        val normalized = expectedSha256.replace(":", "").trim()
        require(normalized.matches(Regex("^[0-9a-fA-F]{64}$"))) { "Expected SHA-256 must contain 64 hex characters" }
        expectedDigest = ByteArray(32) { index ->
            normalized.substring(index * 2, index * 2 + 2).toInt(16).toByte()
        }
    }

    @Synchronized
    fun update(buffer: ByteArray, offset: Int = 0, length: Int = buffer.size - offset) {
        check(!finished) { "Verifier already finalized" }
        check(!failed) { "Verifier is in failed state" }
        require(offset >= 0 && length >= 0 && offset <= buffer.size - length) { "Invalid buffer range" }
        if (length.toLong() > expectedBytes - receivedBytes || length.toLong() > maxBytes - receivedBytes) {
            failed = true
            throw IllegalArgumentException("Transfer exceeds declared or configured byte limit")
        }
        digest.update(buffer, offset, length)
        receivedBytes += length
    }

    @Synchronized
    fun finish(): Boolean {
        check(!finished) { "Verifier already finalized" }
        finished = true
        if (failed || receivedBytes != expectedBytes) return false
        return MessageDigest.isEqual(digest.digest(), expectedDigest)
    }

    companion object {
        fun stagingName(finalName: String, transferId: String): String? {
            if (finalName.isBlank() || finalName == "." || finalName == "..") return null
            if (finalName.any { it.isISOControl() } || '/' in finalName || '\\' in finalName) return null
            if (!transferId.matches(Regex("^[A-Za-z0-9_-]{1,64}$"))) return null
            return ".$finalName.$transferId.partial"
        }
    }
}
