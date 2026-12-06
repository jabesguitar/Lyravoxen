package com.lyravoxen.android.data

import java.io.Closeable
import java.io.File
import java.io.FileOutputStream
import java.io.IOException
import java.io.InputStream
import java.nio.charset.StandardCharsets
import java.security.MessageDigest
import java.util.UUID
import java.util.concurrent.CancellationException

/** App-private immutable-by-contract copy prepared for a later bounded PhoneBox send. */
internal class PhoneBoxPreparedSource internal constructor(
    val file: File,
    val displayName: String,
    val mimeType: String,
    val expectedBytes: Long,
    val expectedSha256: String
) : Closeable {
    override fun close() {
        if (file.exists() && !file.delete()) {
            throw IOException("Could not remove temporary PhoneBox source copy")
        }
    }
}

/**
 * Copies a user-selected SAF stream into an app-private temporary file before network access.
 * The original provider document is never renamed, deleted or modified. Partial cache files are
 * removed on failure/cancellation; a prepared copy is deleted when the caller closes it.
 */
internal class PhoneBoxTransferSourceStager(
    private val cacheDirectory: File,
    private val bufferSize: Int = 32 * 1024
) {
    init {
        require(bufferSize in 1..256 * 1024)
    }

    fun stage(
        input: InputStream,
        displayName: String,
        mimeType: String,
        maxBytes: Long,
        isCancelled: () -> Boolean = { false },
        onProgress: (copiedBytes: Long) -> Unit = {}
    ): PhoneBoxPreparedSource {
        var partialFile: File? = null
        var preparedFile: File? = null
        try {
            require(maxBytes >= 0L) { "Maximum source size cannot be negative" }
            require(
                displayName.toByteArray(StandardCharsets.UTF_8).size in 1..255 &&
                    PhoneBoxTransferIntegrityVerifier.stagingName(displayName, "source") != null
            ) { "Unsafe PhoneBox source filename" }
            require(
                mimeType.toByteArray(StandardCharsets.UTF_8).size in 1..127 &&
                    mimeType.isNotBlank() && mimeType.none { it.isISOControl() }
            ) { "Invalid PhoneBox source MIME type" }
            if (!cacheDirectory.exists() && !cacheDirectory.mkdirs()) {
                throw IOException("PhoneBox private cache directory is unavailable")
            }
            if (!cacheDirectory.isDirectory) {
                throw IOException("PhoneBox cache path is not a directory")
            }

            val partial = File.createTempFile("pbox-source-", ".part", cacheDirectory)
            partialFile = partial
            val prepared = File(cacheDirectory, "pbox-source-${UUID.randomUUID()}.ready")
            preparedFile = prepared
            val digest = MessageDigest.getInstance("SHA-256")
            val buffer = ByteArray(bufferSize)
            var copied = 0L
            input.use { source ->
                FileOutputStream(partial).use { output ->
                    while (true) {
                        if (isCancelled()) throw CancellationException("PhoneBox source staging cancelled")
                        val count = source.read(buffer)
                        if (count < 0) break
                        if (count == 0) throw IOException("PhoneBox source stream made no progress")
                        if (count.toLong() > maxBytes - copied) {
                            throw IOException("PhoneBox source exceeds configured transfer limit")
                        }
                        output.write(buffer, 0, count)
                        digest.update(buffer, 0, count)
                        copied += count
                        onProgress(copied)
                    }
                    output.flush()
                    output.fd.sync()
                }
            }
            if (!partial.renameTo(prepared)) {
                throw IOException("Could not finalize the private PhoneBox source copy")
            }
            val sha256 = digest.digest().joinToString("") { "%02x".format(it.toInt() and 0xff) }
            return PhoneBoxPreparedSource(prepared, displayName, mimeType, copied, sha256)
        } catch (error: Exception) {
            runCatching { input.close() }
            runCatching { partialFile?.delete() }
            runCatching { preparedFile?.delete() }
            throw error
        }
    }
}
