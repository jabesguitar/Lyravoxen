package com.lyravoxen.android.data

import android.content.Context
import android.database.Cursor
import android.database.MatrixCursor
import android.net.Uri
import android.os.CancellationSignal
import android.os.ParcelFileDescriptor
import android.provider.DocumentsContract
import android.provider.DocumentsProvider
import android.provider.OpenableColumns
import android.provider.DocumentsContract.Document
import java.io.File

/**
 * Test-only SAF provider. It exposes a real document row and an audio stream
 * without changing production import validation or production manifest entries.
 */
class OfflineTestAudioProvider : DocumentsProvider() {
    override fun onCreate(): Boolean = true

    override fun queryRoots(projection: Array<out String>?): Cursor {
        val defaults = arrayOf(
            DocumentsContract.Root.COLUMN_ROOT_ID,
            DocumentsContract.Root.COLUMN_DOCUMENT_ID,
            DocumentsContract.Root.COLUMN_TITLE,
            DocumentsContract.Root.COLUMN_FLAGS,
            DocumentsContract.Root.COLUMN_MIME_TYPES
        )
        val columns = projection ?: defaults
        val values = mapOf<String, Any?>(
            DocumentsContract.Root.COLUMN_ROOT_ID to ROOT_ID,
            DocumentsContract.Root.COLUMN_DOCUMENT_ID to ROOT_DOCUMENT_ID,
            DocumentsContract.Root.COLUMN_TITLE to "Offline test audio",
            DocumentsContract.Root.COLUMN_FLAGS to (
                DocumentsContract.Root.FLAG_LOCAL_ONLY or
                    DocumentsContract.Root.FLAG_SUPPORTS_IS_CHILD
                ),
            DocumentsContract.Root.COLUMN_MIME_TYPES to "audio/*"
        )
        return MatrixCursor(columns).apply {
            addRow(columns.map { values[it] }.toTypedArray())
        }
    }

    override fun queryDocument(documentId: String, projection: Array<out String>?): Cursor {
        require(documentId == AUDIO_DOCUMENT_ID)
        return documentCursor(projection)
    }

    override fun queryChildDocuments(
        parentDocumentId: String,
        projection: Array<out String>?,
        sortOrder: String?
    ): Cursor {
        require(parentDocumentId == ROOT_DOCUMENT_ID)
        return documentCursor(projection)
    }

    override fun openDocument(documentId: String, mode: String, signal: CancellationSignal?): ParcelFileDescriptor {
        require(documentId == AUDIO_DOCUMENT_ID && mode == "r")
        return ParcelFileDescriptor.open(sourceFile(), ParcelFileDescriptor.MODE_READ_ONLY)
    }

    override fun isChildDocument(parentDocumentId: String, documentId: String): Boolean =
        parentDocumentId == ROOT_DOCUMENT_ID && documentId == AUDIO_DOCUMENT_ID

    private fun documentCursor(projection: Array<out String>?): Cursor {
        val file = sourceFile()
        val columns = projection ?: DEFAULT_DOCUMENT_PROJECTION
        val values = mapOf<String, Any?>(
            Document.COLUMN_DOCUMENT_ID to AUDIO_DOCUMENT_ID,
            Document.COLUMN_DISPLAY_NAME to "replacement.mp3",
            OpenableColumns.DISPLAY_NAME to "replacement.mp3",
            Document.COLUMN_MIME_TYPE to "audio/mpeg",
            Document.COLUMN_FLAGS to Document.FLAG_SUPPORTS_THUMBNAIL,
            Document.COLUMN_SIZE to file.length(),
            OpenableColumns.SIZE to file.length(),
            Document.COLUMN_LAST_MODIFIED to file.lastModified()
        )
        return MatrixCursor(columns).apply {
            addRow(columns.map { values[it] }.toTypedArray())
        }
    }

    private fun sourceFile(): File {
        val ctx: Context = checkNotNull(context)
        val file = File(ctx.cacheDir, SOURCE_FILE_NAME).canonicalFile
        require(file.path.startsWith(ctx.cacheDir.canonicalPath + File.separator))
        require(file.isFile) { "Test source file is missing." }
        return file
    }

    companion object {
        private const val ROOT_ID = "offline-test"
        private const val ROOT_DOCUMENT_ID = "offline-test-root"
        private const val AUDIO_DOCUMENT_ID = "offline-test-audio"
        private const val SOURCE_FILE_NAME = "offline-provider-replacement.mp3"

        private val DEFAULT_DOCUMENT_PROJECTION = arrayOf(
            Document.COLUMN_DOCUMENT_ID,
            Document.COLUMN_DISPLAY_NAME,
            Document.COLUMN_MIME_TYPE,
            Document.COLUMN_FLAGS,
            Document.COLUMN_SIZE,
            Document.COLUMN_LAST_MODIFIED
        )
    }
}
