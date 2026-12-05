package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxCatalogPolicyTest {
    private fun entry(
        id: String,
        ownership: PhoneBoxContentOwnership = PhoneBoxContentOwnership.APP_MANAGED_COPY,
        pinned: Boolean = false,
        expires: Long = 100L,
        hash: String = "a".repeat(64),
        size: Long = 512L
    ) = PhoneBoxCatalogEntry(id, hash, size, expires, pinned, ownership)

    @Test fun duplicateDetectionRequiresMatchingShaAndSize() {
        val existing = entry("old")
        assertEquals(existing, PhoneBoxCatalogPolicy.findDuplicate(entry("new"), listOf(existing)))
        assertNull(PhoneBoxCatalogPolicy.findDuplicate(entry("new", hash = "b".repeat(64)), listOf(existing)))
        assertNull(PhoneBoxCatalogPolicy.findDuplicate(entry("new", size = 513L), listOf(existing)))
    }

    @Test fun duplicateDetectionIgnoresHashCase() {
        val existing = entry("old", hash = "a".repeat(64))
        val candidate = entry("new", hash = "A".repeat(64))
        assertEquals(existing, PhoneBoxCatalogPolicy.findDuplicate(candidate, listOf(existing)))
    }

    @Test fun expiryUsesOnlyUnpinnedAppManagedCopies() {
        val entries = listOf(
            entry("expired"),
            entry("pinned", pinned = true),
            entry("original", ownership = PhoneBoxContentOwnership.USER_ORIGINAL),
            entry("provider", ownership = PhoneBoxContentOwnership.PROVIDER_REFERENCE),
            entry("future", expires = 101L)
        )
        assertEquals(listOf("expired"), PhoneBoxCatalogPolicy.eligibleForExpiry(entries, 100L).map { it.id })
    }

    @Test fun expiryAtBoundaryIsEligibleAndFutureEntryIsNot() {
        assertTrue(PhoneBoxCatalogPolicy.eligibleForExpiry(listOf(entry("at", expires = 100L)), 100L).isNotEmpty())
        assertTrue(PhoneBoxCatalogPolicy.eligibleForExpiry(listOf(entry("future", expires = 101L)), 100L).isEmpty())
    }

    @Test fun ttlSupportsOnlyExistingSevenFourteenAndThirtyDayChoices() {
        val start = 1_000L
        assertEquals(start + 7L * 86_400_000L, PhoneBoxCatalogPolicy.expiryAt(start, 7))
        assertEquals(start + 14L * 86_400_000L, PhoneBoxCatalogPolicy.expiryAt(start, 14))
        assertEquals(start + 30L * 86_400_000L, PhoneBoxCatalogPolicy.expiryAt(start, 30))
    }

    @Test(expected = IllegalArgumentException::class)
    fun ttlRejectsUnapprovedRetentionDays() {
        PhoneBoxCatalogPolicy.expiryAt(1_000L, 10)
    }
}
