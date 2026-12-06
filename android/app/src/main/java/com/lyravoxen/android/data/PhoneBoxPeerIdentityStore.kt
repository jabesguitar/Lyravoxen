package com.lyravoxen.android.data

import android.content.Context
import android.content.SharedPreferences

/** Stores only public peer certificates and their pins; every add/remove requires user action. */
internal class PhoneBoxPeerIdentityStore(context: Context) {
    private val preferences: SharedPreferences =
        context.applicationContext.getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE)

    fun save(bundle: PhoneBoxPeerIdentityBundle, userConfirmed: Boolean): Boolean {
        require(userConfirmed) { "Explicit confirmation is required to pair a PhoneBox peer" }
        val normalized = normalizeFingerprint(bundle.fingerprint)
        val encoded = PhoneBoxPeerIdentityBundleCodec.encode(bundle.certificateDer)
        val verified = PhoneBoxPeerIdentityBundleCodec.decode(encoded)
        require(verified.fingerprint == normalized) {
            "Peer certificate does not match the confirmed fingerprint"
        }
        val key = KEY_PREFIX + normalized
        val currentCount = preferences.all.keys.count { it.startsWith(KEY_PREFIX) }
        require(preferences.contains(key) || currentCount < MAX_PAIRED_PEERS) {
            "PhoneBox paired-peer limit reached"
        }
        return preferences.edit().putString(key, encoded).commit()
    }

    fun find(fingerprint: String): PhoneBoxPeerIdentityBundle? {
        val normalized = runCatching { normalizeFingerprint(fingerprint) }.getOrNull() ?: return null
        val encoded = preferences.getString(KEY_PREFIX + normalized, null) ?: return null
        return runCatching { PhoneBoxPeerIdentityBundleCodec.decode(encoded) }
            .getOrNull()
            ?.takeIf { it.fingerprint == normalized }
    }

    fun list(): List<PhoneBoxPeerIdentityBundle> =
        preferences.all.entries
            .filter { it.key.startsWith(KEY_PREFIX) }
            .mapNotNull { entry ->
                val expected = entry.key.removePrefix(KEY_PREFIX)
                val encoded = entry.value as? String ?: return@mapNotNull null
                runCatching { PhoneBoxPeerIdentityBundleCodec.decode(encoded) }
                    .getOrNull()
                    ?.takeIf { it.fingerprint == expected }
            }
            .sortedBy { it.fingerprint }

    fun remove(fingerprint: String, userConfirmed: Boolean): Boolean {
        require(userConfirmed) { "Explicit confirmation is required to remove a paired PhoneBox peer" }
        val normalized = normalizeFingerprint(fingerprint)
        return preferences.edit().remove(KEY_PREFIX + normalized).commit()
    }

    private fun normalizeFingerprint(value: String): String {
        val normalized = value.replace(":", "").trim().lowercase()
        require(normalized.matches(Regex("^[0-9a-f]{64}$"))) { "Invalid peer SHA-256 fingerprint" }
        return normalized
    }

    companion object {
        private const val PREFERENCES_NAME = "phonebox_paired_peers_v1"
        private const val KEY_PREFIX = "peer:"
        private const val MAX_PAIRED_PEERS = 32
    }
}
