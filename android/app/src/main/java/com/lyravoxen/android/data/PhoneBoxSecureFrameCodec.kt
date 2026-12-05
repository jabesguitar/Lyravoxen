package com.lyravoxen.android.data

import android.util.Base64
import java.io.Closeable
import java.nio.ByteBuffer
import java.security.SecureRandom
import javax.crypto.AEADBadTagException
import javax.crypto.Cipher
import javax.crypto.Mac
import javax.crypto.spec.GCMParameterSpec
import javax.crypto.spec.SecretKeySpec

/**
 * Authenticated-encryption frame codec for a future local PhoneBox transport.
 * It is deliberately transport-agnostic: no socket/listener is opened by this class.
 */
class PhoneBoxSecureFrameCodec(
    pairingToken: String,
    private val sessionId: String,
    private val maxPayloadBytes: Int = DEFAULT_MAX_PAYLOAD_BYTES,
    private val random: SecureRandom = SecureRandom()
) : Closeable {
    private val keyBytes: ByteArray
    private var nextSendSequence = 0L
    private var nextReceiveSequence = 0L
    private var closed = false

    init {
        require(sessionId.isNotBlank() && sessionId.length <= MAX_SESSION_ID_LENGTH)
        require(maxPayloadBytes in 1..MAX_MAX_PAYLOAD_BYTES)
        val tokenBytes = runCatching {
            Base64.decode(pairingToken, Base64.URL_SAFE or Base64.NO_WRAP or Base64.NO_PADDING)
        }.getOrElse { throw IllegalArgumentException("Invalid PhoneBox pairing token", it) }
        require(tokenBytes.size == PhoneBoxShareSessionVault.TOKEN_BYTES) {
            "PhoneBox pairing token must contain 256 random bits"
        }
        keyBytes = hkdfSha256(tokenBytes, SALT, INFO, KEY_BYTES)
        tokenBytes.fill(0)
    }

    @Synchronized
    fun encrypt(plaintext: ByteArray): ByteArray {
        checkOpen()
        require(plaintext.size <= maxPayloadBytes) { "PhoneBox frame exceeds payload limit" }
        check(nextSendSequence < Long.MAX_VALUE) { "PhoneBox send sequence exhausted" }
        val sequence = nextSendSequence++
        val nonce = ByteArray(NONCE_BYTES).also(random::nextBytes)
        val aad = associatedData(sequence)
        val cipher = Cipher.getInstance("AES/GCM/NoPadding")
        cipher.init(Cipher.ENCRYPT_MODE, SecretKeySpec(keyBytes, "AES"), GCMParameterSpec(TAG_BITS, nonce))
        cipher.updateAAD(aad)
        val ciphertext = cipher.doFinal(plaintext)
        return ByteBuffer.allocate(HEADER_BYTES + ciphertext.size)
            .put(FRAME_VERSION)
            .putLong(sequence)
            .put(nonce)
            .put(ciphertext)
            .array()
    }

    @Synchronized
    fun decrypt(frame: ByteArray): ByteArray {
        checkOpen()
        require(frame.size >= HEADER_BYTES + TAG_BYTES) { "PhoneBox frame is truncated" }
        require(frame.size <= HEADER_BYTES + maxPayloadBytes + TAG_BYTES) { "PhoneBox frame exceeds payload limit" }
        val buffer = ByteBuffer.wrap(frame)
        val version = buffer.get()
        require(version == FRAME_VERSION) { "Unsupported PhoneBox frame version" }
        val sequence = buffer.long
        require(sequence == nextReceiveSequence) { "PhoneBox frame sequence is invalid or replayed" }
        val nonce = ByteArray(NONCE_BYTES).also(buffer::get)
        val ciphertext = ByteArray(buffer.remaining()).also(buffer::get)
        val cipher = Cipher.getInstance("AES/GCM/NoPadding")
        cipher.init(Cipher.DECRYPT_MODE, SecretKeySpec(keyBytes, "AES"), GCMParameterSpec(TAG_BITS, nonce))
        cipher.updateAAD(associatedData(sequence))
        val plaintext = try {
            cipher.doFinal(ciphertext)
        } catch (failure: AEADBadTagException) {
            throw SecurityException("PhoneBox frame authentication failed", failure)
        }
        nextReceiveSequence++
        return plaintext
    }

    private fun associatedData(sequence: Long): ByteArray {
        val session = sessionId.toByteArray(Charsets.UTF_8)
        return ByteBuffer.allocate(1 + 8 + session.size)
            .put(FRAME_VERSION)
            .putLong(sequence)
            .put(session)
            .array()
    }

    private fun checkOpen() = check(!closed) { "PhoneBox secure frame codec is closed" }

    @Synchronized
    override fun close() {
        if (closed) return
        keyBytes.fill(0)
        closed = true
    }

    private fun hmac(key: ByteArray, data: ByteArray): ByteArray {
        val mac = Mac.getInstance("HmacSHA256")
        mac.init(SecretKeySpec(key, "HmacSHA256"))
        return mac.doFinal(data)
    }

    private fun hkdfSha256(ikm: ByteArray, salt: ByteArray, info: ByteArray, length: Int): ByteArray {
        val prk = hmac(salt, ikm)
        val input = info + byteArrayOf(1)
        val output = hmac(prk, input)
        prk.fill(0)
        return output.copyOf(length)
    }

    companion object {
        const val DEFAULT_MAX_PAYLOAD_BYTES = 64 * 1024
        const val MAX_MAX_PAYLOAD_BYTES = 1024 * 1024
        const val MAX_SESSION_ID_LENGTH = 128
        private const val FRAME_VERSION: Byte = 1
        private const val KEY_BYTES = 32
        private const val NONCE_BYTES = 12
        private const val TAG_BITS = 128
        private const val TAG_BYTES = 16
        private const val HEADER_BYTES = 1 + 8 + NONCE_BYTES
        private val SALT = "Lyravoxen.PhoneBox.Share.v1".toByteArray(Charsets.UTF_8)
        private val INFO = "AES-256-GCM frame key".toByteArray(Charsets.UTF_8)
    }
}
