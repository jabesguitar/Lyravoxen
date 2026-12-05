package com.lyravoxen.android.data

import android.util.Base64
import java.security.MessageDigest
import java.security.SecureRandom
import java.util.LinkedHashSet

data class PhoneBoxSharePairing(
    val token: String,
    val expiresAtEpochMs: Long
)

data class PhoneBoxShareDecision(
    val allowed: Boolean,
    val reason: String
)

/**
 * Process-memory pairing vault. The raw bearer token is returned once and never persisted.
 * A future transport must still use authenticated TLS/pinning before sending file bytes.
 */
class PhoneBoxShareSessionVault(
    private val random: SecureRandom = SecureRandom()
) {
    private var tokenDigest: ByteArray? = null
    private var expiresAtEpochMs: Long = 0L
    private val consumedNonces = LinkedHashSet<String>()

    @Synchronized
    fun issue(nowEpochMs: Long, ttlMillis: Long = DEFAULT_TTL_MILLIS): PhoneBoxSharePairing {
        require(nowEpochMs >= 0L)
        require(ttlMillis in MIN_TTL_MILLIS..MAX_TTL_MILLIS)
        require(nowEpochMs <= Long.MAX_VALUE - ttlMillis)
        val raw = ByteArray(TOKEN_BYTES).also(random::nextBytes)
        val token = Base64.encodeToString(raw, Base64.URL_SAFE or Base64.NO_WRAP or Base64.NO_PADDING)
        tokenDigest = MessageDigest.getInstance("SHA-256").digest(token.toByteArray(Charsets.US_ASCII))
        expiresAtEpochMs = nowEpochMs + ttlMillis
        consumedNonces.clear()
        raw.fill(0)
        return PhoneBoxSharePairing(token, expiresAtEpochMs)
    }

    @Synchronized
    fun authorize(token: String, nonce: String, nowEpochMs: Long): Boolean {
        if (nowEpochMs < 0L || token.isBlank() || nonce.length !in MIN_NONCE_LENGTH..MAX_NONCE_LENGTH) return false
        if (!nonce.matches(Regex("^[A-Za-z0-9_-]+$"))) return false
        val expected = tokenDigest ?: return false
        if (nowEpochMs >= expiresAtEpochMs) {
            revoke()
            return false
        }
        val supplied = MessageDigest.getInstance("SHA-256").digest(token.toByteArray(Charsets.US_ASCII))
        if (!MessageDigest.isEqual(expected, supplied)) return false
        if (!consumedNonces.add(nonce)) return false
        while (consumedNonces.size > MAX_CONSUMED_NONCES) {
            consumedNonces.remove(consumedNonces.first())
        }
        return true
    }

    @Synchronized
    fun revoke() {
        tokenDigest?.fill(0)
        tokenDigest = null
        expiresAtEpochMs = 0L
        consumedNonces.clear()
    }

    companion object {
        const val DEFAULT_TTL_MILLIS = 5 * 60 * 1000L
        const val MIN_TTL_MILLIS = 30 * 1000L
        const val MAX_TTL_MILLIS = 10 * 60 * 1000L
        const val TOKEN_BYTES = 32
        const val MIN_NONCE_LENGTH = 16
        const val MAX_NONCE_LENGTH = 128
        const val MAX_CONSUMED_NONCES = 256
    }
}

object PhoneBoxSharePolicy {
    const val DEFAULT_MAX_SHARE_BYTES = 100L * 1024L * 1024L

    fun decide(
        entry: PhoneBoxCatalogEntry,
        nowEpochMs: Long,
        maxBytes: Long = DEFAULT_MAX_SHARE_BYTES
    ): PhoneBoxShareDecision {
        require(nowEpochMs >= 0L && maxBytes > 0L)
        return when {
            entry.ownership != PhoneBoxContentOwnership.APP_MANAGED_COPY ->
                PhoneBoxShareDecision(false, "Somente cópias gerenciadas pelo PhoneBox podem ser compartilhadas nesta etapa.")
            entry.sizeBytes <= 0L -> PhoneBoxShareDecision(false, "Arquivo vazio ou sem tamanho validado.")
            entry.sizeBytes > maxBytes -> PhoneBoxShareDecision(false, "Arquivo acima do limite de compartilhamento.")
            entry.sha256.length != 64 || !entry.sha256.matches(Regex("^[0-9a-fA-F]{64}$")) ->
                PhoneBoxShareDecision(false, "Integridade SHA-256 não validada.")
            entry.expiresAtEpochMs > 0L && entry.expiresAtEpochMs <= nowEpochMs ->
                PhoneBoxShareDecision(false, "Cópia expirada.")
            !isAllowedMime(entry.mimeType) ->
                PhoneBoxShareDecision(false, "Tipo de arquivo não permitido para compartilhamento.")
            else -> PhoneBoxShareDecision(true, "Cópia gerenciada e íntegra elegível para compartilhamento.")
        }
    }

    private fun isAllowedMime(value: String): Boolean {
        val mime = value.substringBefore(';').trim().lowercase()
        return mime.startsWith("audio/") || mime.startsWith("image/") ||
            mime.startsWith("video/") || mime in setOf("application/pdf", "text/plain")
    }
}
