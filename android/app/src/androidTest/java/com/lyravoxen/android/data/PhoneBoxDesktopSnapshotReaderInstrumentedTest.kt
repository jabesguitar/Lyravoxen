package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxDesktopSnapshotReaderInstrumentedTest {
    @Test
    fun snapshotAggregatesManagedCopiesAndExternalLocationWithoutChangingFiles() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val catalog = PhoneBoxCatalogStore(context)
        catalog.removeMetadata("desktop-test-managed")
        catalog.removeMetadata("desktop-test-original")
        catalog.upsert(
            PhoneBoxCatalogEntry("desktop-test-managed", "a".repeat(64), 2048L, 0L, false,
                PhoneBoxContentOwnership.APP_MANAGED_COPY, displayName = "Managed")
        )
        catalog.upsert(
            PhoneBoxCatalogEntry("desktop-test-original", "", 4096L, 0L, true,
                PhoneBoxContentOwnership.USER_ORIGINAL, displayName = "Original")
        )
        try {
            val result = PhoneBoxDesktopSnapshotReader(context).read()
            assertTrue(result.catalogValid)
            assertEquals(2, result.catalogEntryCount)
            assertEquals(2048L, result.cataloguedManagedBytes)
            assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, result.locationStatus)
            assertTrue(result.externalCanRead)
            assertTrue(result.externalCanWrite)
        } finally {
            catalog.removeMetadata("desktop-test-managed")
            catalog.removeMetadata("desktop-test-original")
        }
    }
}
