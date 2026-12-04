package com.lyravoxen.android.data

import android.content.Context
import android.security.keystore.KeyGenParameterSpec
import android.security.keystore.KeyProperties
import android.util.Base64
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import java.nio.charset.StandardCharsets
import java.security.KeyStore
import javax.crypto.Cipher
import javax.crypto.KeyGenerator
import javax.crypto.SecretKey
import javax.crypto.spec.GCMParameterSpec

/**
 * Stores the remote-control PIN encrypted with an app-scoped Android Keystore key.
 * The legacy plaintext value is removed only after the encrypted preference is committed.
 */
class RemoteControlPinVault(context: Context) {
    private val appContext = context.applicationContext
    private val preferences = appContext.getSharedPreferences(PREFERENCES_NAME, Context.MODE_PRIVATE)
    private val ioMutex = Mutex()

    suspend fun load(): String = ioMutex.withLock {
        withContext(Dispatchers.IO) {
            val encrypted = preferences.getString(ENCRYPTED_KEY, null)
            if (!encrypted.isNullOrBlank()) {
                val decrypted = runCatching { decrypt(encrypted) }.getOrNull()
                if (!decrypted.isNullOrBlank()) return@withContext decrypted
            }

            val legacy = preferences.getString(LEGACY_KEY, "").orEmpty()
            if (legacy.isNotBlank()) saveInternal(legacy)
            legacy
        }
    }

    suspend fun save(pin: String): Boolean = ioMutex.withLock {
        withContext(Dispatchers.IO) { saveInternal(pin) }
    }

    private fun saveInternal(pin: String): Boolean {
        if (pin.isBlank()) return clearInternal()
        return runCatching {
            val encrypted = encrypt(pin)
            preferences.edit()
                .putString(ENCRYPTED_KEY, encrypted)
                .remove(LEGACY_KEY)
                .commit()
        }.getOrDefault(false)
    }

    suspend fun clear(): Boolean = ioMutex.withLock { withContext(Dispatchers.IO) { clearInternal() } }

    private fun clearInternal(): Boolean = preferences.edit()
        .remove(ENCRYPTED_KEY)
        .remove(LEGACY_KEY)
        .commit()

    suspend fun hasLegacyPlaintext(): Boolean = ioMutex.withLock {
        withContext(Dispatchers.IO) { preferences.contains(LEGACY_KEY) }
    }

    private fun encrypt(plainText: String): String {
        val payload = try {
            encryptWithKey(getOrCreateKey(), plainText)
        } catch (_: Exception) {
            deleteKey()
            encryptWithKey(generateKey(), plainText)
        }
        return VERSION_PREFIX + Base64.encodeToString(payload, Base64.NO_WRAP)
    }

    private fun decrypt(encoded: String): String {
        require(encoded.startsWith(VERSION_PREFIX)) { "Unsupported encrypted PIN format." }
        val payload = Base64.decode(encoded.removePrefix(VERSION_PREFIX), Base64.NO_WRAP)
        require(payload.size > GCM_IV_BYTES) { "Encrypted PIN payload is incomplete." }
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
            ?: throw IllegalStateException("Remote control PIN key is missing.")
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
        private const val LEGACY_KEY = "pc_pin"
        private const val ENCRYPTED_KEY = "pc_pin_enc_v1"
        private const val KEY_ALIAS = "lyravoxen.remote-control.pin.v1"
        private const val ANDROID_KEYSTORE = "AndroidKeyStore"
        private const val TRANSFORMATION = "AES/GCM/NoPadding"
        private const val VERSION_PREFIX = "v1:"
        private const val GCM_IV_BYTES = 12
        private const val GCM_TAG_BITS = 128
    }
}
