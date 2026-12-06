package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertThrows
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream
import java.io.IOException

class PhoneBoxTransferReceiptCodecTest {
    @Test fun roundTripsAcceptedAndRejectedReceipts() {
        listOf(
            PhoneBoxTransferReceipt("tx_receipt_1", accepted = true),
            PhoneBoxTransferReceipt("tx_receipt_2", accepted = false, reason = "INTEGRITY_REJECTED")
        ).forEach { receipt ->
            val output = ByteArrayOutputStream()
            PhoneBoxTransferReceiptCodec.encode(receipt, output)
            assertEquals(
                receipt,
                PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(output.toByteArray()), receipt.transferId)
            )
        }
    }

    @Test fun rejectsWrongMagicVersionStatusAndTransferId() {
        fun encoded(): ByteArray = ByteArrayOutputStream().also {
            PhoneBoxTransferReceiptCodec.encode(PhoneBoxTransferReceipt("tx_valid", true), it)
        }.toByteArray()

        assertThrows(IOException::class.java) {
            PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(encoded().also { it[0] = 0 }), "tx_valid")
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(encoded().also { it[4] = 2 }), "tx_valid")
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(encoded().also { it[5] = 9 }), "tx_valid")
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(encoded()), "tx_other")
        }
    }

    @Test fun rejectsInconsistentStatusAndReasonAndOversizedFields() {
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferReceiptCodec.encode(
                PhoneBoxTransferReceipt("tx_bad", accepted = true, reason = "NOT_EMPTY"),
                ByteArrayOutputStream()
            )
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferReceiptCodec.encode(
                PhoneBoxTransferReceipt("tx_bad", accepted = false, reason = ""),
                ByteArrayOutputStream()
            )
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferReceiptCodec.encode(
                PhoneBoxTransferReceipt("x".repeat(65), accepted = true),
                ByteArrayOutputStream()
            )
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferReceiptCodec.encode(
                PhoneBoxTransferReceipt("tx_bad", accepted = false, reason = "x".repeat(97)),
                ByteArrayOutputStream()
            )
        }
    }

    @Test fun rejectsTruncatedReceipt() {
        val output = ByteArrayOutputStream()
        PhoneBoxTransferReceiptCodec.encode(PhoneBoxTransferReceipt("tx_short", true), output)
        assertThrows(IOException::class.java) {
            PhoneBoxTransferReceiptCodec.decode(ByteArrayInputStream(output.toByteArray().copyOf(7)), "tx_short")
        }
    }
}
