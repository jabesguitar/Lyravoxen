package com.lyravoxen.android.data

import android.content.Context
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.sync.Mutex

/**
 * Manual process-scoped dependency graph. Every dependency receives applicationContext;
 * no Activity, Compose state, Intent, or UI callback is stored here.
 *
 * This first extraction stabilizes stores, vaults, repositories and command serialization across
 * Activity recreation. The command handler itself remains in the UI layer until the follow-up
 * coordinator migration is separately implemented and tested.
 */
class LyravoxenAppGraph(context: Context) {
    private val appContext = context.applicationContext

    val libraryStore by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { AndroidLibraryStore(appContext) }
    val settingsRepository by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { AndroidSettingsRepository(appContext) }
    val requestTokenVault by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { RequestTokenVault(appContext) }
    val remotePinVault by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { RemoteControlPinVault(appContext) }
    val cloudRequestStore by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { CloudRequestStore(appContext) }
    val preparedNextSongStore by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { PreparedNextSongStore(appContext) }
    val offlineRequestStore by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { OfflineRequestStore(appContext) }
    val engineRuntimeLeaseRegistry by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        EngineRuntimeLeaseRegistry()
    }
    val aiPreparationModeStore by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        AiPreparationModeStore(appContext)
    }
    val aiPreparationStatusFeed by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        AiPreparationStatusFeed()
    }
    val offlineLibraryRefreshService by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        OfflineLibraryRefreshService(offlineRequestStore, processScope)
    }
    val cloudRequestsClient by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { CloudRequestsClient() }
    val bibleRepository by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { BibleRepository(appContext) }
    val remoteControlClient by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { RemoteControlClient() }
    val remoteControlCommandExecutor by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { RemoteControlCommandExecutor() }
    val desktopCommandReadiness by lazy(LazyThreadSafetyMode.SYNCHRONIZED) { ExternalDesktopCommandReadiness() }
    private val processJob = SupervisorJob()
    private val processScope = CoroutineScope(processJob + Dispatchers.Default)
    val aiPreparationOutcomeCache by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        AndroidAiPreparationDiskCache(appContext, AI_PREPARATION_ENGINE_VERSION)
    }
    private var aiPreparationCoordinatorInstance: AiPreparationCoordinator? = null

    /** Builds a provider-injected pipeline over the real Android library and next-song stores. */
    fun createLibraryBackedAiPreparationPipeline(
        findLocalProfile: suspend (AiPreparationRequest) -> AiPreparationProfileMatch? = { null },
        findOnlineLyrics: suspend (AiPreparationRequest) -> AiPreparationOutcome? = { null }
    ): AiPreparationPipeline = AndroidLibraryAiPreparationPipeline(
        loadLibrary = { libraryStore.all() },
        loadPreparedQueue = { preparedNextSongStore.all() },
        findLocalProfile = findLocalProfile,
        findOnlineLyrics = findOnlineLyrics
    )

    /** Returns one process-wide coordinator; the first supplied pipeline is retained. */
    fun getOrCreateAiPreparationCoordinator(
        pipeline: AiPreparationPipeline
    ): AiPreparationCoordinator = synchronized(this) {
        aiPreparationCoordinatorInstance ?: AiPreparationCoordinator(
            scope = processScope,
            pipeline = pipeline,
            statusFeed = aiPreparationStatusFeed,
            cache = aiPreparationOutcomeCache
        ).also { aiPreparationCoordinatorInstance = it }
    }
    val desktopCommandCoordinator by lazy(LazyThreadSafetyMode.SYNCHRONIZED) {
        DesktopCommandCoordinator(desktopCommandReadiness, processScope)
    }
    val requestSyncMutex = Mutex()

    private companion object {
        const val AI_PREPARATION_ENGINE_VERSION = "lyrics-discovery/3"
    }
}
