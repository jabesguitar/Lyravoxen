package com.lyravoxen.android.data

import android.webkit.MimeTypeMap
import java.io.File
import java.io.IOException
import java.security.MessageDigest
import java.util.Locale
import java.util.UUID

/**
 * Copies a PhoneBox-managed internal file into a user-authorized SAF tree.
 *
 * This is copy-only: it never deletes or mutates the internal source. The destination is first
 * written under a hidden staging name, checked against the source byte count and SHA-256, then
 * promoted by the SAF provider's rename operation.
 */
internal class PhoneBoxExternalFileExporter(
    private val catalog: PhoneBoxInternalStorageCatalog,
    private val stagingExporter: PhoneBoxSafStagingExporter,
    private val maxBytes: Long = DEFAULT_MAX_BYTES,
    private val mimeTypeForName: (String) -> String = { name ->
        val extension = name.substringAfterLast('.', "").lowercase(Locale.ROOT)
        MimeTypeMap.getSingleton().getMimeTypeFromExtension(extension)
            ?: "application/octet-stream"
    }
) {
    init {
        require(maxBytes > 0L)
    }

    fun exportManagedFile(
        sourceName: String,
        destinationTreeUri: String,
        isCancelled: () -> Boolean = { false },
        onProgress: (copiedBytes: Long, totalBytes: Long) -> Unit = { _, _ -> }
    ): PhoneBoxStagingOutcome {
        if (destinationTreeUri.isBlank()) {
            return PhoneBoxStagingOutcome.PeerRejected("DESTINATION_NOT_AUTHORIZED")
        }
        val source = catalog.resolveManagedFile(sourceName)
            ?: return PhoneBoxStagingOutcome.PeerRejected("SOURCE_NOT_MANAGED")
        val expectedBytes = source.length()
        if (expectedBytes > maxBytes) {
            return PhoneBoxStagingOutcome.PeerRejected("FILE_EXCEEDS_PHONEBOX_LITE_EXPORT_LIMIT")
        }

        if (isCancelled()) return PhoneBoxStagingOutcome.PreflightCancelled

        val expectedSha256 = try {
            sha256(source, isCancelled)
        } catch (_: ExportPreflightCancelledException) {
            return PhoneBoxStagingOutcome.PreflightCancelled
        } catch (_: Exception) {
            return PhoneBoxStagingOutcome.PeerRejected("SOURCE_UNREADABLE")
        }
        if (isCancelled()) return PhoneBoxStagingOutcome.PreflightCancelled
        val session = try {
            stagingExporter.begin(
                parentTreeUri = destinationTreeUri,
                finalName = source.name,
                transferId = UUID.randomUUID().toString(),
                mimeType = mimeTypeForName(source.name),
                expectedBytes = expectedBytes,
                expectedSha256 = expectedSha256,
                maxBytes = maxBytes
            )
        } catch (_: Exception) {
            return PhoneBoxStagingOutcome.PeerRejected("DESTINATION_UNAVAILABLE")
        }

        return try {
            source.inputStream().use { input ->
                val buffer = ByteArray(BUFFER_SIZE)
                var copied = 0L
                while (true) {
                    if (isCancelled()) return session.cancel()
                    val count = input.read(buffer)
                    if (count < 0) break
                    if (count == 0) throw IOException("PhoneBox export stream made no progress")
                    session.write(buffer, 0, count)
                    copied += count
                    onProgress(copied, expectedBytes)
                }
            }
            if (isCancelled()) session.cancel() else session.finish()
        } catch (_: Exception) {
            session.failWrite()
        }
    }

    private fun sha256(file: File, isCancelled: () -> Boolean): String {
        val digest = MessageDigest.getInstance("SHA-256")
        file.inputStream().use { input ->
            val buffer = ByteArray(BUFFER_SIZE)
            while (true) {
                if (isCancelled()) throw ExportPreflightCancelledException()
                val count = input.read(buffer)
                if (count < 0) break
                if (count == 0) throw IOException("PhoneBox hash stream made no progress")
                digest.update(buffer, 0, count)
            }
        }
        return digest.digest().joinToString("") { "%02x".format(it) }
    }

    private class ExportPreflightCancelledException : Exception()

    companion object {
        const val DEFAULT_MAX_BYTES: Long = 512L * 1024L * 1024L
        private const val BUFFER_SIZE = 32 * 1024
    }
}
