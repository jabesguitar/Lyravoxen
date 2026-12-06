package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.IOException
import java.nio.ByteBuffer

class PhoneBoxTransferManifestCodecTest {
    private val valid = PhoneBoxTransferManifest(
        transferId = "tx_manifest_1",
        fileName = "Louvor.mp3",
        mimeType = "audio/mpeg",
        expectedBytes = 1234,
        expectedSha256 = "ab".repeat(32)
    )

    private fun encode(value: PhoneBoxTransferManifest = valid): ByteArray {
        val out = ByteArrayOutputStream()
        PhoneBoxTransferManifestCodec.encode(value, out)
        return out.toByteArray()
    }

    @Test fun roundTripsVersionedManifestAndLeavesPayloadUnread() {
        val payload = "body".toByteArray()
        val bytes = encode() + payload
        val input = ByteArrayInputStream(bytes)
        assertEquals(valid, PhoneBoxTransferManifestCodec.decode(input, 4096))
        assertArrayEquals(payload, input.readBytes())
    }

    @Test fun rejectsWrongMagicAndUnsupportedVersion() {
        val badMagic = encode().also { it[0] = 0 }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(badMagic), 4096)
        }
        val badVersion = encode().also { it[4] = 2 }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(badVersion), 4096)
        }
    }

    @Test fun rejectsInvalidFieldLengthsBeforeReadingFieldData() {
        val shortTransferId = encode().also { it[6] = 0 }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(shortTransferId), 4096)
        }
        val longFileName = encode().also { it[7] = 1; it[8] = 0 }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(longFileName), 4096)
        }
    }

    @Test fun rejectsNegativeAndOverLimitPayloadSizes() {
        val negative = encode().also { bytes ->
            ByteBuffer.wrap(bytes, 10, 8).putLong(-1L)
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(negative), 4096)
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(encode()), 100)
        }
    }

    @Test fun rejectsMalformedUtf8AndUnsafeMetadata() {
        val malformedUtf8 = encode().also { it[50] = 0xC3.toByte() }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(malformedUtf8), 4096)
        }
        assertThrows(IllegalArgumentException::class.java) {
            encode(valid.copy(fileName = "../outside.bin"))
        }
        assertThrows(IllegalArgumentException::class.java) {
            encode(valid.copy(mimeType = "audio/mpeg\r\nX: yes"))
        }
    }

    @Test fun rejectsUnsupportedMessageTypeBeforeReadingPayload() {
        val unsupportedType = encode().also { it[5] = 2 }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(unsupportedType), 4096)
        }
    }

    @Test fun rejectsNegativeConfiguredTransferLimit() {
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(encode()), -1)
        }
    }

    @Test fun rejectsTruncatedManifest() {
        val truncated = encode().copyOf(24)
        assertThrows(IOException::class.java) {
            PhoneBoxTransferManifestCodec.decode(ByteArrayInputStream(truncated), 4096)
        }
    }
}
