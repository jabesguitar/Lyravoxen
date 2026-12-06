package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.IOException

class PhoneBoxPeerIdentityBundleCodecTest {
    private val certificateHex = "3082018f30820135a003020102021405f18538059cd40ec58f3d9ae2253baf590fee2a300a06082a8648ce3d040302301d311b301906035504030c1250686f6e65426f7820546573742050656572301e170d3236313230363034303334335a170d3237313230363034303334335a301d311b301906035504030c1250686f6e65426f78205465737420506565723059301306072a8648ce3d020106082a8648ce3d0301070342000494c22bae0287cbb47ab8184ad3028c0e2b608d4d0c2877821019c1ef6e28162b0c73437eef84dce143116623e8ba59d876460c9933f4d4741734bed2ae0a8f47a3533051301d0603551d0e04160414a82e6ccca00d14b4f51a44dbb8e2d69c97602e98301f0603551d23041830168014a82e6ccca00d14b4f51a44dbb8e2d69c97602e98300f0603551d130101ff040530030101ff300a06082a8648ce3d0403020348003045022100e4996e2d6b1def2b39180b3dccd45a6025dc8b23847444f0eb5dc6109e2f7ddc0220053dca1975c95f67d201b7bf5324f90fda6db4f3d30daab915d8e831e1516a65"
    private fun certificateDer() = hexToBytes(certificateHex)

    @Test fun encodesAndDecodesPublicCertificateAndFingerprint() {
        val encoded = PhoneBoxPeerIdentityBundleCodec.encode(certificateDer())
        assertTrue(encoded.startsWith("PBOX1:"))
        assertTrue(encoded.length < 4200)
        val decoded = PhoneBoxPeerIdentityBundleCodec.decode(encoded)
        assertEquals(PhoneBoxTlsPolicy.sha256Fingerprint(certificateDer()), decoded.fingerprint)
        assertArrayEquals(certificateDer(), decoded.certificateDer)
        assertTrue(decoded.subject.contains("PhoneBox Test Peer"))
    }

    @Test fun rejectsWrongPrefixMagicVersionLengthAndFingerprintTampering() {
        val encoded = PhoneBoxPeerIdentityBundleCodec.encode(certificateDer())
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX2:" + encoded.substringAfter(':'))
        }
        val original = hexToBytes(encoded.substringAfter(':'))
        assertThrows(IOException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX1:" + bytesToHex(original.copyOf().apply { this[0] = 0 }))
        }
        assertThrows(IOException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX1:" + bytesToHex(original.copyOf().apply { this[4] = 2 }))
        }
        assertThrows(IOException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX1:" + bytesToHex(original.copyOf().apply { this[6] = 1 }))
        }
        assertThrows(IOException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode(
                "PBOX1:" + bytesToHex(original.copyOf().apply { this[this.lastIndex] = (this.last().toInt() xor 1).toByte() })
            )
        }
    }

    @Test fun rejectsMalformedHexAndOversizedOrInvalidCertificates() {
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX1:abc")
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.decode("PBOX1:zz")
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxPeerIdentityBundleCodec.encode(ByteArray(2049))
        }
        assertThrows(Exception::class.java) {
            PhoneBoxPeerIdentityBundleCodec.encode(byteArrayOf(1, 2, 3, 4))
        }
    }

    private fun hexToBytes(value: String): ByteArray =
        ByteArray(value.length / 2) { index ->
            value.substring(index * 2, index * 2 + 2).toInt(16).toByte()
        }

    private fun bytesToHex(bytes: ByteArray): String =
        bytes.joinToString("") { "%02x".format(it.toInt() and 0xff) }
}
