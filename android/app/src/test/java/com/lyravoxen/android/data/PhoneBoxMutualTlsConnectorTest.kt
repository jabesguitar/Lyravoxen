package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.InputStream
import java.io.OutputStream

class PhoneBoxMutualTlsConnectorTest {
    private val cert = byteArrayOf(7, 1, 9, 3, 5)
    private val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(cert)

    private class FakeSocket(
        var protocols: List<String> = listOf("TLSv1.3", "TLSv1.2"),
        var negotiated: String = "TLSv1.3",
        var clientCertificate: Boolean = true,
        var peerCertificate: ByteArray = byteArrayOf(7, 1, 9, 3, 5),
        var handshakeFailure: Boolean = false
    ) : PhoneBoxTlsSocket {
        var host: String? = null
        var port: Int? = null
        var connectTimeout: Int? = null
        var readTimeout: Int? = null
        var enabled: List<String> = emptyList()
        var handshakeStarted = false
        var closed = false
        val outputBytes = ByteArrayOutputStream()

        override fun connect(host: String, port: Int, timeoutMs: Int) {
            this.host = host
            this.port = port
            connectTimeout = timeoutMs
        }
        override fun setReadTimeout(timeoutMs: Int) { readTimeout = timeoutMs }
        override fun supportedProtocols() = protocols
        override fun enableProtocols(protocols: List<String>) { enabled = protocols }
        override fun startHandshake() {
            handshakeStarted = true
            if (handshakeFailure) error("handshake failed")
        }
        override fun negotiatedProtocol() = negotiated
        override fun localClientCertificatePresented() = clientCertificate
        override fun peerCertificateDer() = peerCertificate
        override fun inputStream(): InputStream = ByteArrayInputStream(byteArrayOf(1, 2, 3))
        override fun outputStream(): OutputStream = outputBytes
        override fun close() { closed = true }
    }

    private fun connector(socket: FakeSocket, connectTimeout: Int = 5_000, readTimeout: Int = 10_000) =
        PhoneBoxMutualTlsConnector(PhoneBoxTlsSocketFactory { socket }, connectTimeout, readTimeout)

    @Test fun connectsOnlyAfterConsentAndReturnsPinnedMutualTlsSession() {
        val socket = FakeSocket()
        val connection = connector(socket).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
        assertEquals("TLSv1.3", connection.protocol)
        assertEquals(fingerprint, connection.peerFingerprint)
        assertEquals(listOf("TLSv1.3", "TLSv1.2"), socket.enabled)
        assertEquals(5_000, socket.connectTimeout)
        assertEquals(10_000, socket.readTimeout)
        assertTrue(socket.handshakeStarted)
        assertFalse(socket.closed)
        assertArrayEquals(byteArrayOf(1, 2, 3), connection.input.readBytes())
        val evidence = connection.authorizationEvidence(fingerprint)
        val request = PhoneBoxTransferRequest(
            destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
            finalName = "received.bin",
            transferId = "tx_connector",
            mimeType = "application/octet-stream",
            expectedBytes = 0,
            expectedSha256 = "0".repeat(64),
            maxBytes = 1024
        )
        assertTrue(
            PhoneBoxTransferAuthorizationPolicy.authorize(request, evidence, true)
                is PhoneBoxTransferAuthorizationResult.Authorized
        )
        connection.close()
        connection.close()
        assertTrue(socket.closed)
    }

    @Test fun rejectsWithoutConsentBeforeCreatingSocket() {
        var created = false
        val connector = PhoneBoxMutualTlsConnector(PhoneBoxTlsSocketFactory {
            created = true
            FakeSocket()
        })
        try {
            connector.connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, false)
            fail("Expected consent rejection")
        } catch (_: IllegalStateException) {
            assertFalse(created)
        }
    }

    @Test fun rejectsPublicEndpointBeforeOpeningSocket() {
        var created = false
        val connector = PhoneBoxMutualTlsConnector(PhoneBoxTlsSocketFactory {
            created = true
            FakeSocket()
        })
        try {
            connector.connect(PhoneBoxPeerEndpoint("8.8.8.8", 45678), fingerprint, true)
            fail("Expected endpoint rejection")
        } catch (_: IllegalArgumentException) {
            assertFalse(created)
        }
    }

    @Test fun rejectsWhenTls12Or13IsUnavailable() {
        val socket = FakeSocket(protocols = listOf("TLSv1.1"))
        try {
            connector(socket).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected TLS policy rejection")
        } catch (_: IllegalStateException) {
            assertTrue(socket.closed)
        }
    }

    @Test fun rejectsMissingClientCertificateAndClosesSocket() {
        val socket = FakeSocket(clientCertificate = false)
        try {
            connector(socket).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected mutual TLS rejection")
        } catch (_: IllegalStateException) {
            assertTrue(socket.closed)
        }
    }

    @Test fun rejectsPeerFingerprintMismatchAndClosesSocket() {
        val socket = FakeSocket(peerCertificate = byteArrayOf(8, 8, 8))
        try {
            connector(socket).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected fingerprint rejection")
        } catch (_: IllegalStateException) {
            assertTrue(socket.closed)
        }
    }

    @Test fun closesSocketWhenHandshakeFails() {
        val socket = FakeSocket(handshakeFailure = true)
        try {
            connector(socket).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected handshake failure")
        } catch (_: IllegalStateException) {
            assertTrue(socket.closed)
        }
    }

    @Test fun rejectsEmptyPeerCertificateAndUnexpectedNegotiatedProtocol() {
        val empty = FakeSocket(peerCertificate = byteArrayOf())
        try {
            connector(empty).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected missing peer certificate")
        } catch (_: IllegalStateException) {
            assertTrue(empty.closed)
        }

        val unexpected = FakeSocket(negotiated = "TLSv1.1")
        try {
            connector(unexpected).connect(PhoneBoxPeerEndpoint("192.168.1.9", 45678), fingerprint, true)
            fail("Expected protocol downgrade rejection")
        } catch (_: IllegalStateException) {
            assertTrue(unexpected.closed)
        }
    }
}
