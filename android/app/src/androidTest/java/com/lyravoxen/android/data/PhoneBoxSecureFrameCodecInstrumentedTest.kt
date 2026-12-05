package com.lyravoxen.android.data

import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxSecureFrameCodecInstrumentedTest {
    @Test fun encryptedFramesRoundTripAndRejectReplay() {
        val token = PhoneBoxShareSessionVault().issue(1_000L).token
        val sender = PhoneBoxSecureFrameCodec(token, "session-01")
        val receiver = PhoneBoxSecureFrameCodec(token, "session-01")
        try {
            val first = "Lyravoxen PhoneBox".toByteArray()
            val frame = sender.encrypt(first)
            assertFalse(frame.contentEquals(first))
            assertArrayEquals(first, receiver.decrypt(frame))
            val replay = runCatching { receiver.decrypt(frame) }
            assertTrue(replay.isFailure)
            val second = "next frame".toByteArray()
            assertArrayEquals(second, receiver.decrypt(sender.encrypt(second)))
        } finally {
            sender.close()
            receiver.close()
        }
    }

    @Test fun tamperedFrameAndWrongSessionAreRejected() {
        val token = PhoneBoxShareSessionVault().issue(2_000L).token
        val sender = PhoneBoxSecureFrameCodec(token, "session-a")
        val receiver = PhoneBoxSecureFrameCodec(token, "session-b")
        try {
            val frame = sender.encrypt(byteArrayOf(1, 2, 3, 4))
            val result = runCatching { receiver.decrypt(frame) }
            assertTrue(result.isFailure)
            val receiverSameSession = PhoneBoxSecureFrameCodec(token, "session-a")
            val tampered = frame.clone().apply { this[this.lastIndex] = (this.last().toInt() xor 0x01).toByte() }
            assertTrue(runCatching { receiverSameSession.decrypt(tampered) }.isFailure)
            receiverSameSession.close()
        } finally {
            sender.close()
            receiver.close()
        }
    }

    @Test fun payloadLimitAndClosedCodecAreEnforced() {
        val token = PhoneBoxShareSessionVault().issue(3_000L).token
        val codec = PhoneBoxSecureFrameCodec(token, "small", maxPayloadBytes = 8)
        assertTrue(runCatching { codec.encrypt(ByteArray(9)) }.isFailure)
        codec.close()
        assertTrue(runCatching { codec.encrypt(byteArrayOf(1)) }.isFailure)
    }
}
