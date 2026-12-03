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
 * Test-only content provider for exercising the same ContentResolver metadata and stream
 * contract used after a user selects a document through Android's system file picker.
 *
 * This deliberately is not a DocumentsProvider: DocumentsProvider must be protected by the
 * system-only MANAGE_DOCUMENTS permission and is not directly callable by ordinary test apps.
 */
class OfflineTestAudioProvider : ContentProvider() {
    override fun onCreate(): Boolean = true

    override fun getType(uri: Uri): String? =
        if (uri.lastPathSegment == DOCUMENT_NAME) AUDIO_MIME else null

    override fun query(
        uri: Uri,
        projection: Array<out String>?,
        selection: String?,
        selectionArgs: Array<out String>?,
        sortOrder: String?
    ): Cursor {
        require(uri.lastPathSegment == DOCUMENT_NAME)
        val file = sourceFile()
        val columns = projection ?: DEFAULT_PROJECTION
        val values = mapOf<String, Any?>(
            OpenableColumns.DISPLAY_NAME to DOCUMENT_NAME,
            OpenableColumns.SIZE to file.length()
        )
        return MatrixCursor(columns).apply {
            addRow(columns.map { values[it] }.toTypedArray())
        }
    }

    override fun openFile(uri: Uri, mode: String): ParcelFileDescriptor {
        require(uri.lastPathSegment == DOCUMENT_NAME && mode == "r")
        return ParcelFileDescriptor.open(sourceFile(), ParcelFileDescriptor.MODE_READ_ONLY)
    }

    override fun insert(uri: Uri, values: ContentValues?): Uri? =
        throw UnsupportedOperationException("Read-only test provider")

    override fun delete(uri: Uri, selection: String?, selectionArgs: Array<out String>?): Int =
        throw UnsupportedOperationException("Read-only test provider")

    override fun update(
        uri: Uri,
        values: ContentValues?,
        selection: String?,
        selectionArgs: Array<out String>?
    ): Int = throw UnsupportedOperationException("Read-only test provider")

    private fun sourceFile(): File {
        val cache = checkNotNull(context).cacheDir.canonicalFile
        val file = File(cache, SOURCE_FILE_NAME).canonicalFile
        require(file.path.startsWith(cache.path + File.separator))
        require(file.isFile) { "Test source file is missing." }
        return file
    }

    companion object {
        const val DOCUMENT_NAME = "replacement.mp3"
        const val AUDIO_MIME = "audio/mpeg"
        private const val SOURCE_FILE_NAME = "offline-provider-replacement.mp3"
        private val DEFAULT_PROJECTION = arrayOf(OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE)
    }
}
