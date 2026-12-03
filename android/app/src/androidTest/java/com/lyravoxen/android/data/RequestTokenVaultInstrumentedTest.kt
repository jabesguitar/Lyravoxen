package com.lyravoxen.android.data

import android.content.Context
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class RequestTokenVaultInstrumentedTest {
    private lateinit var preferences: android.content.SharedPreferences
    private lateinit var vault: RequestTokenVault

    @Before
    fun setUp() {
        val context: Context = InstrumentationRegistry.getInstrumentation().targetContext
        preferences = context.getSharedPreferences("lyravoxen_settings", Context.MODE_PRIVATE)
        preferences.edit().remove(LEGACY_KEY).remove(ENCRYPTED_KEY).commit()
        vault = RequestTokenVault(context)
    }

    @After
    fun tearDown() {
        preferences.edit().remove(LEGACY_KEY).remove(ENCRYPTED_KEY).commit()
    }

    @Test
    fun saveRoundTripsWithoutPersistingPlaintext() = runBlocking {
        val token = "ADMIN_TOKEN_Test_Only_123456789"

        assertTrue(vault.save(token))
        val encrypted = preferences.getString(ENCRYPTED_KEY, null)

        assertNotNull(encrypted)
        assertFalse("Ciphertext must not contain the original token", encrypted!!.contains(token))
        assertNull("Legacy plaintext preference must be removed", preferences.getString(LEGACY_KEY, null))
        assertEquals(token, vault.load())
    }

    @Test
    fun legacyPlaintextIsMigratedAndRemovedAfterEncryptedCommit() = runBlocking {
        val token = "ADMIN_TOKEN_Legacy_Migration_987654321"
        assertTrue(preferences.edit().putString(LEGACY_KEY, token).commit())

        assertEquals(token, vault.load())

        assertNotNull(preferences.getString(ENCRYPTED_KEY, null))
        assertNull("Migration must remove plaintext only after encrypted value is saved",
            preferences.getString(LEGACY_KEY, null))
        assertEquals(token, vault.load())
    }

    @Test
    fun clearRemovesEncryptedAndLegacyValues() = runBlocking {
        assertTrue(vault.save("ADMIN_TOKEN_Clear_Test_123456789"))
        assertTrue(vault.clear())

        assertNull(preferences.getString(ENCRYPTED_KEY, null))
        assertNull(preferences.getString(LEGACY_KEY, null))
        assertEquals("", vault.load())
    }

    companion object {
        private const val LEGACY_KEY = "requests_token"
        private const val ENCRYPTED_KEY = "requests_token_enc_v1"
    }
}
