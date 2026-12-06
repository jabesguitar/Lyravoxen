package com.lyravoxen.android

import android.content.BroadcastReceiver
import android.content.ComponentName
import android.content.Intent
import android.content.SharedPreferences
import android.content.IntentFilter
import android.content.res.Configuration
import android.hardware.display.DisplayManager
import android.os.Build
import android.os.Bundle
import android.view.Display
import android.view.KeyboardShortcutGroup
import android.view.KeyboardShortcutInfo
import android.view.Menu
import android.view.KeyEvent
import androidx.activity.ComponentActivity
import androidx.activity.OnBackPressedCallback
import androidx.activity.compose.setContent
import androidx.compose.material3.MaterialTheme
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.core.content.ContextCompat
import androidx.lifecycle.lifecycleScope
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.delay
import kotlinx.coroutines.Job
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import androidx.media3.common.MediaItem
import androidx.media3.common.Player
import androidx.media3.session.MediaController
import androidx.media3.session.SessionToken
import com.google.common.util.concurrent.ListenableFuture
import com.lyravoxen.android.data.DesktopKeyAction
import com.lyravoxen.android.data.DesktopKeyPolicy
import com.lyravoxen.android.data.ExternalInputDevice
import com.lyravoxen.android.data.ExternalInputDeviceMonitor
import com.lyravoxen.android.data.DesktopWorkspace
import com.lyravoxen.android.data.ExternalDesktopAction
import com.lyravoxen.android.data.ExternalDesktopActionBus
import com.lyravoxen.android.data.ExternalDesktopSessionStore
import com.lyravoxen.android.data.DesktopRepository
import com.lyravoxen.android.data.FrameHealthMonitor
import com.lyravoxen.android.data.DevicePowerRepository
import com.lyravoxen.android.data.DesktopAppIconCache
import com.lyravoxen.android.data.DesktopPerformanceProfile
import com.lyravoxen.android.data.DesktopPerformanceTier
import com.lyravoxen.android.data.DesktopLaunchableApp
import com.lyravoxen.android.data.InstalledAppCatalog
import com.lyravoxen.android.data.InstalledAppCatalogPolicy
import com.lyravoxen.android.data.DesktopAppUsageStore
import com.lyravoxen.android.data.ExternalDisplayAppLauncher
import com.lyravoxen.android.data.ExternalDisplayLaunchResult
import com.lyravoxen.android.data.DesktopWindowingCapabilityReader
import java.io.Closeable
import java.util.concurrent.atomic.AtomicLong

/**
 * Independent external-display window. It consumes immutable process-scoped snapshots and sends
 * typed user intents through the bridge; it never owns or creates an audio player/session.
 */
private object ExternalDesktopSessionTokenSource {
    private val sequence = AtomicLong(0L)
    fun next(): Long = sequence.incrementAndGet()
}

class ExternalDesktopActivity : ComponentActivity(), DisplayManager.DisplayListener {
    // Unique per Activity instance, even when Android reuses the same physical display ID.
    private val sessionOwnerToken = ExternalDesktopSessionTokenSource.next()
    private val displayManager by lazy {
        getSystemService(DISPLAY_SERVICE) as DisplayManager
    }
    private var frameHealthMonitor: FrameHealthMonitor? = null
    private var frameMonitorStartRunnable: Runnable? = null
    private var inputDeviceMonitor: ExternalInputDeviceMonitor? = null
    private var connectedInputDevices by mutableStateOf<List<ExternalInputDevice>>(emptyList())
    private val powerRepository by lazy { DevicePowerRepository.get(applicationContext) }
    private var powerLease: Closeable? = null
    private var externalDisplayId: Int = Display.INVALID_DISPLAY
    private var windowingStatus by mutableStateOf("")
    private val appCatalog by lazy { InstalledAppCatalog(applicationContext) }
    private val appUsageStore by lazy { DesktopAppUsageStore(applicationContext) }
    private val appUsagePreferences by lazy { getSharedPreferences(DesktopAppUsageStore.PREFERENCES_NAME, MODE_PRIVATE) }
    private val appUsagePreferencesListener = SharedPreferences.OnSharedPreferenceChangeListener { _, key ->
        if (key == DesktopAppUsageStore.KEY_FAVORITES) {
            installedApps = appUsageStore.orderByRecency(installedApps)
        }
    }
    private var appIconCache: DesktopAppIconCache? = null
    private var appIconCacheTier: DesktopPerformanceTier? = null
    private var appIconCacheConcurrency: Int = -1
    private var runtimeProfile by mutableStateOf<DesktopPerformanceProfile?>(null)
    private var isActivityStarted by mutableStateOf(false)
    private var trimEventsJob: Job? = null
    private var iconPreloadJob: Job? = null
    private var appCatalogLoadJob: Job? = null
    private var packageRefreshJob: Job? = null
    private var packageReceiverRegistered = false

    private fun baseIconCacheEntries(profile: DesktopPerformanceProfile): Int = when (profile.tier) {
        com.lyravoxen.android.data.DesktopPerformanceTier.LITE -> 32
        com.lyravoxen.android.data.DesktopPerformanceTier.BALANCED -> 96
        com.lyravoxen.android.data.DesktopPerformanceTier.PREMIUM -> 192
    }

    private fun iconCache(profile: DesktopPerformanceProfile): DesktopAppIconCache {
        val current = appIconCache
        if (current != null && appIconCacheTier == profile.tier &&
            appIconCacheConcurrency == profile.maxConcurrentVisualTasks
        ) return current
        // Semaphore concurrency is immutable: replace the cache when the runtime budget changes.
        current?.clear()
        return DesktopAppIconCache(
            applicationContext,
            baseIconCacheEntries(profile),
            profile.maxConcurrentVisualTasks
        ).also {
            appIconCache = it
            appIconCacheTier = profile.tier
            appIconCacheConcurrency = profile.maxConcurrentVisualTasks
        }
    }
    private var installedApps by mutableStateOf<List<DesktopLaunchableApp>>(emptyList())
    private var appsLoading by mutableStateOf(false)
    private var appsLoaded = false
    private var appLaunchStatus by mutableStateOf("")

    private val packageChangeReceiver = object : BroadcastReceiver() {
        override fun onReceive(context: android.content.Context?, intent: android.content.Intent?) {
            if (!InstalledAppCatalogPolicy.shouldRefresh(intent?.action)) return
            packageRefreshJob?.cancel()
            packageRefreshJob = lifecycleScope.launch {
                delay(250L)
                refreshInstalledApps()
            }
        }
    }

    @Suppress("DEPRECATION")
    private fun resolveActivityDisplayId(): Int {
        val currentDisplay = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            display
        } else {
            windowManager.defaultDisplay
        }
        return currentDisplay?.displayId ?: Display.INVALID_DISPLAY
    }
    private var controllerFuture: ListenableFuture<MediaController>? = null
    private var externalAudioController by mutableStateOf<MediaController?>(null)

    private val audioListener = object : Player.Listener {
        override fun onIsPlayingChanged(isPlaying: Boolean) {
            DesktopRepository.updateAudioState(playing = isPlaying)
        }

        override fun onMediaItemTransition(mediaItem: MediaItem?, reason: Int) {
            DesktopRepository.updateAudioState(
                title = mediaItem?.mediaMetadata?.title?.toString().orEmpty()
            )
        }
    }

    private fun loadInstalledAppsIfNeeded() {
        if (appsLoading || appsLoaded) return
        appsLoading = true
        appCatalogLoadJob = lifecycleScope.launch {
            val result = try {
                Result.success(withContext(Dispatchers.IO) { appCatalog.load() })
            } catch (cancelled: CancellationException) {
                throw cancelled
            } catch (failure: Exception) {
                Result.failure(failure)
            }
            if (!isFinishing && !isDestroyed) {
                val apps = result.getOrDefault(emptyList())
                // Publish the catalog before any icon decoding: the app list must never wait
                // for PREMIUM preloading to finish before it becomes visible and interactive.
                installedApps = appUsageStore.orderByRecency(apps)
                appsLoaded = result.isSuccess
                appsLoading = false
                if (result.isFailure) {
                    appLaunchStatus = "Não foi possível carregar os aplicativos deste dispositivo."
                }
            }
        }
    }

    private fun refreshInstalledApps() {
        appCatalogLoadJob?.cancel()
        appCatalogLoadJob = null
        appsLoading = false
        appsLoaded = false
        installedApps = emptyList()
        appIconCache?.clear()
        loadInstalledAppsIfNeeded()
    }

    private fun registerPackageChangeReceiver() {
        if (packageReceiverRegistered) return
        val filter = IntentFilter().apply {
            addAction(Intent.ACTION_PACKAGE_ADDED)
            addAction(Intent.ACTION_PACKAGE_REMOVED)
            addAction(Intent.ACTION_PACKAGE_CHANGED)
            addAction(Intent.ACTION_PACKAGE_REPLACED)
            addDataScheme("package")
        }
        ContextCompat.registerReceiver(
            this,
            packageChangeReceiver,
            filter,
            ContextCompat.RECEIVER_NOT_EXPORTED
        )
        packageReceiverRegistered = true
    }

    private fun unregisterPackageChangeReceiver() {
        if (!packageReceiverRegistered) return
        runCatching { unregisterReceiver(packageChangeReceiver) }
        packageReceiverRegistered = false
        packageRefreshJob?.cancel()
        packageRefreshJob = null
    }

    private fun stepBlock(delta: Int) {
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(delta))
    }

    private fun selectSection(section: String) {
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace(section))
    }

    private fun toggleAudio() {
        val controller = externalAudioController ?: return
        if (controller.isPlaying) controller.pause() else {
            if (controller.playbackState == Player.STATE_ENDED) controller.seekTo(0)
            controller.play()
        }
    }

    /**
     * Frame monitoring belongs to this Activity's visible lifecycle. Posting to the decor view
     * waits for a ready Window, while the started-state check closes the onStart/onStop race.
     * The pending callback and monitor are both idempotent across repeated lifecycle transitions.
     */
    private fun startFrameHealthMonitoringWhenReady() {
        if (!isActivityStarted || isFinishing || isDestroyed) return

        frameHealthMonitor?.let { monitor ->
            ExternalDesktopSessionStore.setFrameMonitoringActive(externalDisplayId, sessionOwnerToken, monitor.start(window))
            return
        }
        if (frameMonitorStartRunnable != null) return

        val callback = Runnable {
            frameMonitorStartRunnable = null
            if (isActivityStarted && !isFinishing && !isDestroyed) {
                val monitor = frameHealthMonitor ?: FrameHealthMonitor().also { frameHealthMonitor = it }
                val started = monitor.start(window)
                ExternalDesktopSessionStore.setFrameMonitoringActive(externalDisplayId, sessionOwnerToken, started)
                if (!started) {
                    monitor.close()
                    if (frameHealthMonitor === monitor) frameHealthMonitor = null
                }
            }
        }
        frameMonitorStartRunnable = callback
        window.decorView.post(callback)
    }

    private fun cancelPendingFrameMonitorStart() {
        frameMonitorStartRunnable?.let(window.decorView::removeCallbacks)
        frameMonitorStartRunnable = null
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        externalDisplayId = resolveActivityDisplayId()
        if (externalDisplayId == Display.INVALID_DISPLAY || externalDisplayId == Display.DEFAULT_DISPLAY) {
            finish()
            return
        }
        ExternalDesktopSessionStore.markActivityOpened(externalDisplayId, sessionOwnerToken)
        displayManager.registerDisplayListener(this, null)
        inputDeviceMonitor = ExternalInputDeviceMonitor(applicationContext) { devices ->
            connectedInputDevices = devices
        }
        onBackPressedDispatcher.addCallback(this, object : OnBackPressedCallback(true) {
            override fun handleOnBackPressed() {
                ExternalDesktopSessionStore.markUserDismissed()
                finish()
            }
        })
        val token = SessionToken(this, ComponentName(this, LocalAudioService::class.java))
        val future = MediaController.Builder(this, token).buildAsync()
        controllerFuture = future
        future.addListener({
            val controller = runCatching { future.get() }.getOrNull()
            if (!isFinishing && !isDestroyed && controller != null) {
                externalAudioController = controller
                controller.addListener(audioListener)
            }
        }, ContextCompat.getMainExecutor(this))
        window.setBackgroundDrawableResource(android.R.color.black)

        setContent {
            val snapshot by DesktopRepository.state.collectAsState()
            val powerSnapshot by powerRepository.snapshot.collectAsState()
            LaunchedEffect(
                powerSnapshot.memoryPressure,
                powerSnapshot.thermalStatus,
                powerSnapshot.thermalGuardActive
            ) {
                runtimeProfile = withContext(Dispatchers.IO) {
                    DesktopPerformanceProfile.detect(
                        applicationContext,
                        powerSnapshot.memoryPressure,
                        powerSnapshot.thermalGuardActive == true
                    )
                }
            }
            LaunchedEffect(runtimeProfile, installedApps, appsLoaded, isActivityStarted) {
                val profile = runtimeProfile ?: return@LaunchedEffect
                val constrained = !isActivityStarted || profile.memoryPressure || profile.thermalPressure
                val effectiveEntries = if (isActivityStarted) profile.iconCacheEntries else 0
                appIconCache?.updateBudget(
                    baseIconCacheEntries(profile),
                    effectiveEntries,
                    constrained
                )
                iconPreloadJob?.cancel()
                iconPreloadJob = null
                if (isActivityStarted && !constrained && profile.preloadAppIcons &&
                    profile.maxPreloadedAppIcons > 0 && appsLoaded && installedApps.isNotEmpty()
                ) {
                    val candidates = installedApps.take(profile.maxPreloadedAppIcons)
                    val cache = iconCache(profile)
                    iconPreloadJob = lifecycleScope.launch(Dispatchers.Default) {
                        cache.preload(candidates)
                    }
                }
            }
            LaunchedEffect(Unit) {
                ExternalDesktopSessionStore.closeRequests.collect { requestedDisplayId ->
                    if (requestedDisplayId == externalDisplayId) finish()
                }
            }
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = snapshot.copy(
                        status = listOf(
                            connectedInputDevices.takeIf { it.isNotEmpty() }?.joinToString(separator = " · ") { it.shortLabel },
                            windowingStatus
                        ).filterNot { it.isNullOrBlank() }.joinToString(separator = " · ").ifBlank { snapshot.status }
                    ),
                    onSection = ::selectSection,
                    onBlockStep = ::stepBlock,
                    onAudioToggle = ::toggleAudio,
                    onAudioPrevious = { externalAudioController?.seekToPreviousMediaItem() },
                    onAudioNext = { externalAudioController?.seekToNextMediaItem() },
                    installedApps = installedApps,
                    launchStatus = appLaunchStatus,
                    showAppLauncher = true,
                    appsLoading = appsLoading,
                    onRequestApps = ::loadInstalledAppsIfNeeded,
                    appIconLoader = { app ->
                        val profile = runtimeProfile
                        if (profile == null || !isActivityStarted ||
                            profile.memoryPressure || profile.thermalPressure
                        ) null else iconCache(profile).load(app)
                    },
                    // LITE/BALANCED still load visible icons lazily; their tier only disables preload.
                    onDesktopAction = { command -> ExternalDesktopActionBus.dispatch(command) },
                    iconLoadingEnabled = isActivityStarted && runtimeProfile?.let { profile ->
                        !profile.memoryPressure && !profile.thermalPressure
                    } == true,
                    onLaunchApp = { app ->
                        appLaunchStatus = when (ExternalDisplayAppLauncher.launch(this, app, externalDisplayId)) {
                            ExternalDisplayLaunchResult.LAUNCHED -> {
                                appUsageStore.recordLaunch(app.packageName)
                                installedApps = appUsageStore.orderByRecency(installedApps)
                                "Abrindo ${app.label}. O Android controla as janelas e a alternância entre aplicativos."
                            }
                            ExternalDisplayLaunchResult.UNSUPPORTED ->
                                "Este aparelho não oferece lançamento de aplicativos em tela externa. O modo de apresentação continua disponível."
                            ExternalDisplayLaunchResult.BLOCKED ->
                                "O Android bloqueou a abertura deste aplicativo neste monitor."
                            ExternalDisplayLaunchResult.APP_NOT_FOUND ->
                                "O aplicativo não está mais instalado ou não oferece uma tela inicial."
                        }
                    }
                )
            }
        }
    }

    override fun onResume() {
        super.onResume()
        refreshWindowingStatus()
    }

    override fun onMultiWindowModeChanged(isInMultiWindowMode: Boolean, newConfig: Configuration) {
        super.onMultiWindowModeChanged(isInMultiWindowMode, newConfig)
        refreshWindowingStatus()
    }

    override fun onPictureInPictureModeChanged(isInPictureInPictureMode: Boolean, newConfig: Configuration) {
        super.onPictureInPictureModeChanged(isInPictureInPictureMode, newConfig)
        refreshWindowingStatus()
    }

    private fun refreshWindowingStatus() {
        windowingStatus = DesktopWindowingCapabilityReader.read(this, externalDisplayId).summary
    }

    override fun onStart() {
        super.onStart()
        inputDeviceMonitor?.start()
        registerPackageChangeReceiver()
        appUsagePreferences.registerOnSharedPreferenceChangeListener(appUsagePreferencesListener)
        isActivityStarted = true
        if (powerLease == null) powerLease = powerRepository.acquire()
        startFrameHealthMonitoringWhenReady()
        trimEventsJob?.cancel()
        trimEventsJob = lifecycleScope.launch {
            powerRepository.trimMemoryEvents.collect { level ->
                // Icon decoding is optional; stop it immediately under memory pressure.
                iconPreloadJob?.cancel()
                iconPreloadJob = null
                appIconCache?.onTrimMemory(level)
            }
        }
        frameHealthMonitor?.let { monitor ->
            ExternalDesktopSessionStore.setFrameMonitoringActive(externalDisplayId, sessionOwnerToken, monitor.start(window))
        }
    }

    override fun onStop() {
        inputDeviceMonitor?.stop()
        unregisterPackageChangeReceiver()
        appUsagePreferences.unregisterOnSharedPreferenceChangeListener(appUsagePreferencesListener)
        isActivityStarted = false
        iconPreloadJob?.cancel()
        iconPreloadJob = null
        trimEventsJob?.cancel()
        trimEventsJob = null
        cancelPendingFrameMonitorStart()
        frameHealthMonitor?.stop()
        ExternalDesktopSessionStore.setFrameMonitoringActive(externalDisplayId, sessionOwnerToken, false)
        powerLease?.close()
        powerLease = null
        super.onStop()
    }

    override fun onNewIntent(intent: android.content.Intent) {
        super.onNewIntent(intent)
        setIntent(intent)
    }

    override fun onKeyDown(keyCode: Int, event: KeyEvent): Boolean {
        if (DesktopKeyPolicy.shouldIgnoreRepeat(keyCode, event.repeatCount, event.isCtrlPressed)) return true
        return when (DesktopKeyPolicy.resolve(keyCode, event.isCtrlPressed, DesktopRepository.state.value.section)) {
            DesktopKeyAction.PREVIOUS_BLOCK -> { stepBlock(-1); true }
            DesktopKeyAction.NEXT_BLOCK -> { stepBlock(1); true }
            DesktopKeyAction.LIVE -> { selectSection("Ao vivo"); true }
            DesktopKeyAction.LYRICS -> { selectSection("Letras"); true }
            DesktopKeyAction.NEXT -> { selectSection("Próxima"); true }
            DesktopKeyAction.BIBLE -> { selectSection("Bíblia"); true }
            DesktopKeyAction.HELP -> { selectSection("Ajuda"); true }
            DesktopKeyAction.REQUESTS -> { selectSection("Pedidos"); true }
            DesktopKeyAction.AUDIO_TOGGLE -> { toggleAudio(); true }
            DesktopKeyAction.AUDIO_PREVIOUS -> { externalAudioController?.seekToPreviousMediaItem(); true }
            DesktopKeyAction.AUDIO_NEXT -> { externalAudioController?.seekToNextMediaItem(); true }
            null -> super.onKeyDown(keyCode, event)
        }
    }

    override fun onProvideKeyboardShortcuts(
        data: MutableList<KeyboardShortcutGroup>?,
        menu: Menu?,
        deviceId: Int
    ) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.N) {
            super.onProvideKeyboardShortcuts(data, menu, deviceId)
            data?.add(
                KeyboardShortcutGroup(
                    "Lyravoxen",
                    listOf(
                        KeyboardShortcutInfo("Ao vivo", KeyEvent.KEYCODE_F1, 0),
                        KeyboardShortcutInfo("Letras", KeyEvent.KEYCODE_F2, 0),
                        KeyboardShortcutInfo("Próxima música", KeyEvent.KEYCODE_F3, 0),
                        KeyboardShortcutInfo("Bíblia", KeyEvent.KEYCODE_F4, 0),
                        KeyboardShortcutInfo("Ajuda", KeyEvent.KEYCODE_F5, 0),
                        KeyboardShortcutInfo("Pedidos", KeyEvent.KEYCODE_F6, 0),
                        KeyboardShortcutInfo("Bloco anterior", KeyEvent.KEYCODE_PAGE_UP, 0),
                        KeyboardShortcutInfo("Próximo bloco", KeyEvent.KEYCODE_PAGE_DOWN, 0)
                    )
                )
            )
        }
    }

    override fun onDisplayAdded(displayId: Int) = Unit

    override fun onDisplayRemoved(displayId: Int) {
        if (displayId == externalDisplayId) runOnUiThread { finish() }
    }

    override fun onDisplayChanged(displayId: Int) {
        if (displayId == externalDisplayId) {
            val live = displayManager.getDisplay(displayId)
            if (live == null || !live.isValid || live.state != Display.STATE_ON) {
                runOnUiThread { finish() }
            }
        }
    }

    override fun onDestroy() {
        isActivityStarted = false
        cancelPendingFrameMonitorStart()
        iconPreloadJob?.cancel()
        iconPreloadJob = null
        trimEventsJob?.cancel()
        trimEventsJob = null
        appCatalogLoadJob?.cancel()
        appCatalogLoadJob = null
        packageRefreshJob?.cancel()
        packageRefreshJob = null
        unregisterPackageChangeReceiver()
        powerLease?.close()
        powerLease = null
        runCatching { displayManager.unregisterDisplayListener(this) }
        inputDeviceMonitor?.close()
        inputDeviceMonitor = null
        frameHealthMonitor?.let { monitor ->
            monitor.stop()
            monitor.close()
        }
        frameHealthMonitor = null
        ExternalDesktopSessionStore.setFrameMonitoringActive(externalDisplayId, sessionOwnerToken, false)
        externalAudioController?.removeListener(audioListener)
        externalAudioController = null
        controllerFuture?.let { MediaController.releaseFuture(it) }
        controllerFuture = null
        appIconCache?.clear()
        appIconCache = null
        appIconCacheTier = null
        appIconCacheConcurrency = -1
        if (externalDisplayId != Display.INVALID_DISPLAY) {
            ExternalDesktopSessionStore.markActivityClosed(externalDisplayId, sessionOwnerToken)
        }
        super.onDestroy()
    }
}
