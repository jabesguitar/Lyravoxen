package com.lyravoxen.android.data

import java.io.Closeable
import java.io.InputStream
import java.io.OutputStream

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

internal class PhoneBoxMutualTlsConnection internal constructor(
    private val socket: PhoneBoxTlsSocket,
    val peerFingerprint: String,
    val protocol: String
) : Closeable {
    val input: InputStream get() = socket.inputStream()
    val output: OutputStream get() = socket.outputStream()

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
internal class PhoneBoxMutualTlsConnector(
    private val socketFactory: PhoneBoxTlsSocketFactory,
    private val connectTimeoutMs: Int = 5_000,
    private val readTimeoutMs: Int = 10_000
) {
    init {
        require(connectTimeoutMs in 1..30_000)
        require(readTimeoutMs in 1..60_000)
    }

    fun connect(
        endpoint: PhoneBoxPeerEndpoint,
        expectedPeerFingerprint: String?,
        userConsented: Boolean
    ): PhoneBoxMutualTlsConnection {
        check(userConsented) { "Explicit user consent is required before connecting" }
        val endpointRejection = PhoneBoxPeerEndpointPolicy.validate(endpoint)
        require(endpointRejection == null) { "PhoneBox endpoint rejected: $endpointRejection" }
        require(!expectedPeerFingerprint.isNullOrBlank()) { "A confirmed peer fingerprint is required" }

        val socket = socketFactory.create()
        try {
            val protocols = PhoneBoxTlsPolicy.requireEnabledProtocols(socket.supportedProtocols())
            socket.enableProtocols(protocols)
            socket.connect(endpoint.host, endpoint.port, connectTimeoutMs)
            socket.setReadTimeout(readTimeoutMs)
            socket.startHandshake()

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
                protocol = negotiated
            )
        } catch (error: Throwable) {
            runCatching { socket.close() }
            throw error
        }
    }
}
