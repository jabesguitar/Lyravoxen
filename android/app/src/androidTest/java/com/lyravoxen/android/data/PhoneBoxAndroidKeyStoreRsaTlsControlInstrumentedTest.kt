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
import java.security.cert.X509Certificate
import java.util.Date
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLContext
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLSocket
import javax.net.ssl.X509KeyManager
import javax.security.auth.x500.X500Principal
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

/** Diagnostic-only RSA control to distinguish AndroidKeyStore EC-specific failure from provider-wide failure. */
@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreRsaTlsControlInstrumentedTest {
    private fun certificateProfile(certificate: X509Certificate): String =
        "subject=${certificate.subjectX500Principal.name};issuer=${certificate.issuerX500Principal.name};" +
            "publicKey=${certificate.publicKey.algorithm};signature=${certificate.sigAlgName};" +
            "basicConstraints=${certificate.basicConstraints};keyUsage=${certificate.keyUsage?.contentToString()};" +
            "extendedKeyUsage=${runCatching { certificate.extendedKeyUsage }.getOrNull()};" +
            "san=${runCatching { certificate.subjectAlternativeNames }.getOrNull()};" +
            "criticalOids=${certificate.criticalExtensionOIDs};nonCriticalOids=${certificate.nonCriticalExtensionOIDs}"

    private fun assertRsaServerAuth(protocol: String) {
        val alias = "lyravoxen.phonebox.rsa.control"
        val now = System.currentTimeMillis()
        val generator = KeyPairGenerator.getInstance(
            KeyProperties.KEY_ALGORITHM_RSA,
            "AndroidKeyStore"
        )
        generator.initialize(
            KeyGenParameterSpec.Builder(alias, KeyProperties.PURPOSE_SIGN)
                .setKeySize(2048)
                .setDigests(KeyProperties.DIGEST_SHA256)
                .setSignaturePaddings(
                    KeyProperties.SIGNATURE_PADDING_RSA_PKCS1,
                    KeyProperties.SIGNATURE_PADDING_RSA_PSS
                )
                .setCertificateSubject(X500Principal("CN=Lyravoxen PhoneBox RSA TLS Control"))
                .setCertificateSerialNumber(BigInteger(96, SecureRandom()).abs().add(BigInteger.ONE))
                .setCertificateNotBefore(Date(now - 60_000L))
                .setCertificateNotAfter(Date(now + 365L * 24 * 60 * 60 * 1000))
                .setUserAuthenticationRequired(false)
                .build()
        )
        generator.generateKeyPair()

        val trace = CopyOnWriteArrayList<String>()
        val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
        val factory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
            init(keyStore, null)
        }
        val keyManager = factory.keyManagers.filterIsInstance<X509KeyManager>().firstOrNull()
            ?: throw AssertionError("AndroidKeyStore did not expose an X509KeyManager")
        val selectedAlias = keyManager.chooseServerAlias("RSA", null, null)
            ?: throw AssertionError("Default AndroidKeyStore key manager did not choose an RSA server alias")
        val chain = keyManager.getCertificateChain(selectedAlias)
        assertNotNull(chain)
        assertTrue(chain.isNotEmpty())
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(chain.first().encoded)
        trace += "rsa-selected-alias=$selectedAlias"
        trace += "rsa-private-key-present=${keyManager.getPrivateKey(selectedAlias) != null}"
        trace += "android-keystore-rsa-certificate-profile=" + certificateProfile(chain.first() as X509Certificate)

        val serverContext = SSLContext.getInstance("TLS").apply {
            init(factory.keyManagers, null, SecureRandom())
        }
        val clientContext = SSLContext.getInstance("TLS").apply {
            init(null, arrayOf(PhoneBoxPinnedTrustManager(fingerprint) { trace += it }), SecureRandom())
        }
        val executor = Executors.newSingleThreadExecutor()
        var listener: SSLServerSocket? = null
        var client: SSLSocket? = null
        var serverFuture: java.util.concurrent.Future<String>? = null
        try {
            val server = serverContext.serverSocketFactory.createServerSocket(
                0, 1, InetAddress.getLoopbackAddress()
            ) as SSLServerSocket
            listener = server
            server.needClientAuth = false
            server.enabledProtocols = arrayOf(protocol)
            server.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                server.accept().use { accepted ->
                    val socket = accepted as SSLSocket
                    socket.useClientMode = false
                    socket.needClientAuth = false
                    socket.enabledProtocols = arrayOf(protocol)
                    socket.soTimeout = 10_000
                    socket.startHandshake()
                    "android-keystore-rsa:" + socket.session.protocol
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
            assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(socket.session.peerCertificates.first().encoded, fingerprint))
            assertTrue(trace.contains("client-trust-server-ok"))
            assertEquals("android-keystore-rsa:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
        } catch (failure: Throwable) {
            failure.addSuppressed(IllegalStateException(
                "AndroidKeyStore RSA TLS diagnostic protocol=" + protocol +
                    " selectedAlias=" + selectedAlias + " trace=" + trace.joinToString()
            ))
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(failure::addSuppressed)
            throw failure
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
        }
    }

    @Test fun androidKeyStoreRsaServerAuthSucceedsWithTls12() = assertRsaServerAuth("TLSv1.2")
    @Test fun androidKeyStoreRsaServerAuthSucceedsWithTls13() = assertRsaServerAuth("TLSv1.3")
}
