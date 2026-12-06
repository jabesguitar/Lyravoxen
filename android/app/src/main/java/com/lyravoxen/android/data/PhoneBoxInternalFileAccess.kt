package com.lyravoxen.android.data

import android.content.ClipData
import android.content.Context
import android.content.Intent
import androidx.core.content.FileProvider
import android.webkit.MimeTypeMap
import java.util.Locale

/**
 * Builds read-only intents for files already owned by PhoneBox Lite.
 * FileProvider exposes only the configured filesDir/phonebox subtree.
 */
internal object PhoneBoxInternalFileAccess {
    private fun contentUri(context: Context, catalog: PhoneBoxInternalStorageCatalog, name: String) =
        catalog.resolveManagedFile(name)?.let { file ->
            FileProvider.getUriForFile(
                context,
                "${context.packageName}.phonebox.files",
                file
            )
        }

    private fun mimeType(name: String): String {
        val extension = name.substringAfterLast('.', "").lowercase(Locale.ROOT)
        return MimeTypeMap.getSingleton().getMimeTypeFromExtension(extension)
            ?: "application/octet-stream"
    }

    fun createOpenIntent(
        context: Context,
        catalog: PhoneBoxInternalStorageCatalog,
        name: String
    ): Intent? {
        val uri = contentUri(context, catalog, name) ?: return null
        return Intent(Intent.ACTION_VIEW).apply {
            setDataAndType(uri, mimeType(name))
            addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
        }
    }

    fun createShareIntent(
        context: Context,
        catalog: PhoneBoxInternalStorageCatalog,
        name: String
    ): Intent? {
        val uri = contentUri(context, catalog, name) ?: return null
        val mime = mimeType(name)
        return Intent(Intent.ACTION_SEND).apply {
            type = mime
            putExtra(Intent.EXTRA_STREAM, uri)
            clipData = ClipData.newUri(context.contentResolver, name, uri)
            addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
        }
    }
}
