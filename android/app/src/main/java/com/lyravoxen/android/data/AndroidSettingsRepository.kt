package com.lyravoxen.android.data

import android.content.Context
import androidx.datastore.core.DataStore
import androidx.datastore.preferences.SharedPreferencesMigration
import androidx.datastore.preferences.core.Preferences
import androidx.datastore.preferences.core.booleanPreferencesKey
import androidx.datastore.preferences.core.edit
import androidx.datastore.preferences.core.intPreferencesKey
import androidx.datastore.preferences.core.stringPreferencesKey
import androidx.datastore.preferences.preferencesDataStore
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.map

internal const val LEGACY_SETTINGS_PREFERENCES_NAME = "lyravoxen_settings"

/**
 * Explicit allow-list: credentials remain in the Keystore vaults and must never be copied
 * into Preferences DataStore.
 */
internal val SETTINGS_KEYS_TO_MIGRATE = setOf(
    "light",
    "pc_address",
    "offline_request_ttl_days",
    "requests_url",
    "requests_auto",
    "local_audio_uris",
    "local_audio_name",
    "local_audio_current_uri",
    "local_audio_position_ms",
    "audio_auto_advance",
    "audio_repeat_mode",
    "local_audio_was_playing"
)

private const val SETTINGS_DATASTORE_NAME = "lyravoxen_user_settings"

private object SettingsPreferenceKeys {
    val light = booleanPreferencesKey("light")
    val pcAddress = stringPreferencesKey("pc_address")
    val offlineRequestTtlDays = intPreferencesKey("offline_request_ttl_days")
    val requestsUrl = stringPreferencesKey("requests_url")
    val requestsAuto = booleanPreferencesKey("requests_auto")
    val localAudioUris = stringPreferencesKey("local_audio_uris")
    val localAudioName = stringPreferencesKey("local_audio_name")
    val localAudioCurrentUri = stringPreferencesKey("local_audio_current_uri")
    val localAudioPositionMs = androidx.datastore.preferences.core.longPreferencesKey("local_audio_position_ms")
    val audioAutoAdvance = booleanPreferencesKey("audio_auto_advance")
    val audioRepeatMode = intPreferencesKey("audio_repeat_mode")
    val localAudioWasPlaying = booleanPreferencesKey("local_audio_was_playing")
}

private val Context.lyravoxenSettingsDataStore: DataStore<Preferences> by preferencesDataStore(
    name = SETTINGS_DATASTORE_NAME,
    produceMigrations = { context ->
        listOf(
            SharedPreferencesMigration(
                context = context,
                sharedPreferencesName = LEGACY_SETTINGS_PREFERENCES_NAME,
                keysToMigrate = SETTINGS_KEYS_TO_MIGRATE
            )
        )
    }
)

data class LyravoxenSettings(
    val light: Boolean = false,
    val pcAddress: String = "",
    val offlineRequestTtlDays: Int = 14,
    val requestsUrl: String = CloudRequestsClient.DEFAULT_BASE_URL,
    val requestsAuto: Boolean = true,
    val localAudioUris: String = "",
    val localAudioName: String = "",
    val localAudioCurrentUri: String = "",
    val localAudioPositionMs: Long = 0L,
    val audioAutoAdvance: Boolean = true,
    val audioRepeatMode: Int = 0,
    val localAudioWasPlaying: Boolean = false
)

/**
 * Small UI settings only. Complex library/request stores and Keystore credentials remain separate.
 * DataStore owns disk I/O; callers can safely invoke these suspend updates from UI coroutines.
 */
class AndroidSettingsRepository internal constructor(
    private val dataStore: DataStore<Preferences>
) {
    constructor(context: Context) : this(context.applicationContext.lyravoxenSettingsDataStore)

    val settings: Flow<LyravoxenSettings> = dataStore.data.map { preferences ->
        val storedTtl = preferences[SettingsPreferenceKeys.offlineRequestTtlDays] ?: 14
        LyravoxenSettings(
            light = preferences[SettingsPreferenceKeys.light] ?: false,
            pcAddress = preferences[SettingsPreferenceKeys.pcAddress].orEmpty(),
            offlineRequestTtlDays = storedTtl.takeIf { it in VALID_OFFLINE_TTL_DAYS } ?: 14,
            requestsUrl = preferences[SettingsPreferenceKeys.requestsUrl]
                ?: CloudRequestsClient.DEFAULT_BASE_URL,
            requestsAuto = preferences[SettingsPreferenceKeys.requestsAuto] ?: true,
            localAudioUris = preferences[SettingsPreferenceKeys.localAudioUris].orEmpty(),
            localAudioName = preferences[SettingsPreferenceKeys.localAudioName].orEmpty(),
            localAudioCurrentUri = preferences[SettingsPreferenceKeys.localAudioCurrentUri].orEmpty(),
            localAudioPositionMs = (preferences[SettingsPreferenceKeys.localAudioPositionMs] ?: 0L).coerceAtLeast(0L),
            audioAutoAdvance = preferences[SettingsPreferenceKeys.audioAutoAdvance] ?: true,
            audioRepeatMode = (preferences[SettingsPreferenceKeys.audioRepeatMode] ?: 0).takeIf { it in 0..2 } ?: 0,
            localAudioWasPlaying = preferences[SettingsPreferenceKeys.localAudioWasPlaying] ?: false
        )
    }

    suspend fun updateRemoteSettings(light: Boolean, pcAddress: String) {
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.light] = light
            preferences[SettingsPreferenceKeys.pcAddress] = pcAddress
        }
    }

    suspend fun updateRequestSettings(url: String, autoSync: Boolean) {
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.requestsUrl] = url
            preferences[SettingsPreferenceKeys.requestsAuto] = autoSync
        }
    }

    suspend fun updateOfflineRequestTtlDays(days: Int) {
        require(days in VALID_OFFLINE_TTL_DAYS) { "Offline request TTL must be 7, 14 or 30 days." }
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.offlineRequestTtlDays] = days
        }
    }

    suspend fun updateLocalAudioQueue(uris: String, displayName: String) {
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.localAudioUris] = uris
            preferences[SettingsPreferenceKeys.localAudioName] = displayName
            val availableUris = AudioQueueStore.decode(uris)
            val currentUri = preferences[SettingsPreferenceKeys.localAudioCurrentUri].orEmpty()
            if (currentUri !in availableUris) {
                preferences[SettingsPreferenceKeys.localAudioCurrentUri] = availableUris.firstOrNull().orEmpty()
                preferences[SettingsPreferenceKeys.localAudioPositionMs] = 0L
            }
            if (availableUris.isEmpty()) preferences[SettingsPreferenceKeys.localAudioWasPlaying] = false
        }
    }

    suspend fun updateLocalAudioPosition(uri: String, positionMs: Long, wasPlaying: Boolean? = null) {
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.localAudioCurrentUri] = uri
            preferences[SettingsPreferenceKeys.localAudioPositionMs] = positionMs.coerceAtLeast(0L)
            wasPlaying?.let { preferences[SettingsPreferenceKeys.localAudioWasPlaying] = it }
        }
    }

    suspend fun updateLocalAudioPlaybackSettings(autoAdvance: Boolean, repeatMode: Int) {
        require(repeatMode in 0..2) { "Repeat mode must be 0 (off), 1 (one) or 2 (all)." }
        dataStore.edit { preferences ->
            preferences[SettingsPreferenceKeys.audioAutoAdvance] = autoAdvance
            preferences[SettingsPreferenceKeys.audioRepeatMode] = repeatMode
        }
    }

    companion object {
        internal val MIGRATED_KEYS: Set<String> = SETTINGS_KEYS_TO_MIGRATE
        private val VALID_OFFLINE_TTL_DAYS = setOf(7, 14, 30)
    }
}
