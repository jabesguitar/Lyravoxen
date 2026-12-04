package com.lyravoxen.android

import android.os.Bundle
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
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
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
import com.lyravoxen.android.data.ExternalDesktopSessionStore
import com.lyravoxen.android.data.ExternalDesktopAudioBridge
import com.lyravoxen.android.data.ExternalDesktopActionBus
import com.lyravoxen.android.data.ExternalDesktopCommand
import com.lyravoxen.android.data.ExternalDesktopCommandReadiness
import com.lyravoxen.android.data.DesktopRequestItem
import com.lyravoxen.android.data.DesktopOfflineItem
import com.lyravoxen.android.data.DesktopSnapshot
import com.lyravoxen.android.data.DesktopLayoutProfile
import com.lyravoxen.android.data.WebDesktopReceiverHolder
import com.lyravoxen.android.data.AndroidLibraryStore
import com.lyravoxen.android.data.AndroidSettingsRepository
import com.lyravoxen.android.data.BibleBookItem
import com.lyravoxen.android.data.BibleChapterData
import com.lyravoxen.android.data.BibleRepository
import com.lyravoxen.android.data.RemoteControlClient
import com.lyravoxen.android.data.RequestCommandAckPolicy
import com.lyravoxen.android.data.RequestTokenVault
import com.lyravoxen.android.data.RemoteControlPinVault
import com.lyravoxen.android.data.SavedSong
import com.lyravoxen.android.data.AudioQueueStore
import com.lyravoxen.android.data.CloudRequestStore
import com.lyravoxen.android.data.CloudRequestsClient
import com.lyravoxen.android.data.RequestSyncPolicy
import com.lyravoxen.android.data.SongRequest
import com.lyravoxen.android.data.OfflineRequestStore
import com.lyravoxen.android.data.OfflineRequestCleanupScheduler
import com.lyravoxen.android.data.OfflineRequestCopy
import com.lyravoxen.android.data.OfflineRequestPolicy
import kotlinx.coroutines.delay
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

private enum class Workspace(val label: String) {
    LIVE("Ao vivo"), LYRICS("Letras"), NEXT("Próxima"), BIBLE("Bíblia"), HELP("Ajuda"), REQUESTS("Pedidos"), OFFLINE_LIBRARY("Biblioteca Offline")
}
private val Navy = Color(0xFF07172E)
private val Panel = Color(0xFF102744)
private val Cyan = Color(0xFF20D5E8)
private val Muted = Color(0xFF9CB2C9)

class MainActivity : ComponentActivity() {
    private val powerRepository by lazy { DevicePowerRepository.get(applicationContext) }
    private var powerLease: Closeable? = null
    private val frameHealthMonitor by lazy { FrameHealthMonitor() }
    private var powerSnapshot by mutableStateOf(DevicePowerSnapshot())

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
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
        runCatching { OfflineRequestCleanupScheduler.ensureScheduled(applicationContext) }
        setContent { LyravoxenWorkspace(AndroidLibraryStore(applicationContext), powerSnapshot) }
    }

    override fun onStart() {
        super.onStart()
        if (powerLease == null) powerLease = powerRepository.acquire()
        frameHealthMonitor.start(window)
    }

    override fun onStop() {
        val frameHealth = frameHealthMonitor.stop()
        if (applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0 && frameHealth != null) {
            Log.d("LyravoxenFrameHealth", frameHealth.toDebugSummary())
        }
        powerLease?.close()
        powerLease = null
        super.onStop()
    }

    override fun onDestroy() {
        frameHealthMonitor.close()
        WebDesktopReceiverHolder.instance.stop()
        super.onDestroy()
    }
}

@Composable
private fun LyravoxenWorkspace(store: AndroidLibraryStore, powerSnapshot: DevicePowerSnapshot) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val workloadPolicy = remember(powerSnapshot) { DevicePowerPolicy.resolve(powerSnapshot) }
    val clipboardManager = androidx.compose.ui.platform.LocalClipboardManager.current
    val settingsRepository = remember(context) { AndroidSettingsRepository(context) }
    val persistedSettings by produceState<com.lyravoxen.android.data.LyravoxenSettings?>(initialValue = null, settingsRepository) {
        settingsRepository.settings.collect { value = it }
    }
    var settingsLoaded by remember { mutableStateOf(false) }
    val requestTokenVault = remember { RequestTokenVault(context) }
    val remotePinVault = remember { RemoteControlPinVault(context) }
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
    var url by rememberSaveable { mutableStateOf("") }
    var lyrics by rememberSaveable { mutableStateOf("") }
    var search by rememberSaveable { mutableStateOf("") }
    var currentBlock by rememberSaveable { mutableIntStateOf(0) }
    var projectedText by rememberSaveable { mutableStateOf("A prévia local aparecerá aqui") }
    var savedSongs by remember { mutableStateOf(emptyList<SavedSong>()) }
    var busy by remember { mutableStateOf(false) }
    var bibleBooks by remember { mutableStateOf(emptyList<BibleBookItem>()) }
    var bibleVersion by rememberSaveable { mutableStateOf("alm1911") }
    var bibleReference by rememberSaveable { mutableStateOf("João 3:16") }
    var bibleChapter by remember { mutableStateOf<BibleChapterData?>(null) }
    var bibleStatus by remember { mutableStateOf("Toque em Carregar livros para consultar a Bíblia.") }
    var bibleBookIndex by remember { mutableIntStateOf(-1) }
    var chapterNumber by remember { mutableIntStateOf(1) }
    val remote = remember { RemoteControlClient() }
    val requestStore = remember { CloudRequestStore(context) }
    val desktopCommandReadiness = remember { ExternalDesktopCommandReadiness() }
    val offlineRequestStore = remember { OfflineRequestStore(context) }
    var offlineCopies by remember { mutableStateOf(emptyList<OfflineRequestCopy>()) }
    var offlineStorageWarning by remember { mutableStateOf(offlineRequestStore.storageWarning().orEmpty()) }
    var offlineUnavailableIds by remember { mutableStateOf(emptySet<String>()) }
    var offlineTtlDays by remember { mutableIntStateOf(14) }
    var offlineBusyId by remember { mutableStateOf("") }
    var offlinePlayingPath by rememberSaveable { mutableStateOf<String?>(null) }
    val requestClient = remember { CloudRequestsClient() }
    val requestSyncMutex = remember { Mutex() }
    var requestUrl by rememberSaveable { mutableStateOf(CloudRequestsClient.DEFAULT_BASE_URL) }
    var requestToken by remember { mutableStateOf("") }
    var requestHasLegacyPlaintext by remember { mutableStateOf(false) }
    var requestAuto by remember { mutableStateOf(true) }
    var requests by remember { mutableStateOf(emptyList<SongRequest>()) }
    var requestStatus by remember { mutableStateOf("Carregando configuração segura de pedidos…") }
    var requestBusy by remember { mutableStateOf(false) }
    var projectionStatus by remember { mutableStateOf("Tela externa ainda não aberta.") }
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
        savedSongs = store.all()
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
    val bible = remember { BibleRepository(context) }
    val scope = rememberCoroutineScope()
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
    var audioController by remember { mutableStateOf<MediaController?>(null) }
    var audioPlaying by remember { mutableStateOf(false) }
    var currentAudioTrack by rememberSaveable { mutableStateOf("") }
    var localAudioUris by rememberSaveable { mutableStateOf("") }
    var localAudioName by rememberSaveable { mutableStateOf("") }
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
    DisposableEffect(audioController) {
        val controller = audioController
        if (controller == null) {
            onDispose { }
        } else {
            val listener = object : Player.Listener {
                override fun onIsPlayingChanged(isPlaying: Boolean) { audioPlaying = isPlaying }
                override fun onMediaItemTransition(mediaItem: MediaItem?, reason: Int) {
                    currentAudioTrack = mediaItem?.mediaMetadata?.title?.toString().orEmpty()
                }
            }
            controller.addListener(listener)
            audioPlaying = controller.isPlaying
            currentAudioTrack = controller.currentMediaItem?.mediaMetadata?.title?.toString().orEmpty()
            onDispose { controller.removeListener(listener) }
        }
    }
    LaunchedEffect(audioController, localAudioUris, settingsLoaded) {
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
        } else if (controller != null && uris.isNotEmpty() && !queueAlreadyMatches) {
            runCatching {
                controller.setMediaItems(uris.map { buildLocalAudioMediaItem(context, Uri.parse(it)) })
                controller.prepare()
            }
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
    val audioPicker = rememberLauncherForActivityResult(ActivityResultContracts.OpenMultipleDocuments()) { uris ->
        if (uris.isNotEmpty()) {
            uris.forEach { uri ->
                runCatching {
                    context.contentResolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION)
                }
            }
            localAudioUris = AudioQueueStore.encode(uris.map { it.toString() })
            localAudioName = "${uris.size} faixa(s) na fila local"
            scope.launch { settingsRepository.updateLocalAudioQueue(localAudioUris, localAudioName) }
            val mediaItems = uris.map { uri -> buildLocalAudioMediaItem(context, uri) }
            currentAudioTrack = mediaItems.firstOrNull()?.mediaMetadata?.title?.toString().orEmpty()
            audioController?.run {
                setMediaItems(mediaItems)
                prepare()
                play()
            }
        }
    }
    fun loadSavedSong(song: SavedSong) {
        title = song.title
        artist = song.artist
        author = song.author
        url = song.url
        lyrics = song.lyrics
        val savedUris = AudioQueueStore.decode(song.audioUris)
        localAudioUris = AudioQueueStore.encode(savedUris)
        localAudioName = if (savedUris.isEmpty()) "" else "${savedUris.size} faixa(s) vinculada(s) à música"
        currentAudioTrack = ""
        currentBlock = 0
        projectedText = splitStanzas(song.lyrics).firstOrNull().orEmpty()
        scope.launch { settingsRepository.updateLocalAudioQueue(localAudioUris, localAudioName) }
        audioController?.let { controller ->
            if (savedUris.isEmpty()) {
                controller.pause()
                controller.clearMediaItems()
            } else {
                controller.setMediaItems(savedUris.map { buildLocalAudioMediaItem(context, Uri.parse(it)) })
                controller.prepare()
            }
        }
    }

    val bg = if (light) Color(0xFFF1F5FA) else Navy
    val surface = if (light) Color.White else Panel
    val fg = if (light) Color(0xFF14243A) else Color(0xFFEAF4FF)
    val accent = if (light) Color(0xFF087F9D) else Cyan

    fun saveSettings() {
        scope.launch { settingsRepository.updateRemoteSettings(light, address) }
    }
    fun send(command: String, argument: String = "", done: (String) -> Unit = { remoteStatus = it }) {
        if (busy) return
        busy = true
        scope.launch {
            remote.command(address, pin, command, argument).onSuccess { done(it) }.onFailure { done("Falha: ${it.message}") }
            busy = false
        }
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

    fun openRequest(item: SongRequest) {
        if (item.url.isBlank()) {
            requestStatus = "Este pedido não contém um link reconhecido. Confira o texto recebido."
            return
        }
        runCatching { context.startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(item.url))) }
            .onFailure { requestStatus = "Não foi possível abrir o link: " + (it.message ?: "") }
    }

    fun prepareRequestAsNext(item: SongRequest) {
        val expectedVideoId = extractVideoId(item.url)
        if (expectedVideoId.isBlank()) {
            requestStatus = "O link não é um vídeo do YouTube. Abra o pedido para conferir."
            return
        }
        if (address.isBlank() || pin.isBlank()) {
            requestStatus = "Conecte primeiro ao computador na aba Ao vivo para preparar a próxima música."
            return
        }
        scope.launch {
            requestBusy = true
            remote.command(address, pin, "setnext", "0|" + item.url)
                .onSuccess { message ->
                    requestStatus = message
                    // /api reports HTTP 200 even for handler refusals. Remove the inbox item
                    // only when the exact positive ACK for this video comes back.
                    if (RequestCommandAckPolicy.isSetNextAccepted(message, expectedVideoId)) {
                        removeRequest(item)
                    }
                }
                .onFailure { requestStatus = "Não foi possível enviar ao computador: " + (it.message ?: "") }
            requestBusy = false
        }
    }

    fun playOfflineCopy(copy: OfflineRequestCopy) {
        if (audioController == null) {
            requestStatus = "O player local ainda está conectando. Tente novamente."
            return
        }
        scope.launch {
            // Re-read the canonical catalog entry on IO and verify both size and SHA-256 before playback.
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
                .setMediaId("offline:${verifiedCopy.requestId}")
                .setUri(Uri.fromFile(audioFile))
                .setMediaMetadata(MediaMetadata.Builder().setTitle(verifiedCopy.title).build())
                .build()
            runCatching {
                val activeOfflineIndex = (0 until controller.mediaItemCount).firstOrNull { index ->
                    controller.getMediaItemAt(index).mediaId == item.mediaId
                }
                val targetIndex = activeOfflineIndex ?: controller.mediaItemCount.also {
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
    }

    fun removeOfflineCopy(copy: OfflineRequestCopy) {
        scope.launch {
            val controller = audioController
            val mediaId = "offline:${copy.requestId}"
            val playingIndex = controller?.currentMediaItemIndex?.takeIf { index ->
                index in 0 until controller.mediaItemCount &&
                    controller.getMediaItemAt(index).mediaId == mediaId
            }
            if (playingIndex != null && controller?.isPlaying == true) {
                requestStatus = "Pause a reprodução antes de remover esta cópia offline."
                return@launch
            }

            offlineBusyId = copy.requestId
            val result = runCatching {
                // Remove a paused Media3 reference first so the queue cannot point at a deleted file.
                val playlistIndex = (0 until (controller?.mediaItemCount ?: 0)).firstOrNull { index ->
                    controller?.getMediaItemAt(index)?.mediaId == mediaId
                }
                if (playlistIndex != null) controller?.removeMediaItem(playlistIndex)
                kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                    val removed = offlineRequestStore.remove(copy.requestId)
                    val records = offlineRequestStore.allStrict()
                    val unavailable = records.filterNot { entry -> File(entry.localPath).isFile }
                        .map { entry -> entry.requestId }.toSet()
                    Triple(removed, records, unavailable)
                }
            }
            result.onSuccess { (removed, records, unavailable) ->
                offlineCopies = records
                offlineUnavailableIds = unavailable
                offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                if (offlinePlayingPath == copy.localPath) offlinePlayingPath = null
                requestStatus = if (removed) "Cópia offline removida. O pedido remoto não foi alterado."
                    else "A cópia offline não foi encontrada."
            }.onFailure {
                requestStatus = it.message ?: "Não foi possível remover a cópia offline."
            }
            offlineBusyId = ""
        }
    }

    fun addRequestToQueue(item: SongRequest) {
        if (extractVideoId(item.url).isBlank()) {
            requestStatus = "O link não é um vídeo do YouTube."
            return
        }
        if (address.isBlank() || pin.isBlank()) {
            requestStatus = "Conecte ao computador na aba Ao vivo para usar a fila remota."
            return
        }
        scope.launch {
            requestBusy = true
            remote.command(address, pin, "qadd", "url|" + item.url)
                .onSuccess { requestStatus = it }
                .onFailure { requestStatus = "Falha ao adicionar à fila: " + (it.message ?: "") }
            requestBusy = false
        }
    }

    fun saveRequestOffline(item: SongRequest) {
        if (item.url.isBlank()) {
            requestStatus = "Este pedido não possui um link direto para download. Associe um arquivo MP3/WAV local."
            return
        }
        scope.launch {
            offlineBusyId = item.id
            val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                val saved = offlineRequestStore.saveDirectAudio(item.id, item.name, item.url, offlineTtlDays)
                saved to offlineRequestStore.allStrict()
            }
            result.first.onSuccess {
                offlineCopies = result.second
                offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                requestStatus = "Cópia offline confirmada; o pedido original foi mantido."
            }.onFailure { requestStatus = it.message ?: "Não foi possível salvar o pedido offline." }
            offlineBusyId = ""
        }
    }

    fun refreshOfflineLibrary() {
        scope.launch {
            val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                runCatching {
                    offlineRequestStore.purgeExpired()
                    val records = offlineRequestStore.allStrict()
                    val unavailable = records.filterNot { File(it.localPath).isFile }.map { it.requestId }.toSet()
                    records to unavailable
                }
            }
            result.onSuccess { (records, unavailable) ->
                offlineCopies = records
                offlineUnavailableIds = unavailable
                offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
            }.onFailure { offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline." }
        }
    }

    LaunchedEffect(Unit) {
        ExternalDesktopActionBus.commands.collect { command ->
            desktopCommandReadiness.await(command)
            when (command) {
                is ExternalDesktopCommand.OpenRequest ->
                    requests.firstOrNull { it.id == command.requestId }?.let(::openRequest)
                        ?: run { requestStatus = "O pedido selecionado não está mais disponível." }
                is ExternalDesktopCommand.PrepareRequestAsNext ->
                    requests.firstOrNull { it.id == command.requestId }?.let(::prepareRequestAsNext)
                        ?: run { requestStatus = "O pedido selecionado não está mais disponível." }
                is ExternalDesktopCommand.AddRequestToQueue ->
                    requests.firstOrNull { it.id == command.requestId }?.let(::addRequestToQueue)
                        ?: run { requestStatus = "O pedido selecionado não está mais disponível." }
                is ExternalDesktopCommand.SaveRequestOffline ->
                    requests.firstOrNull { it.id == command.requestId }?.let(::saveRequestOffline)
                        ?: run { requestStatus = "O pedido selecionado não está mais disponível." }
                is ExternalDesktopCommand.PlayOfflineCopy ->
                    offlineCopies.firstOrNull { it.requestId == command.requestId }?.let(::playOfflineCopy)
                        ?: run { requestStatus = "A cópia offline selecionada não está mais disponível." }
                is ExternalDesktopCommand.RemoveOfflineCopy ->
                    offlineCopies.firstOrNull { it.requestId == command.requestId }?.let(::removeOfflineCopy)
                        ?: run { requestStatus = "A cópia offline selecionada não está mais disponível." }
                ExternalDesktopCommand.RefreshOfflineLibrary -> refreshOfflineLibrary()
            }
        }
    }

    LaunchedEffect(Unit) {
        var failures = 0
        var offlineLoaded = false
        while (!offlineLoaded) {
            val loadResult = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                runCatching {
                    // A failed catalog read must not release queued playback/removal commands.
                    offlineRequestStore.purgeExpired()
                    offlineRequestStore.allStrict()
                }
            }
            loadResult.onSuccess { loadedCopies ->
                offlineCopies = loadedCopies
                offlineUnavailableIds = emptySet()
                offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                desktopCommandReadiness.markOfflineReady()
                offlineLoaded = true
            }.onFailure { error ->
                failures += 1
                offlineStorageWarning = "A biblioteca offline ainda não pôde ser lida. Os comandos externos permanecem aguardando; nova tentativa automática. ${error.message ?: "erro desconhecido"}"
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
                .onSuccess { savedSongs = store.all() }
                .onFailure { remoteStatus = "Falha ao excluir música: ${it.message}" }
        }
    }

    fun saveSong(audioUris: String) {
        val id = extractVideoId(url).ifBlank { "local-" + System.currentTimeMillis() }
        scope.launch {
            runCatching { store.save(SavedSong(id, title, artist, url.trim(), lyrics, System.currentTimeMillis(), audioUris, author)) }
                .onSuccess { savedSongs = store.all(); remoteStatus = "Música salva na biblioteca local." }
                .onFailure { remoteStatus = "Falha ao salvar música: ${it.message}" }
        }
    }
    fun loadBibleBooks() {
        if (busy) return
        busy = true; bibleStatus = "Carregando lista de livros…"
        scope.launch {
            bible.books().onSuccess { bibleBooks = it; bibleStatus = "${it.size} livros disponíveis." }
                .onFailure { bibleStatus = "Não foi possível carregar: ${it.message}" }
            busy = false
        }
    }
    fun loadBibleChapter(book: BibleBookItem, chapter: Int) {
        if (busy) return
        busy = true; bibleStatus = "Carregando ${book.name} $chapter…"
        scope.launch {
            bible.chapter(bibleVersion, book, chapter).onSuccess {
                bibleChapter = it; bibleBookIndex = bibleBooks.indexOfFirst { b -> b.slug == book.slug }; chapterNumber = chapter
                bibleReference = "${book.name} $chapter"; bibleStatus = if (it.copyright.isBlank()) "Texto carregado" else it.copyright
            }.onFailure { bibleStatus = "Erro ao carregar capítulo: ${it.message}" }
            busy = false
        }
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
                                url, { url = it }, lyrics, { lyrics = it },
                                { saveSong(localAudioUris); remoteStatus = "Música salva na biblioteca local." },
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
                                onSaveOffline = { item ->
                                    if (item.url.isBlank()) {
                                        requestStatus = "Este pedido não possui um link direto para download. Associe um arquivo MP3/WAV local."
                                    } else {
                                        scope.launch {
                                            offlineBusyId = item.id
                                            val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                                val saved = offlineRequestStore.saveDirectAudio(item.id, item.name, item.url, offlineTtlDays)
                                                saved to offlineRequestStore.allStrict()
                                            }
                                            result.first.onSuccess {
                                                offlineCopies = result.second
                                                offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                                requestStatus = "Cópia offline confirmada (${it.sizeBytes} bytes, SHA-256 validado). O pedido original foi mantido na fila."
                                            }.onFailure {
                                                requestStatus = it.message ?: "Não foi possível salvar o pedido offline."
                                            }
                                            offlineBusyId = ""
                                        }
                                    }
                                },
                                onPlayOffline = { playOfflineCopy(it) },
                                onRemoveOffline = { removeOfflineCopy(it) },
                                onRefreshOffline = {

                                    scope.launch {

                                        val refreshResult = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {


                                            runCatching {


                                                offlineRequestStore.purgeExpired()


                                                val records = offlineRequestStore.allStrict()


                                                val unavailable = records.filterNot { File(it.localPath).isFile }.map { it.requestId }.toSet()


                                                records


                                                records to unavailable


                                            }


                                        }


                                        refreshResult.onSuccess { (records, unavailable) ->


                                            offlineCopies = records


                                            offlineUnavailableIds = unavailable


                                            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()


                                        }.onFailure {


                                            offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline."


                                        }

                                    }

                                },
                                onImportAudio = { item, uri ->
                                    scope.launch {
                                        offlineBusyId = item.id
                                        val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                            val imported = offlineRequestStore.importAudio(item.id, item.name, uri, offlineTtlDays)
                                            imported to offlineRequestStore.allStrict()
                                        }
                                        result.first.onSuccess {
                                            offlineCopies = result.second
                                            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                            requestStatus = "Áudio local copiado para a biblioteca offline. O pedido original foi mantido."
                                        }.onFailure {
                                            requestStatus = it.message ?: "Não foi possível importar o áudio."
                                        }
                                        offlineBusyId = ""
                                    }
                                }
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
                                        onRefresh = {
                                            scope.launch {
                                                val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                                    runCatching {
                                                        offlineRequestStore.purgeExpired()
                                                        val records = offlineRequestStore.allStrict()
                                                        val unavailable = records.filterNot { copy -> File(copy.localPath).isFile }
                                                            .map { copy -> copy.requestId }.toSet()
                                                        records to unavailable
                                                    }
                                                }
                                                result.onSuccess { (records, unavailable) ->
                                                    offlineCopies = records
                                                    offlineUnavailableIds = unavailable
                                                    offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                                }.onFailure {
                                                    offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline."
                                                }
                                            }
                                        }
                                    )
                                }
                            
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
    // required for command delivery: ExternalDesktopSessionStore applies every command itself.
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

    LaunchedEffect(externalDesktop, selected, title, artist, author, lyrics, projectedText, currentBlock, bibleChapter, bibleReference, bibleVersion, search, remoteStatus, requests, offlineCopies, requestStatus, offlineStorageWarning, offlineTtlDays, requestBusy, offlineBusyId, offlineUnavailableIds) {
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
                nextQuery = search,
                remoteStatus = remoteStatus,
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
                            url, { url = it }, lyrics, { lyrics = it }, { saveSong(localAudioUris); remoteStatus = "Música salva na biblioteca local." },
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
                                onSaveOffline = { item ->
                                    if (item.url.isBlank()) requestStatus = "Pedido sem link: associe um áudio MP3/WAV local."
                                    else scope.launch {
                                        offlineBusyId = item.id
                                        val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                            val saved = offlineRequestStore.saveDirectAudio(item.id, item.name, item.url, offlineTtlDays)
                                            saved to offlineRequestStore.allStrict()
                                        }
                                        result.first.onSuccess {
                                            offlineCopies = result.second
                                            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                            requestStatus = "Cópia offline confirmada; pedido original mantido na inbox."
                                        }.onFailure { requestStatus = it.message ?: "Falha ao salvar offline." }
                                        offlineBusyId = ""
                                    }
                                },
                                onPlayOffline = { playOfflineCopy(it) },
                                onRemoveOffline = { removeOfflineCopy(it) },
                                onRefreshOffline = {

                                    scope.launch {

                                        val refreshResult = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {


                                            runCatching {


                                                offlineRequestStore.purgeExpired()


                                                val records = offlineRequestStore.allStrict()


                                                val unavailable = records.filterNot { File(it.localPath).isFile }.map { it.requestId }.toSet()


                                                records


                                                records to unavailable


                                            }


                                        }


                                        refreshResult.onSuccess { (records, unavailable) ->


                                            offlineCopies = records


                                            offlineUnavailableIds = unavailable


                                            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()


                                        }.onFailure {


                                            offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline."


                                        }

                                    }

                                },
                                onImportAudio = { item, uri ->
                                    scope.launch {
                                        offlineBusyId = item.id
                                        val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                            val imported = offlineRequestStore.importAudio(item.id, item.name, uri, offlineTtlDays)
                                            imported to offlineRequestStore.allStrict()
                                        }
                                        result.first.onSuccess {
                                            offlineCopies = result.second
                                            offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                            requestStatus = "Áudio importado; pedido original mantido."
                                        }.onFailure { requestStatus = it.message ?: "Falha ao importar áudio." }
                                        offlineBusyId = ""
                                    }
                                }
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
                                        onRefresh = {
                                            scope.launch {
                                                val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                                    runCatching {
                                                        offlineRequestStore.purgeExpired()
                                                        val records = offlineRequestStore.allStrict()
                                                        val unavailable = records.filterNot { copy -> File(copy.localPath).isFile }
                                                            .map { copy -> copy.requestId }.toSet()
                                                        records to unavailable
                                                    }
                                                }
                                                result.onSuccess { (records, unavailable) ->
                                                    offlineCopies = records
                                                    offlineUnavailableIds = unavailable
                                                    offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                                }.onFailure {
                                                    offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline."
                                                }
                                            }
                                        }
                                    )
                                }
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
                        url, { url = it }, lyrics, { lyrics = it }, { saveSong(localAudioUris); remoteStatus = "Música salva na biblioteca local." },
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
                                        onRefresh = {
                                            scope.launch {
                                                val result = kotlinx.coroutines.withContext(kotlinx.coroutines.Dispatchers.IO) {
                                                    runCatching {
                                                        offlineRequestStore.purgeExpired()
                                                        val records = offlineRequestStore.allStrict()
                                                        val unavailable = records.filterNot { copy -> File(copy.localPath).isFile }
                                                            .map { copy -> copy.requestId }.toSet()
                                                        records to unavailable
                                                    }
                                                }
                                                result.onSuccess { (records, unavailable) ->
                                                    offlineCopies = records
                                                    offlineUnavailableIds = unavailable
                                                    offlineStorageWarning = offlineRequestStore.storageWarning().orEmpty()
                                                }.onFailure {
                                                    offlineStorageWarning = it.message ?: "Não foi possível atualizar a biblioteca offline."
                                                }
                                            }
                                        }
                                    )
                                }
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
    requestContent: (@Composable () -> Unit)? = null,
    offlineLibraryContent: (@Composable () -> Unit)? = null) {
    when (Workspace.valueOf(selected)) {
        Workspace.LIVE -> LiveScreen(wide, fg, surface, accent, address, onAddress, pin, onPin, status, busy, onConnect, onRefresh, onCommand, onOpenProjection, projectionStatus)
        Workspace.LYRICS -> LyricsScreen(wide, fg, surface, accent, title, onTitle, artist, onArtist, author, onAuthor, url, onUrl, lyrics, onLyrics,
            onSave, songs, onLoadSong, onDeleteSong, currentBlock, onSelectBlock, preview, onCommand, onPickAudio, onToggleAudio, onPreviousAudio, onNextAudio, localAudioName, currentAudioTrack, audioPlaying, audioQueueCount)
        Workspace.NEXT -> NextScreen(wide, fg, surface, accent, search, onSearch, onCommand)
        Workspace.BIBLE -> BibleScreen(wide, fg, surface, accent, bibleBooks, bibleVersion, onVersion, bibleReference,
            onBibleReference, bibleChapter, bibleStatus, onLoadBooks, onLoadChapter, bibleBookIndex, chapterNumber, onBookStep, onChapterStep, onCommand)
        Workspace.HELP -> HelpScreen(fg, surface, title, artist, lyrics)
        Workspace.REQUESTS -> requestContent?.invoke() ?: Text("Pedidos indisponíveis.", color = fg)
        Workspace.OFFLINE_LIBRARY -> offlineLibraryContent?.invoke() ?: Text("Biblioteca Offline indisponível.", color = fg)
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
    localAudioName: String, currentAudioTrack: String, audioPlaying: Boolean, audioQueueCount: Int) {
    val blocks = remember(lyrics) { splitStanzas(lyrics) }
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Text("CADASTRO DE LETRAS • BIBLIOTECA LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        CardPanel(surface) {
            Text("PLAYER DE ÁUDIO LOCAL", color = accent, fontWeight = FontWeight.Bold, fontSize = 12.sp)
            Text(localAudioName.ifBlank { "Nenhum arquivo selecionado. Escolha arquivos MP3, WAV ou outros formatos de áudio compatíveis." }, color = fg, fontSize = 11.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
            if (currentAudioTrack.isNotBlank()) {
                Text("Tocando agora: $currentAudioTrack", color = accent, fontSize = 11.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
            }
            Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                Button(onClick = onPickAudio, modifier = Modifier.weight(1.2f)) { Text("Selecionar faixas") }
                OutlinedButton(onClick = onPreviousAudio, enabled = audioQueueCount > 1, modifier = Modifier.weight(.8f)) { Text("Anterior") }
                OutlinedButton(onClick = onToggleAudio, enabled = audioQueueCount > 0, modifier = Modifier.weight(.8f)) {
                    Text(if (audioPlaying) "Pausar" else "Tocar")
                }
                OutlinedButton(onClick = onNextAudio, enabled = audioQueueCount > 1, modifier = Modifier.weight(.8f)) { Text("Próxima") }
            }
            Text("Fila local: $audioQueueCount faixa(s). Os arquivos continuam no local original; o Android guarda o acesso concedido pelo seletor. Ao salvar a música na biblioteca, esta fila fica vinculada a ela. A reprodução usa serviço de mídia em segundo plano.", color = Muted, fontSize = 10.sp)
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(title, onTitle, modifier = Modifier.weight(1f), label = { Text("Título") }, singleLine = true)
            OutlinedTextField(artist, onArtist, modifier = Modifier.weight(1f), label = { Text("Intérprete") }, singleLine = true)
        }
        OutlinedTextField(author, onAuthor, modifier = Modifier.fillMaxWidth(), label = { Text("Autor / compositor") }, singleLine = true)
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
        LazyColumn(Modifier.heightIn(max = 130.dp)) {
            items(songs, key = { it.id }) { song ->
                Row(Modifier.fillMaxWidth().clickable { onLoadSong(song) }.padding(vertical = 5.dp), verticalAlignment = Alignment.CenterVertically) {
                    Column(Modifier.weight(1f)) {
                        Text(song.title.ifBlank { "Sem título" }, color = fg, fontWeight = FontWeight.SemiBold)
                        Text(song.artist, color = Muted, fontSize = 11.sp)
                        if (song.author.isNotBlank()) Text("Autor: ${song.author}", color = Muted, fontSize = 10.sp)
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
private fun NextScreen(wide: Boolean, fg: Color, surface: Color, accent: Color,
    search: String, onSearch: (String) -> Unit, onCommand: (String, String) -> Unit) {
    val context = androidx.compose.ui.platform.LocalContext.current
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
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("PRÓXIMA MÚSICA • PLAYER Y CONTROLE REMOTO", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        CardPanel(surface) {
            OutlinedTextField(search, onSearch, modifier = Modifier.fillMaxWidth(), label = { Text("Pesquise ou cole um link do YouTube") }, singleLine = true)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Button(onClick = {
                    val id = extractVideoId(search)
                    val target = if (id.isNotBlank()) "https://www.youtube.com/embed/$id?playsinline=1&autoplay=0"
                        else "https://www.youtube.com/results?search_query=" + android.net.Uri.encode(search)
                    webView.loadUrl(target)
                }, modifier = Modifier.weight(1f)) { Text("Abrir no YouTube") }
                OutlinedButton(onClick = { webView.reload() }, modifier = Modifier.weight(1f)) { Text("Atualizar player") }
            }
            AndroidView(factory = { webView }, modifier = Modifier.fillMaxWidth().height(if (wide) 390.dp else 260.dp))
            Text("Player oficial incorporado do YouTube. Não baixa nem extrai áudio.", color = Muted, fontSize = 10.sp)
            Button(onClick = { onCommand("setnext", "0|$search") }, modifier = Modifier.fillMaxWidth()) { Text("Preparar próxima no computador") }
            OutlinedButton(onClick = { onCommand("setnext", "1|$search") }, modifier = Modifier.fillMaxWidth()) { Text("Trocar próxima preparada") }
            Button(onClick = { onCommand("playnext", "") }, modifier = Modifier.fillMaxWidth()) { Text("Tocar próxima") }
            OutlinedButton(onClick = { onCommand("autoadvance", "") }, modifier = Modifier.fillMaxWidth()) { Text("Alternar avanço automático") }
            OutlinedButton(onClick = { onCommand("qadd", "url|$search") }, modifier = Modifier.fillMaxWidth()) { Text("Adicionar à fila") }
            OutlinedButton(onClick = { onCommand("nextcheck", "") }, modifier = Modifier.fillMaxWidth()) { Text("Verificar letra da próxima") }
            OutlinedButton(onClick = { onCommand("nextconfirm", "") }, modifier = Modifier.fillMaxWidth()) { Text("Confirmar letra encontrada") }
            OutlinedButton(onClick = { onCommand("fixnames", "") }, modifier = Modifier.fillMaxWidth()) { Text("Corrigir título e intérprete") }
            OutlinedButton(onClick = { onCommand("lyricsfetch", "next|") }, modifier = Modifier.fillMaxWidth()) { Text("Buscar letra no Vagalume (PC)") }
        }
        CardPanel(surface) {
            Text("CONTROLE DO PLAYER", color = accent, fontWeight = FontWeight.Bold)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedButton(onClick = { onCommand("seek", "-10") }, modifier = Modifier.weight(1f)) { Text("−10 s") }
                OutlinedButton(onClick = { onCommand("seek", "10") }, modifier = Modifier.weight(1f)) { Text("+10 s") }
                OutlinedButton(onClick = { onCommand("vol", "-10") }, modifier = Modifier.weight(1f)) { Text("Vol −") }
                OutlinedButton(onClick = { onCommand("vol", "+10") }, modifier = Modifier.weight(1f)) { Text("Vol +") }
            }
            OutlinedButton(onClick = { onCommand("vol", "mute") }, modifier = Modifier.fillMaxWidth()) { Text("Silenciar / ativar som") }
        }
        Text("A preparação e reprodução são executadas pelo Windows conectado; o Android envia os comandos existentes do controle remoto.", color = Muted, fontSize = 11.sp)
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
            runCatching { context.contentResolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION) }
            onImportAudio(target, uri)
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
private fun HelpScreen(fg: Color, surface: Color, title: String, artist: String, lyrics: String) {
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
    LaunchedEffect(Unit) { refreshDeviceReport() }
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
            Text("Inicie o receptor somente quando quiser compartilhar a tela. O endereço contém uma chave temporária de acesso; compartilhe apenas com a TV/TV Box desejada e desligue o receptor ao terminar.", color = fg)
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
