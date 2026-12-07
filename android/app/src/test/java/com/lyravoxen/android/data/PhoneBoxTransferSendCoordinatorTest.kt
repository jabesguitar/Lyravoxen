package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.File
import java.io.IOException
import java.io.InputStream

class PhoneBoxTransferSendCoordinatorTest {
    private fun tempDirectory(): File =
        File.createTempFile("phonebox-coordinator-", ".dir").apply {
            assertTrue(delete())
            assertTrue(mkdir())
        }

    private class TrackingInput(bytes: ByteArray) : ByteArrayInputStream(bytes) {
        var closed = false
        override fun close() {
            closed = true
            super.close()
        }
    }

    private class FailingConnector : PhoneBoxPeerConnector {
        override fun connect(
            endpoint: PhoneBoxPeerEndpoint,
            expectedPeerFingerprint: String?,
            userConsented: Boolean
        ): PhoneBoxAuthenticatedPeerSession {
            throw IOException("simulated mTLS connection failure")
        }
    }

    @Test fun removesPreparedPrivateCopyAfterNetworkFailureAndClosesSafSource() {
        val cache = tempDirectory()
        val payload = "source staged before pinned connection".toByteArray()
        val input = TrackingInput(payload)
        try {
            val coordinator = PhoneBoxTransferSendCoordinator(
                PhoneBoxTransferSourceStager(cache),
                PhoneBoxTransferSender(FailingConnector())
            )
            val outcome = coordinator.sendFromSaf(
                source = input,
                endpoint = PhoneBoxPeerEndpoint("192.168.1.20", 45820),
                expectedPeerFingerprint = "a".repeat(64),
                userConsented = true,
                displayName = "song.mp3",
                mimeType = "audio/mpeg",
                maxBytes = 4096
            )
            assertTrue(outcome is PhoneBoxTransferSendOutcome.Failed)
            assertTrue(input.closed)
            assertEquals("The app-private prepared copy must be deleted after sender failure", 0, cache.listFiles()!!.size)
        } finally {
            cache.deleteRecursively()
        }
    }

    @Test fun cancellationDuringStagingLeavesNoPartialOrPreparedCacheFile() {
        val cache = tempDirectory()
        val input = TrackingInput("cancel before network".toByteArray())
        try {
            val coordinator = PhoneBoxTransferSendCoordinator(
                PhoneBoxTransferSourceStager(cache),
                PhoneBoxTransferSender(FailingConnector())
            )
            val outcome = coordinator.sendFromSaf(
                source = input,
                endpoint = PhoneBoxPeerEndpoint("192.168.1.20", 45820),
                expectedPeerFingerprint = "b".repeat(64),
                userConsented = true,
                displayName = "cancel.bin",
                mimeType = "application/octet-stream",
                maxBytes = 4096,
                isCancelled = { true }
            )
            assertTrue(outcome is PhoneBoxTransferSendOutcome.Cancelled)
            assertTrue(input.closed)
            assertEquals(0, cache.listFiles()!!.size)
        } finally {
            cache.deleteRecursively()
        }
    }

    @Test fun consentAndPeerPinRejectionsCloseSourceWithoutCreatingCacheFiles() {
        val cache = tempDirectory()
        try {
            val coordinator = PhoneBoxTransferSendCoordinator(
                PhoneBoxTransferSourceStager(cache),
                PhoneBoxTransferSender(FailingConnector())
            )
            val noConsentInput = TrackingInput(byteArrayOf(1, 2, 3))
            val noConsent = coordinator.sendFromSaf(
                noConsentInput,
                PhoneBoxPeerEndpoint("192.168.1.20", 45820),
                "c".repeat(64),
                userConsented = false,
                displayName = "no-consent.bin",
                mimeType = "application/octet-stream",
                maxBytes = 4096
            )
            assertEquals(PhoneBoxTransferSendOutcome.Rejected("CONSENT_REQUIRED"), noConsent)
            assertTrue(noConsentInput.closed)

            val noPinInput = TrackingInput(byteArrayOf(1, 2, 3))
            val noPin = coordinator.sendFromSaf(
                noPinInput,
                PhoneBoxPeerEndpoint("192.168.1.20", 45820),
                null,
                userConsented = true,
                displayName = "no-pin.bin",
                mimeType = "application/octet-stream",
                maxBytes = 4096
            )
            assertEquals(PhoneBoxTransferSendOutcome.Rejected("PEER_PIN_REQUIRED"), noPin)
            assertTrue(noPinInput.closed)
            assertFalse(cache.listFiles()!!.any { it.name.endsWith(".ready") || it.name.endsWith(".part") })
        } finally {
            cache.deleteRecursively()
        }
    }
}
