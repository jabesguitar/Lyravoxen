package com.lyravoxen.android.data

import android.content.Context
import androidx.datastore.preferences.SharedPreferencesMigration
import androidx.datastore.preferences.core.PreferenceDataStoreFactory
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import kotlinx.coroutines.async
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import java.io.File

@RunWith(AndroidJUnit4::class)
class AndroidSettingsRepositoryInstrumentedTest {
    private lateinit var preferences: android.content.SharedPreferences
    private lateinit var repository: AndroidSettingsRepository
    private lateinit var dataStoreFile: File

    @Before
    fun setUp() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val suffix = System.nanoTime().toString()
        val legacyName = "lyravoxen_settings_migration_test_$suffix"
        preferences = context.getSharedPreferences(legacyName, Context.MODE_PRIVATE)
        dataStoreFile = File(context.cacheDir, "settings-migration-$suffix.preferences_pb")
        val dataStore = PreferenceDataStoreFactory.create(
            migrations = listOf(
                SharedPreferencesMigration(
                    context = context,
                    sharedPreferencesName = legacyName,
                    keysToMigrate = AndroidSettingsRepository.MIGRATED_KEYS
                )
            ),
            produceFile = { dataStoreFile }
        )
        repository = AndroidSettingsRepository(dataStore)
    }

    @After
    fun tearDown() {
        preferences.edit().clear().commit()
        dataStoreFile.delete()
    }

    @Test
    fun migratesOnlyAllowListedSettingsAndPreservesVaultKeys() = runBlocking {
        val uris = "content://provider/audio-one\ncontent://provider/audio-two"
        assertTrue(
            preferences.edit()
                .putBoolean("light", true)
                .putString("pc_address", "192.168.1.25")
                .putInt("offline_request_ttl_days", 30)
                .putString("requests_url", "https://requests.example.test")
                .putBoolean("requests_auto", false)
                .putString("local_audio_uris", uris)
                .putString("local_audio_name", "2 faixas locais")
                .putString("local_audio_current_uri", "content://provider/audio-two")
                .putLong("local_audio_position_ms", 12500L)
                .putBoolean("audio_auto_advance", false)
                .putInt("audio_repeat_mode", 2)
                .putBoolean("local_audio_was_playing", true)
                .putString("pc_pin", "1234")
                .putString("pc_pin_enc_v1", "encrypted-pin")
                .putString("requests_token", "legacy-admin-token")
                .putString("requests_token_enc_v1", "encrypted-token")
                .commit()
        )

        val settings = repository.settings.first()

        assertEquals(true, settings.light)
        assertEquals("192.168.1.25", settings.pcAddress)
        assertEquals(30, settings.offlineRequestTtlDays)
        assertEquals("https://requests.example.test", settings.requestsUrl)
        assertEquals(false, settings.requestsAuto)
        assertEquals(uris, settings.localAudioUris)
        assertEquals("2 faixas locais", settings.localAudioName)
        assertEquals("content://provider/audio-two", settings.localAudioCurrentUri)
        assertEquals(12500L, settings.localAudioPositionMs)
        assertFalse(settings.audioAutoAdvance)
        assertEquals(2, settings.audioRepeatMode)
        assertTrue(settings.localAudioWasPlaying)

        assertFalse(preferences.contains("light"))
        assertFalse(preferences.contains("pc_address"))
        assertFalse(preferences.contains("offline_request_ttl_days"))
        assertFalse(preferences.contains("requests_url"))
        assertFalse(preferences.contains("requests_auto"))
        assertFalse(preferences.contains("local_audio_uris"))
        assertFalse(preferences.contains("local_audio_name"))
        assertFalse(preferences.contains("local_audio_current_uri"))
        assertFalse(preferences.contains("local_audio_position_ms"))
        assertFalse(preferences.contains("audio_auto_advance"))
        assertFalse(preferences.contains("audio_repeat_mode"))
        assertFalse(preferences.contains("local_audio_was_playing"))

        assertEquals("1234", preferences.getString("pc_pin", null))
        assertEquals("encrypted-pin", preferences.getString("pc_pin_enc_v1", null))
        assertEquals("legacy-admin-token", preferences.getString("requests_token", null))
        assertEquals("encrypted-token", preferences.getString("requests_token_enc_v1", null))
    }

    @Test
    fun missingKeysUseExistingDefaultsAndInvalidTtlNormalizesToFourteenDays() = runBlocking {
        preferences.edit().putInt("offline_request_ttl_days", 8).commit()

        val settings = repository.settings.first()

        assertEquals(false, settings.light)
        assertEquals("", settings.pcAddress)
        assertEquals(14, settings.offlineRequestTtlDays)
        assertEquals(CloudRequestsClient.DEFAULT_BASE_URL, settings.requestsUrl)
        assertEquals(true, settings.requestsAuto)
        assertEquals("", settings.localAudioUris)
        assertEquals("", settings.localAudioName)
        assertEquals("", settings.localAudioCurrentUri)
        assertEquals(0L, settings.localAudioPositionMs)
        assertTrue(settings.audioAutoAdvance)
        assertEquals(0, settings.audioRepeatMode)
        assertFalse(settings.localAudioWasPlaying)
    }

    @Test
    fun removingCurrentAudioUriResetsPositionToFirstRemainingTrack() = runBlocking {
        repository.updateLocalAudioQueue("content://one\ncontent://two", "2 faixas")
        repository.updateLocalAudioPosition("content://two", 5000L)
        repository.updateLocalAudioQueue("content://one", "1 faixa")
        val settings = repository.settings.first()
        assertEquals("content://one", settings.localAudioCurrentUri)
        assertEquals(0L, settings.localAudioPositionMs)
    }

    @Test
    fun concurrentEditsPreserveUnrelatedSettingsAndRejectInvalidTtl() = runBlocking {
        val remote = async { repository.updateRemoteSettings(true, "10.0.0.20") }
        val requests = async { repository.updateRequestSettings("https://cloud.example.test", false) }
        remote.await()
        requests.await()
        repository.updateOfflineRequestTtlDays(7)
        repository.updateLocalAudioQueue("content://one\ncontent://two", "2 faixas")
        repository.updateLocalAudioPosition("content://two", 34567L, wasPlaying = true)
        repository.updateLocalAudioPlaybackSettings(autoAdvance = false, repeatMode = 1)

        val settings = repository.settings.first()
        assertEquals(true, settings.light)
        assertEquals("10.0.0.20", settings.pcAddress)
        assertEquals("https://cloud.example.test", settings.requestsUrl)
        assertEquals(false, settings.requestsAuto)
        assertEquals(7, settings.offlineRequestTtlDays)
        assertEquals("content://one\ncontent://two", settings.localAudioUris)
        assertEquals("2 faixas", settings.localAudioName)
        assertEquals("content://two", settings.localAudioCurrentUri)
        assertEquals(34567L, settings.localAudioPositionMs)
        assertFalse(settings.audioAutoAdvance)
        assertEquals(1, settings.audioRepeatMode)
        assertTrue(settings.localAudioWasPlaying)

        val invalidTtl = runCatching { repository.updateOfflineRequestTtlDays(8) }
        assertTrue(invalidTtl.isFailure)
        assertEquals(7, repository.settings.first().offlineRequestTtlDays)
        assertTrue(runCatching { repository.updateLocalAudioPlaybackSettings(true, 3) }.isFailure)
        assertEquals(1, repository.settings.first().audioRepeatMode)
    }
}
