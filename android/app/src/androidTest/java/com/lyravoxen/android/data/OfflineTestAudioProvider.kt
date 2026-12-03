package com.lyravoxen.android.data

import android.content.Context
import android.database.Cursor
import android.database.MatrixCursor
import android.graphics.Point
import android.net.Uri
import android.os.Bundle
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

    override fun queryRoots(): Cursor {
        val columns = arrayOf(
            DocumentsContract.Root.COLUMN_ROOT_ID,
            DocumentsContract.Root.COLUMN_DOCUMENT_ID,
            DocumentsContract.Root.COLUMN_TITLE,
            DocumentsContract.Root.COLUMN_FLAGS,
            DocumentsContract.Root.COLUMN_MIME_TYPES
        )
        return MatrixCursor(columns).apply {
            addRow(arrayOf<Any?>("offline-test", ROOT_DOCUMENT_ID, "Offline test audio",
                DocumentsContract.Root.FLAG_LOCAL_ONLY or DocumentsContract.Root.FLAG_SUPPORTS_IS_CHILD,
                "audio/*"))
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
        val requested = projection ?: DEFAULT_DOCUMENT_PROJECTION
        val columns = if (OpenableColumns.DISPLAY_NAME in requested) requested else requested + OpenableColumns.DISPLAY_NAME
        val row: Array<Any?> = columns.map { column ->
            when (column) {
                Document.COLUMN_DOCUMENT_ID -> AUDIO_DOCUMENT_ID
                Document.COLUMN_DISPLAY_NAME, OpenableColumns.DISPLAY_NAME -> "replacement.mp3"
                Document.COLUMN_MIME_TYPE -> "audio/mpeg"
                Document.COLUMN_FLAGS -> Document.FLAG_SUPPORTS_THUMBNAIL
                Document.COLUMN_SIZE, OpenableColumns.SIZE -> file.length()
                Document.COLUMN_LAST_MODIFIED -> file.lastModified()
                else -> null
            }
        }.toTypedArray()
        return MatrixCursor(columns).apply { addRow(row) }
    }

    private fun sourceFile(): File {
        val ctx: Context = checkNotNull(context)
        val file = File(ctx.cacheDir, "offline-provider-replacement.mp3").canonicalFile
        require(file.path.startsWith(ctx.cacheDir.canonicalPath + File.separator))
        require(file.isFile) { "Test source file is missing." }
        return file
    }

    companion object {
        private const val ROOT_DOCUMENT_ID = "offline-test-root"
        private const val AUDIO_DOCUMENT_ID = "offline-test-audio"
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
