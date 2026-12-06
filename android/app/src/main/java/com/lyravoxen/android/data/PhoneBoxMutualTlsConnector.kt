package com.lyravoxen.android.data

import java.io.Closeable
import java.io.InputStream
import java.io.OutputStream
import java.net.InetSocketAddress
import javax.net.ssl.SSLSocket
import javax.net.ssl.SSLSocketFactory
import java.security.cert.X509Certificate

/** Minimal socket seam so connector policy can be unit-tested without opening network sockets. */
internal interface PhoneBoxTlsSocket : Closeable {
    fun connect(host: String, port: Int, timeoutMs: Int)
    fun setReadTimeout(timeoutMs: Int)
    fun supportedProtocols(): List<String>
    fun enableProtocols(protocols: List<String>)
    fun startHandshake()
    fun negotiatedProtocol(): String
    fun localClientCertificatePresented(): Boolean
    fun peerCertificateDer(): ByteArray
    fun inputStream(): InputStream
    fun outputStream(): OutputStream
}

internal fun interface PhoneBoxTlsSocketFactory {
    fun create(): PhoneBoxTlsSocket
}

/** Production adapter; the supplied SSLContext must contain the app's client identity and trust anchors. */
internal class AndroidPhoneBoxTlsSocketFactory(
    private val delegate: SSLSocketFactory
) : PhoneBoxTlsSocketFactory {
    override fun create(): PhoneBoxTlsSocket {
        val raw = delegate.createSocket()
        val socket = raw as? SSLSocket
        if (socket == null) {
            runCatching { raw.close() }
            throw IllegalStateException("TLS provider did not create an SSLSocket")
        }
        socket.useClientMode = true
        return AndroidPhoneBoxTlsSocket(socket)
    }
}

private class AndroidPhoneBoxTlsSocket(
    private val socket: SSLSocket
) : PhoneBoxTlsSocket {
    override fun connect(host: String, port: Int, timeoutMs: Int) {
        socket.connect(InetSocketAddress(host, port), timeoutMs)
    }
    override fun setReadTimeout(timeoutMs: Int) {
        socket.soTimeout = timeoutMs
    }
    override fun supportedProtocols(): List<String> = socket.supportedProtocols.toList()
    override fun enableProtocols(protocols: List<String>) {
        socket.enabledProtocols = protocols.toTypedArray()
    }
    override fun startHandshake() = socket.startHandshake()
    override fun negotiatedProtocol(): String = socket.session.protocol
    override fun localClientCertificatePresented(): Boolean =
        !socket.session.localCertificates.isNullOrEmpty()
    override fun peerCertificateDer(): ByteArray =
        (socket.session.peerCertificates.firstOrNull() as? X509Certificate)?.encoded ?: byteArrayOf()
    override fun inputStream(): InputStream = socket.inputStream
    override fun outputStream(): OutputStream = socket.outputStream
    override fun close() = socket.close()
}

internal class PhoneBoxMutualTlsConnection internal constructor(
    private val socket: PhoneBoxTlsSocket,
    override val peerFingerprint: String,
    override val protocol: String,
    private val peerCertificateDer: ByteArray
) : PhoneBoxAuthenticatedPeerSession {
    override val input: InputStream get() = socket.inputStream()
    override val output: OutputStream get() = socket.outputStream()

    override fun authorizationEvidence(expectedFingerprint: String?): PhoneBoxTransferPeerEvidence =
        PhoneBoxTransferPeerEvidence(
            negotiatedProtocol = protocol,
            clientCertificatePresented = true,
            peerCertificateDer = peerCertificateDer.copyOf(),
            expectedPeerFingerprint = expectedFingerprint
        )

    @Volatile
    private var closed = false

    @Synchronized
    override fun close() {
        if (!closed) {
            closed = true
            socket.close()
        }
    }
}

/**
 * Client-only PhoneBox transport. It never starts a listener, never falls back to cleartext,
 * and closes the socket on every failed handshake, missing client identity or pin mismatch.
 */
internal interface PhoneBoxPeerConnector {
    fun connect(
        endpoint: PhoneBoxPeerEndpoint,
        expectedPeerFingerprint: String?,
        userConsented: Boolean
    ): PhoneBoxAuthenticatedPeerSession
}

internal class PhoneBoxMutualTlsConnector(
    private val socketFactory: PhoneBoxTlsSocketFactory,
    private val connectTimeoutMs: Int = 5_000,
    private val readTimeoutMs: Int = 10_000,
    private val diagnostics: ((String) -> Unit)? = null
) : PhoneBoxPeerConnector {
    init {
        require(connectTimeoutMs in 1..30_000)
        require(readTimeoutMs in 1..60_000)
    }

    override fun connect(
        endpoint: PhoneBoxPeerEndpoint,
        expectedPeerFingerprint: String?,
        userConsented: Boolean
    ): PhoneBoxMutualTlsConnection {
        check(userConsented) { "Explicit user consent is required before connecting" }
        val endpointRejection = PhoneBoxPeerEndpointPolicy.validate(endpoint)
        require(endpointRejection == null) { "PhoneBox endpoint rejected: $endpointRejection" }
        require(!expectedPeerFingerprint.isNullOrBlank()) { "A confirmed peer fingerprint is required" }

        val socket = socketFactory.create()
        diagnostics?.invoke("client-socket-created")
        try {
            val protocols = PhoneBoxTlsPolicy.requireEnabledProtocols(socket.supportedProtocols())
            socket.enableProtocols(protocols)
            diagnostics?.invoke("client-protocols-enabled:${protocols.joinToString(",")}")
            socket.connect(endpoint.host, endpoint.port, connectTimeoutMs)
            diagnostics?.invoke("client-tcp-connected")
            socket.setReadTimeout(readTimeoutMs)
            diagnostics?.invoke("client-handshake-start")
            socket.startHandshake()
            diagnostics?.invoke("client-handshake-complete:${socket.negotiatedProtocol()}")

            val negotiated = socket.negotiatedProtocol()
            check(negotiated in protocols) { "Negotiated protocol is not TLS 1.2 or TLS 1.3" }
            check(socket.localClientCertificatePresented()) {
                "Mutual TLS requires the local client certificate to be presented"
            }
            val certificateDer = socket.peerCertificateDer()
            check(certificateDer.isNotEmpty()) { "Peer certificate is missing" }
            check(PhoneBoxTlsPolicy.matchesFingerprint(certificateDer, expectedPeerFingerprint)) {
                "Peer certificate fingerprint does not match the confirmed identity"
            }

            return PhoneBoxMutualTlsConnection(
                socket = socket,
                peerFingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificateDer),
                protocol = negotiated,
                peerCertificateDer = certificateDer.copyOf()
            )
        } catch (error: Throwable) {
            diagnostics?.invoke("client-handshake-error:${error.javaClass.simpleName}:${error.message?.take(180)}")
            runCatching { socket.close() }
            throw error
        }
    }
}
