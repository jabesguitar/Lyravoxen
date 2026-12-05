package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import java.io.File
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxOfflineLibraryCatalogBridgeInstrumentedTest {
    private val context: Context
        get() = ApplicationProvider.getApplicationContext()

    @Test
    fun syncMirrorsOnlyVerifiedCopiesAndRemovesStaleNamespaceMetadata() {
        val root = File(context.filesDir, "offline-requests")
        root.mkdirs()
        val firstFile = File(root, "bridge-one.mp3").apply { writeBytes(byteArrayOf(1, 2, 3, 4)) }
        val secondFile = File(root, "bridge-two.mp3").apply { writeBytes(byteArrayOf(5, 6, 7)) }
        val unrelated = PhoneBoxCatalogEntry(
            id = "user-file:keep",
            sha256 = "",
            sizeBytes = 0L,
            expiresAtEpochMs = 0L,
            pinned = true,
            ownership = PhoneBoxContentOwnership.USER_ORIGINAL,
            displayName = "Keep user file"
        )
        val catalog = PhoneBoxCatalogStore(context)
        catalog.upsert(unrelated)
        val bridge = PhoneBoxOfflineLibraryCatalogBridge(context)
        val hash = "a".repeat(64)
        val one = OfflineRequestCopy("request-one", "First", "https://example.test/a.mp3",
            firstFile.absolutePath, "audio/mpeg", firstFile.length(), hash, 1L, 999_999L, 14)
        val two = OfflineRequestCopy("request-two", "Second", "https://example.test/b.mp3",
            secondFile.absolutePath, "audio/mpeg", secondFile.length(), "b".repeat(64), 2L, 999_999L, 14)
        try {
            bridge.sync(listOf(one, two))
            var result = bridge.snapshot()
            assertTrue(result.isValid)
            assertEquals(3, result.entries.size)
            assertEquals("First", result.entries.first { it.id.endsWith("request-one") }.displayName)
            assertEquals(PhoneBoxContentOwnership.APP_MANAGED_COPY,
                result.entries.first { it.id.endsWith("request-two") }.ownership)

            catalog.upsert(result.entries.first { it.id.endsWith("request-one") }.copy(pinned = true))
            bridge.sync(listOf(two))
            result = bridge.snapshot()
            assertTrue(result.entries.any { it.id == "user-file:keep" })
            assertFalse(result.entries.any { it.id.endsWith("request-one") })
            assertTrue(result.entries.first { it.id.endsWith("request-two") }.id.endsWith("request-two"))
            assertEquals(2, result.entries.size)
            assertTrue(firstFile.isFile && secondFile.isFile)
        } finally {
            firstFile.delete()
            secondFile.delete()
            catalog.removeMetadata("user-file:keep")
            catalog.removeMetadata(PhoneBoxOfflineLibraryCatalogBridge.ID_PREFIX + "request-one")
            catalog.removeMetadata(PhoneBoxOfflineLibraryCatalogBridge.ID_PREFIX + "request-two")
        }
    }

    @Test
    fun syncRejectsFilesOutsideOfflineLibraryAndLeavesCatalogUnchanged() {
        val outside = File(context.cacheDir, "not-offline.mp3").apply { writeBytes(byteArrayOf(1, 2, 3)) }
        val copy = OfflineRequestCopy("outside", "Outside", "", outside.absolutePath,
            "audio/mpeg", outside.length(), "c".repeat(64), 1L, 99L, 7)
        val bridge = PhoneBoxOfflineLibraryCatalogBridge(context)
        try {
            val before = bridge.snapshot().entries
            val result = runCatching { bridge.sync(listOf(copy)) }
            assertTrue(result.isFailure)
            assertEquals(before, bridge.snapshot().entries)
            assertTrue(outside.isFile)
        } finally {
            outside.delete()
        }
    }
}
