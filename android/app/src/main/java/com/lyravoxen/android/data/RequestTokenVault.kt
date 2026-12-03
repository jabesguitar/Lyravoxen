package com.lyravoxen.android.data

import android.content.Context
import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import android.util.Base64
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import java.nio.charset.StandardCharsets
import java.security.KeyStore
import javax.crypto.Cipher
import javax.crypto.KeyGenerator
import javax.crypto.SecretKey
import javax.crypto.spec.GCMParameterSpec

/**
 * Encrypts the Requests ADMIN_TOKEN with a non-exportable AES key held by Android Keystore.
 * A one-time migration reads the former plaintext preference and removes it only after the
 * encrypted value has been durably committed.
 */
class RequestTokenVault(context: Context) {
    private val appContext = context.applicationContext
    private val preferences = appContext.getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE)

    suspend fun load(): String = withContext(Dispatchers.IO) {
        val encrypted = preferences.getString(ENCRYPTED_KEY, null)
        if (!encrypted.isNullOrBlank()) {
            val decrypted = runCatching { decrypt(encrypted) }.getOrNull()
            if (!decrypted.isNullOrBlank()) return@withContext decrypted
        }

        val legacy = preferences.getString(LEGACY_KEY, "").orEmpty()
        if (legacy.isNotBlank()) saveInternal(legacy)
        legacy
    }

    /** Returns false without deleting the previous token if encryption or disk commit fails. */
    suspend fun save(token: String): Boolean = withContext(Dispatchers.IO) {
        saveInternal(token)
    }

    private fun saveInternal(token: String): Boolean {
        if (token.isBlank()) return clearInternal()
        return runCatching {
            val encrypted = encrypt(token)
            preferences.edit()
                .putString(ENCRYPTED_KEY, encrypted)
                .remove(LEGACY_KEY)
                .commit()
        }.getOrDefault(false)
    }

    suspend fun clear(): Boolean = withContext(Dispatchers.IO) { clearInternal() }

    private fun clearInternal(): Boolean = preferences.edit()
        .remove(ENCRYPTED_KEY)
        .remove(LEGACY_KEY)
        .commit()

    /** True only when a legacy plaintext value remains because migration could not commit. */
    suspend fun hasLegacyPlaintext(): Boolean = withContext(Dispatchers.IO) { preferences.contains(LEGACY_KEY) }

    private fun encrypt(plainText: String): String {
        val payload = try {
            encryptWithKey(getOrCreateKey(), plainText)
        } catch (_: Exception) {
            // Recover from an invalidated or unusable key. A legacy token is retained until
            // the replacement ciphertext has been committed successfully.
            deleteKey()
            encryptWithKey(generateKey(), plainText)
        }
        return VERSION_PREFIX + Base64.encodeToString(payload, Base64.NO_WRAP)
    }

    private fun decrypt(encoded: String): String {
        require(encoded.startsWith(VERSION_PREFIX)) { "Unsupported encrypted token format." }
        val payload = Base64.decode(encoded.removePrefix(VERSION_PREFIX), Base64.NO_WRAP)
        require(payload.size > GCM_IV_BYTES) { "Encrypted token payload is incomplete." }
        val iv = payload.copyOfRange(0, GCM_IV_BYTES)
        val ciphertext = payload.copyOfRange(GCM_IV_BYTES, payload.size)
        val cipher = Cipher.getInstance(TRANSFORMATION)
        cipher.init(Cipher.DECRYPT_MODE, getExistingKey(), GCMParameterSpec(GCM_TAG_BITS, iv))
        cipher.updateAAD(aad())
        return String(cipher.doFinal(ciphertext), StandardCharsets.UTF_8)
    }

    private fun encryptWithKey(key: SecretKey, plainText: String): ByteArray {
        val cipher = Cipher.getInstance(TRANSFORMATION)
        cipher.init(Cipher.ENCRYPT_MODE, key)
        cipher.updateAAD(aad())
        val ciphertext = cipher.doFinal(plainText.toByteArray(StandardCharsets.UTF_8))
        val iv = cipher.iv
        require(iv.size == GCM_IV_BYTES) { "Unexpected AES/GCM IV size." }
        return iv + ciphertext
    }

    private fun getOrCreateKey(): SecretKey = runCatching { getExistingKey() }
        .getOrElse { generateKey() }

    private fun getExistingKey(): SecretKey {
        val keyStore = KeyStore.getInstance(ANDROID_KEYSTORE).apply { load(null) }
        return keyStore.getKey(KEY_ALIAS, null) as? SecretKey
            ?: throw IllegalStateException("Request token key is missing.")
    }

    private fun generateKey(): SecretKey {
        val generator = KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES, ANDROID_KEYSTORE)
        generator.init(
            KeyGenParameterSpec.Builder(
                KEY_ALIAS,
                KeyProperties.PURPOSE_ENCRYPT or KeyProperties.PURPOSE_DECRYPT
            )
                .setBlockModes(KeyProperties.BLOCK_MODE_GCM)
                .setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE)
                .setRandomizedEncryptionRequired(true)
                .build()
        )
        return generator.generateKey()
    }

    private fun deleteKey() {
        runCatching {
            KeyStore.getInstance(ANDROID_KEYSTORE).apply { load(null) }.deleteEntry(KEY_ALIAS)
        }
    }

    private fun aad(): ByteArray =
        (appContext.packageName + ":" + ENCRYPTED_KEY).toByteArray(StandardCharsets.UTF_8)

    companion object {
        private const val PREFERENCES_NAME = "lyravoxen_settings"
        private const val LEGACY_KEY = "requests_token"
        private const val ENCRYPTED_KEY = "requests_token_enc_v1"
        private const val KEY_ALIAS = "lyravoxen.requests.admin-token.v1"
        private const val ANDROID_KEYSTORE = "AndroidKeyStore"
        private const val TRANSFORMATION = "AES/GCM/NoPadding"
        private const val VERSION_PREFIX = "v1:"
        private const val GCM_IV_BYTES = 12
        private const val GCM_TAG_BITS = 128
    }
}
