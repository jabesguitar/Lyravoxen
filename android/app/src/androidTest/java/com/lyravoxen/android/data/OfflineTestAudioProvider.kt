package com.lyravoxen.android.data

import android.content.ContentProvider
import android.content.ContentValues
import android.database.Cursor
import android.database.MatrixCursor
import android.net.Uri
import android.os.ParcelFileDescriptor
import android.provider.OpenableColumns
import java.io.File

/**
 * Test-only ContentProvider that simulates a document picker result.
 * The audio bytes and display name are supplied through a test-only backing file.
 */
class OfflineTestAudioProvider : ContentProvider() {
    override fun onCreate(): Boolean = true

    override fun getType(uri: Uri): String = "audio/mpeg"

    override fun query(
        uri: Uri,
        projection: Array<out String>?,
        selection: String?,
        selectionArgs: Array<out String>?,
        sortOrder: String?
    ): Cursor {
        val file = sourceFile(uri)
        val columns = projection ?: arrayOf(OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE)
        val row: Array<Any?> = columns.map { column ->
            when (column) {
                OpenableColumns.DISPLAY_NAME -> file.name as Any?
                OpenableColumns.SIZE -> file.length() as Any?
                else -> null
            }
        }.toTypedArray()
        return MatrixCursor(columns).apply { addRow(row) }
    }

    override fun openFile(uri: Uri, mode: String): ParcelFileDescriptor {
        require(mode == "r") { "Test audio provider is read-only." }
        return ParcelFileDescriptor.open(sourceFile(uri), ParcelFileDescriptor.MODE_READ_ONLY)
    }

    override fun insert(uri: Uri, values: ContentValues?): Uri? = null
    override fun delete(uri: Uri, selection: String?, selectionArgs: Array<out String?>?): Int = 0
    override fun update(uri: Uri, values: ContentValues?, selection: String?, selectionArgs: Array<out String?>?): Int = 0

    private fun sourceFile(uri: Uri): File {
        val context = checkNotNull(context)
        require(uri.authority == context.packageName + ".offline-test-audio")
        val name = uri.lastPathSegment?.takeIf { it.matches(Regex("[A-Za-z0-9._-]+")) }
            ?: error("Missing test source id")
        val file = File(context.cacheDir, "offline-provider-$name").canonicalFile
        require(file.path.startsWith(context.cacheDir.canonicalPath + File.separator))
        require(file.isFile) { "Test source file is missing." }
        return file
    }
}
