package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import android.util.Base64
import java.io.ByteArrayInputStream
import java.security.SecureRandom
import javax.net.ssl.KeyManagerFactory
import java.net.InetAddress
import javax.net.ssl.SSLContext
import javax.net.ssl.X509TrustManager
import javax.net.ssl.X509KeyManager
import java.security.cert.CertificateException
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.net.Inet4Address
import java.net.InetSocketAddress
import java.net.NetworkInterface
import java.security.KeyStore
import java.security.Signature
import java.util.Collections
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLSocket
import java.security.cert.X509Certificate

@RunWith(AndroidJUnit4::class)
class PhoneBoxRawMutualTlsHandshakeInstrumentedTest {
    private fun privateIpv4(): Inet4Address =
        Collections.list(NetworkInterface.getNetworkInterfaces())
            .filter { it.isUp && !it.isLoopback }
            .flatMap { Collections.list(it.inetAddresses) }
            .filterIsInstance<Inet4Address>()
            .firstOrNull { it.isSiteLocalAddress && !it.isLoopbackAddress }
            ?: error("No private IPv4 interface available for raw mTLS diagnostic")

    private fun clear(alias: String) {
        KeyStore.getInstance("AndroidKeyStore").apply {
            load(null)
            if (containsAlias(alias)) deleteEntry(alias)
        }
    }

    private fun assertRawHandshake(protocol: String) {
        val serverAlias = "test.phonebox.raw.server"
        val clientAlias = "test.phonebox.raw.client"
        clear(serverAlias)
        clear(clientAlias)
        val trace = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        var listener: SSLServerSocket? = null
        var client: SSLSocket? = null
        var serverFuture: java.util.concurrent.Future<String>? = null
        try {
            val identities = PhoneBoxAndroidKeyStoreIdentityProvider { event -> trace += event }
            val serverIdentity = identities.loadOrCreateIdentity(serverAlias)
            val clientIdentity = identities.loadOrCreateIdentity(clientAlias)
            val serverFactory = identities.createPinnedServerSocketFactory(
                serverAlias, clientIdentity.fingerprint, clientIdentity.certificate.encoded
            )
            val clientFactory = identities.createPinnedSocketFactory(
                clientAlias, serverIdentity.fingerprint
            )
            fun describeCertificate(role: String, certificate: X509Certificate) {
                val keyUsage = certificate.keyUsage?.joinToString(",") { it.toString() } ?: "none"
                val extendedUsage = runCatching { certificate.extendedKeyUsage?.joinToString(",") ?: "none" }.getOrDefault("unavailable")
                trace += role + "-certificate:publicKey=" + certificate.publicKey.algorithm +
                    ":signature=" + certificate.sigAlgName +
                    ":subject=" + certificate.subjectX500Principal.name +
                    ":issuer=" + certificate.issuerX500Principal.name +
                    ":keyUsage=" + keyUsage + ":extendedKeyUsage=" + extendedUsage
            }
            fun verifyAndroidKeyStoreSigning(alias: String, certificate: X509Certificate, role: String) {
                val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
                val privateKey = keyStore.getKey(alias, null) as java.security.PrivateKey
                val payload = ("PhoneBox mTLS signing probe " + role).toByteArray()
                val signer = Signature.getInstance("SHA256withECDSA")
                signer.initSign(privateKey)
                signer.update(payload)
                val signed = signer.sign()
                val verifier = Signature.getInstance("SHA256withECDSA")
                verifier.initVerify(certificate.publicKey)
                verifier.update(payload)
                check(verifier.verify(signed)) { role + " AndroidKeyStore signature does not match certificate" }
                trace += role + "-android-keystore-signature-probe-ok"
            }
            describeCertificate("server", serverIdentity.certificate)
            describeCertificate("client", clientIdentity.certificate)
            verifyAndroidKeyStoreSigning(serverAlias, serverIdentity.certificate, "server")
            verifyAndroidKeyStoreSigning(clientAlias, clientIdentity.certificate, "client")

            val address = privateIpv4()
            val serverSocket = serverFactory.createServerSocket(0, 1, address) as SSLServerSocket
            listener = serverSocket
            serverSocket.useClientMode = false
            serverSocket.needClientAuth = true
            serverSocket.enabledProtocols = arrayOf(protocol)
            serverSocket.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                try {
                    serverSocket.accept().use { raw ->
                        val accepted = raw as SSLSocket
                        accepted.useClientMode = false
                        accepted.needClientAuth = true
                        accepted.enabledProtocols = arrayOf(protocol)
                        accepted.soTimeout = 10_000
                        trace += "raw-server-socket-configured:needClientAuth=" + accepted.needClientAuth +
                            ":protocols=" + accepted.enabledProtocols.joinToString(",")
                        accepted.startHandshake()
                        val peer = accepted.session.peerCertificates.first() as X509Certificate
                        assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(peer.encoded, clientIdentity.fingerprint))
                        assertTrue(!accepted.session.localCertificates.isNullOrEmpty())
                        "server:" + accepted.session.protocol
                    }
                } catch (failure: Throwable) {
                    trace += "raw-server-error:" + failure.javaClass.simpleName + ":" + (failure.message ?: "")
                    throw failure
                }
            }

            val socket = clientFactory.createSocket() as SSLSocket
            client = socket
            socket.useClientMode = true
            socket.enabledProtocols = arrayOf(protocol)
            socket.soTimeout = 10_000
            socket.connect(InetSocketAddress(address, serverSocket.localPort), 5_000)
            socket.startHandshake()
            assertEquals(protocol, socket.session.protocol)
            assertTrue(!socket.session.localCertificates.isNullOrEmpty())
            val peer = socket.session.peerCertificates.first() as X509Certificate
            assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(peer.encoded, serverIdentity.fingerprint))
            assertEquals("server:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
            assertTrue("Client trust callback missing: " + trace, trace.contains("client-trust-server-ok"))
            assertTrue("Server trust callback missing: " + trace, trace.contains("server-trust-client-ok"))
            assertTrue("Client alias callback missing: " + trace, trace.any { it.startsWith("client-choose-client:") && it.endsWith("selected=true") })
        } catch (error: Throwable) {
            trace += "raw-client-error:" + error.javaClass.simpleName + ":" + (error.message ?: "")
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(error::addSuppressed)
            error.addSuppressed(IllegalStateException("Raw mTLS diagnostic protocol=" + protocol + " trace=" + trace.joinToString()))
            throw error
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
            clear(serverAlias)
            clear(clientAlias)
        }
    }

    @Test fun rawMutualTlsHandshakeSucceedsWithTls12() = assertRawHandshake("TLSv1.2")

    @Test fun rawMutualTlsHandshakeSucceedsWithTls13() = assertRawHandshake("TLSv1.3")

    private fun assertServerAuthenticationOnly(protocol: String) {
        val serverAlias = "test.phonebox.serveronly.server"
        val clientAlias = "test.phonebox.serveronly.client"
        clear(serverAlias)
        clear(clientAlias)
        val trace = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        var listener: SSLServerSocket? = null
        var client: SSLSocket? = null
        var serverFuture: java.util.concurrent.Future<String>? = null
        try {
            val identities = PhoneBoxAndroidKeyStoreIdentityProvider { event -> trace += event }
            val serverIdentity = identities.loadOrCreateIdentity(serverAlias)
            val clientIdentity = identities.loadOrCreateIdentity(clientAlias)
            val serverFactory = identities.createPinnedServerSocketFactory(
                serverAlias, clientIdentity.fingerprint, clientIdentity.certificate.encoded
            )
            val clientFactory = identities.createPinnedSocketFactory(
                clientAlias, serverIdentity.fingerprint
            )
            val address = privateIpv4()
            val serverSocket = serverFactory.createServerSocket(0, 1, address) as SSLServerSocket
            listener = serverSocket
            serverSocket.useClientMode = false
            serverSocket.needClientAuth = false
            serverSocket.wantClientAuth = false
            serverSocket.enabledProtocols = arrayOf(protocol)
            serverSocket.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                try {
                    serverSocket.accept().use { raw ->
                        val accepted = raw as SSLSocket
                        accepted.useClientMode = false
                        accepted.needClientAuth = false
                        accepted.wantClientAuth = false
                        accepted.enabledProtocols = arrayOf(protocol)
                        accepted.soTimeout = 10_000
                        trace += "server-only-socket-configured:needClientAuth=" + accepted.needClientAuth
                        accepted.startHandshake()
                        assertTrue(!accepted.session.localCertificates.isNullOrEmpty())
                        "server-only:" + accepted.session.protocol
                    }
                } catch (failure: Throwable) {
                    trace += "server-only-error:" + failure.javaClass.simpleName + ":" + (failure.message ?: "")
                    throw failure
                }
            }

            val socket = clientFactory.createSocket() as SSLSocket
            client = socket
            socket.useClientMode = true
            socket.enabledProtocols = arrayOf(protocol)
            socket.soTimeout = 10_000
            socket.connect(InetSocketAddress(address, serverSocket.localPort), 5_000)
            socket.startHandshake()
            assertEquals(protocol, socket.session.protocol)
            assertTrue("Client trust callback missing: " + trace, trace.contains("client-trust-server-ok"))
            assertTrue(!socket.session.peerCertificates.isEmpty())
            assertTrue(socket.session.localCertificates.isNullOrEmpty())
            assertEquals("server-only:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
            assertFalse("Client certificate should not be requested: " + trace, trace.any { it.startsWith("client-choose-client:") })
            assertFalse("Server should not validate client certificate: " + trace, trace.contains("server-trust-client-ok"))
        } catch (error: Throwable) {
            trace += "server-only-client-error:" + error.javaClass.simpleName + ":" + (error.message ?: "")
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(error::addSuppressed)
            error.addSuppressed(IllegalStateException("Server-auth-only diagnostic protocol=" + protocol + " trace=" + trace.joinToString()))
            throw error
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
            clear(serverAlias)
            clear(clientAlias)
        }
    }

    @Test fun serverAuthenticationOnlySucceedsWithTls12() = assertServerAuthenticationOnly("TLSv1.2")

    @Test fun serverAuthenticationOnlySucceedsWithTls13() = assertServerAuthenticationOnly("TLSv1.3")

}


@RunWith(AndroidJUnit4::class)
class PhoneBoxSoftwareKeyTlsControlInstrumentedTest {
    private val password = "phonebox-test".toCharArray()

    private fun testKeyStore(): KeyStore =
        KeyStore.getInstance("PKCS12").apply {
            val bytes = Base64.decode(TEST_P12_BASE64, Base64.DEFAULT)
            load(ByteArrayInputStream(bytes), password)
        }

    private fun keyManagers(keyStore: KeyStore) =
        KeyManagerFactory.getInstance(KeyManagerFactory.getDefaultAlgorithm()).apply {
            init(keyStore, password)
        }.keyManagers

    private fun pinnedKeyManagers(keyStore: KeyStore, role: String, trace: MutableList<String>) : Array<javax.net.ssl.KeyManager> {
        val delegate = keyManagers(keyStore).filterIsInstance<X509KeyManager>().first()
        return arrayOf(PhoneBoxPinnedAliasKeyManager(delegate, "phonebox-test", role) { event -> trace += event })
    }

    private fun pinnedTrustManager(
        certificate: X509Certificate,
        fingerprint: String,
        trace: MutableList<String>
    ): X509TrustManager = object : X509TrustManager {
        private fun verify(chain: Array<out X509Certificate>, label: String) {
            val leaf = chain.firstOrNull() ?: throw CertificateException(label + " certificate chain is empty")
            leaf.checkValidity()
            if (!PhoneBoxTlsPolicy.matchesFingerprint(leaf.encoded, fingerprint)) {
                throw CertificateException(label + " certificate pin mismatch")
            }
            trace += label + "-pin-ok"
        }

        override fun checkServerTrusted(chain: Array<out X509Certificate>, authType: String) =
            verify(chain, "client-server")

        override fun checkClientTrusted(chain: Array<out X509Certificate>, authType: String) =
            verify(chain, "server-client")

        override fun getAcceptedIssuers(): Array<X509Certificate> = arrayOf(certificate)
    }

    private fun assertSoftwareKeyHandshake(protocol: String, mutualAuth: Boolean, usePinnedAlias: Boolean = false) {
        val trace = java.util.concurrent.CopyOnWriteArrayList<String>()
        val serverStore = testKeyStore()
        val clientStore = testKeyStore()
        val certificate = serverStore.getCertificate("phonebox-test") as X509Certificate
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate.encoded)
        val serverContext = SSLContext.getInstance("TLS").apply {
            val managers = if (usePinnedAlias) pinnedKeyManagers(serverStore, "software-server", trace) else keyManagers(serverStore)
            init(managers, arrayOf(pinnedTrustManager(certificate, fingerprint, trace)), SecureRandom())
        }
        val clientContext = SSLContext.getInstance("TLS").apply {
            val managers = if (usePinnedAlias) pinnedKeyManagers(clientStore, "software-client", trace) else keyManagers(clientStore)
            init(managers, arrayOf(pinnedTrustManager(certificate, fingerprint, trace)), SecureRandom())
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
            server.useClientMode = false
            server.needClientAuth = mutualAuth
            server.enabledProtocols = arrayOf(protocol)
            server.soTimeout = 10_000

            serverFuture = executor.submit<String> {
                server.accept().use { raw ->
                    val accepted = raw as SSLSocket
                    accepted.useClientMode = false
                    accepted.needClientAuth = mutualAuth
                    accepted.enabledProtocols = arrayOf(protocol)
                    accepted.soTimeout = 10_000
                    accepted.startHandshake()
                    if (mutualAuth) {
                        val peer = accepted.session.peerCertificates.first() as X509Certificate
                        assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(peer.encoded, fingerprint))
                    }
                    "software-server:" + accepted.session.protocol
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
            // Await the server handshake completion before checking its trust callback.
            // TLS 1.3 can return from the client-side startHandshake just before the server
            // thread has finished its final validation and recorded the callback.
            assertEquals("software-server:" + protocol, serverFuture?.get(12, TimeUnit.SECONDS))
            assertTrue(trace.contains("client-server-pin-ok"))
            if (mutualAuth) assertTrue(trace.contains("server-client-pin-ok"))
            else assertFalse(trace.contains("server-client-pin-ok"))
        } catch (failure: Throwable) {
            failure.addSuppressed(IllegalStateException(
                "Software-key TLS diagnostic protocol=" + protocol +
                    " mutualAuth=" + mutualAuth + " trace=" + trace.joinToString()
            ))
            runCatching { serverFuture?.get(2, TimeUnit.SECONDS) }.onFailure(failure::addSuppressed)
            throw failure
        } finally {
            runCatching { client?.close() }
            runCatching { listener?.close() }
            executor.shutdownNow()
        }
    }

    @Test fun softwareKeyServerAuthenticationSucceedsWithTls12() =
        assertSoftwareKeyHandshake("TLSv1.2", mutualAuth = false)

    @Test fun softwareKeyServerAuthenticationSucceedsWithTls13() =
        assertSoftwareKeyHandshake("TLSv1.3", mutualAuth = false)

    @Test fun softwareKeyMutualAuthenticationSucceedsWithTls12() =
        assertSoftwareKeyHandshake("TLSv1.2", mutualAuth = true)

    @Test fun softwareKeyMutualAuthenticationSucceedsWithTls13() =
        assertSoftwareKeyHandshake("TLSv1.3", mutualAuth = true)

    companion object {
        private const val TEST_P12_BASE64 = "MIIEtwIBAzCCBG0GCSqGSIb3DQEHAaCCBF4EggRaMIIEVjCCAtoGCSqGSIb3DQEHBqCCAsswggLHAgEAMIICwAYJKoZIhvcNAQcBMF8GCSqGSIb3DQEFDTBSMDEGCSqGSIb3DQEFDDAkBBAfqx4mGcpuTGBSx7g+RAhAAgIIADAMBggqhkiG9w0CCQUAMB0GCWCGSAFlAwQBKgQQb9Sic/uNqccdjUPtNdFk/oCCAlBhO5GBz4JQ9IQjglbfeePlHaZzCC1sz6ERLQsgt+/5yJ2ABRIx94sAut7mduzPYGaemBDOT35jkKlB2b5jI2ct+0r2bPj4VbknV+5CbsmmBV+mOLi+u+urmP6TOCOgf2wtS5WgsWXlw7mfqEz928E4qQdMelyvWnGmAldMAK5tLmBUsVUTu+wRRNdnRch7vcas0ccKR8dcQYHGlJoybnSW3ZJ6sxYrVbPdIgEhrni6y4xpfzY/XLeEB5lByXaefZInq4qnk9e5NEeejDHFXtDrc3Ss1p2ptfKyhC1aDQQTmleztS3uFnyuX5BWo/iVZx2OFL0O3vIMNRf1gPd7/4hN5SouOMAk9GwqS6WSv6c00YyxIwEHQBeyYn328vtFsCOqjI9t7hk35tWYIvBfRjkVS5TcZrlD35hJlFm9vL4LYzwbqwEyw4fI1z4tEEqnnhsM5hxDwIATwPamC0IUzOrqiMjr629biZRRBK2sPBN5P/MDSIqKCk9An6MuA67WRKmbE1Van+G9zUixF86vBN1oTv6CeB0Blj3rPcQLLhK2CoIaCyLDwZYQt4EPT8HpzZKd219fDdag9/nx6eB0Vyg7Kqtu/NfyeoeNclPrfajzkqKHsjeaJXSRAs8sku6UzMW+33xDbORmVFS00SlUrRYAa2Mq3qO2k3m584S4h3iBy70vhQPgRVCvaOf7UmoIPEfltGY2CDrX8vnoqZJwWI2CK2pwHqVQQnbHTiuPI9ZDCDBSL3npMrCfbj4M8my49UNBkHAwAf+VNq1VAZ5rTWbVMIIBdAYJKoZIhvcNAQcBoIIBZQSCAWEwggFdMIIBWQYLKoZIhvcNAQwKAQKggfcwgfQwXwYJKoZIhvcNAQUNMFIwMQYJKoZIhvcNAQUMMCQEEAkRPkU03FzR5Zh9aApyM20CAggAMAwGCCqGSIb3DQIJBQAwHQYJYIZIAWUDBAEqBBA7vwbBsRbGm+S3fPFiHKWcBIGQJEfAW3d2dceX9PzIqA1paxAALR+UaFimGQoL48cuscOt1GP7sGDwzfTh3lkT+8ZhhXJdtjvc4rFbtVqa5JQNduD5k2+sCK3MY/WmO43rSBUM5a1JsSmEjDxMojAZH8kr+3MeyN4mtQepoZeTIcZ691uAoOpbnSSk0+kTu6Zd25S0Wly9n5tORe0t37E7N1rAMVAwIwYJKoZIhvcNAQkVMRYEFCw/l35+hnRSiD6f5oT4YfRKi2yhMCkGCSqGSIb3DQEJFDEcHhoAcABoAG8AbgBlAGIAbwB4AC0AdABlAHMAdDBBMDEwDQYJYIZIAWUDBAIBBQAEIMrYJAvCJLmrFmFRwdSggbcZLHeEBAvcD9SoTf6qb3UKBAhTxt7bHNYjQQICCAA="
    }

    @Test fun softwareKeyPinnedAliasMutualAuthenticationSucceedsWithTls12() =
        assertSoftwareKeyHandshake("TLSv1.2", mutualAuth = true, usePinnedAlias = true)

    @Test fun softwareKeyPinnedAliasMutualAuthenticationSucceedsWithTls13() =
        assertSoftwareKeyHandshake("TLSv1.3", mutualAuth = true, usePinnedAlias = true)

}
