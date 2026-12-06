package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxStoragePolicyTest {
    @Test fun liteQuotaIsCappedAndSafe() {
        val result = PhoneBoxStoragePolicy.recommendQuota(128L * PhoneBoxStoragePolicy.GIB, 100L * PhoneBoxStoragePolicy.GIB, PhoneBoxPerformanceTier.LITE)
        assertEquals(512L * PhoneBoxStoragePolicy.MIB, result.recommendedQuotaBytes)
        assertTrue(result.recommendedQuotaBytes <= result.maximumSafeQuotaBytes)
    }

    @Test fun balancedAndPremiumUseTheirOwnCaps() {
        val total = 256L * PhoneBoxStoragePolicy.GIB
        val free = 200L * PhoneBoxStoragePolicy.GIB
        assertEquals(2L * PhoneBoxStoragePolicy.GIB, PhoneBoxStoragePolicy.recommendQuota(total, free, PhoneBoxPerformanceTier.BALANCED).recommendedQuotaBytes)
        assertEquals(4L * PhoneBoxStoragePolicy.GIB, PhoneBoxStoragePolicy.recommendQuota(total, free, PhoneBoxPerformanceTier.PREMIUM).recommendedQuotaBytes)
    }

    @Test fun keepsReserveAndTwentyPercentVolumeCap() {
        val result = PhoneBoxStoragePolicy.recommendQuota(32L * PhoneBoxStoragePolicy.GIB, 8L * PhoneBoxStoragePolicy.GIB, PhoneBoxPerformanceTier.PREMIUM)
        assertTrue(result.recommendedQuotaBytes <= 8L * PhoneBoxStoragePolicy.GIB - result.reservedFreeBytes)
        assertTrue(result.recommendedQuotaBytes <= 32L * PhoneBoxStoragePolicy.GIB / 5L)
    }

    @Test fun lowFreeSpaceProducesZeroSafeQuota() {
        val result = PhoneBoxStoragePolicy.recommendQuota(64L * PhoneBoxStoragePolicy.GIB, 256L * PhoneBoxStoragePolicy.MIB, PhoneBoxPerformanceTier.PREMIUM)
        assertEquals(0L, result.maximumSafeQuotaBytes)
        assertEquals(0L, result.recommendedQuotaBytes)
    }

    @Test fun userQuotaIsClampedToSafeMaximum() {
        val recommendation = PhoneBoxStoragePolicy.recommendQuota(64L * PhoneBoxStoragePolicy.GIB, 32L * PhoneBoxStoragePolicy.GIB, PhoneBoxPerformanceTier.BALANCED)
        assertEquals(recommendation.maximumSafeQuotaBytes, PhoneBoxStoragePolicy.clampUserQuota(Long.MAX_VALUE, recommendation))
        assertEquals(0L, PhoneBoxStoragePolicy.clampUserQuota(-1L, recommendation))
    }

    @Test fun statusDistinguishesLowSpaceQuotaReachedAndNormal() {
        assertEquals(PhoneBoxStorageStatus.LOW_SPACE, PhoneBoxStoragePolicy.status(512L, 0L, 1_000L, 512L))
        assertEquals(PhoneBoxStorageStatus.QUOTA_REACHED, PhoneBoxStoragePolicy.status(10_000L, 1_000L, 1_000L, 512L))
        assertEquals(PhoneBoxStorageStatus.INTERNAL, PhoneBoxStoragePolicy.status(10_000L, 500L, 1_000L, 512L))
    }

    @Test fun importMustFitBothQuotaAndFreeSpace() {
        val allowed = PhoneBoxStoragePolicy.decideImport(1_000L, 10_000L, 2_000L, 5_000L, 1_000L)
        assertTrue(allowed.allowed)
        assertEquals(3_000L, allowed.remainingQuotaBytes)
        val tooLargeForQuota = PhoneBoxStoragePolicy.decideImport(4_000L, 10_000L, 2_000L, 5_000L, 1_000L)
        assertFalse(tooLargeForQuota.allowed)
        assertTrue(tooLargeForQuota.reason.contains("cota"))
    }

    @Test fun importCannotConsumeReservedFreeSpace() {
        val decision = PhoneBoxStoragePolicy.decideImport(2_000L, 2_500L, 0L, 10_000L, 1_000L)
        assertFalse(decision.allowed)
        assertTrue(decision.reason.contains("reservado"))
    }

    @Test fun zeroSizedImportIsRejected() {
        val decision = PhoneBoxStoragePolicy.decideImport(0L, 10_000L, 0L, 5_000L, 1_000L)
        assertFalse(decision.allowed)
        assertTrue(decision.reason.contains("válido"))
    }
}
