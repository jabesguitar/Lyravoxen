package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import java.net.InetAddress
import java.net.InetSocketAddress
import java.security.KeyStore
import java.security.SecureRandom
import java.security.cert.X509Certificate
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import javax.net.ssl.KeyManagerFactory
import javax.net.ssl.SSLContext
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLSocket
import javax.net.ssl.X509KeyManager
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

/**
 * Diagnostic-only control: AndroidKeyStore + the platform KeyManagerFactory without
 * PhoneBoxPinnedAliasKeyManager. This determines whether the alias wrapper is responsible
 * for the server-certificate presentation failure. Trust still requires the exact SHA-256 pin.
 */
@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreDefaultManagerControlInstrumentedTest {
    private fun certificateProfile(certificate: X509Certificate): String =
        "subject=${certificate.subjectX500Principal.name};issuer=${certificate.issuerX500Principal.name};" +
            "publicKey=${certificate.publicKey.algorithm};signature=${certificate.sigAlgName};" +
            "basicConstraints=${certificate.basicConstraints};keyUsage=${certificate.keyUsage?.contentToString()};" +
            "extendedKeyUsage=${runCatching { certificate.extendedKeyUsage }.getOrNull()};" +
            "san=${runCatching { certificate.subjectAlternativeNames }.getOrNull()};" +
            "criticalOids=${certificate.criticalExtensionOIDs};nonCriticalOids=${certificate.nonCriticalExtensionOIDs}"

    private fun assertDefaultManagerServerAuth(protocol: String) {
        val trace = CopyOnWriteArrayList<String>()
        val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(
            "lyravoxen.phonebox.default-manager.control"
        )
        val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
        val factory = KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
            init(keyStore, null)
        }
        val keyManager = factory.keyManagers.filterIsInstance<X509KeyManager>().firstOrNull()
            ?: throw AssertionError("AndroidKeyStore did not expose an X509KeyManager")
        val selectedAlias = keyManager.chooseServerAlias("EC", null, null)
            ?: throw AssertionError("Default AndroidKeyStore key manager did not choose an EC server alias")
        val chain = keyManager.getCertificateChain(selectedAlias)
        assertNotNull(chain)
        assertTrue(chain.isNotEmpty())
        val certificate = chain.first()
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate.encoded)
        trace += "default-kmf-selected-alias-present=${keyManager.getPrivateKey(selectedAlias) != null}"
        trace += "identity-fingerprint-matches=${identity.fingerprint.equals(fingerprint, ignoreCase = true)}"
        trace += "android-keystore-certificate-profile=" + certificateProfile(certificate)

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
                    "default-manager-server:" + socket.session.protocol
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
            assertEquals("default-manager-server:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
        } catch (failure: Throwable) {
            failure.addSuppressed(IllegalStateException(
                "AndroidKeyStore default KeyManagerFactory diagnostic protocol=" + protocol +
                    " alias=" + selectedAlias + " trace=" + trace.joinToString()
            ))
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(failure::addSuppressed)
            throw failure
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
        }
    }

    @Test fun defaultAndroidKeyStoreManagerServerAuthSucceedsWithTls12() =
        assertDefaultManagerServerAuth("TLSv1.2")

    @Test fun defaultAndroidKeyStoreManagerServerAuthSucceedsWithTls13() =
        assertDefaultManagerServerAuth("TLSv1.3")
}
