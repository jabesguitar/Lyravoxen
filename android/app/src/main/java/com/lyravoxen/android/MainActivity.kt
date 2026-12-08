package com.lyravoxen.android

import android.os.Bundle
import android.view.InputDevice
import android.util.Log
import android.os.StrictMode
import android.content.pm.ApplicationInfo
import android.content.ComponentName
import android.content.Context
import android.content.Intent
import android.net.Uri
import android.net.ConnectivityManager
import android.net.Network
import android.net.NetworkCapabilities
import android.net.NetworkRequest
import java.io.File
import android.webkit.WebChromeClient
import android.webkit.WebView
import android.webkit.WebViewClient
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.lazy.itemsIndexed
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.input.pointer.pointerInput
import androidx.compose.foundation.gestures.detectDragGestures
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.viewinterop.AndroidView
import androidx.compose.runtime.DisposableEffect
import com.lyravoxen.android.data.ExternalDesktopController
import com.lyravoxen.android.data.DevicePowerPolicy
import com.lyravoxen.android.data.DevicePowerRepository
import com.lyravoxen.android.data.DevicePowerSnapshot
import com.lyravoxen.android.data.FrameHealthMonitor
import com.lyravoxen.android.data.ProcessExitDiagnostics
import com.lyravoxen.android.data.ExternalDesktopSessionStore
import com.lyravoxen.android.data.ExternalDesktopAudioBridge
import com.lyravoxen.android.data.ExternalDesktopActionBus
import com.lyravoxen.android.data.ExternalDesktopAction
import com.lyravoxen.android.data.ExternalInputDevice
import com.lyravoxen.android.data.ExternalInputDeviceMonitor
import com.lyravoxen.android.data.DesktopInputMode
import com.lyravoxen.android.data.DesktopInputModeStore
import com.lyravoxen.android.data.DesktopInputModePolicy
import com.lyravoxen.android.data.TouchpadGesturePolicy
import com.lyravoxen.android.data.ExternalDesktopCommand
import com.lyravoxen.android.data.ExternalDesktopCommandReadiness
import com.lyravoxen.android.data.ExternalDesktopCommandConsumer
import com.lyravoxen.android.data.OfflinePlaybackQueuePolicy
import com.lyravoxen.android.data.DesktopRequestItem
import com.lyravoxen.android.data.DesktopOfflineItem
import com.lyravoxen.android.data.DesktopBibleBook
import com.lyravoxen.android.data.DesktopBibleVersion
import com.lyravoxen.android.data.DesktopSnapshot
import com.lyravoxen.android.data.DesktopLayoutProfile
import com.lyravoxen.android.data.WebDesktopReceiverHolder
import com.lyravoxen.android.data.AndroidLibraryStore
import com.lyravoxen.android.data.AndroidSettingsRepository
import com.lyravoxen.android.data.BibleBookItem
import com.lyravoxen.android.data.BibleChapterData
import com.lyravoxen.android.data.BibleRepository
import com.lyravoxen.android.data.RemoteControlClient
import com.lyravoxen.android.data.RemoteControlAction
import com.lyravoxen.android.data.RemoteControlCommandExecutor
import com.lyravoxen.android.data.RemoteLiveStateParser
import com.lyravoxen.android.data.DesktopRepository
import com.lyravoxen.android.data.RequestCommandAckPolicy
import com.lyravoxen.android.data.RequestTokenVault
import com.lyravoxen.android.data.RemoteControlPinVault
import com.lyravoxen.android.data.SavedSong
import com.lyravoxen.android.data.SavedSongIdentityPolicy
import com.lyravoxen.android.data.AudioQueueStore
import com.lyravoxen.android.data.AudioQueueRestorePolicy
import com.lyravoxen.android.data.LyricTimingPolicy
import com.lyravoxen.android.data.LibraryFolderPolicy
import com.lyravoxen.android.data.PreparedNextSong
import com.lyravoxen.android.data.PreparedNextSongStore
import com.lyravoxen.android.data.AiPreparationMode
import com.lyravoxen.android.data.AiPreparationStage
import com.lyravoxen.android.data.AiPreparationPriority
import com.lyravoxen.android.data.CloudRequestStore
import com.lyravoxen.android.data.CloudRequestsClient
import com.lyravoxen.android.data.RequestSyncPolicy
import com.lyravoxen.android.data.SongRequest
import com.lyravoxen.android.data.OfflineRequestStore
import com.lyravoxen.android.data.OfflineRequestCleanupScheduler
import com.lyravoxen.android.data.OfflineRequestCopy
import com.lyravoxen.android.data.OfflineMutationResult
import com.lyravoxen.android.data.OfflineRequestPolicy
import kotlinx.coroutines.delay
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import kotlinx.coroutines.sync.Mutex
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.core.content.ContextCompat
import androidx.media3.common.MediaItem
import androidx.media3.common.MediaMetadata
import androidx.media3.common.Player
import androidx.media3.session.MediaController
import androidx.media3.session.SessionToken
import kotlinx.coroutines.launch
import kotlinx.coroutines.flow.collect
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.lifecycleScope
import androidx.lifecycle.repeatOnLifecycle
import java.io.Closeable
import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.atomic.AtomicInteger

private enum class Workspace(val label: String) {
    LIVE("Ao vivo"), LYRICS("Letras"), NEXT("Próxima"), BIBLE("Bíblia"), HELP("Ajuda"), REQUESTS("Pedidos"), OFFLINE_LIBRARY("Biblioteca Offline")
}
private val Navy = Color(0xFF07172E)
private val Panel = Color(0xFF102744)
private val Cyan = Color(0xFF20D5E8)
private val Muted = Color(0xFF9CB2C9)

class MainActivity : ComponentActivity() {
    private var inputDeviceMonitor: ExternalInputDeviceMonitor? = null
    private var connectedInputDevices by mutableStateOf<List<ExternalInputDevice>>(emptyList())
    private val powerRepository by lazy { DevicePowerRepository.get(applicationContext) }
    private var powerLease: Closeable? = null
    private val frameHealthMonitor by lazy { FrameHealthMonitor() }
    private var powerSnapshot by mutableStateOf(DevicePowerSnapshot())

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        inputDeviceMonitor = ExternalInputDeviceMonitor(applicationContext) { devices -> connectedInputDevices = devices }
        (application as LyravoxenApplication).graph.desktopCommandReadiness.beginActivitySession()
        lifecycleScope.launch {
            repeatOnLifecycle(Lifecycle.State.STARTED) {
                powerRepository.snapshot.collect { powerSnapshot = it }
            }
        }
        // Freeze Guardian: surface accidental disk/network work on the UI thread in debug builds.
        if (applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0) {
            StrictMode.setThreadPolicy(
                StrictMode.ThreadPolicy.Builder()
                    .detectDiskReads()
                    .detectDiskWrites()
                    .detectNetwork()
                    .penaltyLog()
                    .build()
            )
        }
        // ApplicationExitInfo is optional diagnostics: query only in debug and always off main.
        if (applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0) {
            lifecycleScope.launch {
                ProcessExitDiagnostics.readLatest(applicationContext).forEach { diagnostic ->
                    Log.i("LyravoxenExitDiagnostics", diagnostic.toSafeLogLine())
                }
            }
        }
        runCatching { OfflineRequestCleanupScheduler.ensureScheduled(applicationContext) }
        val appGraph = (application as LyravoxenApplication).graph
        setContent { LyravoxenWorkspace(appGraph.libraryStore, powerSnapshot, connectedInputDevices) }
    }

    override fun onStart() {
        super.onStart()
        inputDeviceMonitor?.start()
        if (powerLease == null) powerLease = powerRepository.acquire()
        frameHealthMonitor.start(window)
    }

    override fun onStop() {
        inputDeviceMonitor?.stop()
        val frameHealth = frameHealthMonitor.stop()
        if (applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0 && frameHealth != null) {
            Log.d("LyravoxenFrameHealth", frameHealth.toDebugSummary())
        }
        powerLease?.close()
        powerLease = null
        super.onStop()
    }

    override fun onDestroy() {
        inputDeviceMonitor?.close()
        inputDeviceMonitor = null
        frameHealthMonitor.close()
        WebDesktopReceiverHolder.instance.stop()
        super.onDestroy()
    }
}

@Composable
private fun LyravoxenWorkspace(store: AndroidLibraryStore, powerSnapshot: DevicePowerSnapshot, connectedInputDevices: List<ExternalInputDevice>) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val appGraph = remember(context) {
        (context.applicationContext as LyravoxenApplication).graph
    }
    val workloadPolicy = remember(powerSnapshot) { DevicePowerPolicy.resolve(powerSnapshot) }
    val clipboardManager = androidx.compose.ui.platform.LocalClipboardManager.current
    val settingsRepository = appGraph.settingsRepository
    val persistedSettings by produceState<com.lyravoxen.android.data.LyravoxenSettings?>(initialValue = null, settingsRepository) {
        settingsRepository.settings.collect { value = it }
    }
    var settingsLoaded by remember { mutableStateOf(false) }
    val requestTokenVault = appGraph.requestTokenVault
    val remotePinVault = appGraph.remotePinVault
    var selected by rememberSaveable { mutableStateOf(Workspace.LIVE.name) }
    var light by remember { mutableStateOf(false) }
    var address by remember { mutableStateOf("") }
    var pin by remember { mutableStateOf("") }
    var pinLoaded by remember { mutableStateOf(false) }
    var pinEdited by remember { mutableStateOf(false) }
    var remoteStatus by remember { mutableStateOf("Configure o endereço e o PIN do Lyravoxen no computador.") }
    var title by rememberSaveable { mutableStateOf("") }
    var artist by rememberSaveable { mutableStateOf("") }
    var author by rememberSaveable { mutableStateOf("") }
    var libraryFolder by rememberSaveable { mutableStateOf("") }
    var url by rememberSaveable { mutableStateOf("") }
    var lyrics by rememberSaveable { mutableStateOf("") }
    var search by rememberSaveable { mutableStateOf("") }
    var currentBlock by rememberSaveable { mutableIntStateOf(0) }
    var lyricCueTimesMs by remember { mutableStateOf(emptyList<Long>()) }
    var lyricLeadOffsetMs by rememberSaveable { mutableStateOf(0L) }
    var currentAudioPositionMs by remember { mutableStateOf(0L) }
    var projectedText by rememberSaveable { mutableStateOf("A prévia local aparecerá aqui") }
    var savedSongs by remember { mutableStateOf(emptyList<SavedSong>()) }
    var editingSavedSongId by rememberSaveable { mutableStateOf<String?>(null) }
    var songDraftGeneration by remember { mutableIntStateOf(0) }
    var isSavingSong by remember { mutableStateOf(false) }
    var libraryBackupStatus by remember { mutableStateOf("Backup da biblioteca: ainda não exportado.") }
    var preparedNextSongs by remember { mutableStateOf(emptyList<PreparedNextSong>()) }
    var busy by remember { mutableStateOf(false) }
    var bibleBooks by remember { mutableStateOf(emptyList<BibleBookItem>()) }
    var bibleVersion by rememberSaveable { mutableStateOf("alm1911") }
    var bibleReference by rememberSaveable { mutableStateOf("João 3:16") }
    var bibleChapter by remember { mutableStateOf<BibleChapterData?>(null) }
    var bibleStatus by remember { mutableStateOf("Toque em Carregar livros para consultar a Bíblia.") }
    var bibleBusy by remember { mutableStateOf(false) }
    var bibleBookIndex by remember { mutableIntStateOf(-1) }
    var chapterNumber by remember { mutableIntStateOf(1) }
    val remote = appGraph.remoteControlClient
    val remoteCommandExecutor = appGraph.remoteControlCommandExecutor
    val requestStore = appGraph.cloudRequestStore
    val preparedNextStore = appGraph.preparedNextSongStore
    val desktopCommandReadiness = appGraph.desktopCommandReadiness
    val offlineRequestStore = appGraph.offlineRequestStore
    val offlineLibraryRefreshService = appGraph.offlineLibraryRefreshService
    var offlineCopies by remember { mutableStateOf(offlineLibraryRefreshService.snapshots.value.copies) }
    var offlineStorageWarning by remember { mutableStateOf(offlineLibraryRefreshService.snapshots.value.storageWarning.orEmpty()) }
    var offlineUnavailableIds by remember { mutableStateOf(offlineLibraryRefreshService.snapshots.value.unavailableIds) }
    var offlineTtlDays by remember { mutableIntStateOf(14) }
    var offlineBusyId by remember { mutableStateOf("") }
    var offlinePlayingPath by rememberSaveable { mutableStateOf<String?>(null) }
    val requestClient = appGraph.cloudRequestsClient
    val requestSyncMutex = appGraph.requestSyncMutex
    var requestUrl by rememberSaveable { mutableStateOf(CloudRequestsClient.DEFAULT_BASE_URL) }
    var requestToken by remember { mutableStateOf("") }
    var requestHasLegacyPlaintext by remember { mutableStateOf(false) }
    var requestAuto by remember { mutableStateOf(true) }
    var requests by remember { mutableStateOf(emptyList<SongRequest>()) }
    var requestStatus by remember { mutableStateOf("Carregando configuração segura de pedidos…") }
    var requestBusy by remember { mutableStateOf(false) }
    var projectionStatus by remember { mutableStateOf("Tela externa ainda não aberta.") }
    fun applyOfflineSnapshot(snapshot: com.lyravoxen.android.data.OfflineLibrarySnapshot) {
        offlineCopies = snapshot.copies
        offlineUnavailableIds = snapshot.unavailableIds
        offlineStorageWarning = snapshot.storageWarning.orEmpty()
    }
    LaunchedEffect(offlineLibraryRefreshService) {
        offlineLibraryRefreshService.snapshots.collect { snapshot -> applyOfflineSnapshot(snapshot) }
    }
    LaunchedEffect(selected, title, artist, author, lyrics, projectedText, remoteStatus) {
        val section = runCatching { Workspace.valueOf(selected).label }.getOrDefault("Ao vivo")
        WebDesktopReceiverHolder.instance.update(
            DesktopSnapshot(
                section = section,
                title = title,
                artist = artist,
                author = author,
                lyrics = projectedText.takeIf { it.isNotBlank() && it != "A prévia local aparecerá aqui" } ?: lyrics,
                status = "Receptor local Lyravoxen"
            )
        )
    }
    LaunchedEffect(store, requestStore, requestTokenVault) {
        runCatching { store.all() }
            .onSuccess { savedSongs = it }
            .onFailure { error ->
                remoteStatus = "Não foi possível carregar a biblioteca local: ${error.message}"
            }
        runCatching { preparedNextStore.all() }
            .onSuccess { preparedNextSongs = it }
            .onFailure { error ->
                remoteStatus = "A fila local de próximas músicas está corrompida e foi preservada: ${error.message}"
            }
        var failures = 0
        var requestsLoaded = false
        while (!requestsLoaded) {
            runCatching { requestStore.all() }
                .onSuccess { loadedRequests ->
                    requests = loadedRequests
                    desktopCommandReadiness.markRequestsReady()
                    requestsLoaded = true
                }
                .onFailure { error ->
                    failures += 1
                    requestStatus = "A caixa local de pedidos ainda não pôde ser lida. Os comandos externos permanecem aguardando; nova tentativa automática. ${error.message ?: "erro desconhecido"}"
                    delay(RequestSyncPolicy.retryDelayMillis(failures))
                }
        }
        requestToken = requestTokenVault.load()
        requestHasLegacyPlaintext = requestTokenVault.hasLegacyPlaintext()
        requestStatus = when {
            requestHasLegacyPlaintext -> "A senha antiga ainda não foi migrada para o Android Keystore. Salve novamente para protegê-la."
            requestToken.isBlank() -> "Configure a senha do serviço para receber pedidos pela internet."
            else -> "Aguardando sincronização."
        }
    }
    val bible = appGraph.bibleRepository
    val bibleVersions = remember(bible) {
        bible.availableVersions().map { DesktopBibleVersion(it.first, it.second) }
    }
    val scope = rememberCoroutineScope()

    val exportLibraryBackup = rememberLauncherForActivityResult(
        ActivityResultContracts.CreateDocument("application/json")
    ) { uri ->
        if (uri == null) {
            libraryBackupStatus = "Exportação cancelada. A biblioteca local não foi alterada."
        } else {
            scope.launch {
                runCatching {
                    val json = store.exportBackup()
                    withContext(Dispatchers.IO) {
                        val output = context.contentResolver.openOutputStream(uri, "wt")
                            ?: error("Não foi possível abrir o destino escolhido.")
                        output.bufferedWriter(Charsets.UTF_8).use { it.write(json) }
                    }
                }.onSuccess {
                    libraryBackupStatus = "Backup exportado. Áudios são preservados como referências URI, não como arquivos embutidos."
                }.onFailure { error ->
                    libraryBackupStatus = "Falha ao exportar backup: ${error.message}"
                }
            }
        }
    }
    val importLibraryBackup = rememberLauncherForActivityResult(
        ActivityResultContracts.OpenDocument()
    ) { uri ->
        if (uri == null) {
            libraryBackupStatus = "Importação cancelada. A biblioteca local não foi alterada."
        } else {
            scope.launch {
                runCatching {
                    val json = withContext(Dispatchers.IO) {
                        val input = context.contentResolver.openInputStream(uri)
                            ?: error("Não foi possível abrir o arquivo selecionado.")
                        input.bufferedReader(Charsets.UTF_8).use { it.readText() }
                    }
                    store.mergeBackup(json)
                }.onSuccess { result ->
                    savedSongs = result.songs
                    libraryBackupStatus = "Backup mesclado: ${result.added} adicionadas, ${result.updated} atualizadas, ${result.unchanged} mantidas. Áudios usam referências URI."
                }.onFailure { error ->
                    libraryBackupStatus = "Falha ao importar backup; biblioteca local preservada: ${error.message}"
                }
            }
        }
    }
    LaunchedEffect(remotePinVault) {
        val storedPin = remotePinVault.load()
        if (!pinEdited) pin = storedPin
        if (remotePinVault.hasLegacyPlaintext()) {
            remoteStatus = "O PIN antigo ainda não foi migrado para o Android Keystore. Salve novamente para protegê-lo."
        }
        pinLoaded = true
    }
    LaunchedEffect(pin, pinLoaded, pinEdited) {
        if (!pinLoaded || !pinEdited) return@LaunchedEffect
        delay(600)
        if (!remotePinVault.save(pin)) {
            remoteStatus = "Não foi possível proteger o PIN do controle remoto. O valor anterior foi preservado."
        }
    }
    LaunchedEffect(settingsLoaded, pinLoaded) {
        if (settingsLoaded && pinLoaded) desktopCommandReadiness.markRemoteReady()
    }
    var audioController by remember { mutableStateOf<MediaController?>(null) }
    var audioPlaying by remember { mutableStateOf(false) }
    var currentAudioTrack by rememberSaveable { mutableStateOf("") }
    var localAudioUris by rememberSaveable { mutableStateOf("") }
    var localAudioName by rememberSaveable { mutableStateOf("") }
    var localAudioQueueTitles by remember { mutableStateOf<List<String>>(emptyList()) }
    var localAudioCurrentUri by rememberSaveable { mutableStateOf("") }
    var localAudioPositionMs by rememberSaveable { mutableStateOf(0L) }
    var localAudioWasPlaying by rememberSaveable { mutableStateOf(false) }
    var audioAutoAdvance by rememberSaveable { mutableStateOf(true) }
    var audioRepeatMode by rememberSaveable { mutableStateOf(Player.REPEAT_MODE_OFF) }
    var audioPlaybackStatus by rememberSaveable { mutableStateOf("") }
    LaunchedEffect(persistedSettings) {
        val settings = persistedSettings ?: return@LaunchedEffect
        if (!settingsLoaded) {
            light = settings.light
            address = settings.pcAddress
            offlineTtlDays = settings.offlineRequestTtlDays
            requestUrl = settings.requestsUrl
            requestAuto = settings.requestsAuto
            localAudioUris = settings.localAudioUris
            localAudioName = settings.localAudioName
            localAudioCurrentUri = settings.localAudioCurrentUri
            localAudioPositionMs = settings.localAudioPositionMs
            localAudioWasPlaying = settings.localAudioWasPlaying
            audioAutoAdvance = settings.audioAutoAdvance
            audioRepeatMode = settings.audioRepeatMode
            settingsLoaded = true
        }
    }
    val sessionToken = remember(context) {
        SessionToken(context, ComponentName(context, LocalAudioService::class.java))
    }
    val controllerFuture = remember(sessionToken) {
        MediaController.Builder(context, sessionToken).buildAsync()
    }
    DisposableEffect(controllerFuture) {
        controllerFuture.addListener({
            audioController = runCatching { controllerFuture.get() }.getOrNull()
        }, ContextCompat.getMainExecutor(context))
        onDispose { MediaController.releaseFuture(controllerFuture) }
    }
    fun refreshLocalQueueTitles(controller: MediaController?) {
        localAudioQueueTitles = if (controller == null) {
            AudioQueueStore.decode(localAudioUris).mapIndexed { index, uri ->
                Uri.parse(uri).lastPathSegment?.takeIf(String::isNotBlank) ?: "Faixa ${index + 1}"
            }
        } else {
            (0 until controller.mediaItemCount).map { index ->
                val item = controller.getMediaItemAt(index)
                item.mediaMetadata.title?.toString()?.takeIf(String::isNotBlank)
                    ?: item.localConfiguration?.uri?.lastPathSegment?.takeIf(String::isNotBlank)
                    ?: "Faixa ${index + 1}"
            }
        }
    }
    DisposableEffect(audioController) {
        val controller = audioController
        if (controller == null) {
            refreshLocalQueueTitles(null)
            onDispose { }
        } else {
            val listener = object : Player.Listener {
                override fun onIsPlayingChanged(isPlaying: Boolean) {
                    audioPlaying = isPlaying
                    val uri = controller.currentMediaItem?.localConfiguration?.uri?.toString().orEmpty()
                    if (uri.isNotBlank()) {
                        localAudioCurrentUri = uri
                        localAudioPositionMs = controller.currentPosition.coerceAtLeast(0L)
                        currentAudioPositionMs = localAudioPositionMs
                        localAudioWasPlaying = isPlaying
                        val position = localAudioPositionMs
                        scope.launch { settingsRepository.updateLocalAudioPosition(uri, position, isPlaying) }
                    }
                }
                override fun onTimelineChanged(timeline: androidx.media3.common.Timeline, reason: Int) {
                    refreshLocalQueueTitles(controller)
                }
                override fun onMediaItemTransition(mediaItem: MediaItem?, reason: Int) {
                    currentAudioTrack = mediaItem?.mediaMetadata?.title?.toString().orEmpty()
                    val uri = mediaItem?.localConfiguration?.uri?.toString().orEmpty()
                    if (uri.isNotBlank()) {
                        localAudioCurrentUri = uri
                        localAudioPositionMs = 0L
                        currentAudioPositionMs = 0L
                        localAudioWasPlaying = audioPlaying
                        scope.launch { settingsRepository.updateLocalAudioPosition(uri, 0L, audioPlaying) }
                    }
                    refreshLocalQueueTitles(controller)
                }
                override fun onPositionDiscontinuity(
                    oldPosition: Player.PositionInfo,
                    newPosition: Player.PositionInfo,
                    reason: Int
                ) {
                    val uri = controller.currentMediaItem?.localConfiguration?.uri?.toString().orEmpty()
                    val position = newPosition.positionMs.coerceAtLeast(0L)
                    currentAudioPositionMs = position
                    localAudioPositionMs = position
                    if (uri.isNotBlank()) {
                        localAudioCurrentUri = uri
                        localAudioWasPlaying = controller.isPlaying
                        scope.launch {
                            settingsRepository.updateLocalAudioPosition(uri, position, controller.isPlaying)
                        }
                    }
                    val blocks = splitStanzas(lyrics)
                    val activeBlock = LyricTimingPolicy.activeBlock(
                        lyricCueTimesMs, position, blocks.size, lyricLeadOffsetMs
                    )
                    if (activeBlock != null && activeBlock != currentBlock) {
                        currentBlock = activeBlock
                        projectedText = blocks.getOrNull(activeBlock).orEmpty()
                    }
                }
            }
            controller.addListener(listener)
            audioPlaying = controller.isPlaying
            currentAudioTrack = controller.currentMediaItem?.mediaMetadata?.title?.toString().orEmpty()
            localAudioCurrentUri = controller.currentMediaItem?.localConfiguration?.uri?.toString().orEmpty()
            currentAudioPositionMs = controller.currentPosition.coerceAtLeast(0L)
            refreshLocalQueueTitles(controller)
            onDispose { controller.removeListener(listener) }
        }
    }
    LaunchedEffect(audioController, audioAutoAdvance, audioRepeatMode, settingsLoaded) {
        val controller = audioController ?: return@LaunchedEffect
        if (!settingsLoaded) return@LaunchedEffect
        runCatching { controller.repeatMode = audioRepeatMode }
        val future = controller.sendCustomCommand(
            LocalAudioSessionCommands.setAutoAdvance,
            Bundle().apply { putBoolean(LocalAudioSessionCommands.EXTRA_ENABLED, audioAutoAdvance) }
        )
        future.addListener({
            val result = runCatching { future.get() }.getOrNull()
            audioPlaybackStatus = if (result?.resultCode == androidx.media3.session.SessionResult.RESULT_SUCCESS) {
                ""
            } else {
                "Não foi possível aplicar as opções de reprodução."
            }
        }, ContextCompat.getMainExecutor(context))
    }
    LaunchedEffect(audioController, audioPlaying, lyrics, lyricCueTimesMs, lyricLeadOffsetMs) {
        val controller = audioController ?: return@LaunchedEffect
        while (audioPlaying) {
            val position = controller.currentPosition.coerceAtLeast(0L)
            // Keep lyric transitions responsive while limiting broad Compose recomposition
            // to four UI clock updates per second on lower-end phones.
            if (position / 250L != currentAudioPositionMs / 250L) {
                currentAudioPositionMs = position
            }
            val activeBlock = LyricTimingPolicy.activeBlock(
                lyricCueTimesMs, position, splitStanzas(lyrics).size, lyricLeadOffsetMs
            )
            if (activeBlock != null && activeBlock != currentBlock) {
                currentBlock = activeBlock
                projectedText = splitStanzas(lyrics).getOrNull(activeBlock).orEmpty()
            }
            delay(100)
        }
    }
    LaunchedEffect(audioController, audioPlaying) {
        val controller = audioController ?: return@LaunchedEffect
        while (audioPlaying) {
            delay(15_000)
            val uri = controller.currentMediaItem?.localConfiguration?.uri?.toString().orEmpty()
            if (uri.isNotBlank()) {
                localAudioCurrentUri = uri
                localAudioPositionMs = controller.currentPosition.coerceAtLeast(0L)
                currentAudioPositionMs = localAudioPositionMs
                localAudioWasPlaying = true
                settingsRepository.updateLocalAudioPosition(uri, localAudioPositionMs, wasPlaying = true)
            }
        }
    }
    LaunchedEffect(audioController, localAudioUris, settingsLoaded, localAudioCurrentUri, localAudioPositionMs, localAudioWasPlaying) {
        if (!settingsLoaded) return@LaunchedEffect
        val controller = audioController
        val uris = AudioQueueStore.decode(localAudioUris)
        val activeUris = if (controller == null) emptyList() else
            (0 until controller.mediaItemCount).mapNotNull { index ->
                controller.getMediaItemAt(index).localConfiguration?.uri?.toString()
            }
        val queueAlreadyMatches = AudioQueueStore.matches(uris, activeUris)
        if (controller != null && uris.isEmpty() && controller.mediaItemCount > 0) {
            controller.pause()
            controller.clearMediaItems()
            localAudioQueueTitles = emptyList()
        } else if (controller != null && uris.isNotEmpty() && !queueAlreadyMatches) {
            runCatching {
                val restorePlan = AudioQueueRestorePolicy.resolve(
                    uris, localAudioCurrentUri, localAudioPositionMs, localAudioWasPlaying
                ) ?: return@runCatching
                controller.setMediaItems(
                    restorePlan.mediaUris.map { buildLocalAudioMediaItem(context, Uri.parse(it)) },
                    restorePlan.startIndex,
                    restorePlan.startPositionMs
                )
                localAudioPositionMs = restorePlan.startPositionMs
                currentAudioPositionMs = restorePlan.startPositionMs
                localAudioWasPlaying = restorePlan.resumePlayback
                controller.prepare()
                if (restorePlan.resumePlayback) controller.play()
            }
        } else if (controller == null) {
            refreshLocalQueueTitles(null)
        }
    }
    DisposableEffect(audioController, lyrics, selected) {
        ExternalDesktopAudioBridge.onToggle = {
            val controller = audioController
            if (controller?.isPlaying == true) controller.pause()
            else controller?.let {
                if (it.playbackState == Player.STATE_ENDED) it.seekTo(0)
                it.play()
            }
        }
        ExternalDesktopAudioBridge.onPrevious = { audioController?.seekToPreviousMediaItem() }
        ExternalDesktopAudioBridge.onNext = { audioController?.seekToNextMediaItem() }
        ExternalDesktopAudioBridge.onSectionSelected = { section ->
            selected = Workspace.values().firstOrNull { it.label == section }?.name ?: selected
        }
        ExternalDesktopAudioBridge.onBlockStep = { delta ->
            val blocks = splitStanzas(lyrics)
            if (blocks.isNotEmpty()) {
                currentBlock = (currentBlock + delta).coerceIn(0, blocks.lastIndex)
                projectedText = blocks[currentBlock]
            }
        }
        onDispose {
            ExternalDesktopAudioBridge.onToggle = null
            ExternalDesktopAudioBridge.onPrevious = null
            ExternalDesktopAudioBridge.onNext = null
            ExternalDesktopAudioBridge.onSectionSelected = null
            ExternalDesktopAudioBridge.onBlockStep = null
        }
    }
    fun persistAudioQueue(uris: List<String>) {
        localAudioUris = AudioQueueStore.encode(uris)
        localAudioName = if (uris.isEmpty()) "" else "${uris.size} faixa(s) na fila local"
        scope.launch { settingsRepository.updateLocalAudioQueue(localAudioUris, localAudioName) }
        refreshLocalQueueTitles(audioController)
    }
    val audioPicker = rememberLauncherForActivityResult(ActivityResultContracts.OpenMultipleDocuments()) { uris ->
        if (uris.isNotEmpty()) {
            uris.forEach { uri ->
                runCatching {
                    context.contentResolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION)
                }
            }
            val selectedUris = AudioQueueStore.decode(AudioQueueStore.encode(uris.map { it.toString() }))
            persistAudioQueue(selectedUris)
            localAudioCurrentUri = selectedUris.firstOrNull().orEmpty()
            localAudioPositionMs = 0L
            localAudioWasPlaying = true
            scope.launch { settingsRepository.updateLocalAudioPosition(localAudioCurrentUri, 0L, wasPlaying = true) }
            val mediaItems = selectedUris.map { uri -> buildLocalAudioMediaItem(context, Uri.parse(uri)) }
            currentAudioTrack = mediaItems.firstOrNull()?.mediaMetadata?.title?.toString().orEmpty()
            audioController?.run {
                setMediaItems(mediaItems, 0, 0L)
                prepare()
                play()
            }
        }
    }
    val audioAddPicker = rememberLauncherForActivityResult(ActivityResultContracts.OpenMultipleDocuments()) { uris ->
        if (uris.isNotEmpty()) {
            uris.forEach { uri ->
                runCatching {
                    context.contentResolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION)
                }
            }
            val existing = AudioQueueStore.decode(localAudioUris)
            val merged = AudioQueueStore.append(existing, uris.map { it.toString() })
            val additions = merged.filterNot(existing.toSet()::contains)
            persistAudioQueue(merged)
            audioController?.addMediaItems(additions.map { buildLocalAudioMediaItem(context, Uri.parse(it)) })
        }
    }
    fun removeLocalAudioAt(index: Int) {
        val current = AudioQueueStore.decode(localAudioUris)
        if (index !in current.indices) return
        val updated = AudioQueueStore.removeAt(current, index)
        val nextCurrent = if (localAudioCurrentUri in updated) localAudioCurrentUri
            else updated.getOrNull(index.coerceAtMost(updated.lastIndex)).orEmpty()
        persistAudioQueue(updated)
        if (nextCurrent != localAudioCurrentUri) localAudioPositionMs = 0L
        localAudioCurrentUri = nextCurrent
        audioController?.let { controller ->
            if (index in 0 until controller.mediaItemCount) controller.removeMediaItem(index)
        }
        if (updated.isEmpty()) localAudioWasPlaying = false
        scope.launch { settingsRepository.updateLocalAudioPosition(nextCurrent, localAudioPositionMs, localAudioWasPlaying) }
    }
    fun moveLocalAudio(fromIndex: Int, toIndex: Int) {
        val current = AudioQueueStore.decode(localAudioUris)
        val updated = AudioQueueStore.move(current, fromIndex, toIndex)
        if (updated == current) return
        persistAudioQueue(updated)
        audioController?.let { controller ->
            if (fromIndex in 0 until controller.mediaItemCount && toIndex in 0 until controller.mediaItemCount) {
                controller.moveMediaItem(fromIndex, toIndex)
            }
        }
    }
    fun toggleAudioAutoAdvance() {
        audioAutoAdvance = !audioAutoAdvance
        scope.launch { settingsRepository.updateLocalAudioPlaybackSettings(audioAutoAdvance, audioRepeatMode) }
    }
    fun cycleAudioRepeatMode() {
        audioRepeatMode = when (audioRepeatMode) {
            Player.REPEAT_MODE_OFF -> Player.REPEAT_MODE_ALL
            Player.REPEAT_MODE_ALL -> Player.REPEAT_MODE_ONE
            else -> Player.REPEAT_MODE_OFF
        }
        scope.launch { settingsRepository.updateLocalAudioPlaybackSettings(audioAutoAdvance, audioRepeatMode) }
    }
    fun loadSavedSong(song: SavedSong) {
        songDraftGeneration += 1
        editingSavedSongId = song.id
        title = song.title
        artist = song.artist
        author = song.author
        libraryFolder = song.folder
        url = song.url
        lyrics = song.lyrics
        val savedUris = AudioQueueStore.decode(song.audioUris)
        localAudioUris = AudioQueueStore.encode(savedUris)
        localAudioName = if (savedUris.isEmpty()) "" else "${savedUris.size} faixa(s) vinculada(s) à música"
        localAudioCurrentUri = savedUris.firstOrNull().orEmpty()
        localAudioPositionMs = 0L
        localAudioWasPlaying = false
        currentAudioTrack = ""
        currentBlock = 0
        lyricCueTimesMs = LyricTimingPolicy.normalize(song.timingCuesMs, splitStanzas(song.lyrics).size)
        lyricLeadOffsetMs = LyricTimingPolicy.normalizeLeadOffset(song.leadOffsetMs)
        currentAudioPositionMs = 0L
        projectedText = splitStanzas(song.lyrics).firstOrNull().orEmpty()
        scope.launch {
            settingsRepository.updateLocalAudioQueue(localAudioUris, localAudioName)
            settingsRepository.updateLocalAudioPosition(localAudioCurrentUri, 0L, wasPlaying = false)
        }
        audioController?.let { controller ->
            if (savedUris.isEmpty()) {
                controller.pause()
                controller.clearMediaItems()
            } else {
                controller.setMediaItems(savedUris.map { buildLocalAudioMediaItem(context, Uri.parse(it)) }, 0, 0L)
                controller.prepare()
            }
        }
    }

    fun startNewSong() {
        songDraftGeneration += 1
        editingSavedSongId = null
        title = ""
        artist = ""
        author = ""
        libraryFolder = ""
        url = ""
        lyrics = ""
        lyricCueTimesMs = emptyList()
        lyricLeadOffsetMs = 0L
        currentBlock = 0
        projectedText = "A prévia local aparecerá aqui"
        remoteStatus = "Novo cadastro de letra. Informe os dados e salve no aparelho."
    }

    val bg = if (light) Color(0xFFF1F5FA) else Navy
    val surface = if (light) Color.White else Panel
    val fg = if (light) Color(0xFF14243A) else Color(0xFFEAF4FF)
    val accent = if (light) Color(0xFF087F9D) else Cyan

    fun saveSettings() {
        scope.launch { settingsRepository.updateRemoteSettings(light, address) }
    }
    fun send(command: String, argument: String = "", done: (String) -> Unit = { remoteStatus = it }) {
        scope.launch {
            remoteCommandExecutor.executeRaw(
                command = command,
                argument = argument,
                sender = { allowedCommand, allowedArgument -> remote.command(address, pin, allowedCommand, allowedArgument) },
                onBusyChanged = { busy = it }
            ).onSuccess(done).onFailure { done("Falha: ${it.message}") }
        }
    }
    fun applyRemoteLiveState(payload: String) {
        RemoteLiveStateParser.parse(payload).onSuccess { state ->
            DesktopRepository.updateRemoteLiveState(state)
            remoteStatus = if (state.title.isBlank() || state.playbackState == "parada") {
                "Estado do computador atualizado: nenhuma música tocando."
            } else {
                "Computador: ${state.title} · ${state.playbackState}"
            }
        }.onFailure { error ->
            remoteStatus = "Não foi possível interpretar o estado do computador: ${error.message ?: "resposta inválida"}"
        }
    }
    fun sendRemote(action: RemoteControlAction) = scope.launch {
        remoteCommandExecutor.execute(
            action = action,
            sender = { allowedCommand, allowedArgument -> remote.command(address, pin, allowedCommand, allowedArgument) },
            onBusyChanged = { busy = it }
        ).onSuccess { response ->
            if (action == RemoteControlAction.RefreshState) {
                applyRemoteLiveState(response)
            } else {
                remoteStatus = response
                val refreshLiveState = action != RemoteControlAction.ClearBibleProjection &&
                    action !is RemoteControlAction.ProjectBibleReference
                if (refreshLiveState) {
                    remoteCommandExecutor.execute(
                        action = RemoteControlAction.RefreshState,
                        sender = { command, argument -> remote.command(address, pin, command, argument) },
                        onBusyChanged = { busy = it }
                    ).onSuccess(::applyRemoteLiveState)
                        .onFailure { remoteStatus = "Comando enviado, mas não foi possível atualizar o estado: ${it.message ?: "erro desconhecido"}" }
                }
            }
        }.onFailure { remoteStatus = "Falha no controle remoto: ${it.message ?: "erro desconhecido"}" }
    }
    suspend fun syncCloudRequests(force: Boolean = false): Boolean {
        if (requestUrl.isBlank() || requestToken.isBlank()) {
            requestStatus = "Configure o endereço e a senha do serviço de pedidos."
            return false
        }
        if (!requestSyncMutex.tryLock()) return true
        requestBusy = true
        return try {
            val version = if (force) "" else requestStore.cloudVersion()
            requestClient.fetch(requestUrl, requestToken, version).fold(
                onSuccess = { batch ->
                    runCatching {
                        val added = requestStore.merge(batch)
                        // Read back the committed inbox before advancing the cloud cursor.
                        val updatedRequests = requestStore.all()
                        requestStore.setCloudVersion(batch.version)
                        requests = updatedRequests
                        requestStatus = if (added > 0) "Conectado • " + added + " novo(s) pedido(s)." else "Conectado • lista atualizada."
                        true
                    }.getOrElse { storageError ->
                        requestStatus = "O serviço respondeu, mas não foi possível confirmar o salvamento local. A versão recebida não foi confirmada; tente novamente. ${storageError.message ?: ""}"
                        false
                    }
                },
                onFailure = { error ->
                    requestStatus = "Sem conexão com o serviço. Pedidos já recebidos continuam salvos neste aparelho. " + (error.message ?: "")
                    false
                }
            )
        } finally {
            requestBusy = false
            requestSyncMutex.unlock()
        }
    }

    fun saveRequestSettings() {
        val normalized = CloudRequestsClient.normalizeBaseUrl(requestUrl)
        val safeToken = CloudRequestsClient.safeToken(requestToken)
        if (requestUrl.isNotBlank() && normalized.isBlank()) {
            requestStatus = "Endereço inválido. Informe o endereço HTTPS do serviço Cloudflare."
            return
        }
        if (safeToken.isNotBlank() && safeToken.length < 12) {
            requestStatus = "A senha do serviço precisa ter pelo menos 12 letras ou números."
            return
        }
        scope.launch {
            val tokenSaved = if (safeToken.isBlank()) requestTokenVault.clear() else requestTokenVault.save(safeToken)
            if (!tokenSaved) {
                requestStatus = "Não foi possível proteger a senha no Android Keystore. A configuração anterior foi preservada."
                return@launch
            }
            requestUrl = normalized
            requestToken = safeToken
            requestHasLegacyPlaintext = false
            settingsRepository.updateRequestSettings(requestUrl, requestAuto)
            if (requestToken.isBlank()) requestStatus = "Configure a senha do serviço de pedidos."
            else requestStatus = "Configuração de pedidos salva com proteção local."
        }
    }

    fun removeRequest(item: SongRequest) {
        // Removing an inbox entry is an explicit user action only. A saved offline copy is independent.
        scope.launch {
            runCatching {
                requestStore.remove(item.id)
                requestStore.all()
            }.onSuccess { updatedRequests ->
                requests = updatedRequests
                requestStatus = "Pedido removido da caixa local."
            }.onFailure { error ->
                requestStatus = "Não foi possível confirmar a remoção local. O pedido foi preservado: ${error.message ?: "erro desconhecido"}"
            }
        }
    }

    fun openRequest(item: SongRequest) = scope.launch {
        if (item.url.isBlank()) {
            requestStatus = "Este pedido não contém um link reconhecido. Confira o texto recebido."
            return@launch
        }
        runCatching { context.startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(item.url))) }
            .onFailure { requestStatus = "Não foi possível abrir o link: " + (it.message ?: "") }
    }

    fun prepareRequestAsNext(item: SongRequest) = scope.launch {
        val expectedVideoId = extractVideoId(item.url)
        if (expectedVideoId.isBlank()) {
            requestStatus = "O link não é um vídeo do YouTube. Abra o pedido para conferir."
            return@launch
        }
        if (address.isBlank() || pin.isBlank()) {
            requestStatus = "Conecte primeiro ao computador na aba Ao vivo para preparar a próxima música."
            return@launch
        }
        requestBusy = true
        try {
            remoteCommandExecutor.executeRaw(
                command = "setnext",
                argument = "0|" + item.url,
                sender = { command, argument -> remote.command(address, pin, command, argument) },
                onBusyChanged = { busy = it }
            ).onSuccess { message ->
                requestStatus = message
                if (RequestCommandAckPolicy.isSetNextAccepted(message, expectedVideoId)) removeRequest(item)
            }.onFailure { requestStatus = "Não foi possível enviar ao computador: " + (it.message ?: "") }
        } finally {
            requestBusy = false
        }
    }

    fun playOfflineCopy(copy: OfflineRequestCopy) = scope.launch {
        val verifiedCopy = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
            offlineRequestStore.findAny(copy.requestId)
        }?.takeIf { !OfflineRequestPolicy.isExpired(it.expiresAt, System.currentTimeMillis()) }
        if (verifiedCopy == null) {
            requestStatus = offlineRequestStore.storageWarning()
                ?: "A cópia offline expirou, foi removida ou não passou na verificação de integridade."
            return@launch
        }
        val controller = audioController
        if (controller == null) {
            requestStatus = "O player local ainda está conectando. Tente novamente."
            return@launch
        }
        val audioFile = File(verifiedCopy.localPath)
        val item = MediaItem.Builder()
            .setMediaId(OfflinePlaybackQueuePolicy.mediaId(verifiedCopy.requestId))
            .setUri(Uri.fromFile(audioFile))
            .setMediaMetadata(MediaMetadata.Builder().setTitle(verifiedCopy.title).build())
            .build()
        runCatching {
            val mediaIds = (0 until controller.mediaItemCount).map { index ->
                controller.getMediaItemAt(index).mediaId
            }
            val targetIndex = OfflinePlaybackQueuePolicy.targetIndex(mediaIds, verifiedCopy.requestId)
            if (OfflinePlaybackQueuePolicy.existingIndex(mediaIds, verifiedCopy.requestId) == null) {
                controller.addMediaItem(item)
            }
            controller.seekTo(targetIndex, 0L)
            controller.prepare()
            controller.play()
        }.onSuccess {
            offlinePlayingPath = verifiedCopy.localPath
            requestStatus = "Reproduzindo a cópia offline: ${verifiedCopy.title}"
        }.onFailure {
            requestStatus = "Não foi possível reproduzir a cópia offline: ${it.message ?: "erro desconhecido"}"
        }
    }

    fun removeOfflineCopy(copy: OfflineRequestCopy) = scope.launch {
        val controller = audioController
        val mediaId = OfflinePlaybackQueuePolicy.mediaId(copy.requestId)
        val playingIndex = controller?.currentMediaItemIndex?.takeIf { index ->
            index in 0 until controller.mediaItemCount &&
                controller.getMediaItemAt(index).mediaId == mediaId
        }
        if (playingIndex != null && controller?.isPlaying == true) {
            requestStatus = "Pause a reprodução antes de remover esta cópia offline."
            return@launch
        }
        offlineBusyId = copy.requestId
        try {
            val (removed, records, unavailable) = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                val didRemove = offlineRequestStore.remove(copy.requestId)
                val strictRecords = offlineRequestStore.allStrict()
                val missing = strictRecords.filterNot { File(it.localPath).isFile }.map { it.requestId }.toSet()
                Triple(didRemove, strictRecords, missing)
            }
            val playlistIndex = (0 until (controller?.mediaItemCount ?: 0)).firstOrNull { index ->
                controller?.getMediaItemAt(index)?.mediaId == mediaId
            }
            if (removed && playlistIndex != null) controller?.removeMediaItem(playlistIndex)
            offlineCopies = records
            offlineUnavailableIds = unavailable
            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
            if (removed && offlinePlayingPath == copy.localPath) offlinePlayingPath = null
            requestStatus = if (removed) "Cópia offline removida. O pedido remoto não foi alterado."
                else "A cópia offline não foi encontrada."
        } catch (error: Exception) {
            if (error is kotlinx.coroutines.CancellationException) throw error
            offlineStorageWarning = offlineRequestStore.storageWarning() ?: error.message.orEmpty()
            requestStatus = "A remoção não pôde ser confirmada pela leitura estrita do catálogo. Verifique a biblioteca antes de repetir."
        } finally {
            offlineBusyId = ""
        }
    }

    fun addRequestToQueue(item: SongRequest) = scope.launch {
        if (extractVideoId(item.url).isBlank()) {
            requestStatus = "O link não é um vídeo do YouTube."
            return@launch
        }
        if (address.isBlank() || pin.isBlank()) {
            requestStatus = "Conecte ao computador na aba Ao vivo para usar a fila remota."
            return@launch
        }
        requestBusy = true
        try {
            remoteCommandExecutor.execute(
                action = RemoteControlAction.AddNextToQueue(item.url),
                sender = { command, argument -> remote.command(address, pin, command, argument) },
                onBusyChanged = { busy = it }
            ).onSuccess { requestStatus = it }
                .onFailure { requestStatus = "Falha ao adicionar à fila: " + (it.message ?: "") }
        } finally {
            requestBusy = false
        }
    }

    fun saveRequestOffline(item: SongRequest) = scope.launch {
        if (item.url.isBlank()) {
            requestStatus = "Este pedido não possui um link direto para download. Associe um arquivo MP3/WAV local."
            return@launch
        }
        offlineBusyId = item.id
        requestStatus = "Salvando áudio no processo do aplicativo…"
        try {
            when (val result = offlineLibraryRefreshService.saveDirectAudio(item.id, item.name, item.url, offlineTtlDays)) {
                is OfflineMutationResult.Saved -> {
                    applyOfflineSnapshot(result.snapshot)
                    requestStatus = "Cópia offline confirmada; o pedido original foi mantido."
                }
                is OfflineMutationResult.Failed -> {
                    offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning.orEmpty()
                    requestStatus = result.reason
                }
                is OfflineMutationResult.RecoveryRequired -> {
                    offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning ?: result.reason
                    requestStatus = result.reason
                }
            }
        } catch (error: Exception) {
            if (error is kotlinx.coroutines.CancellationException) throw error
            offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning ?: error.message.orEmpty()
            requestStatus = "A operação offline foi interrompida antes da confirmação. Atualize a biblioteca para verificar se a cópia foi concluída."
        } finally {
            offlineBusyId = ""
        }
    }

    fun importRequestOffline(item: SongRequest, uri: Uri) = scope.launch {
        offlineBusyId = item.id
        requestStatus = "Importando áudio no processo do aplicativo…"
        try {
            when (val result = offlineLibraryRefreshService.importAudio(item.id, item.name, uri, offlineTtlDays)) {
                is OfflineMutationResult.Saved -> {
                    applyOfflineSnapshot(result.snapshot)
                    requestStatus = "Áudio local copiado para a biblioteca offline. O pedido original foi mantido."
                }
                is OfflineMutationResult.Failed -> {
                    offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning.orEmpty()
                    requestStatus = result.reason
                }
                is OfflineMutationResult.RecoveryRequired -> {
                    offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning ?: result.reason
                    requestStatus = result.reason
                }
            }
        } catch (error: Exception) {
            if (error is kotlinx.coroutines.CancellationException) throw error
            offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning ?: error.message.orEmpty()
            requestStatus = "A operação offline foi interrompida antes da confirmação. Atualize a biblioteca para verificar se a cópia foi concluída."
        } finally {
            offlineBusyId = ""
        }
    }

    fun refreshOfflineLibrary() = scope.launch {
        try {
            // The service owns the actual work in the Application process scope. This UI Job only
            // waits for the result so the command coordinator ACKs after a confirmed refresh.
            applyOfflineSnapshot(offlineLibraryRefreshService.refresh())
        } catch (error: Exception) {
            if (error is kotlinx.coroutines.CancellationException) throw error
            offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning
                ?: error.message.orEmpty()
            // Signal failure as cancellation: acknowledgeAfter() checks isCancelled and releases
            // the envelope for retry, without an unhandled launch exception crashing the Activity.
            throw kotlinx.coroutines.CancellationException(
                "A atualização offline falhou e o comando externo será tentado novamente."
            ).apply { initCause(error) }
        }
    }

    suspend fun fetchBibleChapter(version: String, book: BibleBookItem, chapter: Int) {
        if (chapter !in 1..book.chapters) {
            bibleStatus = "Capítulo fora do intervalo para ${book.name}."
            return
        }
        bibleStatus = "Carregando ${book.name} $chapter…"
        bible.chapter(version, book, chapter).onSuccess {
            bibleChapter = it
            bibleBookIndex = bibleBooks.indexOfFirst { candidate -> candidate.slug == book.slug }
            chapterNumber = chapter
            bibleReference = "${book.name} $chapter"
            bibleStatus = if (it.copyright.isBlank()) "Texto carregado" else it.copyright
        }.onFailure { bibleStatus = "Erro ao carregar capítulo: ${it.message}" }
    }

    fun loadBibleBooks() = scope.launch {
        if (bibleBusy) return@launch
        bibleBusy = true
        bibleStatus = "Carregando lista de livros…"
        try {
            bible.books().onSuccess {
                bibleBooks = it
                bibleStatus = "${it.size} livros disponíveis."
                if (bibleBookIndex !in it.indices) bibleBookIndex = -1
            }.onFailure { bibleStatus = "Não foi possível carregar: ${it.message}" }
        } finally {
            bibleBusy = false
        }
    }

    fun loadBibleChapter(book: BibleBookItem, chapter: Int) = scope.launch {
        if (bibleBusy) return@launch
        bibleBusy = true
        try {
            fetchBibleChapter(bibleVersion, book, chapter)
        } finally {
            bibleBusy = false
        }
    }

    fun loadBibleChapterBySlug(bookSlug: String, chapter: Int) = scope.launch {
        if (bibleBusy) return@launch
        bibleBusy = true
        try {
            var books = bibleBooks
            if (books.isEmpty()) {
                bibleStatus = "Carregando lista de livros…"
                books = bible.books().getOrElse { throw it }
                bibleBooks = books
            }
            val book = books.firstOrNull { it.slug == bookSlug }
                ?: error("O livro selecionado não está disponível na versão atual.")
            fetchBibleChapter(bibleVersion, book, chapter)
        } catch (error: Exception) {
            if (error is kotlinx.coroutines.CancellationException) throw error
            bibleStatus = "Não foi possível abrir a referência bíblica: ${error.message ?: "erro desconhecido"}"
        } finally {
            bibleBusy = false
        }
    }

    fun selectBibleVersion(versionId: String) = scope.launch {
        if (bibleBusy) return@launch
        if (bible.availableVersions().none { it.first == versionId }) {
            bibleStatus = "A versão bíblica selecionada não está disponível."
            return@launch
        }
        bibleVersion = versionId
        val currentBook = bibleBooks.getOrNull(bibleBookIndex)
        if (currentBook == null) {
            bibleStatus = "Versão alterada. Carregue os livros e selecione um capítulo."
            return@launch
        }
        bibleBusy = true
        try {
            fetchBibleChapter(versionId, currentBook, chapterNumber)
        } finally {
            bibleBusy = false
        }
    }

    LaunchedEffect(appGraph.desktopCommandCoordinator) {
        appGraph.desktopCommandCoordinator.pendingCommands.collect { pending ->
            var responded = false
            try {
                appGraph.desktopCommandReadiness.await(pending.command)
                val operation = when (val command = pending.command) {
                    is ExternalDesktopCommand.OpenRequest ->
                        requests.firstOrNull { it.id == command.requestId }?.let(::openRequest)
                            ?: run { requestStatus = "O pedido selecionado não está mais disponível."; null }
                    is ExternalDesktopCommand.PrepareRequestAsNext ->
                        requests.firstOrNull { it.id == command.requestId }?.let(::prepareRequestAsNext)
                            ?: run { requestStatus = "O pedido selecionado não está mais disponível."; null }
                    is ExternalDesktopCommand.AddRequestToQueue ->
                        requests.firstOrNull { it.id == command.requestId }?.let(::addRequestToQueue)
                            ?: run { requestStatus = "O pedido selecionado não está mais disponível."; null }
                    is ExternalDesktopCommand.SaveRequestOffline ->
                        requests.firstOrNull { it.id == command.requestId }?.let(::saveRequestOffline)
                            ?: run { requestStatus = "O pedido selecionado não está mais disponível."; null }
                    is ExternalDesktopCommand.PlayOfflineCopy ->
                        offlineCopies.firstOrNull { it.requestId == command.requestId }?.let(::playOfflineCopy)
                            ?: run { requestStatus = "A cópia offline selecionada não está mais disponível."; null }
                    is ExternalDesktopCommand.RemoveOfflineCopy ->
                        offlineCopies.firstOrNull { it.requestId == command.requestId }?.let(::removeOfflineCopy)
                            ?: run { requestStatus = "A cópia offline selecionada não está mais disponível."; null }
                    ExternalDesktopCommand.RefreshOfflineLibrary -> refreshOfflineLibrary()
                    ExternalDesktopCommand.LoadBibleBooks -> loadBibleBooks()
                    is ExternalDesktopCommand.LoadBibleChapter -> loadBibleChapterBySlug(command.bookSlug, command.chapter)
                    is ExternalDesktopCommand.SelectBibleVersion -> selectBibleVersion(command.versionId)
                    is ExternalDesktopCommand.RemoteControl -> sendRemote(command.action)
                }
                responded = pending.respond(operation)
            } catch (error: Exception) {
                if (error is kotlinx.coroutines.CancellationException) throw error
                requestStatus = "Comando externo não concluído; será tentado novamente. ${error.message ?: "erro desconhecido"}"
                responded = pending.fail(error)
            } finally {
                if (!responded) pending.fail(IllegalStateException("A sessão de interface foi encerrada antes do ACK."))
            }
        }
    }

    LaunchedEffect(offlineLibraryRefreshService) {
        var failures = 0
        var offlineLoaded = false
        while (!offlineLoaded) {
            try {
                // Readiness is released only after a process-owned strict refresh succeeds.
                val snapshot = offlineLibraryRefreshService.refresh()
                applyOfflineSnapshot(snapshot)
                desktopCommandReadiness.markOfflineReady()
                offlineLoaded = true
            } catch (error: Exception) {
                if (error is kotlinx.coroutines.CancellationException) throw error
                failures += 1
                offlineStorageWarning = offlineLibraryRefreshService.snapshots.value.storageWarning
                    ?: "A biblioteca offline ainda não pôde ser lida. Os comandos externos permanecem aguardando; nova tentativa automática. ${error.message ?: "erro desconhecido"}"
                delay(RequestSyncPolicy.retryDelayMillis(failures))
            }
        }
    }

    LaunchedEffect(requestAuto, requestUrl, requestToken, workloadPolicy.requestPollIntervalMs) {
        var failures = 0
        while (true) {
            if (requestAuto && requestUrl.isNotBlank() && requestToken.isNotBlank()) {
                val ok = syncCloudRequests()
                failures = if (ok) 0 else failures + 1
                delay(if (ok) workloadPolicy.requestPollIntervalMs else RequestSyncPolicy.retryDelayMillis(failures))
            } else {
                delay(maxOf(30_000L, workloadPolicy.requestPollIntervalMs))
            }
        }
    }

    DisposableEffect(requestClient, requestAuto, requestUrl, requestToken) {
        val connectivity = context.getSystemService(Context.CONNECTIVITY_SERVICE) as ConnectivityManager
        val callback = object : ConnectivityManager.NetworkCallback() {
            override fun onAvailable(network: Network) {
                scope.launch {
                    if (requestAuto && requestUrl.isNotBlank() && requestToken.isNotBlank()) {
                        requestStatus = "Rede disponível. Retomando a sincronização dos pedidos…"
                        syncCloudRequests()
                    }
                }
            }

            override fun onLost(network: Network) {
                val active = connectivity.activeNetwork
                val capabilities = active?.let { connectivity.getNetworkCapabilities(it) }
                if (capabilities?.hasCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET) != true) {
                    scope.launch {
                        requestStatus = "Sem conexão. A fila já recebida continua salva; a sincronização será retomada quando a rede voltar."
                    }
                }
            }
        }
        val networkRequest = NetworkRequest.Builder()
            .addCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET)
            .build()
        runCatching { connectivity.registerNetworkCallback(networkRequest, callback) }
        onDispose { runCatching { connectivity.unregisterNetworkCallback(callback) } }
    }

    fun deleteSavedSong(song: SavedSong) {
        scope.launch {
            runCatching { store.delete(song.id) }
                .onSuccess {
                    val wasEditingDeletedSong = editingSavedSongId == song.id
                    editingSavedSongId = SavedSongIdentityPolicy.afterSongDeleted(editingSavedSongId, song.id)
                    if (wasEditingDeletedSong) startNewSong()
                    runCatching { store.all() }
                        .onSuccess { refreshedSongs ->
                            savedSongs = refreshedSongs
                            if (!wasEditingDeletedSong) remoteStatus = "Música removida da biblioteca local."
                        }
                        .onFailure { error ->
                            remoteStatus = "Música excluída, mas a biblioteca não pôde ser atualizada: ${error.message}"
                        }
                }
                .onFailure { remoteStatus = "Falha ao excluir música: ${it.message}" }
        }
    }

    fun markCurrentLyricCue() {
        val count = splitStanzas(lyrics).size
        if (count == 0 || currentBlock !in 0 until count) return
        val position = audioController?.currentPosition?.coerceAtLeast(0L) ?: currentAudioPositionMs.coerceAtLeast(0L)
        currentAudioPositionMs = position
        localAudioPositionMs = position
        val cues = LyricTimingPolicy.normalize(lyricCueTimesMs, count).toMutableList()
        cues[currentBlock] = position
        lyricCueTimesMs = cues
        remoteStatus = "Tempo do bloco " + (currentBlock + 1) + " marcado em " + LyricTimingPolicy.formatTimestamp(position) + "."
    }

    fun clearLyricCues() {
        lyricCueTimesMs = List(splitStanzas(lyrics).size) { -1L }
    }

    fun saveSong(audioUris: String) {
        if (isSavingSong) {
            remoteStatus = "Aguarde a gravação atual terminar antes de salvar outra música."
            return
        }
        val generationAtStart = songDraftGeneration
        val now = System.currentTimeMillis()
        val id = SavedSongIdentityPolicy.resolve(editingSavedSongId, extractVideoId(url), now)
        // Capture every editable field before launching: later Compose state changes must not
        // alter the record associated with this save operation.
        val snapshot = SavedSong(
            id = id,
            title = title,
            artist = artist,
            url = url.trim(),
            lyrics = lyrics,
            updatedAt = now,
            audioUris = audioUris,
            author = author,
            timingCuesMs = LyricTimingPolicy.normalize(lyricCueTimesMs.toList(), splitStanzas(lyrics).size),
            leadOffsetMs = LyricTimingPolicy.normalizeLeadOffset(lyricLeadOffsetMs),
            folder = libraryFolder.trim()
        )
        // Reserve the stable ID synchronously so rapid taps cannot create timestamp-based duplicates.
        editingSavedSongId = id
        isSavingSong = true
        scope.launch {
            val result = runCatching {
                store.save(snapshot)
                store.all()
            }
            try {
                result.onSuccess { refreshedSongs ->
                    savedSongs = refreshedSongs
                    if (songDraftGeneration == generationAtStart) {
                        editingSavedSongId = id
                        remoteStatus = "Música salva na biblioteca local."
                    }
                }.onFailure { error ->
                    if (songDraftGeneration == generationAtStart) {
                        remoteStatus = "Falha ao salvar música: ${error.message}"
                    }
                }
            } finally {
                isSavingSong = false
            }
        }
    }
    fun enqueuePreparedNextSong(songTitle: String, songArtist: String, videoUrl: String) {
        if (songTitle.isBlank()) {
            remoteStatus = "Informe o título da música antes de adicioná-la à fila local."
            return
        }
        if (extractVideoId(videoUrl).isBlank()) {
            remoteStatus = "Informe um link válido do YouTube."
            return
        }
        scope.launch {
            val item = PreparedNextSong(
                id = extractVideoId(videoUrl) + "-" + System.currentTimeMillis(),
                title = songTitle,
                artist = songArtist,
                url = videoUrl.trim(),
                createdAt = System.currentTimeMillis()
            )
            runCatching { preparedNextStore.enqueue(item) }
                .onSuccess { preparedNextSongs = it; remoteStatus = "Próxima música salva na fila local deste aparelho." }
                .onFailure { remoteStatus = "Não foi possível salvar a próxima música: ${it.message}" }
        }
    }

    fun removePreparedNextSong(id: String) {
        scope.launch {
            runCatching { preparedNextStore.remove(id) }
                .onSuccess { preparedNextSongs = it }
                .onFailure { remoteStatus = "Não foi possível remover a música: ${it.message}" }
        }
    }

    fun movePreparedNextSong(fromIndex: Int, toIndex: Int) {
        scope.launch {
            runCatching { preparedNextStore.move(fromIndex, toIndex) }
                .onSuccess { preparedNextSongs = it }
                .onFailure { remoteStatus = "Não foi possível reordenar a fila: ${it.message}" }
        }
    }

    fun loadPreparedNextSong(song: PreparedNextSong) {
        songDraftGeneration += 1
        editingSavedSongId = SavedSongIdentityPolicy.afterPreparedNextSongLoaded()
        libraryFolder = ""
        title = song.title
        artist = song.artist
        author = ""
        url = song.url
        lyrics = ""
        lyricCueTimesMs = emptyList()
        lyricLeadOffsetMs = 0L
        currentBlock = 0
        projectedText = ""
        selected = Workspace.LYRICS.name
        remoteStatus = "Música carregada em Letras. Adicione a letra e associe o áudio local para sincronizar."
    }

    val externalDesktop = remember {
        lateinit var controller: ExternalDesktopController
        controller = ExternalDesktopController(
            context,
            onSectionSelected = { section ->
                selected = Workspace.values().firstOrNull { it.label == section }?.name ?: selected
            },
            onBlockStep = { delta ->
                val blocks = splitStanzas(lyrics)
                if (blocks.isNotEmpty()) {
                    currentBlock = (currentBlock + delta).coerceIn(0, blocks.lastIndex)
                    projectedText = blocks[currentBlock]
                }
            },
            onAudioToggle = { ExternalDesktopAudioBridge.onToggle?.invoke() },
            onAudioPrevious = { ExternalDesktopAudioBridge.onPrevious?.invoke() },
            onAudioNext = { ExternalDesktopAudioBridge.onNext?.invoke() },
            desktopContent = {
                val desktopBg = if (light) Color(0xFFF1F5FA) else Navy
                val desktopSurface = if (light) Color.White else Panel
                val desktopFg = if (light) Color(0xFF14243A) else Color(0xFFEAF4FF)
                val desktopAccent = if (light) Color(0xFF087F9D) else Cyan
                MaterialTheme(
                    colorScheme = if (light) lightColorScheme(primary = desktopAccent, background = desktopBg, surface = desktopSurface, onSurface = desktopFg, onBackground = desktopFg)
                    else darkColorScheme(primary = desktopAccent, background = desktopBg, surface = desktopSurface, onSurface = desktopFg, onBackground = desktopFg)
                ) {
                    BoxWithConstraints(Modifier.fillMaxSize().background(desktopBg)) {
                        val layoutTier = DesktopLayoutProfile.tier(maxWidth.value, maxHeight.value)
                        val compact = layoutTier == com.lyravoxen.android.data.DesktopLayoutTier.COMPACT
                        val desktopGutter = DesktopLayoutProfile.contentGutterDp(maxWidth.value, maxHeight.value).dp
                        val desktopRailWidth = DesktopLayoutProfile.navigationRailWidthDp(maxWidth.value, maxHeight.value).dp
                        val desktopMaxContentWidth = DesktopLayoutProfile.maxContentWidthDp(maxWidth.value).dp
                        val renderPanel: @Composable (Boolean) -> Unit = { wide ->
                            MainPanel(
                                selected, wide, desktopFg, desktopSurface, desktopAccent,
                                address, { address = it; saveSettings() },
                                pin, { pin = it; pinEdited = true; saveSettings() },
                                remoteStatus, busy, { send("state") }, { send("live") },
                                { command, arg -> send(command, arg) },
                                title, { title = it }, artist, { artist = it }, author, { author = it },
                                url, { url = it }, lyrics, { value ->
                                    if (lyrics != value) {
                                        lyrics = value
                                        lyricCueTimesMs = emptyList()
                                        currentBlock = 0
                                        projectedText = splitStanzas(value).firstOrNull().orEmpty()
                                    }
                                },
                                { saveSong(localAudioUris) },
                                savedSongs, { song -> loadSavedSong(song) },
                                { song -> deleteSavedSong(song) },
                                search, { search = it },
                                currentBlock, { idx, block -> currentBlock = idx; projectedText = block },
                                projectedText, bibleBooks, bibleVersion, { bibleVersion = it },
                                bibleReference, { bibleReference = it }, bibleChapter, bibleStatus,
                                { loadBibleBooks() }, { book, chapter -> loadBibleChapter(book, chapter) },
                                bibleBookIndex, chapterNumber,
                                { delta ->
                                    val index = (bibleBookIndex + delta).coerceIn(0, bibleBooks.lastIndex)
                                    bibleBooks.getOrNull(index)?.let { loadBibleChapter(it, 1) }
                                },
                                { delta ->
                                    bibleBooks.getOrNull(bibleBookIndex)?.let {
                                        loadBibleChapter(it, (chapterNumber + delta).coerceIn(1, it.chapters))
                                    }
                                },
                                { projectionStatus = controller.toggle() }, projectionStatus,
                                { audioPicker.launch(arrayOf("audio/*")) },
                                {
                                    if (audioController?.isPlaying == true) audioController?.pause()
                                    else audioController?.let {
                                        if (it.playbackState == Player.STATE_ENDED) it.seekTo(0)
                                        it.play()
                                    }
                                },
                                { audioController?.seekToPreviousMediaItem() },
                                { audioController?.seekToNextMediaItem() },
                                localAudioName, currentAudioTrack, audioPlaying,
                                AudioQueueStore.decode(localAudioUris).size,
                                queueItems = localAudioQueueTitles,
                                onAddAudio = { audioAddPicker.launch(arrayOf("audio/*")) },
                                onRemoveAudio = { removeLocalAudioAt(it) },
                                onMoveAudio = { from, to -> moveLocalAudio(from, to) },
                                audioRepeatMode = audioRepeatMode,
                                onCycleRepeatMode = { cycleAudioRepeatMode() },
                                audioAutoAdvance = audioAutoAdvance,
                                onToggleAudioAutoAdvance = { toggleAudioAutoAdvance() },
                                audioPlaybackStatus = audioPlaybackStatus,
                                lyricCueTimesMs = lyricCueTimesMs,
                                currentAudioPositionMs = currentAudioPositionMs,
                                lyricLeadOffsetMs = lyricLeadOffsetMs,
                                onMarkLyricCue = { markCurrentLyricCue() },
                                onClearLyricCues = { clearLyricCues() },
                                onLyricLeadOffsetChange = { lyricLeadOffsetMs = LyricTimingPolicy.normalizeLeadOffset(it) },
                                requestContent = { RequestsScreen(
                                fg = fg, surface = surface, accent = accent,
                                serviceUrl = requestUrl, onServiceUrl = { requestUrl = it },
                                token = requestToken, onToken = { requestToken = it },
                                autoSync = requestAuto, onAutoSync = { requestAuto = it; saveRequestSettings() },
                                status = requestStatus, busy = requestBusy, items = requests,
                                onSave = { saveRequestSettings() },
                                onTest = {
                                    scope.launch {
                                        val normalized = CloudRequestsClient.normalizeBaseUrl(requestUrl)
                                        val tokenValue = CloudRequestsClient.safeToken(requestToken)
                                        if (normalized.isBlank() || tokenValue.length < 12) {
                                            requestStatus = "Informe um endereço HTTPS e uma senha com pelo menos 12 caracteres."
                                        } else {
                                            requestBusy = true
                                            requestClient.ping(normalized, tokenValue).onSuccess {
                                                requestStatus = it
                                                syncCloudRequests(force = true)
                                            }.onFailure { requestStatus = it.message ?: "Falha ao testar conexão." }
                                            requestBusy = false
                                        }
                                    }
                                },
                                onSync = { scope.launch { syncCloudRequests(force = true) } },
                                onOpen = { openRequest(it) }, onPrepare = { prepareRequestAsNext(it) },
                                onQueue = { addRequestToQueue(it) },
                                onCopy = { clipboardManager.setText(androidx.compose.ui.text.AnnotatedString(it)) },
                                onRemove = { removeRequest(it) },
                                offlineCopies = offlineCopies,
                                offlineWarning = offlineStorageWarning,
                                offlineUnavailableIds = offlineUnavailableIds,
                                offlineTtlDays = offlineTtlDays,
                                offlineBusyId = offlineBusyId,
                                onOfflineTtlDays = { days ->
                                    if (days in setOf(7, 14, 30)) {
                                        offlineTtlDays = days
                                        scope.launch { settingsRepository.updateOfflineRequestTtlDays(days) }
                                    }
                                },
                                onSaveOffline = { item -> saveRequestOffline(item) },
                                onPlayOffline = { playOfflineCopy(it) },
                                onRemoveOffline = { removeOfflineCopy(it) },
                                onRefreshOffline = { refreshOfflineLibrary() },
                                onImportAudio = { item, uri -> importRequestOffline(item, uri) },
                                onImportRejected = { requestStatus = it }
                            ) }

                                ,
                                offlineLibraryContent = {
                                    OfflineLibraryScreen(
                                        copies = offlineCopies,
                                        warning = offlineStorageWarning,
                                        unavailableIds = offlineUnavailableIds,
                                        playingPath = offlinePlayingPath,
                                        onPlay = { playOfflineCopy(it) },
                                        onRemove = { removeOfflineCopy(it) },
                                        onRefresh = { refreshOfflineLibrary() }
                                    )
                                },
                                preparedNextSongs = preparedNextSongs,
                                onEnqueuePreparedSong = { songTitle, songArtist, videoUrl -> enqueuePreparedNextSong(songTitle, songArtist, videoUrl) },
                                onRemovePreparedSong = { removePreparedNextSong(it) },
                                onMovePreparedSong = { from, to -> movePreparedNextSong(from, to) },
                                onLoadPreparedSong = { loadPreparedNextSong(it) },
                                libraryFolder = libraryFolder,
                                onLibraryFolderChange = { libraryFolder = it },
                                onNewSong = { startNewSong() },
                                 onExportBackup = { exportLibraryBackup.launch("lyravoxen-backup.json") },
                                 onImportBackup = { importLibraryBackup.launch(arrayOf("application/json")) },
                                 backupStatus = libraryBackupStatus,
                                 connectedInputDevices = connectedInputDevices
                            
                            )
                        }
                        if (!compact) {
                            Row(
                                Modifier.fillMaxSize().padding(desktopGutter),
                                horizontalArrangement = Arrangement.spacedBy(desktopGutter)
                            ) {
                                Column(
                                    Modifier.width(desktopRailWidth).fillMaxHeight().background(desktopSurface, RoundedCornerShape(18.dp)).padding(desktopGutter)
                                ) {
                                    Text("LYRAVOXEN", color = desktopFg, fontSize = 21.sp, fontWeight = FontWeight.Black)
                                    Text("ANDROID • DESKTOP", color = desktopAccent, fontSize = 10.sp, fontWeight = FontWeight.Bold)
                                    HorizontalDivider(Modifier.padding(vertical = 10.dp), color = Muted.copy(alpha = .25f))
                                    Workspace.values().forEach { tab ->
                                        NavigationDrawerItem(
                                            label = { Text(tab.label) },
                                            selected = selected == tab.name,
                                            onClick = { selected = tab.name },
                                            modifier = Modifier.height(48.dp),
                                            colors = NavigationDrawerItemDefaults.colors(
                                                selectedContainerColor = desktopAccent.copy(alpha = .18f),
                                                selectedTextColor = desktopFg,
                                                unselectedTextColor = desktopFg
                                            )
                                        )
                                    }
                                    Spacer(Modifier.weight(1f))
                                    Row(verticalAlignment = Alignment.CenterVertically) {
                                        Text("Tema claro", color = desktopFg, modifier = Modifier.weight(1f), fontSize = 12.sp)
                                        Switch(light, { light = it; saveSettings() })
                                    }
                                }
                                Box(
                                    Modifier.weight(1f).fillMaxHeight(),
                                    contentAlignment = Alignment.TopCenter
                                ) {
                                    Column(Modifier.fillMaxHeight().widthIn(max = desktopMaxContentWidth).fillMaxWidth()) {
                                        Header(desktopFg, desktopAccent, true)
                                        Spacer(Modifier.height(10.dp))
                                        renderPanel(true)
                                    }
                                }
                            }
                        } else {
                            Column(
                                Modifier.fillMaxSize().padding(desktopGutter),
                                verticalArrangement = Arrangement.spacedBy(desktopGutter)
                            ) {
                                Header(desktopFg, desktopAccent, false)
                                Row(
                                    Modifier.fillMaxWidth().horizontalScroll(rememberScrollState()),
                                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                                ) {
                                    Workspace.values().forEach { tab ->
                                        FilterChip(
                                            selected = selected == tab.name,
                                            onClick = { selected = tab.name },
                                            label = { Text(tab.label) }
                                        )
                                    }
                                }
                                Row(verticalAlignment = Alignment.CenterVertically) {
                                    Text("Tema claro", color = desktopFg, modifier = Modifier.weight(1f), fontSize = 12.sp)
                                    Switch(light, { light = it; saveSettings() })
                                }
                                Box(Modifier.weight(1f).fillMaxWidth()) {
                                    renderPanel(false)
                                }
                            }
                        }
                    }
                }
            }
        )
        controller
    }
    DisposableEffect(externalDesktop) {
        externalDesktop.start()
        onDispose { externalDesktop.close() }
    }
    // Both display surfaces observe the same process-scoped state. This collector is not
    // required for command delivery: DesktopRepository applies shared workspace patches and the command bus reduces navigation actions.
    LaunchedEffect(Unit) {
        ExternalDesktopSessionStore.snapshot.collect { shared ->
            selected = Workspace.values().firstOrNull { it.label == shared.section }?.name ?: selected
            if (shared.blocks.isNotEmpty()) {
                currentBlock = shared.currentBlock.coerceIn(0, shared.blocks.lastIndex)
                projectedText = shared.blocks[currentBlock]
            } else if (shared.lyrics.isNotBlank()) {
                projectedText = shared.lyrics
            }
        }
    }

    LaunchedEffect(externalDesktop, selected, title, artist, author, lyrics, projectedText, currentBlock, bibleChapter, bibleReference, bibleVersion, bibleBooks, bibleBookIndex, chapterNumber, bibleStatus, bibleBusy, bibleVersions, search, remoteStatus, busy, requests, offlineCopies, requestStatus, offlineStorageWarning, offlineTtlDays, requestBusy, offlineBusyId, offlineUnavailableIds) {
        val section = runCatching { Workspace.valueOf(selected).label }.getOrDefault("Ao vivo")
        externalDesktop.updateWorkspace(
            DesktopSnapshot(
                section = section,
                title = title,
                artist = artist,
                author = author,
                lyrics = projectedText.takeIf { it.isNotBlank() && it != "A prévia local aparecerá aqui" } ?: lyrics,
                status = "Modo Android independente",
                blocks = splitStanzas(lyrics),
                currentBlock = currentBlock,
                bibleReference = bibleChapter?.let { "${it.book} ${it.chapter}" } ?: bibleReference,
                bibleVersion = bibleChapter?.version ?: bibleVersion,
                bibleText = bibleChapter?.verses?.mapIndexed { index, verse -> "${index + 1}. $verse" }?.joinToString("\n").orEmpty(),
                bibleBooks = bibleBooks.map { DesktopBibleBook(it.name, it.slug, it.chapters) },
                bibleBookIndex = bibleBookIndex,
                bibleChapterNumber = chapterNumber,
                bibleStatus = bibleStatus,
                bibleBusy = bibleBusy,
                bibleVersions = bibleVersions,
                nextQuery = search,
                remoteStatus = remoteStatus,
                remoteBusy = busy,
                requests = requests.map { DesktopRequestItem(it.id, it.name, it.url, it.receivedAt) },
                offlineCopies = offlineCopies.map { DesktopOfflineItem(it.requestId, it.title, it.localPath, it.sizeBytes, it.expiresAt, it.ttlDays, it.imported) },
                requestStatus = requestStatus,
                offlineWarning = offlineStorageWarning,
                offlineTtlDays = offlineTtlDays,
                requestBusy = requestBusy,
                offlineBusyId = offlineBusyId,
                offlineUnavailableIds = offlineUnavailableIds
            )
        )
    }

    LaunchedEffect(externalDesktop, audioPlaying, currentAudioTrack, localAudioName, localAudioUris) {
        externalDesktop.updateAudioState(
            title = currentAudioTrack.ifBlank { localAudioName },
            playing = audioPlaying,
            queueCount = AudioQueueStore.decode(localAudioUris).size
        )
    }

    MaterialTheme(colorScheme = if (light) lightColorScheme(primary = accent, background = bg, surface = surface, onSurface = fg, onBackground = fg)
        else darkColorScheme(primary = accent, background = bg, surface = surface, onSurface = fg, onBackground = fg)) {
        if (!settingsLoaded) {
            Box(Modifier.fillMaxSize().background(bg), contentAlignment = Alignment.Center) {
                Column(horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.spacedBy(12.dp)) {
                    CircularProgressIndicator(color = accent)
                    Text("Carregando configurações…", color = fg)
                }
            }
        } else {
            BoxWithConstraints(Modifier.fillMaxSize().background(bg)) {
            val wide = !DesktopLayoutProfile.isCompact(maxWidth.value, maxHeight.value)
            if (wide) {
                Row(Modifier.fillMaxSize().padding(12.dp), horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                    Column(Modifier.width(215.dp).fillMaxHeight().background(surface, RoundedCornerShape(18.dp)).padding(12.dp)) {
                        Text("LYRAVOXEN", color = fg, fontSize = 21.sp, fontWeight = FontWeight.Black)
                        Text("ANDROID • DESKTOP", color = accent, fontSize = 10.sp, fontWeight = FontWeight.Bold)
                        HorizontalDivider(Modifier.padding(vertical = 10.dp), color = Muted.copy(alpha = .25f))
                        Workspace.values().forEach { tab ->
                            NavigationDrawerItem(label = { Text(tab.label) }, selected = selected == tab.name,
                                onClick = { selected = tab.name }, modifier = Modifier.height(48.dp),
                                colors = NavigationDrawerItemDefaults.colors(selectedContainerColor = accent.copy(alpha = .18f), selectedTextColor = fg, unselectedTextColor = fg))
                        }
                        Spacer(Modifier.weight(1f))
                        Row(verticalAlignment = Alignment.CenterVertically) {
                            Text("Tema claro", color = fg, modifier = Modifier.weight(1f), fontSize = 12.sp)
                            Switch(light, { light = it; saveSettings() })
                        }
                    }
                    Column(Modifier.weight(1f).fillMaxHeight()) {
                        Header(fg, accent, true)
                        Spacer(Modifier.height(10.dp))
                        MainPanel(selected, wide, fg, surface, accent, address, { address = it; saveSettings() },
                            pin, { pin = it; pinEdited = true; saveSettings() }, remoteStatus, busy, { send("state") }, { send("live") },
                            { command, arg -> send(command, arg) }, title, { title = it }, artist, { artist = it }, author, { author = it },
                            url, { url = it }, lyrics, { value ->
                                    if (lyrics != value) {
                                        lyrics = value
                                        lyricCueTimesMs = emptyList()
                                        currentBlock = 0
                                        projectedText = splitStanzas(value).firstOrNull().orEmpty()
                                    }
                                }, { saveSong(localAudioUris) },
                            savedSongs, { song -> loadSavedSong(song) },
                            { song -> deleteSavedSong(song) }, search, { search = it },
                            currentBlock, { idx, block -> currentBlock = idx; projectedText = block;  },
                            projectedText, bibleBooks, bibleVersion, { bibleVersion = it }, bibleReference, { bibleReference = it },
                            bibleChapter, bibleStatus, { loadBibleBooks() }, { book, chapter -> loadBibleChapter(book, chapter) },
                            bibleBookIndex, chapterNumber, { d ->
                                val index = (bibleBookIndex + d).coerceIn(0, bibleBooks.lastIndex)
                                bibleBooks.getOrNull(index)?.let { loadBibleChapter(it, 1) }
                            }, { d -> bibleBooks.getOrNull(bibleBookIndex)?.let { loadBibleChapter(it, (chapterNumber + d).coerceIn(1, it.chapters)) } },
                            { projectionStatus = externalDesktop.toggle() }, projectionStatus,
                            { audioPicker.launch(arrayOf("audio/*")) },
                            { if (audioController?.isPlaying == true) audioController?.pause() else audioController?.let { if (it.playbackState == Player.STATE_ENDED) it.seekTo(0); it.play() } },
                            { audioController?.seekToPreviousMediaItem() },
                            { audioController?.seekToNextMediaItem() },
                            localAudioName, currentAudioTrack, audioPlaying, AudioQueueStore.decode(localAudioUris).size,
                                queueItems = localAudioQueueTitles,
                                onAddAudio = { audioAddPicker.launch(arrayOf("audio/*")) },
                                onRemoveAudio = { removeLocalAudioAt(it) },
                                onMoveAudio = { from, to -> moveLocalAudio(from, to) },
                                audioRepeatMode = audioRepeatMode,
                                onCycleRepeatMode = { cycleAudioRepeatMode() },
                                audioAutoAdvance = audioAutoAdvance,
                                onToggleAudioAutoAdvance = { toggleAudioAutoAdvance() },
                                audioPlaybackStatus = audioPlaybackStatus,
                                lyricCueTimesMs = lyricCueTimesMs,
                                currentAudioPositionMs = currentAudioPositionMs,
                                lyricLeadOffsetMs = lyricLeadOffsetMs,
                                onMarkLyricCue = { markCurrentLyricCue() },
                                onClearLyricCues = { clearLyricCues() },
                                onLyricLeadOffsetChange = { lyricLeadOffsetMs = LyricTimingPolicy.normalizeLeadOffset(it) },
                                requestContent = { RequestsScreen(
                                fg = fg, surface = surface, accent = accent,
                                serviceUrl = requestUrl, onServiceUrl = { requestUrl = it },
                                token = requestToken, onToken = { requestToken = it },
                                autoSync = requestAuto, onAutoSync = { requestAuto = it; saveRequestSettings() },
                                status = requestStatus, busy = requestBusy, items = requests,
                                onSave = { saveRequestSettings() },
                                onTest = {
                                    scope.launch {
                                        val normalized = CloudRequestsClient.normalizeBaseUrl(requestUrl)
                                        val tokenValue = CloudRequestsClient.safeToken(requestToken)
                                        if (normalized.isBlank() || tokenValue.length < 12) {
                                            requestStatus = "Informe um endereço HTTPS e uma senha com pelo menos 12 caracteres."
                                        } else {
                                            requestBusy = true
                                            requestClient.ping(normalized, tokenValue).onSuccess {
                                                requestStatus = it
                                                syncCloudRequests(force = true)
                                            }.onFailure { requestStatus = it.message ?: "Falha ao testar conexão." }
                                            requestBusy = false
                                        }
                                    }
                                },
                                onSync = { scope.launch { syncCloudRequests(force = true) } },
                                onOpen = { openRequest(it) }, onPrepare = { prepareRequestAsNext(it) },
                                onQueue = { addRequestToQueue(it) },
                                onCopy = { clipboardManager.setText(androidx.compose.ui.text.AnnotatedString(it)) },
                                onRemove = { removeRequest(it) },
                                offlineCopies = offlineCopies,
                                offlineWarning = offlineStorageWarning,
                                offlineUnavailableIds = offlineUnavailableIds,
                                offlineTtlDays = offlineTtlDays,
                                offlineBusyId = offlineBusyId,
                                onOfflineTtlDays = { days ->
                                    if (days in setOf(7, 14, 30)) {
                                        offlineTtlDays = days
                                        scope.launch { settingsRepository.updateOfflineRequestTtlDays(days) }
                                    }
                                },
                                onSaveOffline = { item -> saveRequestOffline(item) },
                                onPlayOffline = { playOfflineCopy(it) },
                                onRemoveOffline = { removeOfflineCopy(it) },
                                onRefreshOffline = { refreshOfflineLibrary() },
                                onImportAudio = { item, uri -> importRequestOffline(item, uri) },
                                onImportRejected = { requestStatus = it }
                            ) }

                                ,
                                offlineLibraryContent = {
                                    OfflineLibraryScreen(
                                        copies = offlineCopies,
                                        warning = offlineStorageWarning,
                                        unavailableIds = offlineUnavailableIds,
                                        playingPath = offlinePlayingPath,
                                        onPlay = { playOfflineCopy(it) },
                                        onRemove = { removeOfflineCopy(it) },
                                        onRefresh = { refreshOfflineLibrary() }
                                    )
                                },
                                preparedNextSongs = preparedNextSongs,
                                onEnqueuePreparedSong = { songTitle, songArtist, videoUrl -> enqueuePreparedNextSong(songTitle, songArtist, videoUrl) },
                                onRemovePreparedSong = { removePreparedNextSong(it) },
                                onMovePreparedSong = { from, to -> movePreparedNextSong(from, to) },
                                onLoadPreparedSong = { loadPreparedNextSong(it) },
                                libraryFolder = libraryFolder,
                                onLibraryFolderChange = { libraryFolder = it },
                                onNewSong = { startNewSong() },
                                 onExportBackup = { exportLibraryBackup.launch("lyravoxen-backup.json") },
                                 onImportBackup = { importLibraryBackup.launch(arrayOf("application/json")) },
                                 backupStatus = libraryBackupStatus
                            )
                    }
                }
            } else {
                Column(Modifier.fillMaxSize().padding(10.dp)) {
                    Header(fg, accent, false)
                    Row(Modifier.fillMaxWidth().horizontalScroll(rememberScrollState()), horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        Workspace.values().forEach { tab -> FilterChip(selected == tab.name, { selected = tab.name }, label = { Text(tab.label) }) }
                        TextButton(onClick = { light = !light; saveSettings() }) { Text(if (light) "Escuro" else "Claro") }
                    }
                    MainPanel(selected, false, fg, surface, accent, address, { address = it; saveSettings() },
                        pin, { pin = it; pinEdited = true; saveSettings() }, remoteStatus, busy, { send("state") }, { send("live") },
                        { command, arg -> send(command, arg) }, title, { title = it }, artist, { artist = it }, author, { author = it },
                        url, { url = it }, lyrics, { value ->
                                    if (lyrics != value) {
                                        lyrics = value
                                        lyricCueTimesMs = emptyList()
                                        currentBlock = 0
                                        projectedText = splitStanzas(value).firstOrNull().orEmpty()
                                    }
                                }, { saveSong(localAudioUris) },
                        savedSongs, { song -> loadSavedSong(song) },
                        { song -> deleteSavedSong(song) }, search, { search = it },
                        currentBlock, { idx, block -> currentBlock = idx; projectedText = block }, projectedText,
                        bibleBooks, bibleVersion, { bibleVersion = it }, bibleReference, { bibleReference = it },
                        bibleChapter, bibleStatus, { loadBibleBooks() }, { book, chapter -> loadBibleChapter(book, chapter) },
                        bibleBookIndex, chapterNumber, { d ->
                            val index = (bibleBookIndex + d).coerceIn(0, bibleBooks.lastIndex)
                            bibleBooks.getOrNull(index)?.let { loadBibleChapter(it, 1) }
                        }, { d -> bibleBooks.getOrNull(bibleBookIndex)?.let { loadBibleChapter(it, (chapterNumber + d).coerceIn(1, it.chapters)) } },
                            { projectionStatus = externalDesktop.toggle() }, projectionStatus,
                            { audioPicker.launch(arrayOf("audio/*")) },
                            { if (audioController?.isPlaying == true) audioController?.pause() else audioController?.let { if (it.playbackState == Player.STATE_ENDED) it.seekTo(0); it.play() } },
                            { audioController?.seekToPreviousMediaItem() },
                            { audioController?.seekToNextMediaItem() },
                            localAudioName, currentAudioTrack, audioPlaying, AudioQueueStore.decode(localAudioUris).size,
                                queueItems = localAudioQueueTitles,
                                onAddAudio = { audioAddPicker.launch(arrayOf("audio/*")) },
                                onRemoveAudio = { removeLocalAudioAt(it) },
                                onMoveAudio = { from, to -> moveLocalAudio(from, to) },
                                audioRepeatMode = audioRepeatMode,
                                onCycleRepeatMode = { cycleAudioRepeatMode() },
                                audioAutoAdvance = audioAutoAdvance,
                                onToggleAudioAutoAdvance = { toggleAudioAutoAdvance() },
                                audioPlaybackStatus = audioPlaybackStatus,
                                lyricCueTimesMs = lyricCueTimesMs,
                                currentAudioPositionMs = currentAudioPositionMs,
                                lyricLeadOffsetMs = lyricLeadOffsetMs,
                                onMarkLyricCue = { markCurrentLyricCue() },
                                onClearLyricCues = { clearLyricCues() },
                                onLyricLeadOffsetChange = { lyricLeadOffsetMs = LyricTimingPolicy.normalizeLeadOffset(it) },
                                requestContent = { RequestsScreen(
                                fg = fg, surface = surface, accent = accent,
                                serviceUrl = requestUrl, onServiceUrl = { requestUrl = it },
                                token = requestToken, onToken = { requestToken = it },
                                autoSync = requestAuto, onAutoSync = { requestAuto = it; saveRequestSettings() },
                                status = requestStatus, busy = requestBusy, items = requests,
                                onSave = { saveRequestSettings() },
                                onTest = {
                                    scope.launch {
                                        val normalized = CloudRequestsClient.normalizeBaseUrl(requestUrl)
                                        val tokenValue = CloudRequestsClient.safeToken(requestToken)
                                        if (normalized.isBlank() || tokenValue.length < 12) {
                                            requestStatus = "Informe um endereço HTTPS e uma senha com pelo menos 12 caracteres."
                                        } else {
                                            requestBusy = true
                                            requestClient.ping(normalized, tokenValue).onSuccess {
                                                requestStatus = it
                                                syncCloudRequests(force = true)
                                            }.onFailure { requestStatus = it.message ?: "Falha ao testar conexão." }
                                            requestBusy = false
                                        }
                                    }
                                },
                                onSync = { scope.launch { syncCloudRequests(force = true) } },
                                onOpen = { openRequest(it) }, onPrepare = { prepareRequestAsNext(it) },
                                onQueue = { addRequestToQueue(it) },
                                onCopy = { clipboardManager.setText(androidx.compose.ui.text.AnnotatedString(it)) },
                                onRemove = { removeRequest(it) }
                            ) }

                                ,
                                offlineLibraryContent = {
                                    OfflineLibraryScreen(
                                        copies = offlineCopies,
                                        warning = offlineStorageWarning,
                                        unavailableIds = offlineUnavailableIds,
                                        playingPath = offlinePlayingPath,
                                        onPlay = { playOfflineCopy(it) },
                                        onRemove = { removeOfflineCopy(it) },
                                        onRefresh = { refreshOfflineLibrary() }
                                    )
                                },
                                preparedNextSongs = preparedNextSongs,
                                onEnqueuePreparedSong = { songTitle, songArtist, videoUrl -> enqueuePreparedNextSong(songTitle, songArtist, videoUrl) },
                                onRemovePreparedSong = { removePreparedNextSong(it) },
                                onMovePreparedSong = { from, to -> movePreparedNextSong(from, to) },
                                onLoadPreparedSong = { loadPreparedNextSong(it) },
                                libraryFolder = libraryFolder,
                                onLibraryFolderChange = { libraryFolder = it },
                                onNewSong = { startNewSong() },
                                 onExportBackup = { exportLibraryBackup.launch("lyravoxen-backup.json") },
                                 onImportBackup = { importLibraryBackup.launch(arrayOf("application/json")) },
                                 backupStatus = libraryBackupStatus
                            )
                }
            }
        }
        }
    }
}

@Composable
private fun Header(fg: Color, accent: Color, wide: Boolean) {
    Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
        Column(Modifier.weight(1f)) {
            Text("Lyravoxen", color = fg, fontSize = if (wide) 25.sp else 21.sp, fontWeight = FontWeight.ExtraBold)
            Text(if (wide) "Central de operação • Android Desktop" else "Central de operação", color = accent, fontSize = 11.sp)
        }
        Surface(color = accent.copy(alpha = .13f), shape = RoundedCornerShape(20.dp)) {
            Text("MODO ADAPTATIVO", color = accent, modifier = Modifier.padding(horizontal = 10.dp, vertical = 7.dp), fontSize = 9.sp, fontWeight = FontWeight.Bold)
        }
    }
}

@Composable
private fun MainPanel(selected: String, wide: Boolean, fg: Color, surface: Color, accent: Color,
    address: String, onAddress: (String) -> Unit, pin: String, onPin: (String) -> Unit,
    status: String, busy: Boolean, onConnect: () -> Unit, onRefresh: () -> Unit,
    onCommand: (String, String) -> Unit,
    title: String, onTitle: (String) -> Unit, artist: String, onArtist: (String) -> Unit,
    author: String, onAuthor: (String) -> Unit, url: String, onUrl: (String) -> Unit, lyrics: String, onLyrics: (String) -> Unit, onSave: () -> Unit,
    songs: List<SavedSong>, onLoadSong: (SavedSong) -> Unit, onDeleteSong: (SavedSong) -> Unit,
    search: String, onSearch: (String) -> Unit, currentBlock: Int, onSelectBlock: (Int, String) -> Unit,
    preview: String, bibleBooks: List<BibleBookItem>, bibleVersion: String, onVersion: (String) -> Unit,
    bibleReference: String, onBibleReference: (String) -> Unit, bibleChapter: BibleChapterData?, bibleStatus: String,
    onLoadBooks: () -> Unit, onLoadChapter: (BibleBookItem, Int) -> Unit, bibleBookIndex: Int, chapterNumber: Int,
    onBookStep: (Int) -> Unit, onChapterStep: (Int) -> Unit, onOpenProjection: () -> Unit, projectionStatus: String,
    onPickAudio: () -> Unit, onToggleAudio: () -> Unit, onPreviousAudio: () -> Unit, onNextAudio: () -> Unit,
    localAudioName: String, currentAudioTrack: String, audioPlaying: Boolean, audioQueueCount: Int,
    queueItems: List<String> = emptyList(), onAddAudio: () -> Unit = {},
    onRemoveAudio: (Int) -> Unit = {}, onMoveAudio: (Int, Int) -> Unit = { _, _ -> },
    audioRepeatMode: Int = Player.REPEAT_MODE_OFF, onCycleRepeatMode: () -> Unit = {},
    audioAutoAdvance: Boolean = true, onToggleAudioAutoAdvance: () -> Unit = {},
    audioPlaybackStatus: String = "",
    lyricCueTimesMs: List<Long> = emptyList(),
    currentAudioPositionMs: Long = 0L,
    lyricLeadOffsetMs: Long = 0L,
    onMarkLyricCue: () -> Unit = {},
    onClearLyricCues: () -> Unit = {},
    onLyricLeadOffsetChange: (Long) -> Unit = {},
    requestContent: (@Composable () -> Unit)? = null,
    offlineLibraryContent: (@Composable () -> Unit)? = null,
    preparedNextSongs: List<PreparedNextSong> = emptyList(),
    onEnqueuePreparedSong: (String, String, String) -> Unit = { _, _, _ -> },
    onRemovePreparedSong: (String) -> Unit = {},
    onMovePreparedSong: (Int, Int) -> Unit = { _, _ -> },
    onLoadPreparedSong: (PreparedNextSong) -> Unit = {},
    libraryFolder: String = "",
    onLibraryFolderChange: (String) -> Unit = {},
    onNewSong: () -> Unit = {}, onExportBackup: () -> Unit = {}, onImportBackup: () -> Unit = {}, backupStatus: String = "",
    connectedInputDevices: List<ExternalInputDevice> = emptyList()) {
    when (Workspace.valueOf(selected)) {
        Workspace.LIVE -> LiveScreen(wide, fg, surface, accent, address, onAddress, pin, onPin, status, busy, onConnect, onRefresh, onCommand, onOpenProjection, projectionStatus)
        Workspace.LYRICS -> LyricsScreen(wide, fg, surface, accent, title, onTitle, artist, onArtist, author, onAuthor, url, onUrl, lyrics, onLyrics,
            onSave, songs, onLoadSong, onDeleteSong, currentBlock, onSelectBlock, preview, onCommand, onPickAudio, onToggleAudio, onPreviousAudio, onNextAudio, localAudioName, currentAudioTrack, audioPlaying, audioQueueCount,
            queueItems, onAddAudio, onRemoveAudio, onMoveAudio, audioRepeatMode, onCycleRepeatMode, audioAutoAdvance, onToggleAudioAutoAdvance, audioPlaybackStatus,
            lyricCueTimesMs, currentAudioPositionMs, lyricLeadOffsetMs, onMarkLyricCue, onClearLyricCues, onLyricLeadOffsetChange,
            libraryFolder, onLibraryFolderChange, onNewSong, onExportBackup, onImportBackup, backupStatus)
        Workspace.NEXT -> NextScreen(
            wide, fg, surface, accent, search, onSearch, onCommand,
            preparedNextSongs, onEnqueuePreparedSong, onRemovePreparedSong, onMovePreparedSong, onLoadPreparedSong
        )
        Workspace.BIBLE -> BibleScreen(wide, fg, surface, accent, bibleBooks, bibleVersion, onVersion, bibleReference,
            onBibleReference, bibleChapter, bibleStatus, onLoadBooks, onLoadChapter, bibleBookIndex, chapterNumber, onBookStep, onChapterStep, onCommand)
        Workspace.HELP -> HelpScreen(fg, surface, title, artist, lyrics, connectedInputDevices)
        Workspace.REQUESTS -> requestContent?.invoke() ?: Text("Pedidos indisponíveis.", color = fg)
        Workspace.OFFLINE_LIBRARY -> offlineLibraryContent?.invoke() ?: Text("Biblioteca Offline indisponível.", color = fg)
    }
}


@Composable
private fun AiPreparationModePanel(fg: Color, surface: Color, accent: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val graph = remember(context) {
        (context.applicationContext as LyravoxenApplication).graph
    }
    val scope = rememberCoroutineScope()
    val statuses by graph.aiPreparationStatusFeed.statuses.collectAsState()
    var mode by remember { mutableStateOf(AiPreparationMode.Hybrid) }
    var modeLoaded by remember { mutableStateOf(false) }
    var saveError by remember { mutableStateOf("") }

    LaunchedEffect(graph.aiPreparationModeStore) {
        mode = withContext(Dispatchers.IO) { graph.aiPreparationModeStore.load() }
        modeLoaded = true
    }

    val latestStatus = statuses.firstOrNull {
        it.priority == AiPreparationPriority.CurrentPlayback
    } ?: statuses.firstOrNull()

    CardPanel(surface) {
        Text("PREPARAÇÃO INTELIGENTE • IA", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            listOf(
                AiPreparationMode.Offline to "OFFLINE",
                AiPreparationMode.Hybrid to "HÍBRIDO",
                AiPreparationMode.Online to "ONLINE"
            ).forEach { (candidate, label) ->
                FilterChip(
                    selected = mode == candidate,
                    onClick = {
                        mode = candidate
                        saveError = ""
                        scope.launch(Dispatchers.IO) {
                            if (!graph.aiPreparationModeStore.save(candidate)) {
                                withContext(Dispatchers.Main) {
                                    saveError = "Não foi possível salvar a preferência."
                                }
                            }
                        }
                    },
                    enabled = modeLoaded,
                    label = { Text(label, fontSize = 10.sp) },
                    modifier = Modifier.weight(1f).testTag("ai-preparation-mode-${candidate.name.lowercase()}")
                )
            }
        }
        val description = when (mode) {
            AiPreparationMode.Offline ->
                "Somente biblioteca e perfis locais. A IA não fará consultas à internet."
            AiPreparationMode.Hybrid ->
                "Biblioteca e cache primeiro; consulta online somente quando necessário."
            AiPreparationMode.Online ->
                "Busca online habilitada; perfis locais validados continuam sendo consultados."
        }
        Text(description, color = Muted, fontSize = 10.sp)
        if (latestStatus != null) {
            val stage = when (latestStatus.stage) {
                AiPreparationStage.Received -> "Recebida"
                AiPreparationStage.Queued -> "Na fila inteligente"
                AiPreparationStage.Identifying -> "Identificando música"
                AiPreparationStage.LookingUpProfile -> "Consultando perfis locais"
                AiPreparationStage.FindingLyrics -> "Procurando letra"
                AiPreparationStage.Aligning -> "Sincronizando palavras"
                AiPreparationStage.Saving -> "Salvando preparação"
                AiPreparationStage.SavingProfile -> "Salvando perfil para revisão"
                AiPreparationStage.Ready -> "Preparação disponível"
                AiPreparationStage.NeedsReview -> "Precisa de revisão"
                AiPreparationStage.Failed -> "Falha na preparação"
                AiPreparationStage.Cancelled -> "Cancelada"
            }
            Text(
                "IA • $stage" + (latestStatus.message?.let { " — $it" } ?: ""),
                color = if (latestStatus.stage == AiPreparationStage.Failed)
                    MaterialTheme.colorScheme.error else fg,
                fontSize = 10.sp
            )
        } else {
            Text("Aguardando uma tarefa de preparação. Nenhuma sincronização automática será presumida sem validação.", color = Muted, fontSize = 10.sp)
        }
        if (saveError.isNotBlank()) {
            Text(saveError, color = MaterialTheme.colorScheme.error, fontSize = 10.sp)
        }
    }
}


@Composable
internal fun LibraryBackupControls(
    fg: Color,
    surface: Color,
    accent: Color,
    backupStatus: String,
    onExportBackup: () -> Unit,
    onImportBackup: () -> Unit
) {
    CardPanel(surface) {
        Text("BACKUP DA BIBLIOTECA", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedButton(onClick = onExportBackup, modifier = Modifier.weight(1f).testTag("library-backup-export")) {
                Text("Exportar backup")
            }
            OutlinedButton(onClick = onImportBackup, modifier = Modifier.weight(1f).testTag("library-backup-import")) {
                Text("Importar backup")
            }
        }
        Text(backupStatus, color = fg, fontSize = 10.sp)
        Text("O arquivo JSON preserva letras, autores, intérpretes, pastas e tempos. Áudios são referenciados por URI e precisam continuar acessíveis neste aparelho.", color = Muted, fontSize = 10.sp)
    }
}

@Composable
private fun LiveScreen(wide: Boolean, fg: Color, surface: Color, accent: Color,
    address: String, onAddress: (String) -> Unit, pin: String, onPin: (String) -> Unit,
    status: String, busy: Boolean, onConnect: () -> Unit, onRefresh: () -> Unit, onCommand: (String, String) -> Unit, onOpenProjection: () -> Unit, projectionStatus: String) {
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("AO VIVO • CONEXÃO COM O COMPUTADOR", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        CardPanel(surface) {
            Text("Conectar ao Lyravoxen Windows", color = fg, fontWeight = FontWeight.Bold)
            OutlinedTextField(address, onAddress, modifier = Modifier.fillMaxWidth(), label = { Text("Endereço IP e porta") },
                placeholder = { Text("http://192.168.0.10:5280") }, singleLine = true)
            OutlinedTextField(pin, onPin, modifier = Modifier.fillMaxWidth(), label = { Text("PIN do controle remoto") }, singleLine = true)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = onConnect, enabled = !busy, modifier = Modifier.weight(1f)) { Text("Conectar") }
                OutlinedButton(onClick = onRefresh, enabled = !busy, modifier = Modifier.weight(1f)) { Text("Atualizar estado") }
            }
            Text(status, color = if (status.startsWith("Falha")) MaterialTheme.colorScheme.error else fg, fontSize = 12.sp)
        }
        CardPanel(surface) {
            Text("DESKTOP LYRAVOXEN • MONITOR EXTERNO", color = accent, fontWeight = FontWeight.Bold)
            Button(onClick = onOpenProjection, modifier = Modifier.fillMaxWidth()) { Text("Abrir / fechar desktop no monitor externo") }
            Text(projectionStatus, color = fg, fontSize = 11.sp)
            Text("O desktop externo acompanha as áreas e os blocos selecionados no celular.", color = Muted, fontSize = 10.sp)
        }
        CardPanel(surface) {
            Text("CONTROLES DO COMPUTADOR", color = accent, fontWeight = FontWeight.Bold)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = { onCommand("toggle", "") }, modifier = Modifier.weight(1f)) { Text("Play / Pausa") }
                Button(onClick = { onCommand("endlive", "") }, modifier = Modifier.weight(1f), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF9E3652))) { Text("Encerrar") }
            }
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedButton(onClick = { onCommand("cueprev", "") }, modifier = Modifier.weight(1f)) { Text("Frase anterior") }
                OutlinedButton(onClick = { onCommand("cuenext", "") }, modifier = Modifier.weight(1f)) { Text("Próxima frase") }
            }
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedButton(onClick = { onCommand("clearlive", "") }, modifier = Modifier.weight(1f)) { Text("Limpar telão") }
                OutlinedButton(onClick = { onCommand("auto", "") }, modifier = Modifier.weight(1f)) { Text("Voltar automático") }
            }
            Text("Esses comandos são enviados ao servidor do computador pela rede local e exigem que o Lyravoxen Windows esteja aberto.", color = Muted, fontSize = 11.sp)
        }
    }
}

@Composable
private fun LyricsScreen(wide: Boolean, fg: Color, surface: Color, accent: Color,
    title: String, onTitle: (String) -> Unit, artist: String, onArtist: (String) -> Unit,
    author: String, onAuthor: (String) -> Unit, url: String, onUrl: (String) -> Unit, lyrics: String, onLyrics: (String) -> Unit, onSave: () -> Unit,
    songs: List<SavedSong>, onLoadSong: (SavedSong) -> Unit, onDeleteSong: (SavedSong) -> Unit,
    currentBlock: Int, onSelectBlock: (Int, String) -> Unit, preview: String, onCommand: (String, String) -> Unit,
    onPickAudio: () -> Unit, onToggleAudio: () -> Unit, onPreviousAudio: () -> Unit, onNextAudio: () -> Unit,
    localAudioName: String, currentAudioTrack: String, audioPlaying: Boolean, audioQueueCount: Int,
    queueItems: List<String>, onAddAudio: () -> Unit, onRemoveAudio: (Int) -> Unit,
    onMoveAudio: (Int, Int) -> Unit, audioRepeatMode: Int, onCycleRepeatMode: () -> Unit,
    audioAutoAdvance: Boolean, onToggleAudioAutoAdvance: () -> Unit, audioPlaybackStatus: String,
    lyricCueTimesMs: List<Long>, currentAudioPositionMs: Long, lyricLeadOffsetMs: Long,
    onMarkLyricCue: () -> Unit, onClearLyricCues: () -> Unit, onLyricLeadOffsetChange: (Long) -> Unit,
    libraryFolder: String, onLibraryFolderChange: (String) -> Unit, onNewSong: () -> Unit,
    onExportBackup: () -> Unit, onImportBackup: () -> Unit, backupStatus: String) {
    var selectedFolder by rememberSaveable { mutableStateOf<String?>(null) }
    val folders = remember(songs) { LibraryFolderPolicy.folders(songs) }
    val visibleSongs = remember(songs, selectedFolder) { LibraryFolderPolicy.filter(songs, selectedFolder) }
    val blocks = remember(lyrics) { splitStanzas(lyrics) }
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
            Text("CADASTRO DE LETRAS • BIBLIOTECA LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp, modifier = Modifier.weight(1f))
            TextButton(onClick = onNewSong, modifier = Modifier.testTag("saved-song-new")) { Text("Nova música") }
        }
        AiPreparationModePanel(fg = fg, surface = surface, accent = accent)
        LibraryBackupControls(
            fg = fg, surface = surface, accent = accent, backupStatus = backupStatus,
            onExportBackup = onExportBackup, onImportBackup = onImportBackup
        )
        CardPanel(surface) {
            Text("PLAYER DE ÁUDIO LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 12.sp)
            Text(localAudioName.ifBlank { "Nenhum arquivo selecionado. Escolha arquivos MP3, WAV ou outros formatos de áudio compatíveis." }, color = fg, fontSize = 11.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
            if (currentAudioTrack.isNotBlank()) {
                Text("Tocando agora: $currentAudioTrack", color = accent, fontSize = 11.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
            }
            LocalAudioQueueControls(
                fg = fg,
                accent = accent,
                queueItems = queueItems,
                audioQueueCount = audioQueueCount,
                audioPlaying = audioPlaying,
                audioRepeatMode = audioRepeatMode,
                audioAutoAdvance = audioAutoAdvance,
                audioPlaybackStatus = audioPlaybackStatus,
                onPickAudio = onPickAudio,
                onAddAudio = onAddAudio,
                onPreviousAudio = onPreviousAudio,
                onToggleAudio = onToggleAudio,
                onNextAudio = onNextAudio,
                onCycleRepeatMode = onCycleRepeatMode,
                onToggleAudioAutoAdvance = onToggleAudioAutoAdvance,
                onRemoveAudio = onRemoveAudio,
                onMoveAudio = onMoveAudio
            )
        }
        CardPanel(surface) {
            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                Text("Áudio " + LyricTimingPolicy.formatTimestamp(currentAudioPositionMs), color = fg, fontSize = 11.sp, modifier = Modifier.weight(1f))
                Text("Antecipar " + (LyricTimingPolicy.normalizeLeadOffset(lyricLeadOffsetMs) / 1000f) + "s", color = accent, fontSize = 11.sp)
            }
            Slider(
                value = LyricTimingPolicy.normalizeLeadOffset(lyricLeadOffsetMs).toFloat(),
                onValueChange = { onLyricLeadOffsetChange(it.toLong()) },
                valueRange = 0f..3_000f,
                steps = 5,
                modifier = Modifier.fillMaxWidth().height(28.dp)
            )
            Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                Button(onClick = onMarkLyricCue, modifier = Modifier.weight(1f)) { Text("Marcar bloco " + (currentBlock + 1)) }
                OutlinedButton(onClick = onClearLyricCues, modifier = Modifier.weight(1f)) { Text("Limpar tempos") }
            }
            val marked = lyricCueTimesMs.count { it >= 0L }
            Text(marked.toString() + "/" + blocks.size + " blocos com tempo marcado", color = Muted, fontSize = 10.sp)
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(title, onTitle, modifier = Modifier.weight(1f), label = { Text("Título") }, singleLine = true)
            OutlinedTextField(artist, onArtist, modifier = Modifier.weight(1f), label = { Text("Intérprete") }, singleLine = true)
        }
        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(author, onAuthor, modifier = Modifier.weight(1f), label = { Text("Autor / compositor") }, singleLine = true)
            OutlinedTextField(libraryFolder, onLibraryFolderChange, modifier = Modifier.weight(1f), label = { Text("Pasta / playlist") }, singleLine = true)
        }
        OutlinedTextField(url, onUrl, modifier = Modifier.fillMaxWidth(), label = { Text("Link do YouTube (opcional)") }, singleLine = true)
        OutlinedTextField(lyrics, onLyrics, modifier = Modifier.fillMaxWidth().height(if (wide) 105.dp else 130.dp), label = { Text("Letra completa") })
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            Button(onClick = onSave, modifier = Modifier.weight(1f)) { Text("Salvar no aparelho") }
            OutlinedButton(onClick = { onCommand("lyricsnext", lyrics) }, modifier = Modifier.weight(1f)) { Text("Enviar p/ próxima") }
            OutlinedButton(onClick = { onCommand("lyricsnow", lyrics) }, modifier = Modifier.weight(1f)) { Text("Enviar p/ atual") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            OutlinedButton(onClick = { onCommand("estimate", "") }, modifier = Modifier.weight(1f)) { Text("Estimar tempos") }
            OutlinedButton(onClick = { onCommand("tapstart", "") }, modifier = Modifier.weight(1f)) { Text("Iniciar toque") }
            Button(onClick = { onCommand("tapmark", "") }, modifier = Modifier.weight(1f)) { Text("Marcar estrofe") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            OutlinedButton(onClick = { onCommand("tapundo", "") }, modifier = Modifier.weight(1f)) { Text("Desfazer marcação") }
            OutlinedButton(onClick = { onCommand("tapfinish", "") }, modifier = Modifier.weight(1f)) { Text("Finalizar e salvar tempos") }
            OutlinedButton(onClick = { onCommand("tapcancel", "") }, modifier = Modifier.weight(1f)) { Text("Cancelar") }
        }
        Text("BLOCOS • ${blocks.size} ESTROFAS", color = accent, fontWeight = FontWeight.Bold, fontSize = 12.sp)
        if (wide) {
            Row(Modifier.weight(1f).fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                blocks.forEachIndexed { i, block -> BlockCard(i, block, i == currentBlock, fg, surface, accent, Modifier.weight(1f).fillMaxHeight()) { onSelectBlock(i, block) } }
                if (blocks.size < 3) repeat(3 - blocks.size) { Spacer(Modifier.weight(1f)) }
            }
        } else {
            Column(Modifier.weight(1f).verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(7.dp)) {
                blocks.forEachIndexed { i, block -> BlockCard(i, block, i == currentBlock, fg, surface, accent, Modifier.fillMaxWidth().heightIn(min = 90.dp)) { onSelectBlock(i, block) } }
            }
        }
        CardPanel(surface) {
            Text("PRÉVIA LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
            Text(preview, color = fg)
            Text("A prévia local não é a saída do telão. Use Enviar p/ atual/próxima para transferir a letra ao computador conectado.", color = Muted, fontSize = 10.sp)
        }
        Text("MÚSICAS SALVAS NESTE CELULAR", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
        Row(Modifier.fillMaxWidth().horizontalScroll(rememberScrollState()), horizontalArrangement = Arrangement.spacedBy(5.dp)) {
            FilterChip(selected = selectedFolder == null, onClick = { selectedFolder = null }, label = { Text("Todas") })
            FilterChip(selected = selectedFolder == "", onClick = { selectedFolder = "" }, label = { Text("Sem pasta") })
            folders.forEach { folder ->
                FilterChip(selected = selectedFolder == folder, onClick = { selectedFolder = folder }, label = { Text(folder) })
            }
        }
        LazyColumn(Modifier.heightIn(max = 130.dp)) {
            items(visibleSongs, key = { it.id }) { song ->
                Row(Modifier.fillMaxWidth().clickable { onLoadSong(song) }.padding(vertical = 5.dp), verticalAlignment = Alignment.CenterVertically) {
                    Column(Modifier.weight(1f)) {
                        Text(song.title.ifBlank { "Sem título" }, color = fg, fontWeight = FontWeight.SemiBold)
                        Text(song.artist, color = Muted, fontSize = 11.sp)
                        if (song.author.isNotBlank()) Text("Autor: ${song.author}", color = Muted, fontSize = 10.sp)
                        if (song.folder.isNotBlank()) Text("Pasta: ${song.folder}", color = accent, fontSize = 10.sp)
                        val linkedAudioCount = AudioQueueStore.decode(song.audioUris).size
                        if (linkedAudioCount > 0) {
                            Text("$linkedAudioCount faixa(s) de áudio vinculadas", color = accent, fontSize = 10.sp)
                        }
                    }
                    TextButton(onClick = { onDeleteSong(song) }) { Text("Excluir") }
                }
                HorizontalDivider(color = Muted.copy(alpha = .2f))
            }
        }
    }
}

@Composable
internal fun NextScreen(
    wide: Boolean, fg: Color, surface: Color, accent: Color,
    search: String, onSearch: (String) -> Unit, onCommand: (String, String) -> Unit,
    preparedSongs: List<PreparedNextSong>,
    onEnqueuePreparedSong: (String, String, String) -> Unit,
    onRemovePreparedSong: (String) -> Unit,
    onMovePreparedSong: (Int, Int) -> Unit,
    onLoadPreparedSong: (PreparedNextSong) -> Unit
) {
    val context = androidx.compose.ui.platform.LocalContext.current
    var preparedTitle by rememberSaveable { mutableStateOf("") }
    var preparedArtist by rememberSaveable { mutableStateOf("") }
    val webView = remember {
        WebView(context).apply {
            settings.javaScriptEnabled = true
            settings.domStorageEnabled = true
            settings.mediaPlaybackRequiresUserGesture = true
            settings.loadWithOverviewMode = true
            settings.useWideViewPort = true
            webChromeClient = WebChromeClient()
            webViewClient = WebViewClient()
            setBackgroundColor(android.graphics.Color.BLACK)
        }
    }
    DisposableEffect(webView) {
        onDispose { webView.stopLoading(); webView.destroy() }
    }
    fun openVideo(videoUrl: String, autoplay: Boolean) {
        val id = extractVideoId(videoUrl)
        if (id.isNotBlank()) {
            webView.loadUrl("https://www.youtube.com/embed/" + id + "?playsinline=1&autoplay=" + (if (autoplay) "1" else "0"))
        }
    }
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("PRÓXIMA MÚSICA • FILA LOCAL E PLAYER", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        CardPanel(surface) {
            OutlinedTextField(search, onSearch, modifier = Modifier.fillMaxWidth(), label = { Text("Pesquise ou cole um link do YouTube") }, singleLine = true)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = {
                    val id = extractVideoId(search)
                    val target = if (id.isNotBlank()) "https://www.youtube.com/embed/" + id + "?playsinline=1&autoplay=0"
                        else "https://www.youtube.com/results?search_query=" + android.net.Uri.encode(search)
                    webView.loadUrl(target)
                }, modifier = Modifier.weight(1f)) { Text("Pesquisar / pré-visualizar") }
                OutlinedButton(onClick = { webView.reload() }, modifier = Modifier.weight(1f)) { Text("Atualizar") }
            }
            AndroidView(factory = { webView }, modifier = Modifier.fillMaxWidth().height(if (wide) 390.dp else 260.dp))
            Text("Player oficial incorporado do YouTube. Não baixa nem extrai áudio.", color = Muted, fontSize = 10.sp)
            HorizontalDivider(color = Muted.copy(alpha = .2f))
            Text("ADICIONAR À FILA LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
            OutlinedTextField(preparedTitle, { preparedTitle = it }, modifier = Modifier.fillMaxWidth(), label = { Text("Título informado por você") }, singleLine = true)
            OutlinedTextField(preparedArtist, { preparedArtist = it }, modifier = Modifier.fillMaxWidth(), label = { Text("Intérprete (opcional)") }, singleLine = true)
            Button(
                onClick = { onEnqueuePreparedSong(preparedTitle, preparedArtist, search) },
                enabled = preparedTitle.isNotBlank() && extractVideoId(search).isNotBlank(),
                modifier = Modifier.fillMaxWidth().testTag("prepared-next-enqueue")
            ) { Text("Salvar próxima música neste aparelho") }
            Text("A fila local funciona sem computador conectado. Título e intérprete são preservados exatamente como informados.", color = Muted, fontSize = 10.sp)
        }
        CardPanel(surface) {
            Text("FILA LOCAL DE PRÓXIMAS MÚSICAS • ${preparedSongs.size}", color = accent, fontWeight = FontWeight.Bold)
            if (preparedSongs.isEmpty()) {
                Text("Nenhuma música preparada. Cole um link do YouTube, informe o título e salve na fila.", color = Muted, fontSize = 12.sp)
            } else {
                LazyColumn(Modifier.fillMaxWidth().heightIn(max = if (wide) 310.dp else 260.dp).testTag("prepared-next-list")) {
                    itemsIndexed(preparedSongs, key = { _, song -> song.id }) { index, song ->
                        Column(Modifier.fillMaxWidth().padding(vertical = 6.dp)) {
                            Text(song.title, color = fg, fontWeight = FontWeight.SemiBold)
                            if (song.artist.isNotBlank()) Text(song.artist, color = Muted, fontSize = 11.sp)
                            Text(song.url, color = Muted, fontSize = 9.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                            Row(horizontalArrangement = Arrangement.spacedBy(4.dp), verticalAlignment = Alignment.CenterVertically) {
                                Button(onClick = { openVideo(song.url, true) }, modifier = Modifier.weight(1f)) { Text("Tocar") }
                                OutlinedButton(onClick = { onLoadPreparedSong(song) }, modifier = Modifier.weight(1f).testTag("prepared-next-load-$index")) { Text("Abrir em Letras") }
                            }
                            Row(horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                TextButton(onClick = { onMovePreparedSong(index, index - 1) }, modifier = Modifier.testTag("prepared-next-move-up-$index"), enabled = index > 0) { Text("Subir") }
                                TextButton(onClick = { onMovePreparedSong(index, index + 1) }, modifier = Modifier.testTag("prepared-next-move-down-$index"), enabled = index < preparedSongs.lastIndex) { Text("Descer") }
                                Spacer(Modifier.weight(1f))
                                TextButton(onClick = { onRemovePreparedSong(song.id) }, modifier = Modifier.testTag("prepared-next-remove-$index")) { Text("Remover") }
                            }
                            HorizontalDivider(color = Muted.copy(alpha = .15f))
                        }
                    }
                }
            }
        }
        CardPanel(surface) {
            Text("CONTROLE REMOTO DO COMPUTADOR • OPCIONAL", color = accent, fontWeight = FontWeight.Bold)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = { onCommand("setnext", "0|$search") }, modifier = Modifier.weight(1f)) { Text("Preparar no PC") }
                OutlinedButton(onClick = { onCommand("setnext", "1|$search") }, modifier = Modifier.weight(1f)) { Text("Trocar no PC") }
            }
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = { onCommand("playnext", "") }, modifier = Modifier.weight(1f)) { Text("Tocar no PC") }
                OutlinedButton(onClick = { onCommand("autoadvance", "") }, modifier = Modifier.weight(1f)) { Text("Avanço automático") }
            }
            OutlinedButton(onClick = { onCommand("qadd", "url|$search") }, modifier = Modifier.fillMaxWidth()) { Text("Adicionar à fila do PC") }
            OutlinedButton(onClick = { onCommand("nextcheck", "") }, modifier = Modifier.fillMaxWidth()) { Text("Verificar letra da próxima no PC") }
            OutlinedButton(onClick = { onCommand("nextconfirm", "") }, modifier = Modifier.fillMaxWidth()) { Text("Confirmar letra encontrada no PC") }
            OutlinedButton(onClick = { onCommand("fixnames", "") }, modifier = Modifier.fillMaxWidth()) { Text("Corrigir título e intérprete no PC") }
            OutlinedButton(onClick = { onCommand("lyricsfetch", "next|") }, modifier = Modifier.fillMaxWidth()) { Text("Buscar letra no Vagalume (PC)") }
            Text("Os comandos desta seção exigem Lyravoxen Windows conectado. A fila local e o player incorporado funcionam independentemente.", color = Muted, fontSize = 10.sp)
        }
    }
}

@Composable
private fun BibleScreen(wide: Boolean, fg: Color, surface: Color, accent: Color,
    books: List<BibleBookItem>, version: String, onVersion: (String) -> Unit, reference: String, onReference: (String) -> Unit,
    chapter: BibleChapterData?, status: String, onLoadBooks: () -> Unit, onLoadChapter: (BibleBookItem, Int) -> Unit,
    bookIndex: Int, chapterNumber: Int, onBookStep: (Int) -> Unit, onChapterStep: (Int) -> Unit,
    onCommand: (String, String) -> Unit) {
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Text("CENTRAL BÍBLICA • LEITURA COM CACHE", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        Row(horizontalArrangement = Arrangement.spacedBy(7.dp)) {
            OutlinedTextField(reference, onReference, modifier = Modifier.weight(1f), label = { Text("Referência") }, singleLine = true)
            Button(onClick = {
                val match = Regex("^(.+?)\\s+(\\d+)(?::(\\d+))?$").find(reference.trim())
                val book = books.firstOrNull { b -> match?.groupValues?.get(1)?.let { b.name.equals(it, true) || b.name.startsWith(it, true) } == true }
                if (book != null) onLoadChapter(book, match?.groupValues?.get(2)?.toIntOrNull() ?: 1)
                else onCommand("ref", reference)
            }) { Text("Buscar") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalAlignment = Alignment.CenterVertically) {
            var expanded by remember { mutableStateOf(false) }
            Box {
                OutlinedButton(onClick = { expanded = true }) { Text("Versão: $version") }
                DropdownMenu(expanded, { expanded = false }) {
                    listOf("alm1911", "almeida-livre", "bpm", "blpt").forEach { v ->
                        DropdownMenuItem(text = { Text(v) }, onClick = { onVersion(v); expanded = false })
                    }
                }
            }
            Button(onClick = onLoadBooks) { Text("Carregar livros") }
        }
        Text(status, color = Muted, fontSize = 11.sp)
        if (books.isNotEmpty()) {
            Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                OutlinedButton(onClick = { onBookStep(-1) }, enabled = bookIndex > 0) { Text("Livro ◀") }
                OutlinedButton(onClick = { onChapterStep(-1) }, enabled = chapterNumber > 1) { Text("Capítulo ◀") }
                OutlinedButton(onClick = { onChapterStep(1) }) { Text("Capítulo ▶") }
                OutlinedButton(onClick = { onBookStep(1) }, enabled = bookIndex < books.lastIndex) { Text("Livro ▶") }
            }
        }
        if (chapter != null) {
            Text("${chapter.book} ${chapter.chapter} • ${chapter.version}", color = accent, fontWeight = FontWeight.Bold)
            LazyColumn(Modifier.weight(1f).fillMaxWidth().background(surface, RoundedCornerShape(14.dp)).padding(10.dp)) {
                items(chapter.verses.size) { i ->
                    Text("${i + 1}. ${chapter.verses[i]}", color = fg, modifier = Modifier.padding(vertical = 5.dp), lineHeight = 22.sp)
                }
            }
            Text(chapter.copyright, color = Muted, fontSize = 9.sp)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = { onCommand("ref", "${chapter.book} ${chapter.chapter}") }, modifier = Modifier.weight(1f)) { Text("Projetar capítulo no PC") }
                OutlinedButton(onClick = { onCommand("clear", "") }, modifier = Modifier.weight(1f)) { Text("Limpar telão") }
            }
        } else {
            CardPanel(surface) {
                Text("A Bíblia usa a mesma API de consulta do serviço Windows, com cache local de capítulos consultados. A primeira carga exige internet.", color = fg)
                Text("Versões disponíveis: alm1911 (domínio público), almeida-livre (CC BY), bpm (domínio público) e blpt (CC BY-SA 4.0).", color = Muted, fontSize = 11.sp)
            }
            if (books.isNotEmpty()) {
                LazyColumn(Modifier.weight(1f)) {
                    items(books) { book -> Text(book.name + " • ${book.chapters} capítulos", color = fg,
                        modifier = Modifier.fillMaxWidth().clickable { onLoadChapter(book, 1) }.padding(8.dp)) }
                }
            }
        }
    }
}


@Composable
private fun RequestsScreen(
    fg: Color, surface: Color, accent: Color,
    serviceUrl: String, onServiceUrl: (String) -> Unit,
    token: String, onToken: (String) -> Unit,
    autoSync: Boolean, onAutoSync: (Boolean) -> Unit,
    status: String, busy: Boolean, items: List<SongRequest>,
    onSave: () -> Unit, onTest: () -> Unit, onSync: () -> Unit,
    onOpen: (SongRequest) -> Unit, onPrepare: (SongRequest) -> Unit,
    onQueue: (SongRequest) -> Unit, onCopy: (String) -> Unit,
    onRemove: (SongRequest) -> Unit,
    offlineCopies: List<OfflineRequestCopy> = emptyList(),
    offlineWarning: String = "",
    offlineUnavailableIds: Set<String> = emptySet(),
    offlineTtlDays: Int = 14,
    offlineBusyId: String = "",
    onOfflineTtlDays: (Int) -> Unit = {},
    onSaveOffline: (SongRequest) -> Unit = {},
    onImportAudio: (SongRequest, Uri) -> Unit = { _, _ -> },
    onImportRejected: (String) -> Unit = {},
    onPlayOffline: (OfflineRequestCopy) -> Unit = {},
    onRemoveOffline: (OfflineRequestCopy) -> Unit = {},
    onRefreshOffline: () -> Unit = {}
) {
    val context = androidx.compose.ui.platform.LocalContext.current
    var importTarget by remember { mutableStateOf<SongRequest?>(null) }
    var showOfflineLibrary by rememberSaveable { mutableStateOf(false) }
    val audioImportPicker = rememberLauncherForActivityResult(ActivityResultContracts.OpenDocument()) { uri ->
        val target = importTarget
        if (uri != null && target != null) {
            val grant = runCatching {
                context.contentResolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION)
            }
            if (grant.isSuccess) {
                onImportAudio(target, uri)
            } else {
                onImportRejected("O Android não concedeu acesso persistente ao arquivo escolhido. Selecione o áudio novamente em um provedor que permita acesso persistente; nenhum arquivo foi importado.")
            }
        }
        importTarget = null
    }
    LazyColumn(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(9.dp),
        contentPadding = PaddingValues(bottom = 12.dp)) {
        item {
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp), modifier = Modifier.fillMaxWidth()) {
                FilterChip(selected = !showOfflineLibrary, onClick = { showOfflineLibrary = false },
                    label = { Text("Pedidos") }, modifier = Modifier.weight(1f))
                FilterChip(selected = showOfflineLibrary, onClick = { showOfflineLibrary = true; onRefreshOffline() },
                    label = { Text("Biblioteca Offline (${offlineCopies.size})") }, modifier = Modifier.weight(1f))
            }
        }
        if (showOfflineLibrary) {
            item {
                CardPanel(surface) {
                    Text("BIBLIOTECA OFFLINE", color = accent, fontWeight = FontWeight.Bold)
                    Text("Cópias guardadas neste aparelho. Esta biblioteca é independente da inbox: remover um pedido remoto não apaga o áudio salvo.",
                        color = fg, fontSize = 12.sp)
                    Text("${offlineCopies.size} áudio(s) disponível(is)", color = Muted, fontSize = 11.sp)
                    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                        OutlinedButton(onClick = onRefreshOffline, modifier = Modifier.weight(1f)) { Text("Atualizar") }
                        TextButton(onClick = { showOfflineLibrary = false }) { Text("Voltar aos pedidos") }
                    }
                    if (offlineWarning.isNotBlank()) {
                        Text("Atenção: os arquivos foram preservados. $offlineWarning",
                            color = MaterialTheme.colorScheme.error, fontSize = 11.sp)
                    }
                }
            }
            if (offlineCopies.isEmpty()) {
                item {
                    CardPanel(surface) {
                        Text("Nenhum áudio salvo offline.", color = fg, fontWeight = FontWeight.Bold)
                        Text("Na aba Pedidos, use Baixar offline ou Importar MP3/WAV. Os áudios salvos aparecem aqui mesmo depois que o pedido sair da inbox.",
                            color = Muted, fontSize = 12.sp)
                    }
                }
            } else {
                items(offlineCopies, key = { it.requestId }) { copy ->
                    val exists = copy.requestId !in offlineUnavailableIds
                    val format = copy.mimeType.substringAfter('/', copy.mimeType).uppercase()
                    val remainingMs = (copy.expiresAt - System.currentTimeMillis()).coerceAtLeast(0L)
                    val remainingDays = (remainingMs + 86_400_000L - 1L) / 86_400_000L
                    CardPanel(surface) {
                        Text(copy.title.ifBlank { "Áudio sem título" }, color = fg, fontWeight = FontWeight.Bold)
                        Text("$format • ${android.text.format.Formatter.formatShortFileSize(context, copy.sizeBytes)}",
                            color = Muted, fontSize = 11.sp)
                        Text("Salvo em " + java.text.DateFormat.getDateTimeInstance(
                            java.text.DateFormat.SHORT, java.text.DateFormat.SHORT
                        ).format(java.util.Date(copy.savedAt)), color = Muted, fontSize = 10.sp)
                        Text("Validade: ${remainingDays} dia(s) restante(s) • ${copy.ttlDays} dias configurados",
                            color = if (remainingDays <= 2L) MaterialTheme.colorScheme.error else Muted, fontSize = 11.sp)
                        Text(if (copy.imported) "Origem: arquivo importado do aparelho" else "Origem: download direto",
                            color = Muted, fontSize = 10.sp)
                        if (!exists) Text("Arquivo não encontrado neste dispositivo.",
                            color = MaterialTheme.colorScheme.error, fontSize = 11.sp)
                        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                            Button(onClick = { onPlayOffline(copy) }, enabled = exists && offlineBusyId != copy.requestId,
                                modifier = Modifier.weight(1f)) { Text("Tocar") }
                            OutlinedButton(onClick = { onRemoveOffline(copy) }, enabled = offlineBusyId != copy.requestId,
                                modifier = Modifier.weight(1f)) {
                                Text(if (offlineBusyId == copy.requestId) "Aguarde…" else "Remover cópia")
                            }
                        }
                    }
                }
            }
        } else {
        item {
            CardPanel(surface) {
                Text("PEDIDOS • RECEBIMENTO PELA INTERNET", color = accent, fontWeight = FontWeight.Bold)
                Text("O serviço original do Lyravoxen continua recebendo pedidos de qualquer rede. Este aparelho sincroniza a fila e mantém uma cópia local para consulta durante quedas de internet.", color = fg, fontSize = 12.sp)
                OutlinedTextField(serviceUrl, onServiceUrl, modifier = Modifier.fillMaxWidth(), singleLine = true,
                    label = { Text("Endereço do serviço Cloudflare") },
                    placeholder = { Text("https://lyravoxen-pedidos.workers.dev") })
                OutlinedTextField(token, onToken, modifier = Modifier.fillMaxWidth(), singleLine = true,
                    visualTransformation = PasswordVisualTransformation(), label = { Text("Senha ADMIN_TOKEN") })
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Text("Sincronização automática", color = fg, modifier = Modifier.weight(1f))
                    Switch(checked = autoSync, onCheckedChange = onAutoSync)
                }
                Text(status, color = if (status.startsWith("Conectado")) accent else Muted, fontSize = 12.sp)
                if (offlineWarning.isNotBlank()) {
                    Text("A biblioteca offline precisa de atenção. Os arquivos foram preservados. $offlineWarning",
                        color = MaterialTheme.colorScheme.error, fontSize = 11.sp)
                }
                Row(verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("Validade offline", color = fg, modifier = Modifier.weight(1f), fontSize = 12.sp)
                    listOf(7, 14, 30).forEach { days ->
                        FilterChip(selected = offlineTtlDays == days, onClick = { onOfflineTtlDays(days) }, label = { Text("${days}d") })
                    }
                }
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    Button(onClick = onSave, enabled = !busy, modifier = Modifier.weight(1f)) { Text("Salvar") }
                    OutlinedButton(onClick = onTest, enabled = !busy, modifier = Modifier.weight(1f)) { Text("Testar conexão") }
                }
                OutlinedButton(onClick = onSync, enabled = !busy, modifier = Modifier.fillMaxWidth()) {
                    Text(if (busy) "Sincronizando…" else "Atualizar pedidos agora")
                }
            }
        }
        item {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Text("FILA DE PEDIDOS", color = accent, fontWeight = FontWeight.Bold, modifier = Modifier.weight(1f))
                Text(items.size.toString() + " aguardando", color = Muted, fontSize = 11.sp)
            }
        }
        if (items.isEmpty()) {
            item {
                CardPanel(surface) {
                    Text("Nenhum pedido aguardando.", color = fg)
                    Text("Quando houver conexão, os pedidos enviados pelo formulário aparecerão aqui. Os pedidos já recebidos ficam salvos no aparelho.", color = Muted, fontSize = 11.sp)
                }
            }
        } else {
            items(items, key = { it.id }) { item ->
                val savedOffline = offlineCopies.firstOrNull { copy -> copy.requestId == item.id }
                CardPanel(surface) {
                    Text(item.name.ifBlank { "Pedido sem nome" }, color = fg, fontWeight = FontWeight.Bold)
                    if (item.group.isNotBlank()) Text("Conjunto: " + item.group, color = Muted, fontSize = 11.sp)
                    Text(java.text.DateFormat.getDateTimeInstance(java.text.DateFormat.SHORT, java.text.DateFormat.SHORT)
                        .format(java.util.Date(item.receivedAt)), color = Muted, fontSize = 10.sp)
                    if (item.url.isNotBlank()) Text(item.url, color = accent, fontSize = 11.sp)
                    else Text(item.rawText, color = Muted, fontSize = 11.sp, maxLines = 5, overflow = TextOverflow.Ellipsis)
                    Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        Button(onClick = { onPrepare(item) }, enabled = item.url.isNotBlank() && !busy, modifier = Modifier.weight(1f)) { Text("Preparar próxima") }
                        OutlinedButton(onClick = { onQueue(item) }, enabled = item.url.isNotBlank() && !busy, modifier = Modifier.weight(1f)) { Text("Adicionar à fila") }
                    }
                    Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        Button(onClick = { onSaveOffline(item) }, enabled = !busy && offlineBusyId != item.id && savedOffline == null, modifier = Modifier.weight(1f)) { Text(if (offlineBusyId == item.id) "Salvando…" else if (savedOffline != null) "Salvo offline" else "Baixar offline") }
                        OutlinedButton(onClick = { importTarget = item; audioImportPicker.launch(arrayOf("audio/*")) }, enabled = offlineBusyId != item.id, modifier = Modifier.weight(1f)) { Text("Importar MP3/WAV") }
                    }
                    Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        OutlinedButton(onClick = { onOpen(item) }, enabled = item.url.isNotBlank(), modifier = Modifier.weight(1f)) { Text("Abrir") }
                        OutlinedButton(onClick = { onCopy(item.url) }, enabled = item.url.isNotBlank(), modifier = Modifier.weight(1f)) { Text("Copiar link") }
                        TextButton(onClick = { onRemove(item) }) { Text("Descartar") }
                    }
                }
            }
        }
        }
    }
}

@Composable
private fun HelpScreen(fg: Color, surface: Color, title: String, artist: String, lyrics: String, connectedInputDevices: List<ExternalInputDevice>) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val clipboardManager = androidx.compose.ui.platform.LocalClipboardManager.current
    val receiver = remember { WebDesktopReceiverHolder.instance }
    val diagnostics = remember(context) { com.lyravoxen.android.data.AndroidDisplayDiagnostics(context) }
    var receiverUrl by remember { mutableStateOf("") }
    var receiverStatus by remember { mutableStateOf("Receptor desligado. A TV/TV Box deve estar na mesma rede Wi-Fi.") }
    var deviceReport by remember { mutableStateOf("") }
    fun refreshDeviceReport() {
        deviceReport = runCatching { diagnostics.createReport() }
            .getOrElse { "Não foi possível montar o diagnóstico: ${it.message}" }
    }
    LaunchedEffect(title, artist, lyrics) {
        receiver.update(DesktopSnapshot(section = "Ajuda", title = title, artist = artist, lyrics = lyrics, status = "Receptor Lyravoxen ativo"))
    }
    LaunchedEffect(Unit) {
        deviceReport = "Toque em Atualizar diagnóstico para consultar displays, USB e capacidades DeX."
    }
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        CardPanel(surface) {
            Text("DIAGNÓSTICO DO APARELHO", color = Cyan, fontWeight = FontWeight.Bold)
            Text("O relatório técnico estruturado identifica fabricante/modelo, versão Android, USB Host, periféricos e displays. Ele diferencia evidências observadas de capacidades que exigem confirmação oficial e teste físico.", color = fg)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = { refreshDeviceReport() }) { Text("Atualizar diagnóstico") }
                OutlinedButton(onClick = {
                    if (deviceReport.isNotBlank()) clipboardManager.setText(androidx.compose.ui.text.AnnotatedString(deviceReport))
                }, enabled = deviceReport.isNotBlank()) { Text("Copiar relatório") }
            }
            Text(deviceReport.ifBlank { "Preparando diagnóstico…" }, color = Muted, fontSize = 10.sp, lineHeight = 14.sp)
        }
        CardPanel(surface) {
            Text("MODO DESKTOP INDEPENDENTE", color = Cyan, fontWeight = FontWeight.Bold)
            Text("O Lyravoxen abre uma área de trabalho própria e interativa no monitor secundário reconhecido pelo Android. Ao vivo, Letras, Próxima, Bíblia, Ajuda, biblioteca e áudio usam os mesmos estados da tela do telefone. Não exige Samsung DeX; exige que o aparelho/adaptador forneça vídeo.", color = fg)
            Text("Se o aparelho não tiver DP Alt Mode, DisplayLink Direct pode ser avaliado apenas com dock compatível e aparelho ARM64; o receptor local pelo navegador de Smart TV/TV Box continua como alternativa de rede.", color = Muted, fontSize = 12.sp)
        }
        CardPanel(surface) {
            Text("ATALHOS DE TECLADO NO MONITOR", color = Cyan, fontWeight = FontWeight.Bold)
            Text("F1–F6 ou Ctrl+1–6: alternar entre Ao vivo, Letras, Próxima, Bíblia, Ajuda e Pedidos.", color = fg)
            Text("Page Up / Page Down: bloco anterior/próximo • Ctrl + seta esquerda/direita: navegar entre blocos • Play/Pause, Anterior e Próxima: controles de áudio.", color = Muted, fontSize = 12.sp)
        }
        CardPanel(surface) {
            Text("TELA EXTERNA POR REDE LOCAL", color = Cyan, fontWeight = FontWeight.Bold)
            Text("Inicie o receptor somente quando quiser compartilhar a tela. Ele aceita apenas uma interface IPv4 privada e usa uma chave temporária no fragmento do endereço (não enviada na requisição HTTP). ATENÇÃO: o conteúdo ainda trafega em HTTP sem criptografia; use somente em rede privada confiável, nunca em Wi-Fi público, e desligue o receptor ao terminar. Isto não é o transporte PhoneBox mTLS.", color = fg)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = {
                    if (receiver.isRunning()) {
                        receiver.stop()
                        receiverUrl = ""
                        receiverStatus = "Receptor desligado."
                    } else {
                        receiver.update(DesktopSnapshot(section = "Letras", title = title, artist = artist, lyrics = lyrics, status = "Receptor Lyravoxen ativo"))
                        receiver.start().onSuccess {
                            receiverUrl = it
                            receiverStatus = "Receptor ativo. Abra o endereço no navegador da TV/TV Box."
                        }.onFailure {
                            receiverStatus = "Não foi possível iniciar: ${it.message}"
                        }
                    }
                }) { Text(if (receiver.isRunning()) "Desligar receptor" else "Iniciar receptor") }
            }
            if (receiverUrl.isNotBlank()) {
                Text(receiverUrl, color = Cyan, fontSize = 12.sp)
                TextButton(onClick = {
                    clipboardManager.setText(androidx.compose.ui.text.AnnotatedString(receiverUrl))
                }) { Text("Copiar endereço") }
            }
            Text(receiverStatus, color = fg, fontSize = 12.sp)
        }
        CardPanel(surface) {
            Text("COMO O DESKTOP SE COMPORTA EM CADA SAÍDA", color = Cyan, fontWeight = FontWeight.Bold)
            Text("Quando o Android expõe um monitor secundário, o Lyravoxen abre uma Presentation interativa com a interface completa e o mesmo estado do telefone. Em aparelhos com desktop de tela conectada do Android, a própria Activity pode ocupar o monitor. DisplayLink Presenter normalmente espelha a tela do telefone; isso não é uma segunda área independente.", color = fg)
            Text("O layout externo escolhe modo compacto ou expandido pela largura/altura lógica em dp: telas menores ou de alta densidade usam navegação superior; telas maiores usam barra lateral; ultrawide limita a área principal a 1800 dp.", color = Muted, fontSize = 11.sp)
        }
        CardPanel(surface) {
            Text("CONEXÕES CABEADAS COMPATÍVEIS", color = Cyan, fontWeight = FontWeight.Bold)
            Text("USB-C com DisplayPort Alt Mode funciona com hubs HDMI compatíveis, desde que o modelo exato suporte vídeo. DisplayLink Presenter é espelhamento. DisplayLink Direct v2.0.0 é um SDK proprietário (bibliotecas core fechadas), somente ARM64, com integração USB Host via UsbManager documentada sem root e dependência de dock com chip DisplayLink. Não está integrado nem aprovado; exige confirmação escrita de licença e custo pela Synaptics. Um hub HDMI comum não cria vídeo em celular sem suporte de hardware.", color = fg)
        }
        CardPanel(surface) {
            Text("LIMITES IMPORTANTES", color = Cyan, fontWeight = FontWeight.Bold)
            Text("O receptor Web transmite a apresentação pela rede local; não transforma USB-C em HDMI. A interface completa no monitor já foi implementada e passou por compilação/testes automatizados; ainda faltam testes físicos de cabos, docks, teclado/mouse, áudio e hot-plug, além da decisão de licença para DisplayLink Direct.", color = Muted, fontSize = 12.sp)
        }
        PhoneBoxStoragePanel(fg = fg, surface = surface)
        PhoneBoxInternalFilesPanel(fg = fg, surface = surface)
        PhoneBoxPeerPairingPanel(fg = fg, surface = surface)
        PhoneBoxTransferPanel(fg = fg, surface = surface)
        PhoneBoxExternalLocationPanel(fg = fg, surface = surface)
        PhoneInputControllerPanel(fg = fg, surface = surface, physicalDevices = connectedInputDevices)
        DesktopAppFavoritesPanel(fg = fg, surface = surface)

    }
}



@Composable
private fun PhoneInputControllerPanel(
    fg: Color,
    surface: Color,
    physicalDevices: List<ExternalInputDevice>
) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val store = remember(context) { DesktopInputModeStore(context) }
    var mode by remember { mutableStateOf(store.read()) }
    var focusedSection by rememberSaveable { mutableStateOf(0) }
    var query by rememberSaveable { mutableStateOf("") }
    val sections = remember { listOf("Ao vivo", "Letras", "Próxima", "Bíblia", "Pedidos", "Biblioteca Offline", "Ajuda") }
    val hasKeyboard = physicalDevices.any { it.hasKeyboard }
    val hasPointer = physicalDevices.any { it.hasMouse || it.hasTrackpad }
    val resolution = remember(mode, hasKeyboard, hasPointer) {
        DesktopInputModePolicy.resolve(mode, hasKeyboard, hasPointer, phoneControllerActive = true)
    }
    val selectedSection = sections[focusedSection.coerceIn(sections.indices)]

    CardPanel(surface) {
        Text("CONTROLE DO DESKTOP PELO CELULAR", color = Cyan, fontWeight = FontWeight.Bold)
        Text("O celular pode navegar pelo Desktop Space e enviar texto aos campos próprios do Lyravoxen. Este controle não injeta cliques nem teclado em aplicativos de terceiros.", color = fg, fontSize = 12.sp)
        Text("Modo de entrada", color = fg, fontWeight = FontWeight.SemiBold)
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp), modifier = Modifier.fillMaxWidth()) {
            DesktopInputMode.values().forEach { option ->
                FilterChip(
                    selected = mode == option,
                    onClick = {
                        mode = option
                        store.write(option)
                    },
                    label = { Text(option.label, fontSize = 10.sp) }
                )
            }
        }
        Text(
            "Detectado: " + physicalDevices.joinToString(" · ") { it.shortLabel }.ifBlank { "sem teclado/mouse físico" },
            color = Muted,
            fontSize = 11.sp
        )
        Text(
            "Teclado: ${if (resolution.usePhysicalKeyboard) "físico" else if (resolution.usePhoneKeyboard) "celular" else "indisponível"} · Ponteiro: ${if (resolution.usePhysicalPointer) "físico" else if (resolution.usePhoneTouchpad) "gestos do celular" else "indisponível"}",
            color = fg,
            fontSize = 11.sp
        )
        Text("TOUCHPAD DE NAVEGAÇÃO", color = Cyan, fontWeight = FontWeight.Bold, fontSize = 10.sp)
        Text("Deslize para esquerda/direita para escolher uma área; para cima/baixo para avançar ou voltar blocos de letra.", color = Muted, fontSize = 11.sp)
        androidx.compose.foundation.layout.Box(
            modifier = Modifier
                .fillMaxWidth()
                .height(132.dp)
                .background(Color(0xFF0A1A2B), RoundedCornerShape(14.dp))
                .border(1.dp, Cyan.copy(alpha = 0.45f), RoundedCornerShape(14.dp))
                .pointerInput(mode, focusedSection) {
                    var totalX = 0f
                    var totalY = 0f
                    detectDragGestures(
                        onDragEnd = {
                            when (TouchpadGesturePolicy.resolve(totalX, totalY)) {
                                TouchpadGesturePolicy.Action.NEXT_SECTION -> focusedSection = (focusedSection + 1) % sections.size
                                TouchpadGesturePolicy.Action.PREVIOUS_SECTION -> focusedSection = (focusedSection - 1 + sections.size) % sections.size
                                TouchpadGesturePolicy.Action.NEXT_BLOCK -> ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(1))
                                TouchpadGesturePolicy.Action.PREVIOUS_BLOCK -> ExternalDesktopActionBus.dispatch(ExternalDesktopAction.StepLyricsBlock(-1))
                                TouchpadGesturePolicy.Action.NONE -> Unit
                            }
                        },
                        onDragCancel = { totalX = 0f; totalY = 0f },
                        onDrag = { change, amount ->
                            change.consume()
                            totalX += amount.x
                            totalY += amount.y
                        }
                    )
                },
            contentAlignment = Alignment.Center
        ) {
            Column(horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.spacedBy(5.dp)) {
                Text("⌖", color = Cyan, fontSize = 28.sp)
                Text(selectedSection, color = fg, fontWeight = FontWeight.Bold)
                Text("Deslize para navegar", color = Muted, fontSize = 10.sp)
            }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp), modifier = Modifier.fillMaxWidth()) {
            OutlinedButton(onClick = { focusedSection = (focusedSection - 1 + sections.size) % sections.size }) { Text("← Área") }
            Button(onClick = { ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace(selectedSection)) }) {
                Text("Abrir $selectedSection")
            }
            OutlinedButton(onClick = { focusedSection = (focusedSection + 1) % sections.size }) { Text("Área →") }
        }
        Text("TECLADO DO CELULAR", color = Cyan, fontWeight = FontWeight.Bold, fontSize = 10.sp)
        OutlinedTextField(
            value = query,
            onValueChange = { query = it },
            modifier = Modifier.fillMaxWidth(),
            singleLine = true,
            label = { Text("Texto para Próxima Música") },
            placeholder = { Text("Digite usando o teclado Android") }
        )
        Button(
            onClick = { ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SetNextQuery(query.take(240))) },
            enabled = query.isNotBlank()
        ) { Text("Enviar texto ao Desktop Space") }
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp), modifier = Modifier.fillMaxWidth()) {
            listOf("Ao vivo", "Letras", "Próxima", "Bíblia").forEach { section ->
                TextButton(onClick = { ExternalDesktopActionBus.dispatch(ExternalDesktopAction.SelectWorkspace(section)) }) {
                    Text(section, fontSize = 10.sp)
                }
            }
        }
    }
}

@Composable
private fun DesktopAppFavoritesPanel(fg: Color, surface: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val usageStore = remember(context) { com.lyravoxen.android.data.DesktopAppUsageStore(context) }
    var apps by remember { mutableStateOf<List<com.lyravoxen.android.data.DesktopLaunchableApp>>(emptyList()) }
    var favorites by remember { mutableStateOf(usageStore.favoritePackages().toSet()) }
    var query by rememberSaveable { mutableStateOf("") }
    var loading by remember { mutableStateOf(true) }

    LaunchedEffect(context) {
        loading = true
        apps = withContext(Dispatchers.IO) {
            com.lyravoxen.android.data.InstalledAppCatalog(context).load()
        }
        favorites = usageStore.favoritePackages().toSet()
        loading = false
    }

    val filtered = remember(apps, query) {
        apps.filter {
            query.isBlank() ||
                it.label.contains(query.trim(), ignoreCase = true) ||
                it.packageName.contains(query.trim(), ignoreCase = true)
        }.take(40)
    }

    CardPanel(surface) {
        Text("FAVORITOS DO DESKTOP", color = Cyan, fontWeight = FontWeight.Bold)
        Text("Escolha aplicativos para aparecerem primeiro no launcher do monitor. A lista usa somente apps que o Android expõe pelo contrato MAIN/LAUNCHER.", color = fg, fontSize = 12.sp)
        OutlinedTextField(
            value = query,
            onValueChange = { query = it },
            modifier = Modifier.fillMaxWidth(),
            singleLine = true,
            label = { Text("Buscar aplicativo") }
        )
        if (loading) Text("Carregando aplicativos…", color = Muted)
        else if (filtered.isEmpty()) Text("Nenhum aplicativo encontrado.", color = Muted)
        else LazyColumn(modifier = Modifier.fillMaxWidth().heightIn(max = 280.dp)) {
            items(filtered, key = { it.componentName }) { app ->
                Row(
                    modifier = Modifier.fillMaxWidth().padding(vertical = 4.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text(app.label, color = fg, modifier = Modifier.weight(1f), maxLines = 1, overflow = TextOverflow.Ellipsis)
                    TextButton(onClick = {
                        usageStore.toggleFavorite(app.packageName)
                        favorites = usageStore.favoritePackages().toSet()
                    }) {
                        Text(if (app.packageName in favorites) "Remover" else "Favoritar")
                    }
                }
            }
        }
        Text("Favoritos são locais ao aparelho. O Android continua responsável por abrir e gerenciar janelas de outros aplicativos.", color = Muted, fontSize = 10.sp)
    }
}

@Composable
private fun PhoneBoxStoragePanel(fg: Color, surface: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val reader = remember(context) { com.lyravoxen.android.data.PhoneBoxStorageSnapshotReader(context) }
    val scope = rememberCoroutineScope()
    var snapshot by remember { mutableStateOf<com.lyravoxen.android.data.PhoneBoxStorageSnapshot?>(null) }
    var loading by remember { mutableStateOf(false) }
    var error by remember { mutableStateOf("") }

    fun refresh() {
        if (loading) return
        scope.launch {
            loading = true
            error = ""
            try {
                snapshot = withContext(Dispatchers.IO) {
                    reader.read(com.lyravoxen.android.data.PhoneBoxPerformanceTier.LITE)
                }
            } catch (failure: Exception) {
                error = "Não foi possível consultar o armazenamento: ${failure.message ?: "erro desconhecido"}"
            } finally {
                loading = false
            }
        }
    }

    LaunchedEffect(reader) { refresh() }

    CardPanel(surface) {
        Text("PHONEBOX • ARMAZENAMENTO", color = Cyan, fontWeight = FontWeight.Bold)
        Text(
            "PhoneBox Lite usa primeiro o armazenamento interno. A cota é conservadora e mantém espaço livre reservado para o Android.",
            color = fg,
            fontSize = 12.sp
        )
        Button(onClick = { refresh() }, enabled = !loading) {
            Text(if (loading) "Consultando…" else "Atualizar armazenamento")
        }
        snapshot?.let { value ->
            Text("Armazenamento do volume interno: ${android.text.format.Formatter.formatShortFileSize(context, value.totalBytes)}", color = fg, fontSize = 12.sp)
            Text("Espaço livre agora: ${android.text.format.Formatter.formatShortFileSize(context, value.availableBytes)}", color = fg, fontSize = 12.sp)
            Text("Reserva protegida: ${android.text.format.Formatter.formatShortFileSize(context, value.recommendation.reservedFreeBytes)}", color = Muted, fontSize = 11.sp)
            Text("Cota recomendada PhoneBox Lite: ${android.text.format.Formatter.formatShortFileSize(context, value.recommendation.recommendedQuotaBytes)}", color = Cyan, fontWeight = FontWeight.Bold)
            Text(
                when (value.status) {
                    com.lyravoxen.android.data.PhoneBoxStorageStatus.LOW_SPACE -> "Pouco espaço livre. Novas cópias devem aguardar liberação de espaço."
                    com.lyravoxen.android.data.PhoneBoxStorageStatus.QUOTA_REACHED -> "Cota PhoneBox atingida."
                    com.lyravoxen.android.data.PhoneBoxStorageStatus.INTERNAL -> "Armazenamento interno disponível."
                },
                color = if (value.status == com.lyravoxen.android.data.PhoneBoxStorageStatus.LOW_SPACE) MaterialTheme.colorScheme.error else fg,
                fontSize = 11.sp
            )
        }
        if (error.isNotBlank()) Text(error, color = MaterialTheme.colorScheme.error, fontSize = 11.sp)
        Text(
            "Esta leitura não varre pastas nem altera arquivos. A pasta SD/USB pode ser selecionada opcionalmente via SAF; transferências seguras aguardam pareamento mTLS e confirmação do dispositivo.",
            color = Muted,
            fontSize = 10.sp
        )
    }
}






@Composable
internal fun PhoneBoxExportProgressPanel(
    fileName: String,
    copiedBytes: Long,
    totalBytes: Long,
    isCopying: Boolean,
    onCancel: () -> Unit
) {
    val safeTotal = totalBytes.coerceAtLeast(0L)
    val safeCopied = copiedBytes.coerceIn(0L, safeTotal)
    val fraction = if (safeTotal == 0L) 0f else safeCopied.toFloat() / safeTotal.toFloat()
    val percent = (fraction * 100f).toInt()
    Column(
        modifier = Modifier.fillMaxWidth().testTag("phonebox-export-progress"),
        verticalArrangement = Arrangement.spacedBy(4.dp)
    ) {
        Text(if (isCopying) "Copiando: $fileName" else "Verificando integridade: $fileName", color = Cyan, fontSize = 11.sp)
        LinearProgressIndicator(progress = { fraction }, modifier = Modifier.fillMaxWidth().testTag("phonebox-export-progress-bar"))
        Text("$percent% • $safeCopied / $safeTotal bytes", color = Muted, fontSize = 10.sp)
        TextButton(onClick = onCancel, modifier = Modifier.testTag("phonebox-export-cancel")) {
            Text("Cancelar exportação")
        }
    }
}

@Composable
private fun PhoneBoxInternalFilesPanel(fg: Color, surface: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val scope = rememberCoroutineScope()
    val root = remember(context) {
        com.lyravoxen.android.data.PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
    }
    val catalog = remember(root) { com.lyravoxen.android.data.PhoneBoxInternalStorageCatalog(root) }
    val locationStore = remember(context) { com.lyravoxen.android.data.PhoneBoxLocationStore(context) }
    val externalExporter = remember(context, catalog) {
        com.lyravoxen.android.data.PhoneBoxExternalFileExporter(
            catalog,
            com.lyravoxen.android.data.PhoneBoxSafStagingExporter(
                com.lyravoxen.android.data.AndroidSafPhoneBoxDocumentProvider(context.contentResolver)
            )
        )
    }
    var files by remember { mutableStateOf<List<com.lyravoxen.android.data.PhoneBoxInternalStoredFile>>(emptyList()) }
    var loading by remember { mutableStateOf(false) }
    var status by remember { mutableStateOf("") }
    var renameTarget by remember { mutableStateOf<com.lyravoxen.android.data.PhoneBoxInternalStoredFile?>(null) }
    var deleteTarget by remember { mutableStateOf<com.lyravoxen.android.data.PhoneBoxInternalStoredFile?>(null) }
    var renameValue by rememberSaveable { mutableStateOf("") }
    var exportingName by remember { mutableStateOf<String?>(null) }
    var exportProgress by remember { mutableStateOf(0L to 0L) }
    var exportIsCopying by remember { mutableStateOf(false) }
    var exportCancellation by remember { mutableStateOf<AtomicBoolean?>(null) }

    fun refresh() {
        if (loading || exportingName != null) return
        scope.launch {
            loading = true
            try {
                files = withContext(Dispatchers.IO) { catalog.list() }
                status = ""
            } catch (failure: Exception) {
                status = "Não foi possível listar os arquivos internos: " + (failure.message ?: "erro desconhecido")
            } finally {
                loading = false
            }
        }
    }

    LaunchedEffect(catalog) { refresh() }

    CardPanel(surface) {
        Text("PHONEBOX LITE • MEUS ARQUIVOS", color = Cyan, fontWeight = FontWeight.Bold)
        Text(
            "Arquivos recebidos para o armazenamento privado do PhoneBox aparecem aqui. Esta lista não varre o cartão SD, USB nem pastas pessoais do aparelho.",
            color = fg,
            fontSize = 12.sp
        )
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalAlignment = Alignment.CenterVertically) {
            Button(onClick = { refresh() }, enabled = !loading && exportingName == null) {
                Text(if (loading) "Atualizando…" else "Atualizar arquivos")
            }
            Text(files.size.toString() + " arquivo(s)", color = Muted, fontSize = 10.sp)
        }
        if (files.isEmpty() && !loading) {
            Text("Nenhum arquivo recebido no PhoneBox Lite ainda.", color = Muted, fontSize = 11.sp)
        }
        files.forEach { file ->
            Column(
                modifier = Modifier.fillMaxWidth().padding(vertical = 4.dp),
                verticalArrangement = Arrangement.spacedBy(2.dp)
            ) {
                Column(Modifier.fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(2.dp)) {
                    Text(file.name, color = fg, fontSize = 11.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                    Text(
                        android.text.format.Formatter.formatShortFileSize(context, file.sizeBytes),
                        color = Muted,
                        fontSize = 9.sp
                    )
                }
                Row(horizontalArrangement = Arrangement.spacedBy(6.dp), verticalAlignment = Alignment.CenterVertically) {
                    TextButton(enabled = exportingName == null, onClick = {
                        try {
                            val intent = com.lyravoxen.android.data.PhoneBoxInternalFileAccess
                                .createOpenIntent(context, catalog, file.name)
                            if (intent == null) {
                                status = "Arquivo indisponível ou fora da pasta PhoneBox."
                            } else {
                                context.startActivity(Intent.createChooser(intent, "Abrir arquivo com"))
                            }
                        } catch (failure: Exception) {
                            status = "Não foi possível abrir o arquivo: " + (failure.message ?: "erro desconhecido")
                        }
                    }) { Text("Abrir") }
                    TextButton(enabled = exportingName == null, onClick = {
                        try {
                            val intent = com.lyravoxen.android.data.PhoneBoxInternalFileAccess
                                .createShareIntent(context, catalog, file.name)
                            if (intent == null) {
                                status = "Arquivo indisponível ou fora da pasta PhoneBox."
                            } else {
                                context.startActivity(Intent.createChooser(intent, "Compartilhar arquivo"))
                            }
                        } catch (failure: Exception) {
                            status = "Não foi possível compartilhar o arquivo: " + (failure.message ?: "erro desconhecido")
                        }
                    }) { Text("Compartilhar") }
                }
                Row(horizontalArrangement = Arrangement.spacedBy(6.dp), verticalAlignment = Alignment.CenterVertically) {
                    TextButton(
                        enabled = exportingName == null,
                        onClick = {
                            val destinationTree = locationStore.selectedTreeUriString(requireWrite = true)
                            if (destinationTree.isNullOrBlank()) {
                                status = "Selecione primeiro uma pasta SD/USB no painel de armazenamento externo."
                            } else {
                                scope.launch {
                                    exportingName = file.name
                                    status = ""
                                    exportProgress = 0L to file.sizeBytes
                                    exportIsCopying = false
                                    val cancellation = AtomicBoolean(false)
                                    val lastReportedPercent = AtomicInteger(-1)
                                    exportCancellation = cancellation
                                    val exportJob = kotlinx.coroutines.currentCoroutineContext()[kotlinx.coroutines.Job]
                                    try {
                                        val outcome = withContext(Dispatchers.IO) {
                                            externalExporter.exportManagedFile(
                                                file.name,
                                                destinationTree,
                                                isCancelled = { cancellation.get() || exportJob?.isActive == false },
                                                onProgress = { copied, total ->
                                                    val percent = if (total <= 0L) 100 else
                                                        ((copied * 100L) / total).toInt().coerceIn(0, 100)
                                                    val previous = lastReportedPercent.get()
                                                    if (percent != previous && lastReportedPercent.compareAndSet(previous, percent)) {
                                                        scope.launch {
                                                            if (exportCancellation === cancellation) {
                                                                exportProgress = copied to total
                                                                exportIsCopying = true
                                                            }
                                                        }
                                                    }
                                                }
                                            )
                                        }
                                        status = when (outcome) {
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.Promoted ->
                                                "Exportação concluída. O original interno foi preservado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.RenameUnavailable ->
                                                "O destino não permite finalizar a cópia com segurança; o arquivo parcial permanece com nome temporário."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.IntegrityRejected ->
                                                "A cópia externa não passou na verificação SHA-256; o original foi preservado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.WriteFailed ->
                                                "Falha ao gravar no destino externo; o original foi preservado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.Incomplete ->
                                                "A cópia externa ficou incompleta; o original foi preservado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.ProtocolRejected ->
                                                "O destino rejeitou a operação de exportação."
                                            com.lyravoxen.android.data.PhoneBoxStagingOutcome.PreflightCancelled ->
                                                "Exportação cancelada durante a verificação inicial; nenhum arquivo externo foi criado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.Cancelled ->
                                                "Exportação cancelada; o original foi preservado."
                                            is com.lyravoxen.android.data.PhoneBoxStagingOutcome.PeerRejected ->
                                                when (outcome.reason) {
                                                    "FILE_EXCEEDS_PHONEBOX_LITE_EXPORT_LIMIT" -> "Arquivo excede o limite de exportação do PhoneBox Lite (512 MiB)."
                                                    "SOURCE_NOT_MANAGED" -> "Arquivo não pertence ao armazenamento interno gerenciado."
                                                    "DESTINATION_NOT_AUTHORIZED" -> "Destino externo não autorizado."
                                                    else -> "Não foi possível exportar: " + outcome.reason
                                                }
                                        }
                                        files = withContext(Dispatchers.IO) { catalog.list() }
                                    } catch (cancelled: kotlinx.coroutines.CancellationException) {
                                        throw cancelled
                                    } catch (failure: Exception) {
                                        status = "Falha na exportação: " + (failure.message ?: "erro desconhecido")
                                    } finally {
                                        exportCancellation = null
                                        exportProgress = 0L to 0L
                                        exportIsCopying = false
                                        exportingName = null
                                    }
                                }
                            }
                        }
                    ) { Text(if (exportingName == file.name) "Exportando…" else "Exportar SD/USB") }
                    TextButton(enabled = exportingName == null, onClick = {
                        renameTarget = file
                        renameValue = file.name
                    }) { Text("Renomear") }
                    TextButton(enabled = exportingName == null, onClick = { deleteTarget = file }) { Text("Excluir") }
                }
            }
        }
        exportingName?.let { name ->
            PhoneBoxExportProgressPanel(
                fileName = name,
                copiedBytes = exportProgress.first,
                totalBytes = exportProgress.second,
                isCopying = exportIsCopying,
                onCancel = { exportCancellation?.set(true) }
            )
        }
        if (status.isNotBlank()) Text(
            status,
            color = if (status.startsWith("Exportação concluída")) Cyan else MaterialTheme.colorScheme.error,
            fontSize = 10.sp
        )
        Text(
            "Exportar SD/USB copia para a pasta SAF selecionada, verifica SHA-256 e mantém o original interno. Renomear e excluir atuam somente nas cópias privadas do PhoneBox.",
            color = Muted,
            fontSize = 10.sp
        )
    }

    renameTarget?.let { file ->
        AlertDialog(
            onDismissRequest = { renameTarget = null },
            title = { Text("Renomear arquivo") },
            text = {
                OutlinedTextField(
                    value = renameValue,
                    onValueChange = { renameValue = it },
                    singleLine = true,
                    label = { Text("Novo nome") }
                )
            },
            confirmButton = {
                TextButton(onClick = {
                    val oldName = file.name
                    val newName = renameValue.trim()
                    renameTarget = null
                    scope.launch {
                        loading = true
                        try {
                            val renamed = withContext(Dispatchers.IO) { catalog.rename(oldName, newName) }
                            files = withContext(Dispatchers.IO) { catalog.list() }
                            status = if (renamed) "Arquivo renomeado." else "Nome inválido, arquivo protegido ou destino já existente."
                        } catch (failure: Exception) {
                            status = "Falha ao renomear: " + (failure.message ?: "erro desconhecido")
                        } finally {
                            loading = false
                        }
                    }
                }) { Text("Salvar nome") }
            },
            dismissButton = { TextButton(onClick = { renameTarget = null }) { Text("Cancelar") } }
        )
    }

    deleteTarget?.let { file ->
        AlertDialog(
            onDismissRequest = { deleteTarget = null },
            title = { Text("Excluir cópia do PhoneBox?") },
            text = { Text("Esta ação remove somente a cópia privada " + file.name + ". Não apaga o arquivo original.") },
            confirmButton = {
                TextButton(onClick = {
                    val name = file.name
                    deleteTarget = null
                    scope.launch {
                        loading = true
                        try {
                            val deleted = withContext(Dispatchers.IO) { catalog.delete(name) }
                            files = withContext(Dispatchers.IO) { catalog.list() }
                            status = if (deleted) "Cópia removida do PhoneBox." else "Não foi possível remover esta cópia."
                        } catch (failure: Exception) {
                            status = "Falha ao excluir: " + (failure.message ?: "erro desconhecido")
                        } finally {
                            loading = false
                        }
                    }
                }) { Text("Excluir cópia") }
            },
            dismissButton = { TextButton(onClick = { deleteTarget = null }) { Text("Cancelar") } }
        )
    }
}


@Composable
internal fun PhoneBoxPeerPairingPanel(fg: Color, surface: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val scope = rememberCoroutineScope()
    val store = remember(context) { com.lyravoxen.android.data.PhoneBoxPeerIdentityStore(context) }
    var ownBundle by remember { mutableStateOf("") }
    var ownFingerprint by remember { mutableStateOf("") }
    var peerBundleInput by rememberSaveable { mutableStateOf("") }
    var peers by remember { mutableStateOf<List<com.lyravoxen.android.data.PhoneBoxPeerIdentityBundle>>(emptyList()) }
    var pendingPeer by remember { mutableStateOf<com.lyravoxen.android.data.PhoneBoxPeerIdentityBundle?>(null) }
    var pendingRemoval by remember { mutableStateOf<com.lyravoxen.android.data.PhoneBoxPeerIdentityBundle?>(null) }
    var loading by remember { mutableStateOf(false) }
    var status by remember { mutableStateOf("") }

    LaunchedEffect(store) {
        loading = true
        status = ""
        try {
            val identity = withContext(Dispatchers.IO) {
                com.lyravoxen.android.data.PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity()
            }
            ownFingerprint = identity.fingerprint
            ownBundle = com.lyravoxen.android.data.PhoneBoxPeerIdentityBundleCodec.encode(identity.certificate.encoded)
            peers = withContext(Dispatchers.IO) { store.list() }
        } catch (failure: Exception) {
            status = "Não foi possível preparar a identidade deste aparelho: " + (failure.message ?: "erro desconhecido")
        } finally {
            loading = false
        }
    }

    CardPanel(surface) {
        Text("PHONEBOX • PAREAMENTO DE DISPOSITIVOS", color = Cyan, fontWeight = FontWeight.Bold)
        Text(
            "Troque o código público PBOX1 entre os aparelhos. Antes de confirmar, compare o fingerprint SHA-256 por um canal confiável. A chave privada permanece protegida no AndroidKeyStore.",
            color = fg,
            fontSize = 12.sp
        )
        if (loading) {
            Row(verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                CircularProgressIndicator(modifier = Modifier.size(18.dp), strokeWidth = 2.dp)
                Text("Preparando identidade segura…", color = Muted, fontSize = 11.sp)
            }
        } else if (ownBundle.isNotBlank()) {
            Text("Meu fingerprint SHA-256", color = Muted, fontSize = 10.sp)
            Text(ownFingerprint.chunked(4).joinToString(":"), color = Cyan, fontWeight = FontWeight.Bold, fontSize = 11.sp)
            Button(
                onClick = {
                    val clipboard = context.getSystemService(android.content.ClipboardManager::class.java)
                    clipboard?.setPrimaryClip(android.content.ClipData.newPlainText("PhoneBox PBOX1", ownBundle))
                    status = if (clipboard != null) "Código público copiado. Compartilhe somente com o dispositivo escolhido." else "Não foi possível acessar a área de transferência."
                },
                modifier = Modifier.testTag("phonebox-copy-own-bundle")
            ) { Text("Copiar meu código PBOX1") }
        }

        Text("Código PBOX1 recebido do outro aparelho", color = fg, fontWeight = FontWeight.SemiBold, fontSize = 12.sp)
        OutlinedTextField(
            value = peerBundleInput,
            onValueChange = { peerBundleInput = it },
            modifier = Modifier.fillMaxWidth().testTag("phonebox-peer-bundle-input"),
            minLines = 2,
            maxLines = 4,
            label = { Text("Cole o código público do outro aparelho") },
            placeholder = { Text("PBOX1:…") }
        )
        Button(
            onClick = {
                try {
                    val bundle = com.lyravoxen.android.data.PhoneBoxPeerIdentityBundleCodec.decode(peerBundleInput.trim())
                    val certificate = java.security.cert.CertificateFactory.getInstance("X.509")
                        .generateCertificate(java.io.ByteArrayInputStream(bundle.certificateDer)) as java.security.cert.X509Certificate
                    certificate.checkValidity()
                    require(bundle.fingerprint != ownFingerprint) { "Este código pertence a este mesmo aparelho" }
                    pendingPeer = bundle
                    status = ""
                } catch (failure: Exception) {
                    pendingPeer = null
                    status = "Código recusado: " + (failure.message ?: "formato ou certificado inválido")
                }
            },
            enabled = !loading && peerBundleInput.isNotBlank(),
            modifier = Modifier.testTag("phonebox-validate-peer-bundle")
        ) { Text("Validar código") }

        if (peers.isEmpty()) {
            Text("Nenhum dispositivo pareado ainda.", color = Muted, fontSize = 11.sp)
        } else {
            Text("DISPOSITIVOS CONFIRMADOS (" + peers.size + "/32)", color = Cyan, fontWeight = FontWeight.Bold, fontSize = 10.sp)
            peers.forEach { peer ->
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Column(Modifier.weight(1f), verticalArrangement = Arrangement.spacedBy(2.dp)) {
                        Text(peer.subject, color = fg, fontSize = 11.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                        Text(peer.fingerprint.chunked(4).joinToString(":"), color = Muted, fontSize = 9.sp)
                    }
                    TextButton(onClick = { pendingRemoval = peer }, modifier = Modifier.testTag("phonebox-request-remove-peer")) { Text("Remover") }
                }
            }
        }
        if (status.isNotBlank()) {
            Text(status, color = if (status.startsWith("Código recusado")) MaterialTheme.colorScheme.error else fg, fontSize = 10.sp)
        }
        Text(
            "O pareamento salva somente certificado público e fingerprint. Ainda não inicia transferência: cada envio exigirá destino, consentimento explícito e validação mTLS.",
            color = Muted,
            fontSize = 10.sp
        )
    }

    pendingPeer?.let { peer ->
        AlertDialog(
            onDismissRequest = { pendingPeer = null },
            title = { Text("Confirmar dispositivo") },
            text = {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text(peer.subject)
                    Text("Fingerprint SHA-256:", fontWeight = FontWeight.Bold)
                    Text(peer.fingerprint.chunked(4).joinToString(":"))
                    Text("Confirme somente se esse fingerprint foi comparado com o outro aparelho por um canal confiável.")
                }
            },
            confirmButton = {
                TextButton(onClick = {
                    val selected = peer
                    pendingPeer = null
                    scope.launch {
                        loading = true
                        try {
                            withContext(Dispatchers.IO) { store.save(selected, userConfirmed = true) }
                            peers = withContext(Dispatchers.IO) { store.list() }
                            status = "Dispositivo pareado. Nenhuma chave privada foi compartilhada."
                        } catch (failure: Exception) {
                            status = "Não foi possível salvar o pareamento: " + (failure.message ?: "erro desconhecido")
                        } finally {
                            loading = false
                        }
                    }
                }, modifier = Modifier.testTag("phonebox-confirm-peer")) { Text("Confirmar fingerprint") }
            },
            dismissButton = { TextButton(onClick = { pendingPeer = null }) { Text("Cancelar") } }
        )
    }

    pendingRemoval?.let { peer ->
        AlertDialog(
            onDismissRequest = { pendingRemoval = null },
            title = { Text("Remover dispositivo pareado?") },
            text = { Text(peer.subject + "\n" + peer.fingerprint.chunked(4).joinToString(":")) },
            confirmButton = {
                TextButton(onClick = {
                    val selected = peer
                    pendingRemoval = null
                    scope.launch {
                        try {
                            withContext(Dispatchers.IO) { store.remove(selected.fingerprint, userConfirmed = true) }
                            peers = withContext(Dispatchers.IO) { store.list() }
                            status = "Dispositivo removido deste aparelho."
                        } catch (failure: Exception) {
                            status = "Não foi possível remover o dispositivo: " + (failure.message ?: "erro desconhecido")
                        }
                    }
                }, modifier = Modifier.testTag("phonebox-confirm-remove-peer")) { Text("Remover") }
            },
            dismissButton = { TextButton(onClick = { pendingRemoval = null }) { Text("Cancelar") } }
        )
    }
}


@Composable
private fun PhoneBoxExternalLocationPanel(fg: Color, surface: Color) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val store = remember(context) { com.lyravoxen.android.data.PhoneBoxLocationStore(context) }
    var state by remember { mutableStateOf(store.current()) }
    val treePicker = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.OpenDocumentTree()
    ) { uri ->
        if (uri != null) state = store.persistTree(uri) else state = store.current()
    }

    CardPanel(surface) {
        Text("PHONEBOX EXPANDIDO • SD / USB / PROVEDORES", color = Cyan, fontWeight = FontWeight.Bold)
        Text(
            "Opcional. Escolha uma pasta disponibilizada pelo Android para usar um cartão SD, unidade USB ou outro provedor compatível. A disponibilidade depende do aparelho e do provedor.",
            color = fg,
            fontSize = 12.sp
        )
        Button(onClick = { treePicker.launch(null) }) { Text("Conectar pasta ou unidade") }
        Text(
            when (state.status) {
                com.lyravoxen.android.data.PhoneBoxLocationStatus.INTERNAL_ONLY -> "Somente armazenamento interno ativo."
                com.lyravoxen.android.data.PhoneBoxLocationStatus.PROVIDER_AVAILABLE -> "Pasta externa autorizada para leitura e gravação."
                com.lyravoxen.android.data.PhoneBoxLocationStatus.READ_ONLY -> "Pasta externa autorizada somente para leitura."
                com.lyravoxen.android.data.PhoneBoxLocationStatus.PERMISSION_REVOKED -> "A permissão da pasta foi revogada ou não pôde ser mantida. Selecione novamente."
            },
            color = if (state.status == com.lyravoxen.android.data.PhoneBoxLocationStatus.PERMISSION_REVOKED) MaterialTheme.colorScheme.error else fg,
            fontSize = 11.sp
        )
        if (state.status != com.lyravoxen.android.data.PhoneBoxLocationStatus.INTERNAL_ONLY) {
            OutlinedButton(onClick = { store.clear(); state = store.current() }) {
                Text("Desconectar pasta")
            }
        }
        Text(
            "O PhoneBox guarda somente a referência SAF e a permissão escolhida. Nenhum original é movido ou apagado; a recepção segura exige pareamento mTLS, consentimento e validação SHA-256.",
            color = Muted,
            fontSize = 10.sp
        )
    }
}

@Composable
private fun BlockCard(index: Int, text: String, active: Boolean, fg: Color, surface: Color, accent: Color, modifier: Modifier, onClick: () -> Unit) {
    Column(modifier.background(surface, RoundedCornerShape(14.dp))
        .border(if (active) 2.dp else 1.dp, if (active) accent else Muted.copy(alpha = .25f), RoundedCornerShape(14.dp))
        .clickable(onClick = onClick).padding(11.dp), verticalArrangement = Arrangement.spacedBy(7.dp)) {
        Text("BLOCO ${index + 1}${if (active) " • SELECIONADO" else ""}", color = accent, fontSize = 10.sp, fontWeight = FontWeight.Bold)
        Text(text, color = fg, fontSize = 14.sp, lineHeight = 20.sp, maxLines = 14, overflow = TextOverflow.Ellipsis)
        Text("Selecionar", color = accent, fontSize = 10.sp)
    }
}

@Composable
private fun CardPanel(surface: Color, content: @Composable ColumnScope.() -> Unit) {
    Surface(color = surface, shape = RoundedCornerShape(15.dp), tonalElevation = 1.dp, modifier = Modifier.fillMaxWidth()) {
        Column(Modifier.padding(12.dp), verticalArrangement = Arrangement.spacedBy(8.dp), content = content)
    }
}

private fun splitStanzas(text: String): List<String> {
    val normalized = text.replace("\r\n", "\n").replace('\r', '\n')
    val stanzas = normalized.split(Regex("\\n\\s*\\n")).map { it.trim() }.filter { it.isNotBlank() }
    if (stanzas.size == 1 && stanzas[0].lines().size > 6) return stanzas[0].lines().chunked(4).map { it.joinToString("\n") }
    return stanzas.ifEmpty { if (text.isBlank()) emptyList() else listOf(text.trim()) }
}

private fun extractVideoId(input: String): String {
    val raw = input.trim()
    if (Regex("^[A-Za-z0-9_-]{11}$").matches(raw)) return raw
    val uri = runCatching { java.net.URI(raw) }.getOrNull() ?: return ""
    val host = uri.host?.lowercase().orEmpty()
    val id = when {
        host == "youtu.be" || host == "www.youtu.be" -> uri.path.trim('/')
        host.endsWith("youtube.com") -> when {
            uri.path == "/watch" -> uri.rawQuery.orEmpty().split('&').firstOrNull { it.startsWith("v=") }?.substringAfter("v=")
            uri.path.startsWith("/embed/") || uri.path.startsWith("/shorts/") -> uri.path.substringAfterLast('/')
            else -> null
        }
        else -> null
    }.orEmpty()
    return id.takeIf { Regex("^[A-Za-z0-9_-]{11}$").matches(it) }.orEmpty()
}

private fun buildLocalAudioMediaItem(context: Context, uri: Uri): MediaItem {
    val displayName = runCatching {
        context.contentResolver.query(
            uri,
            arrayOf(android.provider.OpenableColumns.DISPLAY_NAME),
            null,
            null,
            null
        )?.use { cursor -> if (cursor.moveToFirst()) cursor.getString(0) else null }
    }.getOrNull() ?: uri.lastPathSegment?.substringAfterLast('/') ?: "Áudio local"
    return MediaItem.Builder()
        .setUri(uri)
        .setMediaMetadata(
            androidx.media3.common.MediaMetadata.Builder().setTitle(displayName).build()
        )
        .build()
}
