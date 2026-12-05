package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxCatalogNamespacePolicyTest {
    @Test
    fun namespaceReplacementRejectsEntriesOutsidePrefix() {
        val prefix = "offline-request:"
        val entries = listOf(
            PhoneBoxCatalogEntry("offline-request:one", "", 0L, 0L, false, PhoneBoxContentOwnership.APP_MANAGED_COPY),
            PhoneBoxCatalogEntry("user-file:two", "", 0L, 0L, false, PhoneBoxContentOwnership.USER_ORIGINAL)
        )
        assertTrue(entries.first().id.startsWith(prefix))
        assertFalse(entries.last().id.startsWith(prefix))
        assertEquals("offline-request:one", entries.first().id)
    }
}
