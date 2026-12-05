package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import java.io.File
import java.io.IOException
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class PhoneBoxCatalogStoreInstrumentedTest {
    private fun store(context: Context) =
        PhoneBoxCatalogStore(context, "catalog_test.json")

    @Test
    fun catalogPersistsAndReopensAcrossInstances() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val store = store(context)
        store.removeMetadata("one")
        val entry = PhoneBoxCatalogEntry(
            id = "one",
            sha256 = "a".repeat(64),
            sizeBytes = 1024L,
            expiresAtEpochMs = 99_000L,
            pinned = false,
            ownership = PhoneBoxContentOwnership.APP_MANAGED_COPY,
            contentUri = "content://phonebox/item/one",
            displayName = "Example audio",
            mimeType = "audio/mpeg"
        )
        store.upsert(entry)
        assertEquals(entry, store(context).read().entries.single())
    }

    @Test
    fun corruptCatalogBlocksMutationAndPreservesOriginalBytes() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val file = File(File(context.filesDir, "phonebox"), "corrupt_test.json")
        file.parentFile?.mkdirs()
        val original = "{not-json".toByteArray()
        file.writeBytes(original)
        val store = PhoneBoxCatalogStore(context, "corrupt_test.json")
        assertFalse(store.read().isValid)
        try {
            store.upsert(
                PhoneBoxCatalogEntry("new", "", 1L, 0L, false, PhoneBoxContentOwnership.APP_MANAGED_COPY)
            )
            throw AssertionError("Expected corrupt catalog mutation to be blocked")
        } catch (_: IOException) {
            assertTrue(file.readBytes().contentEquals(original))
        }
    }

    @Test
    fun atomicBackupIsRecoveredWhenBaseFileIsMissing() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val directory = File(context.filesDir, "phonebox")
        directory.mkdirs()
        val base = File(directory, "backup_test.json")
        base.delete()
        File(base.path + ".bak").writeText(
            """{"schemaVersion":1,"entries":[{"id":"recovered","sha256":"","sizeBytes":0,"expiresAtEpochMs":0,"pinned":true,"ownership":"USER_ORIGINAL","contentUri":"","displayName":"Recovered","mimeType":""}]}"""
        )
        val result = PhoneBoxCatalogStore(context, "backup_test.json").read()
        assertTrue(result.isValid)
        assertEquals("recovered", result.entries.single().id)
        assertTrue(base.exists())
    }

    @Test
    fun expiryQueryReturnsOnlyEligibleManagedCopies() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val store = store(context)
        store.removeMetadata("expired")
        store.removeMetadata("pinned")
        store.removeMetadata("original")
        store.upsert(PhoneBoxCatalogEntry("expired", "a".repeat(64), 10L, 100L, false, PhoneBoxContentOwnership.APP_MANAGED_COPY))
        store.upsert(PhoneBoxCatalogEntry("pinned", "b".repeat(64), 10L, 100L, true, PhoneBoxContentOwnership.APP_MANAGED_COPY))
        store.upsert(PhoneBoxCatalogEntry("original", "c".repeat(64), 10L, 100L, false, PhoneBoxContentOwnership.USER_ORIGINAL))
        assertEquals(listOf("expired"), store.expiredManagedCopies(100L).map { it.id })
    }
}
