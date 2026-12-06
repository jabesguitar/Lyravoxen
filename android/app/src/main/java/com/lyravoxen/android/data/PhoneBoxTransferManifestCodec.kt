package com.lyravoxen.android.data

import java.io.DataInputStream
import java.io.DataOutputStream
import java.io.IOException
import java.io.InputStream
import java.io.OutputStream
import java.nio.ByteBuffer
import java.nio.charset.CodingErrorAction
import java.nio.charset.StandardCharsets

internal data class PhoneBoxTransferManifest(
    val transferId: String,
    val fileName: String,
    val mimeType: String,
    val expectedBytes: Long,
    val expectedSha256: String
)

/**
 * Versioned, bounded manifest frame. All variable fields are length-prefixed before allocation;
 * payload bytes immediately follow the manifest and are read separately by the stream pump.
 */
internal object PhoneBoxTransferManifestCodec {
    private val magic = byteArrayOf(0x50, 0x42, 0x4f, 0x58) // PBOX
    private const val VERSION = 1
    private const val TYPE_FILE_TRANSFER = 1
    private const val MAX_TRANSFER_ID_BYTES = 64
    private const val MAX_FILE_NAME_BYTES = 255
    private const val MAX_MIME_BYTES = 127

    fun encode(manifest: PhoneBoxTransferManifest, output: OutputStream) {
        validate(manifest, Long.MAX_VALUE)
        val transferId = manifest.transferId.toByteArray(StandardCharsets.UTF_8)
        val fileName = manifest.fileName.toByteArray(StandardCharsets.UTF_8)
        val mime = manifest.mimeType.toByteArray(StandardCharsets.UTF_8)
        val digest = hexToBytes(manifest.expectedSha256)
        val data = DataOutputStream(output)
        data.write(magic)
        data.writeByte(VERSION)
        data.writeByte(TYPE_FILE_TRANSFER)
        data.writeByte(transferId.size)
        data.writeShort(fileName.size)
        data.writeByte(mime.size)
        data.writeLong(manifest.expectedBytes)
        data.write(digest)
        data.write(transferId)
        data.write(fileName)
        data.write(mime)
        data.flush()
    }

    fun decode(input: InputStream, maxBytes: Long): PhoneBoxTransferManifest {
        if (maxBytes < 0L) throw IllegalArgumentException("Maximum transfer size cannot be negative")
        val data = DataInputStream(input)
        val receivedMagic = ByteArray(magic.size)
        data.readFully(receivedMagic)
        if (!receivedMagic.contentEquals(magic)) throw IOException("Invalid PhoneBox manifest magic")
        if (data.readUnsignedByte() != VERSION) throw IOException("Unsupported PhoneBox manifest version")
        if (data.readUnsignedByte() != TYPE_FILE_TRANSFER) throw IOException("Unsupported PhoneBox message type")

        val transferIdLength = data.readUnsignedByte()
        val fileNameLength = data.readUnsignedShort()
        val mimeLength = data.readUnsignedByte()
        if (transferIdLength !in 1..MAX_TRANSFER_ID_BYTES ||
            fileNameLength !in 1..MAX_FILE_NAME_BYTES ||
            mimeLength !in 1..MAX_MIME_BYTES
        ) throw IOException("PhoneBox manifest field length is invalid")

        val expectedBytes = data.readLong()
        if (expectedBytes < 0L || expectedBytes > maxBytes) {
            throw IOException("PhoneBox manifest exceeds configured transfer limit")
        }

        val digest = ByteArray(32)
        data.readFully(digest)
        val transferId = decodeUtf8(readBytes(data, transferIdLength))
        val fileName = decodeUtf8(readBytes(data, fileNameLength))
        val mime = decodeUtf8(readBytes(data, mimeLength))
        val manifest = PhoneBoxTransferManifest(
            transferId = transferId,
            fileName = fileName,
            mimeType = mime,
            expectedBytes = expectedBytes,
            expectedSha256 = digest.joinToString("") { "%02x".format(it.toInt() and 0xff) }
        )
        try {
            validate(manifest, maxBytes)
        } catch (error: IllegalArgumentException) {
            throw IOException("PhoneBox manifest metadata rejected", error)
        }
        return manifest
    }

    private fun validate(manifest: PhoneBoxTransferManifest, maxBytes: Long) {
        require(PhoneBoxTransferIntegrityVerifier.stagingName(manifest.fileName, manifest.transferId) != null)
        require(manifest.expectedBytes >= 0L && manifest.expectedBytes <= maxBytes)
        require(manifest.mimeType.isNotBlank() && manifest.mimeType.length <= MAX_MIME_BYTES)
        require(manifest.mimeType.none { it.isISOControl() })
        require(manifest.expectedSha256.replace(":", "").trim().matches(Regex("^[0-9a-fA-F]{64}$")))
        require(manifest.transferId.toByteArray(StandardCharsets.UTF_8).size in 1..MAX_TRANSFER_ID_BYTES)
        require(manifest.fileName.toByteArray(StandardCharsets.UTF_8).size in 1..MAX_FILE_NAME_BYTES)
        require(manifest.mimeType.toByteArray(StandardCharsets.UTF_8).size in 1..MAX_MIME_BYTES)
    }

    private fun readBytes(input: DataInputStream, length: Int): ByteArray {
        val bytes = ByteArray(length)
        input.readFully(bytes)
        return bytes
    }

    private fun decodeUtf8(bytes: ByteArray): String =
        StandardCharsets.UTF_8.newDecoder()
            .onMalformedInput(CodingErrorAction.REPORT)
            .onUnmappableCharacter(CodingErrorAction.REPORT)
            .decode(ByteBuffer.wrap(bytes))
            .toString()

    private fun hexToBytes(value: String): ByteArray {
        val normalized = value.replace(":", "").trim()
        require(normalized.matches(Regex("^[0-9a-fA-F]{64}$")))
        return ByteArray(32) { index ->
            normalized.substring(index * 2, index * 2 + 2).toInt(16).toByte()
        }
    }
}
