package com.lyravoxen.android.data

import android.content.Context
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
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
class RemoteControlPinVaultInstrumentedTest {
    private lateinit var preferences: android.content.SharedPreferences
    private lateinit var vault: RemoteControlPinVault

    @Before
    fun setUp() {
        val context: Context = InstrumentationRegistry.getInstrumentation().targetContext
        preferences = context.getSharedPreferences("lyravoxen_settings", Context.MODE_PRIVATE)
        preferences.edit().remove(LEGACY_KEY).remove(ENCRYPTED_KEY).commit()
        vault = RemoteControlPinVault(context)
    }

    @After
    fun tearDown() {
        preferences.edit().remove(LEGACY_KEY).remove(ENCRYPTED_KEY).commit()
    }

    @Test
    fun saveRoundTripsWithoutPersistingPlaintext() = runBlocking {
        val pin = "4826"
        assertTrue(vault.save(pin))

        val encrypted = preferences.getString(ENCRYPTED_KEY, null)
        assertNotNull(encrypted)
        assertFalse(encrypted!!.contains(pin))
        assertNull(preferences.getString(LEGACY_KEY, null))
        assertEquals(pin, vault.load())
    }

    @Test
    fun legacyPlaintextMigratesOnlyAfterEncryptedCommit() = runBlocking {
        val pin = "7319"
        assertTrue(preferences.edit().putString(LEGACY_KEY, pin).commit())

        assertEquals(pin, vault.load())

        assertNotNull(preferences.getString(ENCRYPTED_KEY, null))
        assertNull(preferences.getString(LEGACY_KEY, null))
        assertEquals(pin, vault.load())
    }

    @Test
    fun clearRemovesEncryptedAndLegacyValues() = runBlocking {
        assertTrue(vault.save("1357"))
        assertTrue(vault.clear())

        assertNull(preferences.getString(ENCRYPTED_KEY, null))
        assertNull(preferences.getString(LEGACY_KEY, null))
        assertEquals("", vault.load())
    }

    @Test
    fun concurrentSavesDoNotCorruptEncryptedValue() = runBlocking {
        val first = async(Dispatchers.IO) { vault.save("2468") }
        val second = kotlinx.coroutines.async(kotlinx.coroutines.Dispatchers.IO) { vault.save("8642") }

        assertTrue(first.await())
        assertTrue(second.await())

        val loaded = vault.load()
        assertTrue(loaded == "2468" || loaded == "8642")
        assertNull(preferences.getString(LEGACY_KEY, null))
        assertNotNull(preferences.getString(ENCRYPTED_KEY, null))
    }

    companion object {
        private const val LEGACY_KEY = "pc_pin"
        private const val ENCRYPTED_KEY = "pc_pin_enc_v1"
    }
}
