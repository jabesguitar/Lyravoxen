package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.OutputStream
import java.net.ConnectException
import java.net.Inet4Address
import java.net.InetAddress
import java.net.NetworkInterface
import java.net.ServerSocket
import java.security.KeyStore
import java.util.concurrent.CopyOnWriteArrayList
import java.util.concurrent.Executors
import java.util.concurrent.TimeUnit
import java.util.UUID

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
        val peerStore = PhoneBoxPeerIdentityStore(InstrumentationRegistry.getInstrumentation().targetContext)
        var pairedFingerprints = emptyList<String>()
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider { event -> diagnostics += event }
            val serverIdentity = provider.loadOrCreateIdentity(serverAlias)
            val clientIdentity = provider.loadOrCreateIdentity(clientAlias)

            // The mTLS pins come from explicitly confirmed public PBOX1 identities, not raw
            // caller-entered fingerprints. The private keys remain in AndroidKeyStore.
            val serverBundle = PhoneBoxPeerIdentityBundle(
                serverIdentity.fingerprint,
                serverIdentity.certificate.encoded,
                serverIdentity.certificate.subjectX500Principal.name
            )
            val clientBundle = PhoneBoxPeerIdentityBundle(
                clientIdentity.fingerprint,
                clientIdentity.certificate.encoded,
                clientIdentity.certificate.subjectX500Principal.name
            )
            pairedFingerprints = listOf(serverBundle.fingerprint, clientBundle.fingerprint)
            assertTrue(peerStore.save(serverBundle, userConfirmed = true))
            assertTrue(peerStore.save(clientBundle, userConfirmed = true))
            val persistedPins = peerStore.list().map { it.fingerprint }.toSet()
            assertTrue("Confirmed server identity must be persisted", serverBundle.fingerprint in persistedPins)
            assertTrue("Confirmed client identity must be persisted", clientBundle.fingerprint in persistedPins)
            val confirmedServerPeer = peerStore.find(serverIdentity.fingerprint)
                ?: error("Confirmed server peer identity was not found")
            val confirmedClientPeer = peerStore.find(clientIdentity.fingerprint)
                ?: error("Confirmed client peer identity was not found")
            assertArrayEquals(serverIdentity.certificate.encoded, confirmedServerPeer.certificateDer)
            assertArrayEquals(clientIdentity.certificate.encoded, confirmedClientPeer.certificateDer)

            val pairedTlsFactory = PhoneBoxPairedPeerTlsFactory(provider, peerStore)
            assertThrows(IllegalArgumentException::class.java) {
                pairedTlsFactory.createClientSocketFactory(clientAlias, "0".repeat(64))
            }
            assertThrows(IllegalArgumentException::class.java) {
                pairedTlsFactory.createClientConnector(clientAlias, "0".repeat(64))
            }
            assertThrows(IllegalArgumentException::class.java) {
                pairedTlsFactory.createOneShotServer(serverAlias, "0".repeat(64))
            }
            val serverInstance = pairedTlsFactory.createOneShotServer(
                serverAlias,
                confirmedClientPeer.fingerprint,
                acceptTimeoutMs = 15_000,
                handshakeTimeoutMs = 10_000,
                transferReadTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            val connector = pairedTlsFactory.createClientConnector(
                clientAlias,
                confirmedServerPeer.fingerprint,
                connectTimeoutMs = 5_000,
                readTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )

            val host = privateIpv4()
            val address = InetAddress.getByName(host)
            val probe = ServerSocket(0, 1, address)
            val port = probe.localPort
            probe.close()
            val endpoint = PhoneBoxPeerEndpoint(host, port)

            server = serverInstance
            val future = executor.submit<PhoneBoxServerPeerSession> {
                serverInstance.acceptOne(endpoint, confirmedClientPeer.fingerprint, userConsented = true)
            }

            var clientConnection: PhoneBoxMutualTlsConnection? = null
            var lastConnectError: java.net.ConnectException? = null
            val connectDeadline = System.currentTimeMillis() + 5_000L
            while (clientConnection == null && System.currentTimeMillis() < connectDeadline) {
                try {
                    clientConnection = connector.connect(
                        endpoint, confirmedServerPeer.fingerprint, userConsented = true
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
            assertTrue("Internal receive must negotiate TLS 1.2 or TLS 1.3: ${serverSession.protocol}",
                serverSession.protocol in listOf("TLSv1.2", "TLSv1.3"))
            assertEquals(confirmedClientPeer.fingerprint, serverSession.peerFingerprint)
            assertEquals(confirmedServerPeer.fingerprint, connected.peerFingerprint)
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
                    expectedPeerFingerprint = confirmedClientPeer.fingerprint,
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
            pairedFingerprints.forEach { fingerprint ->
                runCatching { peerStore.remove(fingerprint, userConfirmed = true) }
            }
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
            server.acceptOne(PhoneBoxPeerEndpoint("192.168.1.20", 45678), "a".repeat(64), userConsented = false)
            fail("Expected explicit consent requirement")
        } catch (_: IllegalStateException) {
            assertTrue(true)
        } finally {
            server.stop()
            clearTestIdentities()
        }
        assertNotNull(identity.fingerprint)
    }

    @Test fun optInPrivateInterfaceServerReceivesIntoPhoneBoxInternalStorageAndBrowserListsFile() {
        clearTestIdentities()
        val diagnostics = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        val root = File(
            InstrumentationRegistry.getInstrumentation().targetContext.cacheDir,
            "phonebox-mtls-internal-${System.nanoTime()}"
        )
        var server: PhoneBoxMutualTlsServer? = null
        var client: PhoneBoxMutualTlsConnection? = null
        val peerStore = PhoneBoxPeerIdentityStore(InstrumentationRegistry.getInstrumentation().targetContext)
        var pairedFingerprints = emptyList<String>()
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider { event -> diagnostics += event }
            val serverIdentity = provider.loadOrCreateIdentity(serverAlias)
            val clientIdentity = provider.loadOrCreateIdentity(clientAlias)
            val serverBundle = PhoneBoxPeerIdentityBundle(
                serverIdentity.fingerprint,
                serverIdentity.certificate.encoded,
                serverIdentity.certificate.subjectX500Principal.name
            )
            val clientBundle = PhoneBoxPeerIdentityBundle(
                clientIdentity.fingerprint,
                clientIdentity.certificate.encoded,
                clientIdentity.certificate.subjectX500Principal.name
            )
            pairedFingerprints = listOf(serverBundle.fingerprint, clientBundle.fingerprint)
            assertTrue(peerStore.save(serverBundle, userConfirmed = true))
            assertTrue(peerStore.save(clientBundle, userConfirmed = true))
            val confirmedServerPeer = peerStore.find(serverIdentity.fingerprint)
                ?: error("Confirmed server peer identity was not found")
            val confirmedClientPeer = peerStore.find(clientIdentity.fingerprint)
                ?: error("Confirmed client peer identity was not found")
            assertArrayEquals(serverIdentity.certificate.encoded, confirmedServerPeer.certificateDer)
            assertArrayEquals(clientIdentity.certificate.encoded, confirmedClientPeer.certificateDer)
            val pairedTlsFactory = PhoneBoxPairedPeerTlsFactory(provider, peerStore)

            val host = privateIpv4()
            val address = InetAddress.getByName(host)
            val probe = ServerSocket(0, 1, address)
            val port = probe.localPort
            probe.close()
            val endpoint = PhoneBoxPeerEndpoint(host, port)

            val serverInstance = pairedTlsFactory.createOneShotServer(
                serverAlias,
                confirmedClientPeer.fingerprint,
                acceptTimeoutMs = 15_000,
                handshakeTimeoutMs = 10_000,
                transferReadTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            server = serverInstance
            val future = executor.submit<PhoneBoxServerPeerSession> {
                serverInstance.acceptOne(endpoint, confirmedClientPeer.fingerprint, userConsented = true)
            }

            val connector = pairedTlsFactory.createClientConnector(
                clientAlias,
                confirmedServerPeer.fingerprint,
                connectTimeoutMs = 5_000,
                readTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            var clientConnection: PhoneBoxMutualTlsConnection? = null
            var lastConnectError: java.net.ConnectException? = null
            val connectDeadline = System.currentTimeMillis() + 5_000L
            while (clientConnection == null && System.currentTimeMillis() < connectDeadline) {
                try {
                    clientConnection = connector.connect(endpoint, confirmedServerPeer.fingerprint, userConsented = true)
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
            assertEquals(confirmedClientPeer.fingerprint, serverSession.peerFingerprint)
            assertEquals(confirmedServerPeer.fingerprint, connected.peerFingerprint)
            assertTrue("Client certificate selection failed: $diagnostics", diagnostics.any {
                it.startsWith("client-choose-client:") && it.endsWith("selected=true")
            })
            assertTrue("Server certificate selection failed: $diagnostics", diagnostics.any {
                it.startsWith("server-choose-server-socket:") && it.endsWith("selected=true")
            })
            assertTrue(diagnostics.contains("server-trust-client-ok"))
            assertTrue(diagnostics.contains("client-trust-server-ok"))

            val payload = "PhoneBox private receive via pinned mTLS".toByteArray()
            val fileName = "received-internal.bin"
            val manifest = PhoneBoxTransferManifest(
                transferId = "tx_mtls_internal_e2e",
                fileName = fileName,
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

            val internalExporter = PhoneBoxInternalStagingExporter(
                rootDirectory = root,
                quotaBytesProvider = { 4096L }
            )
            val outcome = PhoneBoxTransferReceiver(internalExporter).receiveFromPeer(
                serverSession,
                destinationTreeUri = PhoneBoxTransferDestination.INTERNAL_URI,
                maxBytes = 4096L,
                expectedPeerFingerprint = confirmedClientPeer.fingerprint,
                userConsented = true
            )

            assertTrue("Internal mTLS receive was not promoted: $outcome", outcome is PhoneBoxStagingOutcome.Promoted)
            assertArrayEquals(payload, File(root, fileName).readBytes())
            val browserFiles = PhoneBoxInternalStorageCatalog(root).list()
            assertEquals(listOf(fileName), browserFiles.map { it.name })
            assertEquals(payload.size.toLong(), browserFiles.single().sizeBytes)
            assertTrue("The browser must never expose partial staging files", browserFiles.none { it.name.endsWith(".partial", ignoreCase = true) })
            assertEquals("Only the verified final file may remain after promotion", listOf(fileName), root.listFiles()?.map { it.name })
        } finally {
            runCatching { client?.close() }
            runCatching { server?.stop() }
            executor.shutdownNow()
            pairedFingerprints.forEach { fingerprint ->
                runCatching { peerStore.remove(fingerprint, userConfirmed = true) }
            }
            clearTestIdentities()
            root.deleteRecursively()
        }
    }

    @Test
    fun pairedPeerSafSendCoordinatorDeliversOverRealMtlsIntoPhoneBoxInternalBrowser() {
        clearTestIdentities()
        val diagnostics = CopyOnWriteArrayList<String>()
        val executor = Executors.newSingleThreadExecutor()
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val peerStore = PhoneBoxPeerIdentityStore(context)
        val internalRoot = File(context.filesDir, "phonebox-e2e-${UUID.randomUUID()}")
        val sourceCache = File(context.cacheDir, "phonebox-send-e2e-${UUID.randomUUID()}")
        var server: PhoneBoxMutualTlsServer? = null
        var pairedFingerprints: List<String> = emptyList()
        try {
            val identityProvider = PhoneBoxAndroidKeyStoreIdentityProvider { event -> diagnostics += event }
            val serverIdentity = identityProvider.loadOrCreateIdentity(serverAlias)
            val clientIdentity = identityProvider.loadOrCreateIdentity(clientAlias)
            val serverBundle = PhoneBoxPeerIdentityBundle(
                serverIdentity.fingerprint,
                serverIdentity.certificate.encoded,
                serverIdentity.certificate.subjectX500Principal.name
            )
            val clientBundle = PhoneBoxPeerIdentityBundle(
                clientIdentity.fingerprint,
                clientIdentity.certificate.encoded,
                clientIdentity.certificate.subjectX500Principal.name
            )
            pairedFingerprints = listOf(serverBundle.fingerprint, clientBundle.fingerprint)
            assertTrue(peerStore.save(serverBundle, userConfirmed = true))
            assertTrue(peerStore.save(clientBundle, userConfirmed = true))

            val pairedTlsFactory = PhoneBoxPairedPeerTlsFactory(identityProvider, peerStore)
            val serverInstance = pairedTlsFactory.createOneShotServer(
                serverAlias,
                clientBundle.fingerprint,
                acceptTimeoutMs = 15_000,
                handshakeTimeoutMs = 10_000,
                transferReadTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            server = serverInstance
            val host = privateIpv4()
            val address = InetAddress.getByName(host)
            val probe = ServerSocket(0, 1, address)
            val port = probe.localPort
            probe.close()
            val endpoint = PhoneBoxPeerEndpoint(host, port)

            val receiverFuture = executor.submit<PhoneBoxStagingOutcome> {
                val authenticatedPeer = serverInstance.acceptOne(
                    endpoint,
                    expectedClientFingerprint = clientBundle.fingerprint,
                    userConsented = true
                )
                PhoneBoxTransferReceiver(
                    PhoneBoxInternalStagingExporter(
                        internalRoot,
                        quotaBytesProvider = { Long.MAX_VALUE }
                    )
                ).receiveFromPeer(
                    authenticatedPeer,
                    destinationTreeUri = PhoneBoxTransferDestination.INTERNAL_URI,
                    maxBytes = 4096,
                    expectedPeerFingerprint = clientBundle.fingerprint,
                    userConsented = true
                )
            }

            val productionConnector = pairedTlsFactory.createClientConnector(
                clientAlias,
                serverBundle.fingerprint,
                connectTimeoutMs = 5_000,
                readTimeoutMs = 15_000,
                diagnostics = { event -> diagnostics += event }
            )
            val retryingConnector = object : PhoneBoxPeerConnector {
                override fun connect(
                    endpoint: PhoneBoxPeerEndpoint,
                    expectedPeerFingerprint: String?,
                    userConsented: Boolean
                ): PhoneBoxAuthenticatedPeerSession {
                    val deadline = System.currentTimeMillis() + 5_000L
                    var lastError: ConnectException? = null
                    while (System.currentTimeMillis() < deadline) {
                        try {
                            return productionConnector.connect(endpoint, expectedPeerFingerprint, userConsented)
                        } catch (error: ConnectException) {
                            lastError = error
                            Thread.sleep(100)
                        }
                    }
                    throw lastError ?: IllegalStateException("PhoneBox internal listener did not become ready")
                }
            }

            class TrackingInput(bytes: ByteArray) : ByteArrayInputStream(bytes) {
                var closed = false
                override fun close() {
                    closed = true
                    super.close()
                }
            }
            val payload = "Real PhoneBox SAF source through paired mTLS into internal storage".toByteArray()
            val input = TrackingInput(payload)
            val phases = mutableListOf<PhoneBoxTransferSendPhase>()
            val sendOutcome = PhoneBoxTransferSendCoordinator(
                PhoneBoxTransferSourceStager(sourceCache, bufferSize = 7),
                PhoneBoxTransferSender(retryingConnector, bufferSize = 9)
            ).sendFromSaf(
                source = input,
                endpoint = endpoint,
                expectedPeerFingerprint = serverBundle.fingerprint,
                userConsented = true,
                displayName = "phonebox-e2e.bin",
                mimeType = "application/octet-stream",
                maxBytes = 4096,
                onProgress = { phases += it.phase }
            )

            assertTrue("Sender must report Delivered only after the receiver's matching positive receipt: $sendOutcome; $diagnostics",
                sendOutcome is PhoneBoxTransferSendOutcome.Delivered)
            assertTrue("The original SAF InputStream must be closed after staging", input.closed)
            assertEquals(
                listOf(PhoneBoxTransferSendPhase.STAGING, PhoneBoxTransferSendPhase.SENDING),
                phases.distinct()
            )

            val receiveOutcome = receiverFuture.get(15, TimeUnit.SECONDS)
            assertTrue("Internal receiver must promote the verified payload: $receiveOutcome", receiveOutcome is PhoneBoxStagingOutcome.Promoted)
            val catalog = PhoneBoxInternalStorageCatalog(internalRoot)
            val stored = catalog.list().single()
            assertEquals("phonebox-e2e.bin", stored.name)
            assertEquals(payload.size.toLong(), stored.sizeBytes)
            assertArrayEquals(payload, catalog.resolveManagedFile(stored.name)!!.readBytes())
            assertTrue("No hidden partial transfer may appear in the internal browser",
                catalog.list().none { it.name.endsWith(".partial", ignoreCase = true) })
            assertTrue("Private source staging cache must be empty after send",
                sourceCache.listFiles().orEmpty().isEmpty())
        } finally {
            runCatching { server?.stop() }
            executor.shutdownNow()
            pairedFingerprints.forEach { fingerprint ->
                runCatching { peerStore.remove(fingerprint, userConfirmed = true) }
            }
            clearTestIdentities()
            internalRoot.listFiles().orEmpty().forEach { runCatching { it.delete() } }
            runCatching { internalRoot.delete() }
            sourceCache.listFiles().orEmpty().forEach { runCatching { it.delete() } }
            runCatching { sourceCache.delete() }
        }
    }

}
