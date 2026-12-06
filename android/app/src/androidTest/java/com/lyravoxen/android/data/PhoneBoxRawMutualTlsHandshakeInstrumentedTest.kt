package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.net.Inet4Address
import java.net.InetSocketAddress
import java.net.NetworkInterface
import java.security.KeyStore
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
            serverSocket.needClientAuth = true
            serverSocket.enabledProtocols = arrayOf(protocol)
            serverSocket.soTimeout = 10_000

            val serverFuture = executor.submit<String> {
                serverSocket.accept().use { raw ->
                    val accepted = raw as SSLSocket
                    accepted.useClientMode = false
                    accepted.needClientAuth = true
                    accepted.enabledProtocols = arrayOf(protocol)
                    accepted.soTimeout = 10_000
                    accepted.startHandshake()
                    val peer = accepted.session.peerCertificates.first() as X509Certificate
                    assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(peer.encoded, clientIdentity.fingerprint))
                    assertTrue(!accepted.session.localCertificates.isNullOrEmpty())
                    "server:" + accepted.session.protocol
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
            assertEquals("server:" + protocol, serverFuture.get(12, TimeUnit.SECONDS))
            assertTrue("Client trust callback missing: " + trace, trace.contains("client-trust-server-ok"))
            assertTrue("Server trust callback missing: " + trace, trace.contains("server-trust-client-ok"))
            assertTrue("Client alias callback missing: " + trace, trace.any { it.startsWith("client-choose-client:") && it.endsWith("selected=true") })
        } catch (error: Throwable) {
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
}
