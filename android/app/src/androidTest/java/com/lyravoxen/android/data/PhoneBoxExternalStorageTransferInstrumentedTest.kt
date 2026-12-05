package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import java.io.File
import java.security.MessageDigest
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxExternalStorageTransferInstrumentedTest {
    @Test fun exportWithoutAuthorizedSafLocationFailsAndPreservesSource() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        PhoneBoxLocationStore(context).clear()
        val root = File(context.filesDir, "offline-requests").apply { mkdirs() }
        val source = File(root, "transfer-source.mp3").apply { writeBytes(byteArrayOf(1, 2, 3, 4, 5)) }
        val hash = MessageDigest.getInstance("SHA-256").digest(source.readBytes())
            .joinToString("") { "%02x".format(it) }
        val copy = OfflineRequestCopy("transfer-test", "Transfer", "", source.absolutePath,
            "audio/mpeg", source.length(), hash, 1L, Long.MAX_VALUE, 14)
        try {
            val result = PhoneBoxExternalStorageTransfer(context).exportManagedCopy(copy)
            assertTrue(result.isFailure)
            assertTrue(source.isFile)
            assertTrue(source.readBytes().contentEquals(byteArrayOf(1, 2, 3, 4, 5)))
        } finally {
            source.delete()
            PhoneBoxCatalogStore(context).removeMetadata(PhoneBoxExternalStorageTransfer.CATALOG_ID_PREFIX + copy.requestId)
        }
    }

    @Test fun exportRejectsSourceOutsideManagedOfflineRoot() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val source = File(context.cacheDir, "outside-managed.mp3").apply { writeBytes(byteArrayOf(1, 2, 3)) }
        val copy = OfflineRequestCopy("outside", "Outside", "", source.absolutePath,
            "audio/mpeg", source.length(), "a".repeat(64), 1L, Long.MAX_VALUE, 14)
        try {
            val result = PhoneBoxExternalStorageTransfer(context).exportManagedCopy(copy)
            assertFalse(result.isSuccess)
            assertTrue(source.isFile)
        } finally {
            source.delete()
        }
    }
}
