package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent
import android.net.Uri
import android.provider.DocumentsContract

enum class PhoneBoxLocationStatus {
    INTERNAL_ONLY,
    PROVIDER_AVAILABLE,
    READ_ONLY,
    PERMISSION_REVOKED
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
        if (!DocumentsContract.isTreeUri(uri)) {
            return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        }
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

    /** Returns only a persisted, readable tree; writes require the user-granted write flag too. */
    fun selectedTreeUri(requireWrite: Boolean = true): Uri? {
        val raw = preferences.getString(KEY_TREE_URI, null) ?: return null
        val uri = runCatching { Uri.parse(raw) }.getOrNull() ?: return null
        if (!DocumentsContract.isTreeUri(uri)) return null
        val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri } ?: return null
        if (!grant.isReadPermission || (requireWrite && !grant.isWritePermission)) return null
        return uri
    }

    fun selectedTreeUriString(requireWrite: Boolean = true): String? =
        selectedTreeUri(requireWrite)?.toString()

    fun current(): PhoneBoxLocationSnapshot {
        val raw = preferences.getString(KEY_TREE_URI, null)
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.INTERNAL_ONLY, true, true)
        val uri = runCatching { Uri.parse(raw) }.getOrNull()
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        if (!DocumentsContract.isTreeUri(uri)) {
            return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        }
        val grant = resolver.persistedUriPermissions.firstOrNull { it.uri == uri }
            ?: return PhoneBoxLocationSnapshot(PhoneBoxLocationStatus.PERMISSION_REVOKED, false, false)
        val status = PhoneBoxLocationPolicy.resolve(
            hasStoredUri = true,
            hasReadGrant = grant.isReadPermission,
            hasWriteGrant = grant.isWritePermission
        )
        return PhoneBoxLocationSnapshot(status, grant.isReadPermission, grant.isWritePermission)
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
