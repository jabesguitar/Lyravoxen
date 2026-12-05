package com.lyravoxen.android.data

import android.annotation.SuppressLint
import java.io.Closeable
import javax.net.ssl.SSLSocket
import javax.net.ssl.SSLSocketFactory

data class PhoneBoxTlsCapabilitySnapshot(
    val supportedProtocols: Set<String>,
    val supportedCipherSuites: Set<String>,
    val supportsTls13: Boolean,
    val supportsTls12: Boolean,
    val supportsModernTls12: Boolean
)

/**
 * Read-only diagnostic of the platform TLS capabilities.
 * It does not negotiate a connection or authorize a protocol downgrade.
 */
object PhoneBoxTlsCapabilityReader {
    private val tls13Suites = setOf(
        "TLS_AES_128_GCM_SHA256",
        "TLS_AES_256_GCM_SHA384",
        "TLS_CHACHA20_POLY1305_SHA256"
    )

    private val modernTls12Suites = setOf(
        "TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256",
        "TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384",
        "TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256",
        "TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384",
        "TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256",
        "TLS_ECDHE_RSA_WITH_CHACHA20_POLY1305_SHA256"
    )

    fun fromSupported(
        protocols: Iterable<String>,
        cipherSuites: Iterable<String>
    ): PhoneBoxTlsCapabilitySnapshot {
        val protocolSet = protocols.toSet()
        val cipherSet = cipherSuites.toSet()
        val tls12 = "TLSv1.2" in protocolSet
        val tls13 = "TLSv1.3" in protocolSet
        return PhoneBoxTlsCapabilitySnapshot(
            supportedProtocols = protocolSet,
            supportedCipherSuites = cipherSet,
            supportsTls13 = tls13 && cipherSet.any { it in tls13Suites },
            supportsTls12 = tls12,
            supportsModernTls12 = tls12 && cipherSet.any { it in modernTls12Suites }
        )
    }

    @SuppressLint("CustomX509TrustManager")
    fun readDefault(): PhoneBoxTlsCapabilitySnapshot {
        val socket = SSLSocketFactory.getDefault().createSocket() as SSLSocket
        return try {
            fromSupported(socket.supportedProtocols.asIterable(), socket.supportedCipherSuites.asIterable())
        } finally {
            socket.close()
        }
    }
}
