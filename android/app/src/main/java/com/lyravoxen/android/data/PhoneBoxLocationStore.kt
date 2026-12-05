package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent
import android.net.Uri
import android.provider.DocumentsContract

enum class PhoneBoxLocationStatus {
    INTERNAL_ONLY,
    PROVIDER_AVAILABLE,
    READ_ONLY,
    PERMISSION_REVOKED,
    TEMPORARILY_UNAVAILABLE
}

data class PhoneBoxLocationSnapshot(
    val status: PhoneBoxLocationStatus,
    val canRead: Boolean,
    val canWrite: Boolean
)

/** Persists only a user-selected SAF tree URI and its persisted grants. */
class PhoneBoxLocationStore(context: Context) {
    private val appContext = context.applicationContext
    private val resolver = appContext.contentResolver
    private val preferences = appContext.getSharedPreferences("phonebox_locations", Context.MODE_PRIVATE)

    fun persistTree(uri: Uri): PhoneBoxLocationSnapshot {
        val readFlag = Intent.FLAG_GRANT_READ_URI_PERMISSION
        val writeFlag = Intent.FLAG_GRANT_WRITE_URI_PERMISSION
        runCatching { resolver.takePersistableUriPermission(uri, readFlag or writeFlag) }
        if (resolver.persistedUriPermissions.none { it.uri == uri && it.isReadPermission }) {
            runCatching { resolver.takePersistableUriPermission(uri, readFlag) }
        }
        val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri }
        if (grant?.isReadPermission != true) {
            return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        }
        preferences.edit().putString(KEY_TREE_URI, uri.toString()).apply()
        return current()
    }

    fun current(): PhoneBoxLocationSnapshot {
        val raw = preferences.getString(KEY_TREE_URI, null)
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.INTERNAL_ONLY, true, true)
        val uri = runCatching { Uri.parse(raw) }.getOrNull()
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri }
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        val status = PhoneBoxLocationPolicy.resolve(
            hasStoredUri = true,
            hasReadGrant = grant.isReadPermission,
            hasWriteGrant = grant.isWritePermission
        )
        return PhoneBoxLocationSnapshot(status, grant.isReadPermission, grant.isWritePermission)
    }


    /**
     * Performs a foreground, read-only provider probe. A missing provider is distinguished from
     * a revoked persisted grant so reconnection can recover without asking the user to reselect.
     */
    fun probe(): PhoneBoxLocationSnapshot {
        val raw = preferences.getString(KEY_TREE_URI, null)
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.INTERNAL_ONLY, true, true)
        val uri = runCatching { Uri.parse(raw) }.getOrNull()
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri }
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        if (!grant.isReadPermission) {
            return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        }
        val providerAvailable = runCatching {
            val documentId = DocumentsContract.getTreeDocumentId(uri)
            val documentUri = DocumentsContract.buildDocumentUriUsingTree(uri, documentId)
            resolver.query(
                documentUri,
                arrayOf(DocumentsContract.Document.COLUMN_DOCUMENT_ID),
                null,
                null,
                null
            )?.use { it.moveToFirst() } == true
        }.getOrDefault(false)
        val status = PhoneBoxLocationPolicy.resolve(
            hasStoredUri = true,
            hasReadGrant = grant.isReadPermission,
            hasWriteGrant = grant.isWritePermission,
            providerAvailable = providerAvailable
        )
        return PhoneBoxLocationSnapshot(status, grant.isReadPermission, grant.isWritePermission)
    }

    fun selectedTreeUri(): Uri? = preferences.getString(KEY_TREE_URI, null)?.let { raw ->
        runCatching { Uri.parse(raw) }.getOrNull()
    }

    fun clear() {
        val raw = preferences.getString(KEY_TREE_URI, null)
        val uri = raw?.let { runCatching { Uri.parse(it) }.getOrNull() }
        if (uri != null) {
            val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri }
            val flags = (if (grant?.isReadPermission == true) Intent.FLAG_GRANT_READ_URI_PERMISSION else 0) or
                (if (grant?.isWritePermission == true) Intent.FLAG_GRANT_WRITE_URI_PERMISSION else 0)
            if (flags != 0) runCatching { resolver.releasePersistableUriPermission(uri, flags) }
        }
        preferences.edit().remove(KEY_TREE_URI).apply()
    }

    private companion object {
        const val KEY_TREE_URI = "selected_tree_uri"
    }
}
