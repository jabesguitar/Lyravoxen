package com.lyravoxen.android.data

import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import java.math.BigInteger
import java.security.KeyPairGenerator
import java.security.KeyStore
import java.security.SecureRandom
import java.security.cert.CertificateException
import java.security.cert.X509Certificate
import java.util.Date
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLContext
import javax.net.ssl.SSLSocketFactory
import javax.net.ssl.X509TrustManager
import javax.security.auth.x500.X500Principal

internal data class PhoneBoxDeviceIdentity(
    val alias: String,
    val certificate: X509Certificate,
    val fingerprint: String
)

/**
 * Creates and retains a non-exportable EC client key in AndroidKeyStore. Private key material is
 * never returned to callers; the SSLContext is assembled only for a user-confirmed peer pin.
 */
internal class PhoneBoxAndroidKeyStoreIdentityProvider {
    fun loadOrCreateIdentity(alias: String = DEFAULT_ALIAS): PhoneBoxDeviceIdentity {
        requireValidAlias(alias)
        val initialStore = loadKeyStore()
        if (!initialStore.containsAlias(alias)) generateIdentity(alias)

        val keyStore = loadKeyStore()
        check(keyStore.isKeyEntry(alias)) { "PhoneBox client identity key entry is unavailable" }
        val certificate = keyStore.getCertificate(alias) as? X509Certificate
            ?: throw IllegalStateException("PhoneBox client certificate is unavailable")
        return PhoneBoxDeviceIdentity(
            alias = alias,
            certificate = certificate,
            fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate.encoded)
        )
    }

    fun createPinnedSocketFactory(alias: String, expectedPeerFingerprint: String?): SSLSocketFactory {
        requireValidAlias(alias)
        val normalizedPin = expectedPeerFingerprint?.replace(":", "")?.trim()
        require(!normalizedPin.isNullOrBlank() && normalizedPin.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "A confirmed peer SHA-256 fingerprint is required"
        }

        val keyStore = loadKeyStore()
        check(keyStore.isKeyEntry(alias)) { "PhoneBox client identity must exist before TLS setup" }
        val keyManagerFactory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm())
        keyManagerFactory.init(keyStore, null)

        val context = SSLContext.getInstance("TLS")
        context.init(
            keyManagerFactory.keyManagers,
            arrayOf(PhoneBoxPinnedTrustManager(normalizedPin)),
            SecureRandom()
        )
        return context.socketFactory
    }

    fun createPinnedServerSocketFactory(alias: String, expectedClientFingerprint: String?): javax.net.ssl.SSLServerSocketFactory {
        requireValidAlias(alias)
        val normalizedPin = expectedClientFingerprint?.replace(":", "")?.trim()
        require(!normalizedPin.isNullOrBlank() && normalizedPin.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "A confirmed client fingerprint is required"
        }

        val keyStore = loadKeyStore()
        check(keyStore.isKeyEntry(alias)) { "PhoneBox server identity must exist before TLS setup" }
        val keyManagerFactory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm())
        keyManagerFactory.init(keyStore, null)

        val context = SSLContext.getInstance("TLS")
        context.init(
            keyManagerFactory.keyManagers,
            arrayOf(PhoneBoxPinnedClientTrustManager(normalizedPin)),
            SecureRandom()
        )
        return context.serverSocketFactory
    }

    private fun generateIdentity(alias: String) {
        val now = System.currentTimeMillis()
        val generator = KeyPairGenerator.getInstance(
            KeyProperties.KEY_ALGORITHM_EC,
            ANDROID_KEY_STORE
        )
        val spec = KeyGenParameterSpec.Builder(alias, KeyProperties.PURPOSE_SIGN)
            .setAlgorithmParameterSpec(java.security.spec.ECGenParameterSpec("secp256r1"))
            .setDigests(KeyProperties.DIGEST_SHA256)
            .setCertificateSubject(X500Principal("CN=Lyravoxen PhoneBox Client"))
            .setCertificateSerialNumber(BigInteger(96, SecureRandom()).abs().add(BigInteger.ONE))
            .setCertificateNotBefore(Date(now - 60_000L))
            .setCertificateNotAfter(Date(now + CERTIFICATE_VALIDITY_MILLIS))
            .setUserAuthenticationRequired(false)
            .build()
        generator.initialize(spec)
        generator.generateKeyPair()
    }

    private fun loadKeyStore(): KeyStore =
        KeyStore.getInstance(ANDROID_KEY_STORE).apply { load(null) }

    private fun requireValidAlias(alias: String) {
        require(alias.matches(Regex("^[A-Za-z0-9_.-]{1,64}$"))) { "Invalid AndroidKeyStore alias" }
    }

    companion object {
        const val DEFAULT_ALIAS = "lyravoxen.phonebox.client.v1"
        private const val ANDROID_KEY_STORE = "AndroidKeyStore"
        private const val CERTIFICATE_VALIDITY_MILLIS = 5L * 365 * 24 * 60 * 60 * 1000
    }
}

/** Pin-only peer trust manager; no trust-all behavior and no cleartext downgrade. */
internal class PhoneBoxPinnedTrustManager(
    expectedFingerprint: String
) : X509TrustManager {
    private val normalizedFingerprint = expectedFingerprint.replace(":", "").trim()

    init {
        require(normalizedFingerprint.matches(Regex("^[0-9a-fA-F]{64}$")))
    }

    override fun checkServerTrusted(chain: Array<out X509Certificate>, authType: String) {
        val leaf = chain.firstOrNull() ?: throw CertificateException("Peer certificate chain is empty")
        try {
            leaf.checkValidity()
        } catch (error: Exception) {
            throw CertificateException("Peer certificate is outside its validity window", error)
        }
        if (!PhoneBoxTlsPolicy.matchesFingerprint(leaf.encoded, normalizedFingerprint)) {
            throw CertificateException("Peer certificate fingerprint does not match the confirmed pin")
        }
    }

    override fun checkClientTrusted(chain: Array<out X509Certificate>, authType: String) {
        throw CertificateException("Client-mode trust manager cannot validate inbound client certificates")
    }

    override fun getAcceptedIssuers(): Array<X509Certificate> = emptyArray()
}


/** Server-side trust manager; only the explicitly pinned client certificate is accepted. */
internal class PhoneBoxPinnedClientTrustManager(
    expectedFingerprint: String
) : X509TrustManager {
    private val normalizedFingerprint = expectedFingerprint.replace(":", "").trim()

    init {
        require(normalizedFingerprint.matches(Regex("^[0-9a-fA-F]{64}$")))
    }

    override fun checkClientTrusted(chain: Array<out X509Certificate>, authType: String) {
        val leaf = chain.firstOrNull() ?: throw CertificateException("Client certificate chain is empty")
        try {
            leaf.checkValidity()
        } catch (error: Exception) {
            throw CertificateException("Client certificate is outside its validity window", error)
        }
        if (!PhoneBoxTlsPolicy.matchesFingerprint(leaf.encoded, normalizedFingerprint)) {
            throw CertificateException("Client certificate fingerprint does not match the confirmed pin")
        }
    }

    override fun checkServerTrusted(chain: Array<out X509Certificate>, authType: String) {
        throw CertificateException("Server-mode trust manager cannot validate server certificates")
    }

    override fun getAcceptedIssuers(): Array<X509Certificate> = emptyArray()
}
