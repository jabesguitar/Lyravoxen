package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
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

    private fun assertRawHandshake(protocol: String, advertiseClientIssuer: Boolean = true) {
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
                serverAlias, clientIdentity.fingerprint, clientIdentity.certificate.encoded,
                advertiseAcceptedIssuers = advertiseClientIssuer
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


    @Test fun rawMutualTlsHandshakeSucceedsWithTls12AndNoAdvertisedIssuer() =
        assertRawHandshake("TLSv1.2", advertiseClientIssuer = false)

    @Test fun rawMutualTlsHandshakeSucceedsWithTls13AndNoAdvertisedIssuer() =
        assertRawHandshake("TLSv1.3", advertiseClientIssuer = false)

}
