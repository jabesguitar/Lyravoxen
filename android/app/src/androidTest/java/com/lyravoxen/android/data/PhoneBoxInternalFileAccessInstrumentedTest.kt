package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import java.io.File

@RunWith(AndroidJUnit4::class)
class PhoneBoxInternalFileAccessInstrumentedTest {
    private val context: Context
        get() = ApplicationProvider.getApplicationContext()

    @Test
    fun openAndShareUseScopedReadOnlyContentUrisForManagedFiles() {
        val root = PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
        val file = File(root, "phonebox-share-test.txt")
        root.mkdirs()
        file.writeText("PhoneBox private test content")
        try {
            val catalog = PhoneBoxInternalStorageCatalog(root)
            val open = PhoneBoxInternalFileAccess.createOpenIntent(context, catalog, file.name)
            val share = PhoneBoxInternalFileAccess.createShareIntent(context, catalog, file.name)

            assertNotNull(open)
            assertNotNull(share)
            assertEquals(Intent.ACTION_VIEW, open?.action)
            assertEquals("text/plain", open?.type)
            assertEquals(Intent.ACTION_SEND, share?.action)
            assertEquals("text/plain", share?.type)

            val openUri = open?.data
            val shareUri = share?.getParcelableExtra<android.net.Uri>(Intent.EXTRA_STREAM)
            assertNotNull(openUri)
            assertNotNull(shareUri)
            assertEquals("content", openUri?.scheme)
            assertEquals("content", shareUri?.scheme)
            assertEquals("${context.packageName}.phonebox.files", openUri?.authority)
            val provider = context.packageManager.resolveContentProvider(
                "${context.packageName}.phonebox.files",
                PackageManager.GET_META_DATA
            )
            assertNotNull(provider)
            assertFalse(provider!!.exported)
            assertTrue(provider.grantUriPermissions)
            assertEquals(openUri, shareUri)
            assertTrue(open!!.flags and Intent.FLAG_GRANT_READ_URI_PERMISSION != 0)
            assertTrue(share!!.flags and Intent.FLAG_GRANT_READ_URI_PERMISSION != 0)
            assertFalse(open.flags and Intent.FLAG_GRANT_WRITE_URI_PERMISSION != 0)
            assertFalse(share.flags and Intent.FLAG_GRANT_WRITE_URI_PERMISSION != 0)
            assertEquals(openUri, share.clipData?.getItemAt(0)?.uri)

            assertNull(PhoneBoxInternalFileAccess.createOpenIntent(context, catalog, "../outside.txt"))
            assertNull(PhoneBoxInternalFileAccess.createShareIntent(context, catalog, ".incoming.partial"))
        } finally {
            file.delete()
        }
    }
}
