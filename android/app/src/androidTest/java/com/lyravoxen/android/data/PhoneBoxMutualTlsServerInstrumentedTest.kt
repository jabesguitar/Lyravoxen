package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.OutputStream
import java.net.Inet4Address
import java.net.InetAddress
import java.net.NetworkInterface
import java.net.ServerSocket
import java.security.KeyStore
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit

@RunWith(AndroidJUnit4::class)
class PhoneBoxMutualTlsServerInstrumentedTest {
    private val serverAlias = "test.phonebox.server.e2e"
    private val clientAlias = "test.phonebox.client.e2e"

    private class FakeProvider : PhoneBoxDocumentProvider {
        val bytes = ByteArrayOutputStream()
        var stagingName: String? = null
        var promotedName: String? = null

        override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String {
            stagingName = displayName
            return "content://provider/document/$displayName"
        }
        override fun openOutputStream(documentUri: String): OutputStream = bytes
        override fun renameDocument(documentUri: String, newDisplayName: String): String? {
            promotedName = newDisplayName
            return "content://provider/document/$newDisplayName"
        }
    }

    private fun privateIpv4(): String {
        val addresses = java.util.Collections.list(NetworkInterface.getNetworkInterfaces())
            .filter { it.isUp && !it.isLoopback }
            .flatMap { network -> java.util.Collections.list(network.inetAddresses) }
            .filterIsInstance<Inet4Address>()
        return addresses.firstOrNull { address ->
            !address.isLoopbackAddress &&
                PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint(address.hostAddress ?: "", 45678)) == null
        }?.hostAddress ?: error("No private IPv4 interface is available for the mTLS emulator test")
    }

    private fun clearTestIdentities() {
        KeyStore.getInstance("AndroidKeyStore").apply {
            load(null)
            if (containsAlias(serverAlias)) deleteEntry(serverAlias)
            if (containsAlias(clientAlias)) deleteEntry(clientAlias)
        }
    }

    @Test fun optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive() {
        clearTestIdentities()
        val diagnostics = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        var server: PhoneBoxMutualTlsServer? = null
        var client: PhoneBoxMutualTlsConnection? = null
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider { event -> diagnostics += event }
            val serverIdentity = provider.loadOrCreateIdentity(serverAlias)
            val clientIdentity = provider.loadOrCreateIdentity(clientAlias)
            val serverFactory = provider.createPinnedServerSocketFactory(serverAlias, clientIdentity.fingerprint, clientIdentity.certificate.encoded)
            val clientFactory = provider.createPinnedSocketFactory(clientAlias, serverIdentity.fingerprint)

            val host = privateIpv4()
            val address = InetAddress.getByName(host)
            val probe = ServerSocket(0, 1, address)
            val port = probe.localPort
            probe.close()
            val endpoint = PhoneBoxPeerEndpoint(host, port)

            val serverInstance = PhoneBoxMutualTlsServer(
                socketFactory = serverFactory,
                acceptTimeoutMs = 15_000,
                handshakeTimeoutMs = 10_000,
                transferReadTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            server = serverInstance
            val future = executor.submit<PhoneBoxServerPeerSession> {
                serverInstance.acceptOne(endpoint, clientIdentity.fingerprint, userConsented = true)
            }

            val connector = PhoneBoxMutualTlsConnector(
                AndroidPhoneBoxTlsSocketFactory(clientFactory),
                connectTimeoutMs = 5_000,
                readTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            var clientConnection: PhoneBoxMutualTlsConnection? = null
            var lastConnectError: java.net.ConnectException? = null
            val connectDeadline = System.currentTimeMillis() + 5_000L
            while (clientConnection == null && System.currentTimeMillis() < connectDeadline) {
                try {
                    clientConnection = connector.connect(
                        endpoint, serverIdentity.fingerprint, userConsented = true
                    )
                } catch (error: java.net.ConnectException) {
                    lastConnectError = error
                    Thread.sleep(100)
                } catch (error: Exception) {
                    val serverFailure = runCatching { future.get(12, TimeUnit.SECONDS) }.exceptionOrNull()
                    if (serverFailure != null) error.addSuppressed(serverFailure)
                    error.addSuppressed(IllegalStateException("PhoneBox TLS trace: ${diagnostics.joinToString()}"))
                    throw error
                }
            }
            val connected = clientConnection ?: throw (lastConnectError
                ?: IllegalStateException("PhoneBox mTLS server did not become ready"))
            client = connected

            val serverSession = try {
                future.get(15, TimeUnit.SECONDS)
            } catch (clientFailure: Exception) {
                val serverFailure = runCatching { future.get(2, TimeUnit.SECONDS) }.exceptionOrNull()
                if (serverFailure != null) clientFailure.addSuppressed(serverFailure)
                clientFailure.addSuppressed(IllegalStateException("PhoneBox TLS trace: ${diagnostics.joinToString()}"))
                throw clientFailure
            }
            assertTrue(serverSession.protocol in listOf("TLSv1.2", "TLSv1.3"))
            assertEquals(clientIdentity.fingerprint, serverSession.peerFingerprint)
            assertEquals(serverIdentity.fingerprint, connected.peerFingerprint)
            assertTrue("Client identity alias was not selected: $diagnostics", diagnostics.any { it.startsWith("client-choose-client:") && it.endsWith("selected=true") })
            assertTrue("Server identity alias was not selected: $diagnostics", diagnostics.any { it.startsWith("server-choose-server-socket:") && it.endsWith("selected=true") })
            assertTrue("Server did not pin the client certificate: $diagnostics", diagnostics.contains("server-trust-client-ok"))
            assertTrue("Client did not pin the server certificate: $diagnostics", diagnostics.contains("client-trust-server-ok"))

            val payload = "PhoneBox mTLS end-to-end transfer".toByteArray()
            val manifest = PhoneBoxTransferManifest(
                transferId = "tx_mtls_e2e",
                fileName = "mTLS-received.bin",
                mimeType = "application/octet-stream",
                expectedBytes = payload.size.toLong(),
                expectedSha256 = java.security.MessageDigest.getInstance("SHA-256")
                    .digest(payload).joinToString("") { "%02x".format(it.toInt() and 0xff) }
            )
            val wire = ByteArrayOutputStream()
            PhoneBoxTransferManifestCodec.encode(manifest, wire)
            wire.write(payload)
            connected.output.write(wire.toByteArray())
            connected.output.flush()

            val providerDocuments = FakeProvider()
            val outcome = PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(providerDocuments))
                .receiveFromPeer(
                    serverSession,
                    destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
                    maxBytes = 4096,
                    expectedPeerFingerprint = clientIdentity.fingerprint,
                    userConsented = true
                )
            assertTrue(outcome is PhoneBoxStagingOutcome.Promoted)
            assertArrayEquals(payload, providerDocuments.bytes.toByteArray())
            assertEquals("mTLS-received.bin", providerDocuments.promotedName)
            assertTrue(providerDocuments.stagingName!!.endsWith(".partial"))
        } finally {
            runCatching { client?.close() }
            runCatching { server?.stop() }
            executor.shutdownNow()
            clearTestIdentities()
        }
    }

    @Test
    fun senderReportsDeliveredOnlyAfterPinnedReceiverPromotesSafFile() {
        clearTestIdentities()
        val diagnostics = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        var server: PhoneBoxMutualTlsServer? = null
        var sourceFile: File? = null
        try {
            val identityProvider = PhoneBoxAndroidKeyStoreIdentityProvider { event -> diagnostics += event }
            val serverIdentity = identityProvider.loadOrCreateIdentity(serverAlias)
            val clientIdentity = identityProvider.loadOrCreateIdentity(clientAlias)
            val serverFactory = identityProvider.createPinnedServerSocketFactory(
                serverAlias,
                clientIdentity.fingerprint,
                clientIdentity.certificate.encoded
            )
            val clientFactory = identityProvider.createPinnedSocketFactory(
                clientAlias,
                serverIdentity.fingerprint
            )

            val host = privateIpv4()
            val address = InetAddress.getByName(host)
            val probe = ServerSocket(0, 1, address)
            val port = probe.localPort
            probe.close()
            val endpoint = PhoneBoxPeerEndpoint(host, port)

            val serverInstance = PhoneBoxMutualTlsServer(
                socketFactory = serverFactory,
                acceptTimeoutMs = 15_000,
                handshakeTimeoutMs = 10_000,
                transferReadTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            server = serverInstance
            val providerDocuments = FakeProvider()
            val receiverFuture = executor.submit<PhoneBoxStagingOutcome> {
                val authenticatedPeer = serverInstance.acceptOne(
                    endpoint,
                    expectedClientFingerprint = clientIdentity.fingerprint,
                    userConsented = true
                )
                PhoneBoxTransferReceiver(PhoneBoxSafStagingExporter(providerDocuments))
                    .receiveFromPeer(
                        authenticatedPeer,
                        destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
                        maxBytes = 4096,
                        expectedPeerFingerprint = clientIdentity.fingerprint,
                        userConsented = true
                    )
            }

            val productionConnector = PhoneBoxMutualTlsConnector(
                AndroidPhoneBoxTlsSocketFactory(clientFactory),
                connectTimeoutMs = 5_000,
                readTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            // The server binds on its worker thread. Retry only connection-refused while that
            // one-shot listener is starting; all TLS/authentication failures propagate unchanged.
            val retryingConnector = object : PhoneBoxPeerConnector {
                override fun connect(
                    endpoint: PhoneBoxPeerEndpoint,
                    expectedPeerFingerprint: String?,
                    userConsented: Boolean
                ): PhoneBoxAuthenticatedPeerSession {
                    val deadline = System.currentTimeMillis() + 5_000L
                    var lastError: java.net.ConnectException? = null
                    while (System.currentTimeMillis() < deadline) {
                        try {
                            return productionConnector.connect(endpoint, expectedPeerFingerprint, userConsented)
                        } catch (error: java.net.ConnectException) {
                            lastError = error
                            Thread.sleep(100)
                        }
                    }
                    throw lastError ?: IllegalStateException("PhoneBox one-shot listener did not become ready")
                }
            }

            val payload = "PhoneBox real mTLS sender to receiver receipt".toByteArray()
            val digest = java.security.MessageDigest.getInstance("SHA-256")
                .digest(payload).joinToString("") { "%02x".format(it.toInt() and 0xff) }
            val manifest = PhoneBoxTransferManifest(
                transferId = "tx_sender_receiver_mtls",
                fileName = "sender-received.bin",
                mimeType = "application/octet-stream",
                expectedBytes = payload.size.toLong(),
                expectedSha256 = digest
            )
            val source = File.createTempFile("phonebox-mtls-sender-", ".bin").apply {
                writeBytes(payload)
            }
            sourceFile = source

            val sendOutcome = PhoneBoxTransferSender(retryingConnector, bufferSize = 7).send(
                endpoint = endpoint,
                expectedPeerFingerprint = serverIdentity.fingerprint,
                userConsented = true,
                manifest = manifest,
                sourceFile = source,
                maxBytes = 4096
            )
            assertTrue("Sender must receive a positive receipt before reporting Delivered: $sendOutcome; $diagnostics",
                sendOutcome is PhoneBoxTransferSendOutcome.Delivered)
            val delivered = sendOutcome as PhoneBoxTransferSendOutcome.Delivered
            assertEquals(payload.size.toLong(), delivered.bytesSent)
            assertTrue("PhoneBox sender must negotiate TLS 1.2 or TLS 1.3", delivered.protocol in listOf("TLSv1.2", "TLSv1.3"))

            val receiveOutcome = receiverFuture.get(15, TimeUnit.SECONDS)
            assertTrue("Receiver must promote only the verified SAF staging file: $receiveOutcome", receiveOutcome is PhoneBoxStagingOutcome.Promoted)
            assertArrayEquals(payload, providerDocuments.bytes.toByteArray())
            assertEquals("sender-received.bin", providerDocuments.promotedName)
            assertTrue(providerDocuments.stagingName!!.endsWith(".partial"))
        } finally {
            sourceFile?.delete()
            runCatching { server?.stop() }
            executor.shutdownNow()
            clearTestIdentities()
        }
    }

    @Test fun listenerRequiresConsentBeforeCreatingAnyServerSocket() {
        val provider = PhoneBoxAndroidKeyStoreIdentityProvider()
        val identity = provider.loadOrCreateIdentity(serverAlias)
        val clientIdentity = provider.loadOrCreateIdentity(clientAlias)
        val server = PhoneBoxMutualTlsServer(
            socketFactory = provider.createPinnedServerSocketFactory(
                serverAlias,
                clientIdentity.fingerprint,
                clientIdentity.certificate.encoded
            )
        )
        try {
            server.acceptOne(
                PhoneBoxPeerEndpoint("192.168.1.20", 45678),
                clientIdentity.fingerprint,
                userConsented = false
            )
            fail("Expected explicit consent requirement")
        } catch (_: IllegalStateException) {
            assertTrue(true)
        } finally {
            server.stop()
            clearTestIdentities()
        }
        assertNotNull(identity.fingerprint)
    }
}
