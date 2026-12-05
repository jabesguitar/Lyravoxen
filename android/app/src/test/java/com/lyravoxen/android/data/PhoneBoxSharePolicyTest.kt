package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxSharePolicyTest {
    private fun entry(
        ownership: PhoneBoxContentOwnership = PhoneBoxContentOwnership.APP_MANAGED_COPY,
        expiresAt: Long = 10_000L,
        size: Long = 1024L,
        mime: String = "audio/mpeg",
        hash: String = "a".repeat(64)
    ) = PhoneBoxCatalogEntry("share-test", hash, size, expiresAt, false, ownership,
        contentUri = "content://test/item", displayName = "Audio", mimeType = mime)

    @Test fun allowsOnlyVerifiedManagedNonExpiredMediaCopies() {
        assertTrue(PhoneBoxSharePolicy.decide(entry(), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(expiresAt = 1_000L), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(ownership = PhoneBoxContentOwnership.USER_ORIGINAL), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(ownership = PhoneBoxContentOwnership.PROVIDER_REFERENCE), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(mime = "application/x-executable"), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(hash = "bad"), 1_000L).allowed)
        assertFalse(PhoneBoxSharePolicy.decide(entry(size = 101L), 1_000L, maxBytes = 100L).allowed)
    }
}
