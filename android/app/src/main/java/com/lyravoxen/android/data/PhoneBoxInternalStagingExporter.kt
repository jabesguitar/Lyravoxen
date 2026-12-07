package com.lyravoxen.android.data

import java.io.File
import java.io.FileOutputStream
import java.io.OutputStream
import java.net.URI
import java.util.Collections

/** PhoneBox Lite private-storage budget: keep at least 512 MiB free and cap imports at 512 MiB. */
internal object PhoneBoxInternalStorageQuotaPolicy {
    const val MIB: Long = 1024L * 1024L
    private const val MINIMUM_RESERVE_BYTES = 512L * MIB
    const val MAX_LITE_IMPORT_BYTES = 512L * MIB

    fun recommendedBytes(totalBytes: Long, availableBytes: Long): Long {
        require(totalBytes >= 0L)
        require(availableBytes >= 0L && availableBytes <= totalBytes)
        val reserve = maxOf(MINIMUM_RESERVE_BYTES, totalBytes / 8L)
        val volumeCap = totalBytes / 5L
        val aboveReserve = (availableBytes - reserve).coerceAtLeast(0L)
        return minOf(volumeCap, aboveReserve, MAX_LITE_IMPORT_BYTES)
    }
}

/**
 * File-backed implementation scoped to one app-private directory. URI parsing is accepted only
 * for files directly inside the canonical root; traversal, sibling paths and symlink escapes fail.
 */
internal class PhoneBoxInternalDocumentProvider(
    rootDirectory: File
) : PhoneBoxDocumentProvider {
    private val root: File = rootDirectory.canonicalFile
    private val createdStagingUris = Collections.synchronizedSet(mutableSetOf<String>())
    private val openedStagingUris = Collections.synchronizedSet(mutableSetOf<String>())

    init {
        if (!root.exists() && !root.mkdirs()) {
            throw IllegalStateException("PhoneBox internal directory could not be created")
        }
        require(root.isDirectory) { "PhoneBox internal path is not a directory" }
    }

    override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String? {
        if (parentTreeUri != PhoneBoxTransferDestination.INTERNAL_URI) return null
        if (!validName(displayName) || !validMimeType(mimeType)) return null
        return PhoneBoxInternalStagingLeaseRegistry.withLock {
            val file = safeChild(displayName) ?: return@withLock null
            if (file.exists() || !file.createNewFile()) return@withLock null
            val uri = file.toURI().toString()
            createdStagingUris.add(uri)
            PhoneBoxInternalStagingLeaseRegistry.registerLocked(uri)
            uri
        }
    }

    override fun openOutputStream(documentUri: String): OutputStream? {
        if (documentUri !in createdStagingUris || !openedStagingUris.add(documentUri)) return null
        val file = resolve(documentUri) ?: run {
            openedStagingUris.remove(documentUri)
            return null
        }
        if (!file.isFile || file.length() != 0L) {
            openedStagingUris.remove(documentUri)
            return null
        }
        return runCatching { FileOutputStream(file, false) }
            .getOrElse {
                openedStagingUris.remove(documentUri)
                null
            }
    }

    override fun deleteDocument(documentUri: String): Boolean =
        PhoneBoxInternalStagingLeaseRegistry.withLock {
            if (documentUri !in createdStagingUris) return@withLock false
            val file = resolve(documentUri)
            val deleted = file != null && file.isFile &&
                file.name.endsWith(".partial", ignoreCase = true) && file.delete()
            if (deleted) {
                createdStagingUris.remove(documentUri)
                openedStagingUris.remove(documentUri)
            }
            // Release the lease after the owning session ends. If deletion failed, a later
            // idle sweep may retry, but it still applies canonical-path and symlink checks.
            PhoneBoxInternalStagingLeaseRegistry.releaseLocked(documentUri)
            deleted
        }

    override fun renameDocument(documentUri: String, newDisplayName: String): String? =
        PhoneBoxInternalStagingLeaseRegistry.withLock {
            if (!validName(newDisplayName)) return@withLock null
            if (documentUri !in createdStagingUris || documentUri !in openedStagingUris) return@withLock null
            val source = resolve(documentUri) ?: return@withLock null
            val target = safeChild(newDisplayName) ?: return@withLock null
            if (!source.isFile || target.exists()) return@withLock null
            if (!source.renameTo(target)) return@withLock null
            createdStagingUris.remove(documentUri)
            openedStagingUris.remove(documentUri)
            PhoneBoxInternalStagingLeaseRegistry.releaseLocked(documentUri)
            target.toURI().toString()
        }

    private fun resolve(documentUri: String): File? {
        val parsed = runCatching { URI(documentUri) }.getOrNull() ?: return null
        if (parsed.scheme != "file") return null
        val lexical = runCatching { File(parsed).absoluteFile }.getOrNull() ?: return null
        val file = runCatching { lexical.canonicalFile }.getOrNull() ?: return null
        // Reject symlink replacement, even when its target remains inside the private root.
        if (file != lexical) return null
        return file.takeIf { it.parentFile == root }
    }

    private fun safeChild(name: String): File? {
        if (!validName(name)) return null
        val lexical = File(root, name).absoluteFile
        val candidate = runCatching { lexical.canonicalFile }.getOrNull() ?: return null
        if (candidate != lexical) return null
        return candidate.takeIf { it.parentFile == root }
    }

    private fun validName(name: String): Boolean =
        name.isNotBlank() && name != "." && name != ".." &&
            name.toByteArray(Charsets.UTF_8).size <= 255 &&
            name.none { it.isISOControl() || it == '/' || it == '\\' }

    private fun validMimeType(mimeType: String): Boolean =
        mimeType.isNotBlank() && mimeType.toByteArray(Charsets.UTF_8).size <= 127 &&
            mimeType.none { it.isISOControl() }
}

/** Authorized PhoneBox Lite destination. It never writes outside the app-private root. */
internal class PhoneBoxInternalStagingExporter(
    private val rootDirectory: File,
    private val provider: PhoneBoxDocumentProvider = PhoneBoxInternalDocumentProvider(rootDirectory),
    private val quotaBytesProvider: (File) -> Long = { root ->
        PhoneBoxInternalStorageQuotaPolicy.recommendedBytes(root.totalSpace, root.usableSpace)
    }
) : PhoneBoxTransferStagingExporter {

    override fun beginAuthorized(grant: PhoneBoxTransferGrant): PhoneBoxStagingSession {
        val request = grant.request
        require(request.destinationTreeUri == PhoneBoxTransferDestination.INTERNAL_URI) {
            "PhoneBox internal destination marker is required"
        }
        require(request.expectedBytes >= 0L && request.maxBytes >= 0L) { "Transfer sizes cannot be negative" }
        require(request.expectedBytes <= request.maxBytes) { "Transfer exceeds request limit" }
        val quota = quotaBytesProvider(rootDirectory)
        require(quota >= 0L && request.expectedBytes <= quota) {
            "PhoneBox internal quota does not allow this transfer"
        }
        // Validate the declared size/hash before creating any staging artifact.
        val verifier = PhoneBoxTransferIntegrityVerifier(
            request.expectedBytes,
            request.expectedSha256,
            minOf(request.maxBytes, quota)
        )
        val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName(request.finalName, request.transferId)
            ?: throw IllegalArgumentException("Unsafe PhoneBox internal filename")
        val stagingUri = provider.createDocument(
            PhoneBoxTransferDestination.INTERNAL_URI,
            request.mimeType,
            stagingName
        ) ?: throw IllegalStateException("PhoneBox internal staging file could not be created")
        val output = provider.openOutputStream(stagingUri) ?: run {
            provider.deleteDocument(stagingUri)
            throw IllegalStateException("PhoneBox internal staging file could not be opened")
        }
        return PhoneBoxStagingSession(
            provider, stagingUri, request.finalName, output, verifier, cleanupOnAbort = true
        )
    }
}
