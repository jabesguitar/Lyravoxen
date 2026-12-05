package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxStagingIntegrityPolicyTest {
    private val hash = "0123456789abcdef".repeat(4)

    private fun input(
        expectedSize: Long = 4096L,
        receivedSize: Long = expectedSize,
        expectedHash: String = hash,
        computedHash: String = hash,
        staging: Boolean = true,
        fsync: Boolean = true,
        session: Boolean = true,
        write: Boolean = true,
        destination: Boolean = true,
        exists: Boolean = false,
        overwrite: Boolean = false,
        atomic: Boolean = true
    ) = PhoneBoxStagingPromotionInput(
        expectedSize, receivedSize, expectedHash, computedHash, staging, fsync,
        session, write, destination, exists, overwrite, atomic
    )

    @Test fun allowsCompleteSyncedAndVerifiedStagingCopy() {
        assertTrue(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input()).allowed)
    }

    @Test fun rejectsMissingStagingOrUnauthenticatedSession() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(staging = false)).allowed)
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(session = false)).allowed)
    }

    @Test fun rejectsPartialOrOversizedTransfer() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(receivedSize = 4095L)).allowed)
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(
            input(expectedSize = PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES + 1L)
        ).allowed)
    }

    @Test fun rejectsInvalidOrMismatchedHashes() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(expectedHash = "bad")).allowed)
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(
            input(computedHash = "f".repeat(64))
        ).allowed)
    }

    @Test fun requiresFsyncBeforePromotion() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(fsync = false)).allowed)
    }

    @Test fun requiresWritableAvailableDestination() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(write = false)).allowed)
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(destination = false)).allowed)
    }

    @Test fun overwriteRequiresExplicitUserConfirmation() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(exists = true)).allowed)
        assertTrue(PhoneBoxStagingIntegrityPolicy.authorizePromotion(
            input(exists = true, overwrite = true)
        ).allowed)
    }

    @Test fun rejectsProvidersWithoutAtomicPromotion() {
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(input(atomic = false)).allowed)
    }

    @Test fun acceptsMaximumAllowedSizeAndRejectsNegativeSize() {
        assertTrue(PhoneBoxStagingIntegrityPolicy.authorizePromotion(
            input(expectedSize = PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES)
        ).allowed)
        assertFalse(PhoneBoxStagingIntegrityPolicy.authorizePromotion(
            input(expectedSize = -1L, receivedSize = -1L)
        ).allowed)
    }
}
