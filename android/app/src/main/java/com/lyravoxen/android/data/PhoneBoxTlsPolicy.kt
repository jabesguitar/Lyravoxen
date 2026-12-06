package com.lyravoxen.android.data

import java.security.MessageDigest

/** Policy primitives for the future authenticated PhoneBox transport. No socket/listener is created here. */
internal object PhoneBoxTlsPolicy {
    private val preferredProtocols = listOf("TLSv1.3", "TLSv1.2")
    private val fingerprintPattern = Regex("^[0-9a-fA-F]{64}$")

    fun enabledProtocols(supportedProtocols: Collection<String>): List<String> =
        preferredProtocols.filter { it in supportedProtocols }

    fun requireEnabledProtocols(supportedProtocols: Collection<String>): List<String> =
        enabledProtocols(supportedProtocols).also {
            check(it.isNotEmpty()) { "No supported TLS 1.2+ protocol is available" }
        }

    fun sha256Fingerprint(certificateDer: ByteArray): String =
        MessageDigest.getInstance("SHA-256").digest(certificateDer)
            .joinToString("") { byte -> "%02x".format(byte.toInt() and 0xff) }

    fun matchesFingerprint(certificateDer: ByteArray, expectedFingerprint: String?): Boolean {
        if (expectedFingerprint.isNullOrBlank()) return false
        val normalized = expectedFingerprint.replace(":", "").trim()
        if (!fingerprintPattern.matches(normalized)) return false
        val expected = ByteArray(32) { index ->
            normalized.substring(index * 2, index * 2 + 2).toInt(16).toByte()
        }
        val actual = MessageDigest.getInstance("SHA-256").digest(certificateDer)
        return MessageDigest.isEqual(actual, expected)
    }

    fun requiresMutualAuthentication(): Boolean = true
    fun allowsCleartextTransport(): Boolean = false
}
