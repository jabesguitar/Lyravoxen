package com.lyravoxen.android.data

import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import androidx.test.ext.junit.runners.AndroidJUnit4
import java.math.BigInteger
import java.net.InetAddress
import java.net.InetSocketAddress
import java.security.KeyPairGenerator
import java.security.KeyStore
import java.security.SecureRandom
import java.security.Signature
import java.security.cert.X509Certificate
import java.security.spec.ECGenParameterSpec
import java.util.Date
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLContext
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLSocket
import javax.net.ssl.X509KeyManager
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import javax.security.auth.x500.X500Principal

/**
 * Test-only AndroidKeyStore authorization-profile matrix. The same TLS harness is used for
 * sign-only vs sign+verify purposes and SHA-256-only vs SHA-256+SHA-512 digest authorizations.
 * No production key policy is changed by this diagnostic.
 */
@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreAuthorizationProfileTlsControlInstrumentedTest {
    private fun clear(alias: String) {
        KeyStore.getInstance("AndroidKeyStore").apply {
            load(null)
            if (containsAlias(alias)) deleteEntry(alias)
        }
    }

    private fun assertServerAuth(
        protocol: String,
        purposes: Int,
        digests: Array<String>,
        profile: String
    ) {
        val alias = "test.phonebox.auth.$profile.${protocol.lowercase().replace(".", "")}"
        clear(alias)
        val trace = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        var listener: SSLServerSocket? = null
        var client: SSLSocket? = null
        var serverFuture: java.util.concurrent.Future<String>? = null
        try {
            val now = System.currentTimeMillis()
            val generator = KeyPairGenerator.getInstance(
                KeyProperties.KEY_ALGORITHM_EC,
                "AndroidKeyStore"
            )
            generator.initialize(
                KeyGenParameterSpec.Builder(alias, purposes)
                    .setAlgorithmParameterSpec(ECGenParameterSpec("secp256r1"))
                    .setDigests(*digests)
                    .setCertificateSubject(X500Principal("CN=PhoneBox Authorization Profile $profile"))
                    .setCertificateSerialNumber(BigInteger(96, SecureRandom()).abs().add(BigInteger.ONE))
                    .setCertificateNotBefore(Date(now - 60_000L))
                    .setCertificateNotAfter(Date(now + 365L * 24 * 60 * 60 * 1000))
                    .setUserAuthenticationRequired(false)
                    .build()
            )
            generator.generateKeyPair()

            val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
            val privateKey = keyStore.getKey(alias, null) as? java.security.PrivateKey
            val certificate = keyStore.getCertificate(alias) as? X509Certificate
                ?: throw AssertionError("AndroidKeyStore certificate missing for $profile")
            assertTrue("Private key must remain non-exportable", privateKey != null && privateKey.encoded == null)
            certificate.checkValidity()
            certificate.verify(certificate.publicKey)
            val chain = keyStore.getCertificateChain(alias)
            assertTrue("AndroidKeyStore certificate chain missing", !chain.isNullOrEmpty())
            trace += "profile=$profile:purposes=$purposes:digests=${digests.joinToString(",")}"
            trace += "key=${privateKey?.algorithm}:class=${privateKey?.javaClass?.name}:format=${privateKey?.format}:nonExportable=${privateKey?.encoded == null}"
            trace += "certificate=${certificate.sigAlgName}:keyUsage=${certificate.keyUsage?.joinToString(",") ?: "none"}"
            if (privateKey != null) {
                val payload = "PhoneBox TLS signature probe".toByteArray()
                listOf("SHA256withECDSA", "NONEwithECDSA").forEach { algorithm ->
                    runCatching {
                        val signer = Signature.getInstance(algorithm).apply {
                            initSign(privateKey)
                            update(payload)
                        }
                        val signed = signer.sign()
                        val verifier = Signature.getInstance(algorithm).apply {
                            initVerify(certificate.publicKey)
                            update(payload)
                        }
                        check(verifier.verify(signed))
                        trace += "signature-probe-$algorithm-ok"
                    }.onFailure { trace += "signature-probe-$algorithm-failed:${it.javaClass.simpleName}:${it.message}" }
                }
            }

            if (KeyProperties.DIGEST_NONE in digests) {
                check(trace.contains("signature-probe-NONEwithECDSA-ok")) {
                    "AndroidKeyStore raw ECDSA signature probe failed: $trace"
                }
            }

            val keyManagerFactory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
                init(keyStore, null)
            }
            val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate.encoded)
            val delegate = keyManagerFactory.keyManagers
                .filterIsInstance<X509KeyManager>()
                .firstOrNull()
                ?: throw AssertionError("AndroidKeyStore X509KeyManager missing")
            val pinnedServerKeyManager = PhoneBoxPinnedAliasKeyManager(
                delegate,
                alias,
                "authorization-matrix-server"
            ) { trace += it }
            val serverContext = SSLContext.getInstance("TLS").apply {
                init(arrayOf(pinnedServerKeyManager), null, SecureRandom())
            }
            trace += "ssl-context-provider=${serverContext.provider.name}"
            val clientContext = SSLContext.getInstance("TLS").apply {
                init(null, arrayOf(PhoneBoxPinnedTrustManager(fingerprint) { trace += it }), SecureRandom())
            }

            val server = serverContext.serverSocketFactory.createServerSocket(
                0, 1, InetAddress.getLoopbackAddress()
            ) as SSLServerSocket
            listener = server
            server.needClientAuth = false
            server.enabledProtocols = arrayOf(protocol)
            server.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                try {
                    server.accept().use { raw ->
                        val accepted = raw as SSLSocket
                        accepted.useClientMode = false
                        accepted.needClientAuth = false
                        accepted.enabledProtocols = arrayOf(protocol)
                        accepted.soTimeout = 10_000
                        accepted.startHandshake()
                        "server:$protocol:${accepted.session.cipherSuite}"
                    }
                } catch (failure: Throwable) {
                    trace += "server-error=${failure.javaClass.simpleName}:${failure.message}"
                    throw failure
                }
            }

            val socket = clientContext.socketFactory.createSocket() as SSLSocket
            client = socket
            socket.useClientMode = true
            socket.enabledProtocols = arrayOf(protocol)
            socket.soTimeout = 10_000
            socket.connect(InetSocketAddress(InetAddress.getLoopbackAddress(), server.localPort), 5_000)
            socket.startHandshake()
            assertEquals(protocol, socket.session.protocol)
            val peer = socket.session.peerCertificates.first() as X509Certificate
            assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(peer.encoded, fingerprint))
            assertTrue("Pinned trust callback missing: $trace", trace.contains("client-trust-server-ok"))
            val serverResult = serverFuture?.get(12, TimeUnit.SECONDS)
            assertTrue("Server handshake result missing: $trace", serverResult?.startsWith("server:$protocol:") == true)
            trace += "handshake-ok:${socket.session.protocol}:${socket.session.cipherSuite}"
        } catch (failure: Throwable) {
            trace += "client-error=${failure.javaClass.simpleName}:${failure.message}"
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(failure::addSuppressed)
            failure.addSuppressed(IllegalStateException("AndroidKeyStore authorization profile trace=$trace"))
            throw failure
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
            clear(alias)
        }
    }

    @Test fun signOnlyNoneAndSha256ServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256), "sign-only-none-sha256"
    )

    @Test fun signOnlyNoneAndSha256ServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256), "sign-only-none-sha256"
    )

    @Test fun signOnlyAllDigestsServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA384, KeyProperties.DIGEST_SHA512),
        "sign-only-all-digests"
    )

    @Test fun signOnlyAllDigestsServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA384, KeyProperties.DIGEST_SHA512),
        "sign-only-all-digests"
    )

    @Test fun signVerifyAllDigestsServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA384, KeyProperties.DIGEST_SHA512),
        "sign-verify-all-digests"
    )

    @Test fun signVerifyAllDigestsServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_NONE, KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA384, KeyProperties.DIGEST_SHA512),
        "sign-verify-all-digests"
    )

    @Test fun signOnlySha256Sha512ServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA512), "sign-only-wide-digest"
    )

    @Test fun signOnlySha256Sha512ServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN,
        arrayOf(KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA512), "sign-only-wide-digest"
    )

    @Test fun signVerifySha256ServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_SHA256), "sign-verify-sha256"
    )

    @Test fun signVerifySha256ServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_SHA256), "sign-verify-sha256"
    )

    @Test fun signVerifySha256Sha512ServerAuthTls12() = assertServerAuth(
        "TLSv1.2", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA512), "sign-verify-wide-digest"
    )

    @Test fun signVerifySha256Sha512ServerAuthTls13() = assertServerAuth(
        "TLSv1.3", KeyProperties.PURPOSE_SIGN or KeyProperties.PURPOSE_VERIFY,
        arrayOf(KeyProperties.DIGEST_SHA256, KeyProperties.DIGEST_SHA512), "sign-verify-wide-digest"
    )
}
