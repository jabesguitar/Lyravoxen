package com.lyravoxen.android.data;

import android.content.ContentProvider;
import android.content.ContentValues;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.Bundle;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;

import java.io.FileNotFoundException;
import java.io.IOException;

/**
 * Test-only ContentProvider for the ContentResolver import contract.
 * Implemented in Java so the provider process does not need Kotlin runtime classes.
 */
public final class OfflineTestAudioProvider extends ContentProvider {
    public static final String DOCUMENT_NAME = "replacement.mp3";
    public static final String AUDIO_MIME = "audio/mpeg";
    public static final String METHOD_SET_FIXTURE = "set_test_audio_fixture";
    public static final String METHOD_CLEAR_FIXTURE = "clear_test_audio_fixture";
    public static final String KEY_FIXTURE_BYTES = "fixture_bytes";
    public static final String KEY_OK = "ok";

    private volatile byte[] fixtureBytes;

    @Override
    public boolean onCreate() {
        return true;
    }

    @Override
    public Bundle call(String method, String arg, Bundle extras) {
        if (METHOD_SET_FIXTURE.equals(method)) {
            byte[] bytes = extras == null ? null : extras.getByteArray(KEY_FIXTURE_BYTES);
            fixtureBytes = bytes;
            Bundle result = new Bundle();
            result.putBoolean(KEY_OK, bytes != null);
            return result;
        }
        if (METHOD_CLEAR_FIXTURE.equals(method)) {
            fixtureBytes = null;
            Bundle result = new Bundle();
            result.putBoolean(KEY_OK, true);
            return result;
        }
        return super.call(method, arg, extras);
    }

    @Override
    public String getType(Uri uri) {
        return DOCUMENT_NAME.equals(uri.getLastPathSegment()) && fixtureBytes != null
                ? AUDIO_MIME : null;
    }

    @Override
    public Cursor query(Uri uri, String[] projection, String selection,
                        String[] selectionArgs, String sortOrder) {
        if (!DOCUMENT_NAME.equals(uri.getLastPathSegment())) {
            throw new IllegalArgumentException("Unknown test audio document");
        }
        byte[] bytes = fixtureBytes;
        if (bytes == null) throw new IllegalStateException("Test audio fixture was not configured");
        String[] columns = projection == null
                ? new String[]{OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE}
                : projection;
        MatrixCursor cursor = new MatrixCursor(columns);
        Object[] row = new Object[columns.length];
        for (int i = 0; i < columns.length; i++) {
            if (OpenableColumns.DISPLAY_NAME.equals(columns[i])) row[i] = DOCUMENT_NAME;
            else if (OpenableColumns.SIZE.equals(columns[i])) row[i] = (long) bytes.length;
        }
        cursor.addRow(row);
        return cursor;
    }

    @Override
    public ParcelFileDescriptor openFile(Uri uri, String mode) throws FileNotFoundException {
        if (!DOCUMENT_NAME.equals(uri.getLastPathSegment()) || !"r".equals(mode)) {
            throw new IllegalArgumentException("Unsupported test audio request");
        }
        byte[] bytes = fixtureBytes;
        if (bytes == null) throw new IllegalStateException("Test audio fixture was not configured");
        ParcelFileDescriptor[] pipe;
        try {
            pipe = ParcelFileDescriptor.createPipe();
        } catch (IOException error) {
            FileNotFoundException failure = new FileNotFoundException(
                    "Unable to create test audio pipe");
            failure.initCause(error);
            throw failure;
        }
        final ParcelFileDescriptor writeEnd = pipe[1];
        Thread writer = new Thread(() -> {
            try (ParcelFileDescriptor.AutoCloseOutputStream output =
                         new ParcelFileDescriptor.AutoCloseOutputStream(writeEnd)) {
                output.write(bytes);
            } catch (IOException ignored) {
                // The consumer may close early when cancelling an import.
            }
        }, "offline-test-audio-pipe");
        writer.start();
        return pipe[0];
    }

    @Override
    public Uri insert(Uri uri, ContentValues values) {
        throw new UnsupportedOperationException("Read-only test provider");
    }

    @Override
    public int delete(Uri uri, String selection, String[] selectionArgs) {
        throw new UnsupportedOperationException("Read-only test provider");
    }

    @Override
    public int update(Uri uri, ContentValues values, String selection, String[] selectionArgs) {
        throw new UnsupportedOperationException("Read-only test provider");
    }
}
