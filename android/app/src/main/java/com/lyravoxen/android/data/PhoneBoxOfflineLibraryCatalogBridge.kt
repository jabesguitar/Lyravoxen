package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import java.io.File
import java.io.IOException

/**
 * Mirrors only verified OfflineLibrary snapshots into PhoneBox metadata.
 *
 * OfflineRequestStore remains the source of truth for bytes, TTL and deletion. This bridge
 * updates metadata only and never removes audio files or changes the OfflineLibrary index.
 */
class PhoneBoxOfflineLibraryCatalogBridge(context: Context) {
    private val appContext = context.applicationContext
    private val offlineRoot = File(appContext.filesDir, "offline-requests").canonicalFile
    private val catalog = PhoneBoxCatalogStore(appContext)

    @Synchronized
    @Throws(IOException::class)
    fun sync(copies: List<OfflineRequestCopy>) {
        val entries = copies.map { copy ->
            require(copy.requestId.isNotBlank()) { "Offline request id must not be blank" }
            val file = File(copy.localPath).canonicalFile
            require(file.path.startsWith(offlineRoot.path + File.separator) && file.isFile) {
                "Offline copy is outside the managed library or is unavailable"
            }
            require(file.length() == copy.sizeBytes && copy.sizeBytes > 0L) {
                "Offline copy size changed before PhoneBox catalog synchronization"
            }
            require(copy.sha256.matches(Regex("^[0-9a-fA-F]{64}$"))) {
                "Offline copy SHA-256 metadata is invalid"
            }
            PhoneBoxCatalogEntry(
                id = ID_PREFIX + copy.requestId,
                sha256 = copy.sha256,
                sizeBytes = copy.sizeBytes,
                expiresAtEpochMs = copy.expiresAt,
                pinned = false,
                ownership = PhoneBoxContentOwnership.APP_MANAGED_COPY,
                contentUri = Uri.fromFile(file).toString(),
                displayName = copy.title,
                mimeType = copy.mimeType
            )
        }
        catalog.replaceEntriesByIdPrefix(ID_PREFIX, entries)
    }

    fun snapshot(): PhoneBoxCatalogReadResult = catalog.read()

    companion object {
        const val ID_PREFIX = "offline-request:"
    }
}
