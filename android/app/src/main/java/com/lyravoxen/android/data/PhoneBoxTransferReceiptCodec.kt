package com.lyravoxen.android.data

import java.io.DataInputStream
import java.io.DataOutputStream
import java.io.IOException
import java.io.InputStream
import java.io.OutputStream
import java.nio.ByteBuffer
import java.nio.charset.CodingErrorAction
import java.nio.charset.StandardCharsets

internal data class PhoneBoxTransferReceipt(
    val transferId: String,
    val accepted: Boolean,
    val reason: String = ""
)

/** Small bounded acknowledgement frame; it never carries credentials or file contents. */
internal object PhoneBoxTransferReceiptCodec {
    private val magic = byteArrayOf(0x50, 0x42, 0x52, 0x58) // PBRX
    private const val VERSION = 1
    private const val ACCEPTED = 1
    private const val REJECTED = 2
    private const val MAX_TRANSFER_ID_BYTES = 64
    private const val MAX_REASON_BYTES = 96

    fun encode(receipt: PhoneBoxTransferReceipt, output: OutputStream) {
        val transferId = receipt.transferId.toByteArray(StandardCharsets.UTF_8)
        val reason = receipt.reason.toByteArray(StandardCharsets.UTF_8)
        require(transferId.size in 1..MAX_TRANSFER_ID_BYTES) { "Invalid receipt transfer ID" }
        require(reason.size <= MAX_REASON_BYTES && reason.none { it.toInt() < 0x20 || it.toInt() == 0x7f }) {
            "Invalid receipt reason"
        }
        require(if (receipt.accepted) receipt.reason.isEmpty() else receipt.reason.isNotBlank()) {
            "Receipt status and reason are inconsistent"
        }
        val data = DataOutputStream(output)
        data.write(magic)
        data.writeByte(VERSION)
        data.writeByte(if (receipt.accepted) ACCEPTED else REJECTED)
        data.writeByte(transferId.size)
        data.writeByte(reason.size)
        data.write(transferId)
        data.write(reason)
        data.flush()
    }

    fun decode(input: InputStream, expectedTransferId: String): PhoneBoxTransferReceipt {
        val data = DataInputStream(input)
        val receivedMagic = ByteArray(magic.size)
        data.readFully(receivedMagic)
        if (!receivedMagic.contentEquals(magic)) throw IOException("Invalid PhoneBox receipt magic")
        if (data.readUnsignedByte() != VERSION) throw IOException("Unsupported PhoneBox receipt version")
        val status = data.readUnsignedByte()
        if (status != ACCEPTED && status != REJECTED) throw IOException("Invalid PhoneBox receipt status")
        val transferIdLength = data.readUnsignedByte()
        val reasonLength = data.readUnsignedByte()
        if (transferIdLength !in 1..MAX_TRANSFER_ID_BYTES || reasonLength > MAX_REASON_BYTES) {
            throw IOException("PhoneBox receipt field length is invalid")
        }
        val transferIdBytes = ByteArray(transferIdLength)
        data.readFully(transferIdBytes)
        val reasonBytes = ByteArray(reasonLength)
        data.readFully(reasonBytes)
        val transferId = decodeUtf8(transferIdBytes)
        val reason = decodeUtf8(reasonBytes)
        if (transferId != expectedTransferId) throw IOException("PhoneBox receipt transfer ID mismatch")
        if (reason.any { it.isISOControl() }) throw IOException("PhoneBox receipt reason contains control characters")
        val accepted = status == ACCEPTED
        if (accepted && reason.isNotEmpty()) throw IOException("Accepted receipt cannot contain a rejection reason")
        if (!accepted && reason.isBlank()) throw IOException("Rejected receipt must contain a reason")
        return PhoneBoxTransferReceipt(transferId, accepted, reason)
    }

    private fun decodeUtf8(bytes: ByteArray): String =
        StandardCharsets.UTF_8.newDecoder()
            .onMalformedInput(CodingErrorAction.REPORT)
            .onUnmappableCharacter(CodingErrorAction.REPORT)
            .decode(ByteBuffer.wrap(bytes))
            .toString()
}
