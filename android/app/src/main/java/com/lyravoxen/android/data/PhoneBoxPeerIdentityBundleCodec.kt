package com.lyravoxen.android.data

import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.DataInputStream
import java.io.DataOutputStream
import java.io.IOException
import java.security.cert.CertificateFactory
import java.security.cert.X509Certificate

internal data class PhoneBoxPeerIdentityBundle(
    val fingerprint: String,
    val certificateDer: ByteArray,
    val subject: String
)

/**
 * Portable public-identity bundle for explicit peer pairing. It contains only an X.509 public
 * certificate and its SHA-256 fingerprint; no private key, PIN, token or payload is included.
 */
internal object PhoneBoxPeerIdentityBundleCodec {
    private val magic = byteArrayOf(0x50, 0x42, 0x49, 0x31) // PBI1
    private const val VERSION = 1
    private const val MAX_CERTIFICATE_BYTES = 2048
    private const val HEADER_BYTES = 4 + 1 + 2 + 32
    private const val PREFIX = "PBOX1:"

    fun encode(certificateDer: ByteArray): String {
        require(certificateDer.size in 1..MAX_CERTIFICATE_BYTES) { "Peer certificate size is invalid" }
        val certificate = parseCertificate(certificateDer)
        certificate.checkValidity()
        require(certificate.encoded.contentEquals(certificateDer)) { "Peer certificate must be canonical DER" }
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificateDer)
        val output = ByteArrayOutputStream(HEADER_BYTES + certificateDer.size)
        DataOutputStream(output).use { data ->
            data.write(magic)
            data.writeByte(VERSION)
            data.writeShort(certificateDer.size)
            data.write(hexToBytes(fingerprint))
            data.write(certificateDer)
        }
        return PREFIX + bytesToHex(output.toByteArray())
    }

    fun decode(encoded: String): PhoneBoxPeerIdentityBundle {
        require(encoded.startsWith(PREFIX)) { "Unsupported PhoneBox peer identity prefix" }
        val hex = encoded.substring(PREFIX.length)
        require(hex.isNotEmpty() && hex.length % 2 == 0) { "PhoneBox peer identity encoding is malformed" }
        require(hex.length <= (HEADER_BYTES + MAX_CERTIFICATE_BYTES) * 2) {
            "PhoneBox peer identity bundle exceeds its size limit"
        }
        val bytes = hexToBytes(hex)
        if (bytes.size < HEADER_BYTES) throw IOException("PhoneBox peer identity header is truncated")
        val data = DataInputStream(ByteArrayInputStream(bytes))
        val receivedMagic = ByteArray(magic.size)
        data.readFully(receivedMagic)
        if (!receivedMagic.contentEquals(magic)) throw IOException("Invalid PhoneBox peer identity magic")
        if (data.readUnsignedByte() != VERSION) throw IOException("Unsupported PhoneBox peer identity version")
        val certificateLength = data.readUnsignedShort()
        if (certificateLength !in 1..MAX_CERTIFICATE_BYTES || bytes.size != HEADER_BYTES + certificateLength) {
            throw IOException("PhoneBox peer identity certificate length is invalid")
        }
        val fingerprintBytes = ByteArray(32)
        data.readFully(fingerprintBytes)
        val certificateDer = ByteArray(certificateLength)
        data.readFully(certificateDer)
        val certificate = parseCertificate(certificateDer)
        certificate.checkValidity()
        if (!certificate.encoded.contentEquals(certificateDer)) {
            throw IOException("PhoneBox peer certificate is not canonical DER")
        }
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificateDer)
        if (!fingerprintBytes.contentEquals(hexToBytes(fingerprint))) {
            throw IOException("PhoneBox peer identity fingerprint does not match its certificate")
        }
        return PhoneBoxPeerIdentityBundle(
            fingerprint = fingerprint,
            certificateDer = certificateDer.copyOf(),
            subject = certificate.subjectX500Principal.name
        )
    }

    private fun parseCertificate(bytes: ByteArray): X509Certificate =
        CertificateFactory.getInstance("X.509")
            .generateCertificate(ByteArrayInputStream(bytes)) as? X509Certificate
            ?: throw IllegalArgumentException("PhoneBox peer certificate is not X.509")

    private fun bytesToHex(bytes: ByteArray): String =
        buildString(bytes.size * 2) {
            bytes.forEach { byte ->
                val value = byte.toInt() and 0xff
                append("0123456789abcdef"[value ushr 4])
                append("0123456789abcdef"[value and 0x0f])
            }
        }

    private fun hexToBytes(value: String): ByteArray {
        require(value.length % 2 == 0) { "Hex data must have an even length" }
        val result = ByteArray(value.length / 2)
        for (index in result.indices) {
            val high = value[index * 2].digitToIntOrNull(16)
                ?: throw IllegalArgumentException("PhoneBox peer identity contains invalid hex")
            val low = value[index * 2 + 1].digitToIntOrNull(16)
                ?: throw IllegalArgumentException("PhoneBox peer identity contains invalid hex")
            result[index] = ((high shl 4) or low).toByte()
        }
        return result
    }
}
