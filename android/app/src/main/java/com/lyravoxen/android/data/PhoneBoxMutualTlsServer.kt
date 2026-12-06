package com.lyravoxen.android.data

import java.io.InputStream
import java.io.OutputStream
import java.net.InetAddress
import java.net.InetSocketAddress
import java.net.SocketTimeoutException
import java.security.cert.X509Certificate
import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.atomic.AtomicReference
import javax.net.ssl.SSLServerSocket
import javax.net.ssl.SSLServerSocketFactory
import javax.net.ssl.SSLSocket

internal class PhoneBoxServerPeerSession internal constructor(
    private val socket: SSLSocket,
    override val peerFingerprint: String,
    override val protocol: String,
    private val peerCertificateDer: ByteArray,
    private val onClosed: () -> Unit
) : PhoneBoxAuthenticatedPeerSession {
    private val closed = AtomicBoolean(false)
    override val input: InputStream get() = socket.inputStream
    override val output: OutputStream get() = socket.outputStream

    override fun authorizationEvidence(expectedFingerprint: String?): PhoneBoxTransferPeerEvidence =
        PhoneBoxTransferPeerEvidence(
            negotiatedProtocol = protocol,
            clientCertificatePresented = true,
            peerCertificateDer = peerCertificateDer.copyOf(),
            expectedPeerFingerprint = expectedFingerprint
        )

    override fun close() {
        if (closed.compareAndSet(false, true)) {
            try {
                socket.close()
            } finally {
                onClosed()
            }
        }
    }
}

/**
 * Explicit, one-peer, one-transfer TLS server. It binds only to the user-selected private IPv4
 * address, requires a pinned client certificate and closes the listening socket after one accept.
 */
internal class PhoneBoxMutualTlsServer(
    private val socketFactory: SSLServerSocketFactory,
    private val acceptTimeoutMs: Int = 15_000,
    private val handshakeTimeoutMs: Int = 10_000,
    private val transferReadTimeoutMs: Int = 30_000,
    private val diagnostics: ((String) -> Unit)? = null
) {
    private val activeServer = AtomicReference<SSLServerSocket?>(null)
    private val activePeer = AtomicReference<SSLSocket?>(null)

    init {
        require(acceptTimeoutMs in 1..60_000)
        require(handshakeTimeoutMs in 1..30_000)
        require(transferReadTimeoutMs in 1..120_000)
    }

    fun stop() {
        activeServer.getAndSet(null)?.let { runCatching { it.close() } }
        activePeer.getAndSet(null)?.let { runCatching { it.close() } }
    }

    fun acceptOne(
        endpoint: PhoneBoxPeerEndpoint,
        expectedClientFingerprint: String?,
        userConsented: Boolean
    ): PhoneBoxServerPeerSession {
        check(userConsented) { "Explicit user consent is required before starting PhoneBox listener" }
        val endpointRejection = PhoneBoxPeerEndpointPolicy.validate(endpoint)
        require(endpointRejection == null) { "PhoneBox bind endpoint rejected: $endpointRejection" }
        val normalizedPin = expectedClientFingerprint?.replace(":", "")?.trim()
        require(!normalizedPin.isNullOrBlank() && normalizedPin.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "A confirmed client fingerprint is required"
        }
        check(activePeer.get() == null) { "A PhoneBox peer session is already active" }

        val rawServer = socketFactory.createServerSocket()
        val server = rawServer as? SSLServerSocket
        if (server == null) {
            runCatching { rawServer.close() }
            throw IllegalStateException("TLS provider did not create an SSLServerSocket")
        }
        if (!activeServer.compareAndSet(null, server)) {
            runCatching { server.close() }
            throw IllegalStateException("A PhoneBox listener is already active")
        }

        var accepted: SSLSocket? = null
        try {
            server.useClientMode = false
            server.needClientAuth = true
            server.enabledProtocols = PhoneBoxTlsPolicy.requireEnabledProtocols(
                server.supportedProtocols.toList()
            ).toTypedArray()
            diagnostics?.invoke("server-listener-configured:protocols=${server.enabledProtocols.joinToString(",")}:needClientAuth=${server.needClientAuth}:cipherCount=${server.enabledCipherSuites.size}")
            server.soTimeout = acceptTimeoutMs
            server.bind(
                InetSocketAddress(privateIpv4Address(endpoint.host), endpoint.port),
                1
            )

            accepted = server.accept() as? SSLSocket
                ?: throw IllegalStateException("TLS provider accepted a non-SSL socket")
            val acceptedSocket = accepted ?: throw IllegalStateException("Accepted TLS socket is unavailable")
            check(activePeer.compareAndSet(null, acceptedSocket)) { "A PhoneBox peer session is already active" }
            diagnostics?.invoke("server-tcp-peer-accepted:${acceptedSocket.inetAddress.hostAddress}")
            acceptedSocket.useClientMode = false
            acceptedSocket.needClientAuth = true
            acceptedSocket.enabledProtocols = server.enabledProtocols
            acceptedSocket.soTimeout = handshakeTimeoutMs
            diagnostics?.invoke("server-handshake-start:protocols=${acceptedSocket.enabledProtocols.joinToString(",")}:needClientAuth=${acceptedSocket.needClientAuth}")
            acceptedSocket.startHandshake()
            diagnostics?.invoke("server-handshake-complete:${acceptedSocket.session.protocol}")

            val session = acceptedSocket.session
            check(session.protocol in server.enabledProtocols) { "Negotiated protocol is not TLS 1.2 or TLS 1.3" }
            check(!session.localCertificates.isNullOrEmpty()) { "PhoneBox server identity was not presented" }
            val peerCertificate = session.peerCertificates.firstOrNull() as? X509Certificate
                ?: throw IllegalStateException("Client certificate is missing")
            peerCertificate.checkValidity()
            check(PhoneBoxTlsPolicy.matchesFingerprint(peerCertificate.encoded, normalizedPin)) {
                "Client certificate fingerprint does not match the confirmed pin"
            }
            acceptedSocket.soTimeout = transferReadTimeoutMs

            val result = PhoneBoxServerPeerSession(
                socket = acceptedSocket,
                peerFingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(peerCertificate.encoded),
                protocol = session.protocol,
                peerCertificateDer = peerCertificate.encoded.copyOf(),
                onClosed = { activePeer.compareAndSet(acceptedSocket, null) }
            )
            accepted = null
            return result
        } catch (error: SocketTimeoutException) {
            diagnostics?.invoke("server-handshake-timeout:${error.message?.take(180)}")
            throw error
        } catch (error: Exception) {
            diagnostics?.invoke("server-handshake-error:${error.javaClass.simpleName}:${error.message?.take(180)}")
            throw error
        } finally {
            accepted?.let {
                runCatching { it.close() }
                activePeer.compareAndSet(it, null)
            }
            activeServer.compareAndSet(server, null)
            runCatching { server.close() }
        }
    }

    private fun privateIpv4Address(host: String): InetAddress {
        val bytes = host.split('.').map { it.toInt().toByte() }.toByteArray()
        return InetAddress.getByAddress(bytes)
    }
}
