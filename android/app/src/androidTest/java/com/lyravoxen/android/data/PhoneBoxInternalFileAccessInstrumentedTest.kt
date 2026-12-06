package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import androidx.test.core.app.ApplicationProvider
import androidx.core.content.FileProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Assert.fail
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
            val openIntent = PhoneBoxInternalFileAccess.createOpenIntent(context, catalog, file.name)
                ?: error("Expected a content URI for the managed file")
            val shareIntent = PhoneBoxInternalFileAccess.createShareIntent(context, catalog, file.name)
                ?: error("Expected a share intent for the managed file")

            assertEquals(Intent.ACTION_VIEW, openIntent.action)
            assertEquals("text/plain", openIntent.type)
            assertEquals(Intent.ACTION_SEND, shareIntent.action)
            assertEquals("text/plain", shareIntent.type)

            val openUri = openIntent.data
            val shareUri = shareIntent.getParcelableExtra<android.net.Uri>(Intent.EXTRA_STREAM)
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
            assertTrue((openIntent.flags and Intent.FLAG_GRANT_READ_URI_PERMISSION) != 0)
            assertTrue((shareIntent.flags and Intent.FLAG_GRANT_READ_URI_PERMISSION) != 0)
            assertFalse((openIntent.flags and Intent.FLAG_GRANT_WRITE_URI_PERMISSION) != 0)
            assertFalse((shareIntent.flags and Intent.FLAG_GRANT_WRITE_URI_PERMISSION) != 0)
            assertEquals(openUri, shareIntent.clipData?.getItemAt(0)?.uri)

            assertNull(PhoneBoxInternalFileAccess.createOpenIntent(context, catalog, "../outside.txt"))
            assertNull(PhoneBoxInternalFileAccess.createShareIntent(context, catalog, ".incoming.partial"))

            // The provider XML must not expose sibling files elsewhere in filesDir.
            val outside = File(context.filesDir, "phonebox-provider-scope-test.txt")
            outside.writeText("must remain outside provider scope")
            try {
                runCatching {
                    FileProvider.getUriForFile(
                        context,
                        "${context.packageName}.phonebox.files",
                        outside
                    )
                }.onSuccess { fail("FileProvider exposed a file outside filesDir/phonebox") }
            } finally {
                outside.delete()
            }
        } finally {
            file.delete()
        }
    }
}
