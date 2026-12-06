package com.lyravoxen.android.data

import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import java.math.BigInteger
import java.io.ByteArrayInputStream
import java.net.Socket
import java.security.Principal
import java.security.PrivateKey
import java.security.KeyPairGenerator
import java.security.KeyStore
import java.security.SecureRandom
import java.security.cert.CertificateException
import java.security.cert.CertificateFactory
import java.security.cert.X509Certificate
import java.util.Date
import javax.net.ssl.KeyManager
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLEngine
import javax.net.ssl.X509ExtendedKeyManager
import javax.net.ssl.X509KeyManager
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
internal class PhoneBoxAndroidKeyStoreIdentityProvider(
    private val diagnostics: ((String) -> Unit)? = null
) {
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
        // Pin the local client alias explicitly. The server's pin-only trust manager exposes
        // no public CA issuers, so the platform key manager may otherwise omit the client
        // certificate from the TLS Certificate message and the mutual-auth handshake is closed.
        context.init(
            pinnedKeyManagers(keyManagerFactory.keyManagers, alias, "client"),
            arrayOf(PhoneBoxPinnedTrustManager(normalizedPin, diagnostics)),
            SecureRandom()
        )
        return context.socketFactory
    }

    fun createPinnedServerSocketFactory(
        alias: String,
        expectedClientFingerprint: String?,
        expectedClientCertificateDer: ByteArray
    ): javax.net.ssl.SSLServerSocketFactory {
        requireValidAlias(alias)
        val normalizedPin = expectedClientFingerprint?.replace(":", "")?.trim()
        require(!normalizedPin.isNullOrBlank() && normalizedPin.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "A confirmed client fingerprint is required"
        }

        require(expectedClientCertificateDer.isNotEmpty()) { "Pinned client certificate is required for mTLS issuer selection" }
        val expectedClientCertificate = CertificateFactory.getInstance("X.509")
            .generateCertificate(ByteArrayInputStream(expectedClientCertificateDer)) as? X509Certificate
            ?: throw IllegalArgumentException("Pinned client certificate is invalid")
        expectedClientCertificate.checkValidity()
        require(PhoneBoxTlsPolicy.matchesFingerprint(expectedClientCertificate.encoded, normalizedPin)) {
            "Pinned client certificate does not match the confirmed fingerprint"
        }

        val keyStore = loadKeyStore()
        check(keyStore.isKeyEntry(alias)) { "PhoneBox server identity must exist before TLS setup" }
        val keyManagerFactory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm())
        keyManagerFactory.init(keyStore, null)

        val context = SSLContext.getInstance("TLS")
        context.init(
            pinnedKeyManagers(keyManagerFactory.keyManagers, alias, "server"),
            arrayOf(PhoneBoxPinnedClientTrustManager(normalizedPin, expectedClientCertificate, diagnostics)),
            SecureRandom()
        )
        return context.serverSocketFactory
    }

    private fun pinnedKeyManagers(managers: Array<KeyManager>, alias: String, role: String): Array<KeyManager> {
        val delegate = managers.filterIsInstance<X509KeyManager>().firstOrNull()
            ?: throw IllegalStateException("AndroidKeyStore did not provide an X.509 key manager")
        check(delegate.getPrivateKey(alias) != null && !delegate.getCertificateChain(alias).isNullOrEmpty()) {
            "Requested PhoneBox identity alias is not available to the TLS key manager"
        }
        diagnostics?.invoke("$role-alias-ready")
        return arrayOf(PhoneBoxPinnedAliasKeyManager(delegate, alias, role, diagnostics))
    }

    private fun generateIdentity(alias: String) {
        val now = System.currentTimeMillis()
        val generator = KeyPairGenerator.getInstance(
            KeyProperties.KEY_ALGORITHM_EC,
            ANDROID_KEY_STORE
        )
        val spec = KeyGenParameterSpec.Builder(alias, KeyProperties.PURPOSE_SIGN)
            .setAlgorithmParameterSpec(java.security.spec.ECGenParameterSpec("secp256r1"))
            // AndroidOpenSSL's ECDSA TLS path signs a precomputed digest via NONEwithECDSA.
            // AndroidKeyStore must authorize DIGEST_NONE as well as SHA-256 or TLS closes the
            // handshake before peer certificate validation, despite a valid key/certificate.
            .setDigests(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256)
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
        const val DEFAULT_ALIAS = "lyravoxen.phonebox.client.v2"
        private const val ANDROID_KEY_STORE = "AndroidKeyStore"
        private const val CERTIFICATE_VALIDITY_MILLIS = 5L * 365 * 24 * 60 * 60 * 1000
    }
}

/** Pin-only peer trust manager; no trust-all behavior and no cleartext downgrade. */
internal class PhoneBoxPinnedTrustManager(
    expectedFingerprint: String,
    private val diagnostics: ((String) -> Unit)? = null
) : X509TrustManager {
    private val normalizedFingerprint = expectedFingerprint.replace(":", "").trim()

    init {
        require(normalizedFingerprint.matches(Regex("^[0-9a-fA-F]{64}$")))
    }

    override fun checkServerTrusted(chain: Array<out X509Certificate>, authType: String) {
        diagnostics?.invoke("client-trust-server-check:chain=${chain.size}:auth=$authType")
        val leaf = chain.firstOrNull() ?: throw CertificateException("Peer certificate chain is empty")
        try {
            leaf.checkValidity()
        } catch (error: Exception) {
            throw CertificateException("Peer certificate is outside its validity window", error)
        }
        if (!PhoneBoxTlsPolicy.matchesFingerprint(leaf.encoded, normalizedFingerprint)) {
            diagnostics?.invoke("client-trust-server-pin-mismatch")
            throw CertificateException("Peer certificate fingerprint does not match the confirmed pin")
        }
        diagnostics?.invoke("client-trust-server-ok")
    }

    override fun checkClientTrusted(chain: Array<out X509Certificate>, authType: String) {
        throw CertificateException("Client-mode trust manager cannot validate inbound client certificates")
    }

    override fun getAcceptedIssuers(): Array<X509Certificate> {
        diagnostics?.invoke("client-trust-accepted-issuers:0")
        return emptyArray()
    }
}


/** Server-side trust manager; only the explicitly pinned client certificate is accepted. */
internal class PhoneBoxPinnedClientTrustManager(
    expectedFingerprint: String,
    private val expectedClientCertificate: X509Certificate,
    private val diagnostics: ((String) -> Unit)? = null
) : X509TrustManager {
    private val normalizedFingerprint = expectedFingerprint.replace(":", "").trim()

    init {
        require(normalizedFingerprint.matches(Regex("^[0-9a-fA-F]{64}$")))
        require(PhoneBoxTlsPolicy.matchesFingerprint(expectedClientCertificate.encoded, normalizedFingerprint)) {
            "Accepted client certificate does not match the configured pin"
        }
        expectedClientCertificate.checkValidity()
    }

    override fun checkClientTrusted(chain: Array<out X509Certificate>, authType: String) {
        diagnostics?.invoke("server-trust-client-check:chain=${chain.size}:auth=$authType")
        val leaf = chain.firstOrNull() ?: throw CertificateException("Client certificate chain is empty")
        try {
            leaf.checkValidity()
        } catch (error: Exception) {
            throw CertificateException("Client certificate is outside its validity window", error)
        }
        if (!PhoneBoxTlsPolicy.matchesFingerprint(leaf.encoded, normalizedFingerprint)) {
            diagnostics?.invoke("server-trust-client-pin-mismatch")
            throw CertificateException("Client certificate fingerprint does not match the confirmed pin")
        }
        diagnostics?.invoke("server-trust-client-ok")
    }

    override fun checkServerTrusted(chain: Array<out X509Certificate>, authType: String) {
        throw CertificateException("Server-mode trust manager cannot validate server certificates")
    }

    override fun getAcceptedIssuers(): Array<X509Certificate> {
        // Conscrypt uses this issuer list when selecting a client certificate for CertificateRequest.
        // The PhoneBox peer certificate is self-signed, so its subject is also the accepted issuer.
        diagnostics?.invoke("server-trust-accepted-issuers:1")
        return arrayOf(expectedClientCertificate)
    }
}


/** Forces the exact AndroidKeyStore alias so client and server identities cannot be confused. */
private class PhoneBoxPinnedAliasKeyManager(
    private val delegate: X509KeyManager,
    private val pinnedAlias: String,
    private val role: String,
    private val diagnostics: ((String) -> Unit)?
) : X509ExtendedKeyManager() {
    private fun supports(keyType: String): Boolean {
        val algorithm = delegate.getCertificateChain(pinnedAlias)?.firstOrNull()?.publicKey?.algorithm
            ?: return false
        return keyType.equals(algorithm, ignoreCase = true) ||
            (algorithm.equals("EC", ignoreCase = true) && keyType.contains("EC", ignoreCase = true))
    }

    override fun getClientAliases(keyType: String, issuers: Array<out Principal>?): Array<String>? {
        val supported = supports(keyType)
        diagnostics?.invoke("$role-get-client-aliases:$keyType:selected=$supported:issuerCount=${issuers?.size ?: -1}")
        return if (supported) arrayOf(pinnedAlias) else null
    }

    override fun chooseClientAlias(
        keyType: Array<out String>,
        issuers: Array<out Principal>?,
        socket: Socket?
    ): String? {
        val selected = if (keyType.any(::supports)) pinnedAlias else null
        diagnostics?.invoke("$role-choose-client:${keyType.joinToString(",")}:selected=${selected != null}")
        return selected
    }

    override fun getServerAliases(keyType: String, issuers: Array<out Principal>?): Array<String>? {
        val supported = supports(keyType)
        diagnostics?.invoke("$role-get-server-aliases:$keyType:selected=$supported:issuerCount=${issuers?.size ?: -1}")
        return if (supported) arrayOf(pinnedAlias) else null
    }

    override fun chooseServerAlias(
        keyType: String,
        issuers: Array<out Principal>?,
        socket: Socket?
    ): String? {
        val selected = if (supports(keyType)) pinnedAlias else null
        diagnostics?.invoke("$role-choose-server-socket:$keyType:selected=${selected != null}")
        return selected
    }

    override fun chooseEngineClientAlias(
        keyType: Array<out String>,
        issuers: Array<out Principal>?,
        engine: SSLEngine?
    ): String? {
        val selected = if (keyType.any(::supports)) pinnedAlias else null
        diagnostics?.invoke("$role-choose-engine-client:${keyType.joinToString(",")}:selected=${selected != null}")
        return selected
    }

    override fun chooseEngineServerAlias(
        keyType: String,
        issuers: Array<out Principal>?,
        engine: SSLEngine?
    ): String? {
        val selected = if (supports(keyType)) pinnedAlias else null
        diagnostics?.invoke("$role-choose-server:$keyType:selected=${selected != null}")
        return selected
    }

    override fun getCertificateChain(alias: String): Array<X509Certificate>? {
        val selected = alias == pinnedAlias
        val chain = if (selected) delegate.getCertificateChain(alias) else null
        diagnostics?.invoke("$role-get-certificate-chain:selected=$selected:chainCount=${chain?.size ?: 0}")
        return chain
    }

    override fun getPrivateKey(alias: String): PrivateKey? {
        val selected = alias == pinnedAlias
        val key = if (selected) delegate.getPrivateKey(alias) else null
        diagnostics?.invoke("$role-get-private-key:selected=$selected:available=${key != null}")
        return key
    }
}

