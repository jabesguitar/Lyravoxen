package com.lyravoxen.android.data

import android.content.ContentProvider
import android.content.ContentValues
import android.database.Cursor
import android.database.MatrixCursor
import android.net.Uri
import android.os.Bundle
import android.os.ParcelFileDescriptor
import android.provider.OpenableColumns

/**
 * Test-only ContentProvider for the ContentResolver contract used after a document is selected.
 * The fixture is transferred over Binder and streamed through a pipe; no cross-package cache
 * directory or privileged DocumentsProvider permission is required.
 */
class OfflineTestAudioProvider : ContentProvider() {
    @Volatile
    private var fixtureBytes: ByteArray? = null

    override fun onCreate(): Boolean = true

    override fun call(method: String, arg: String?, extras: Bundle?): Bundle? =
        when (method) {
            METHOD_SET_FIXTURE -> {
                fixtureBytes = extras?.getByteArray(KEY_FIXTURE_BYTES)
                Bundle().apply { putBoolean(KEY_OK, fixtureBytes != null) }
            }
            METHOD_CLEAR_FIXTURE -> {
                fixtureBytes = null
                Bundle().apply { putBoolean(KEY_OK, true) }
            }
            else -> super.call(method, arg, extras)
        }

    override fun getType(uri: Uri): String? =
        if (uri.lastPathSegment == DOCUMENT_NAME && fixtureBytes != null) AUDIO_MIME else null

    override fun query(
        uri: Uri,
        projection: Array<out String>?,
        selection: String?,
        selectionArgs: Array<out String>?,
        sortOrder: String?
    ): Cursor {
        require(uri.lastPathSegment == DOCUMENT_NAME)
        val size = checkNotNull(fixtureBytes) { "Test audio fixture was not configured." }.size.toLong()
        val columns = projection ?: DEFAULT_PROJECTION
        val values = mapOf<String, Any?>(
            OpenableColumns.DISPLAY_NAME to DOCUMENT_NAME,
            OpenableColumns.SIZE to size
        )
        return MatrixCursor(columns).apply {
            addRow(columns.map { values[it] }.toTypedArray())
        }
    }

    override fun openFile(uri: Uri, mode: String): ParcelFileDescriptor {
        require(uri.lastPathSegment == DOCUMENT_NAME && mode == "r")
        val bytes = checkNotNull(fixtureBytes) { "Test audio fixture was not configured." }
        val (readEnd, writeEnd) = ParcelFileDescriptor.createPipe()
        Thread({
            ParcelFileDescriptor.AutoCloseOutputStream(writeEnd).use { output ->
                output.write(bytes)
            }
        }, "offline-test-audio-pipe").start()
        return readEnd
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

    companion object {
        const val DOCUMENT_NAME = "replacement.mp3"
        const val AUDIO_MIME = "audio/mpeg"
        const val METHOD_SET_FIXTURE = "set_test_audio_fixture"
        const val METHOD_CLEAR_FIXTURE = "clear_test_audio_fixture"
        const val KEY_FIXTURE_BYTES = "fixture_bytes"
        const val KEY_OK = "ok"
        private val DEFAULT_PROJECTION = arrayOf(OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE)
    }
}
