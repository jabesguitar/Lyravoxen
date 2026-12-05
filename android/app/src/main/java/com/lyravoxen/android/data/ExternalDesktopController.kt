package com.lyravoxen.android.data


import android.app.ActivityManager
import android.app.ActivityOptions
import android.app.Presentation
import android.content.Context
import android.content.ContextWrapper
import android.content.Intent
import android.content.pm.PackageManager
import android.hardware.display.DisplayManager
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.content.pm.ApplicationInfo
import android.util.Log
import com.lyravoxen.android.ExternalDesktopActivity
import android.view.Display
import android.view.KeyEvent
import android.view.WindowManager
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.border
import androidx.compose.foundation.hoverable
import androidx.compose.foundation.focusable
import androidx.compose.foundation.interaction.MutableInteractionSource
import androidx.compose.foundation.interaction.collectIsHoveredAsState
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.BoxWithConstraints
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.lazy.grid.GridCells
import androidx.compose.foundation.lazy.grid.LazyVerticalGrid
import androidx.compose.foundation.lazy.grid.rememberLazyGridState
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.lazy.grid.items
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.OutlinedTextFieldDefaults
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.produceState
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import androidx.compose.runtime.setValue
import android.graphics.drawable.Drawable
import androidx.compose.ui.Alignment
import androidx.compose.ui.focus.onFocusChanged
import androidx.compose.foundation.focusGroup
import androidx.compose.ui.input.key.Key
import androidx.compose.ui.input.key.KeyEventType
import androidx.compose.ui.input.key.type
import androidx.compose.ui.input.key.key
import androidx.compose.ui.input.key.onPreviewKeyEvent
import androidx.compose.ui.input.pointer.PointerEventType
import androidx.compose.ui.input.pointer.PointerEventPass
import androidx.compose.ui.input.pointer.isSecondaryPressed
import androidx.compose.ui.input.pointer.pointerInput
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.ComposeView
import androidx.compose.ui.platform.testTag
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.LifecycleEventObserver
import androidx.lifecycle.LifecycleRegistry
import androidx.lifecycle.LifecycleOwner
import androidx.lifecycle.setViewTreeLifecycleOwner
import androidx.savedstate.SavedStateRegistry
import androidx.savedstate.SavedStateRegistryController
import androidx.savedstate.SavedStateRegistryOwner
import androidx.savedstate.setViewTreeSavedStateRegistryOwner
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.core.graphics.drawable.toBitmap

private fun Context.findLifecycleOwner(): LifecycleOwner? {
    var current: Context? = this
    while (current != null) {
        if (current is LifecycleOwner) return current
        current = (current as? ContextWrapper)?.baseContext
    }
    return null
}

/**
 * Opens a Lyravoxen-owned desktop surface when Android exposes a real secondary display.
 * This does not create HDMI capability: the phone, adapter or receiver must provide a display
 * that Android can enumerate.
 */
object ExternalDesktopAudioBridge {
    @Volatile var onToggle: (() -> Unit)? = null
    @Volatile var onPrevious: (() -> Unit)? = null
    @Volatile var onNext: (() -> Unit)? = null
    @Volatile var onSectionSelected: ((String) -> Unit)? = null
    @Volatile var onBlockStep: ((Int) -> Unit)? = null
}

class ExternalDesktopController(
    context: Context,
    private val onSectionSelected: (String) -> Unit = {},
    private val onBlockStep: (Int) -> Unit = {},
    private val onAudioToggle: () -> Unit = {},
    private val onAudioPrevious: () -> Unit = {},
    private val onAudioNext: () -> Unit = {},
    private val desktopContent: (@Composable () -> Unit)? = null
) : DisplayManager.DisplayListener {
    private val hostContext = context
    private val appContext = context.applicationContext
    private val hostLifecycleOwner = context.findLifecycleOwner()
    private val displayManager = appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
    private val mainHandler = Handler(Looper.getMainLooper())
    private val hostLifecycleObserver = LifecycleEventObserver { _, event ->
        when (event) {
            Lifecycle.Event.ON_START -> mainHandler.post { openIfAvailable() }
            Lifecycle.Event.ON_STOP -> mainHandler.post { dismissPresentation() }
            else -> Unit
        }
    }
    private var presentation: DesktopPresentation? = null
    private var presentationFrameHealthMonitor: FrameHealthMonitor? = null
    private var lastFrameHealthSnapshot: FrameHealthSnapshot? = null
    private var started = false
    private var manuallyHidden = false
    private val secondaryActivityRejectedDisplayIds = mutableSetOf<Int>()
    private val snapshot: DesktopSnapshot get() = DesktopRepository.state.value

    fun start() {
        if (started) return
        started = true
        manuallyHidden = ExternalDesktopSessionStore.userDismissed
        hostLifecycleOwner?.lifecycle?.addObserver(hostLifecycleObserver)
        displayManager.registerDisplayListener(this, mainHandler)
        openIfAvailable()
    }

    fun update(value: DesktopSnapshot) {
        DesktopRepository.replace(value)
        mainHandler.post { presentation?.update(DesktopRepository.state.value) }
    }

    /** Workspace patch updates the shared repository without replacing audio state. */
    fun updateWorkspace(value: DesktopSnapshot) {
        DesktopRepository.updateWorkspace(value)
        mainHandler.post { presentation?.update(DesktopRepository.state.value) }
    }

    /** Audio patch updates the same repository without replacing workspace state. */
    fun updateAudioState(title: String? = null, playing: Boolean? = null, queueCount: Int? = null) {
        DesktopRepository.updateAudioState(title, playing, queueCount)
        mainHandler.post { presentation?.update(DesktopRepository.state.value) }
    }

    /** Internal state probe used by Android instrumentation tests. */
    internal fun activePresentationDisplayIdForTest(): Int? = presentation?.display?.displayId

    /** Last external-window frame counters, exposed only to instrumentation tests. */
    internal fun lastFrameHealthSnapshotForTest(): FrameHealthSnapshot? = lastFrameHealthSnapshot
    internal fun isExternalFrameHealthTrackingForTest(): Boolean = presentationFrameHealthMonitor != null

    private fun startPresentationFrameTracking(value: DesktopPresentation) {
        stopPresentationFrameTracking()
        val window = value.window ?: return
        val monitor = FrameHealthMonitor()
        if (monitor.start(window)) presentationFrameHealthMonitor = monitor else monitor.close()
    }

    private fun stopPresentationFrameTracking() {
        val monitor = presentationFrameHealthMonitor ?: return
        lastFrameHealthSnapshot = monitor.stop()
        if (appContext.applicationInfo.flags and ApplicationInfo.FLAG_DEBUGGABLE != 0) {
            lastFrameHealthSnapshot?.let { Log.d("LyravoxenExternalFrameHealth", it.toDebugSummary()) }
        }
        monitor.close()
        presentationFrameHealthMonitor = null
    }

    fun close() {
        if (started) {
            runCatching { displayManager.unregisterDisplayListener(this) }
            hostLifecycleOwner?.lifecycle?.removeObserver(hostLifecycleObserver)
            started = false
        }
        mainHandler.post { dismissPresentation() }
    }

    /**
     * Android returns presentation displays in system preference order.
     * Keep that order instead of guessing that the largest resolution is the best target:
     * OEMs and docks may expose mirrored, wireless, or auxiliary displays with different roles.
     */
    private fun findPresentationDisplay(): Display? {
        val available = displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
        val hostDisplayId = currentHostDisplayId()
        val preferredId = PresentationDisplayPolicy.selectPreferred(
            available.map { display ->
                val capabilities = ExternalDisplayCapabilitiesReader.read(display)
                PresentationDisplayCandidate(
                    displayId = capabilities.displayId,
                    isValid = capabilities.isValid,
                    isOn = capabilities.isOn,
                    isHostDisplay = capabilities.displayId == hostDisplayId,
                    isPresentation = capabilities.isPresentation,
                    isPrivate = capabilities.isPrivate
                )
            }
        ) ?: return null
        return available.firstOrNull { it.displayId == preferredId }
    }

    @Suppress("DEPRECATION")
    private fun currentHostDisplayId(): Int = runCatching {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            hostContext.display?.displayId ?: Display.DEFAULT_DISPLAY
        } else {
            (hostContext.getSystemService(Context.WINDOW_SERVICE) as WindowManager)
                .defaultDisplay.displayId
        }
    }.getOrDefault(Display.DEFAULT_DISPLAY)

    private fun handlePresentationStopped(displayId: Int) {
        if (presentation?.display?.displayId != displayId) return
        stopPresentationFrameTracking()
        presentation = null
        // Android can dismiss a Presentation itself when focus/eligibility changes.
        // Clear the stale reference and recover if the display is still available.
        val hostIsActive = hostLifecycleOwner?.lifecycle?.currentState
            ?.isAtLeast(Lifecycle.State.STARTED) == true
        if (PresentationRecoveryPolicy.shouldReopen(started, manuallyHidden, hostIsActive)) {
            mainHandler.post { openIfAvailable() }
        }
    }

    private fun dismissPresentation() {
        val old = presentation
        presentation = null
        stopPresentationFrameTracking()
        runCatching { old?.dismiss() }
    }

    private fun openIfAvailable() {
        if (!started || manuallyHidden || ExternalDesktopSessionStore.userDismissed) return
        val connected = findPresentationDisplay()
        val activeDisplayId = ExternalDesktopSessionStore.activeDisplayId
        if (activeDisplayId != null) {
            val activeDisplay = displayManager.getDisplay(activeDisplayId)
            if (activeDisplay?.isValid == true && activeDisplay.state == Display.STATE_ON) return
            ExternalDesktopSessionStore.requestClose()
        }
        val current = presentation
        if (current != null) {
            val currentDisplayId = runCatching { current.display.displayId }.getOrNull()
            val liveDisplay = currentDisplayId?.let { displayManager.getDisplay(it) }
            val stillConnected = liveDisplay?.let {
                PresentationConnectionPolicy.shouldKeep(
                    currentDisplayId = currentDisplayId,
                    liveDisplayValid = it.isValid,
                    liveDisplayOn = it.state == Display.STATE_ON,
                    preferredDisplayId = connected?.displayId
                )
            } ?: false
            if (stillConnected) return
            dismissPresentation()
        }
        val display = connected ?: return
        val hostIsActive = hostLifecycleOwner?.lifecycle?.currentState
            ?.isAtLeast(Lifecycle.State.STARTED) == true
        if (!hostIsActive) return
        if (launchSecondaryActivityIfSupported(display)) return
        runCatching {
            DesktopPresentation(appContext, display, snapshot, onSectionSelected, onBlockStep, onAudioToggle, onAudioPrevious, onAudioNext, ::handlePresentationStopped, desktopContent).also {
                presentation = it
                it.show()
                startPresentationFrameTracking(it)
            }
        }.onFailure {
            dismissPresentation()
        }
    }

    private fun launchSecondaryActivityIfSupported(display: Display): Boolean {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.O) return false
        if (display.displayId in secondaryActivityRejectedDisplayIds) return false
        if (ExternalDesktopSessionStore.activeDisplayId == display.displayId ||
            ExternalDesktopSessionStore.pendingDisplayId == display.displayId
        ) return true

        val intent = Intent(appContext, ExternalDesktopActivity::class.java)
            .addFlags(Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_SINGLE_TOP)
        val supportsFeature = appContext.packageManager.hasSystemFeature(
            PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS
        )
        val preflight = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            runCatching {
                ((appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager)
                    .isActivityStartAllowedOnDisplay(appContext, display.displayId, intent))
            }.getOrDefault(false)
        } else null
        val mode = ExternalDisplayLaunchPolicy.resolve(
            ExternalDisplayLaunchCapabilities(
                apiLevel = Build.VERSION.SDK_INT,
                supportsActivitiesOnSecondaryDisplays = supportsFeature,
                activityLaunchAllowed = preflight
            )
        )
        if (mode != ExternalDisplayLaunchMode.SECONDARY_ACTIVITY) return false

        return runCatching {
            val options = ActivityOptions.makeBasic().setLaunchDisplayId(display.displayId)
            ExternalDesktopSessionStore.markLaunchRequested(display.displayId)
            appContext.startActivity(intent, options.toBundle())
            mainHandler.postDelayed({
                if (ExternalDesktopSessionStore.activeDisplayId != display.displayId) {
                    ExternalDesktopSessionStore.clearPendingLaunch(display.displayId)
                    secondaryActivityRejectedDisplayIds.add(display.displayId)
                    openIfAvailable()
                }
            }, 5_000)
            true
        }.onFailure {
            ExternalDesktopSessionStore.clearPendingLaunch(display.displayId)
            secondaryActivityRejectedDisplayIds.add(display.displayId)
            Log.w("LyravoxenExternalDesktop", "Secondary Activity launch rejected; keeping Presentation fallback", it)
        }.getOrDefault(false)
    }

    /** Toggles the single Lyravoxen desktop surface; avoids stacking a second external window. */
    fun toggle(): String {
        if (ExternalDesktopSessionStore.activeDisplayId != null ||
            ExternalDesktopSessionStore.pendingDisplayId != null
        ) {
            manuallyHidden = true
            ExternalDesktopSessionStore.markUserDismissed()
            ExternalDesktopSessionStore.requestClose()
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            return "Desktop Lyravoxen fechado no monitor externo."
        }
        if (presentation != null) {
            manuallyHidden = true
            ExternalDesktopSessionStore.markUserDismissed()
            dismissPresentation()
            return "Desktop Lyravoxen fechado no monitor externo."
        }
        manuallyHidden = false
        ExternalDesktopSessionStore.clearUserDismissed()
        val display = findPresentationDisplay()
            ?: return "Nenhum monitor externo foi detectado. Verifique HDMI/DisplayLink, USB Host/OTG e se o Android reconheceu a tela."
        if (launchSecondaryActivityIfSupported(display)) {
            return "Desktop Lyravoxen aberto em Activity independente no monitor externo."
        }
        return runCatching {
            DesktopPresentation(appContext, display, snapshot, onSectionSelected, onBlockStep, onAudioToggle, onAudioPrevious, onAudioNext, ::handlePresentationStopped, desktopContent).also {
                presentation = it
                it.show()
                startPresentationFrameTracking(it)
            }
            "Desktop Lyravoxen aberto no monitor externo."
        }.getOrElse {
            dismissPresentation()
            "Não foi possível abrir o desktop externo: ${it.message}"
        }
    }

    override fun onDisplayAdded(displayId: Int) {
        mainHandler.post {
            secondaryActivityRejectedDisplayIds.remove(displayId)
            openIfAvailable()
        }
    }

    override fun onDisplayRemoved(displayId: Int) {
        mainHandler.post {
            if (ExternalDesktopSessionStore.activeDisplayId == displayId) ExternalDesktopSessionStore.requestClose()
            ExternalDesktopSessionStore.clearPendingLaunch(displayId)
            secondaryActivityRejectedDisplayIds.remove(displayId)
            if (presentation?.display?.displayId == displayId) dismissPresentation()
            // A dock may expose another eligible screen after one panel disappears.
            openIfAvailable()
        }
    }

    override fun onDisplayChanged(displayId: Int) {
        mainHandler.post {
            if (ExternalDesktopSessionStore.activeDisplayId == displayId) {
                val active = displayManager.getDisplay(displayId)
                if (active == null || !active.isValid || active.state != Display.STATE_ON) {
                    ExternalDesktopSessionStore.requestClose()
                }
            }
            // Handles power-state, mode and density changes as well as reconnects.
            if (presentation?.display?.displayId == displayId) {
                // Refresh the Display object instead of trusting a cached instance after mode,
                // density, power-state or topology changes.
                val liveDisplay = displayManager.getDisplay(displayId)
                if (liveDisplay == null || !liveDisplay.isValid || liveDisplay.state != Display.STATE_ON) {
                    dismissPresentation()
                }
            }
            openIfAvailable()
        }
    }

    private class DesktopPresentation(
        appContext: Context,
        display: Display,
        initial: DesktopSnapshot,
        private val onSectionSelected: (String) -> Unit,
        private val onBlockStep: (Int) -> Unit,
        private val onAudioToggle: () -> Unit,
        private val onAudioPrevious: () -> Unit,
        private val onAudioNext: () -> Unit,
        private val onStopped: (Int) -> Unit,
        private val desktopContent: (@Composable () -> Unit)?,
    ) : Presentation(appContext, display), LifecycleOwner, SavedStateRegistryOwner {
        private val lifecycleRegistry = LifecycleRegistry(this)
        private val savedStateController = SavedStateRegistryController.create(this)

        override val lifecycle: Lifecycle
            get() = lifecycleRegistry

        override val savedStateRegistry: SavedStateRegistry
            get() = savedStateController.savedStateRegistry

        private var current by mutableStateOf(initial)

        override fun onStart() {
            super.onStart()
            if (lifecycleRegistry.currentState == Lifecycle.State.CREATED) {
                lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_START)
            }
        }

        override fun onStop() {
            if (lifecycleRegistry.currentState.isAtLeast(Lifecycle.State.STARTED)) {
                lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_STOP)
            }
            if (lifecycleRegistry.currentState != Lifecycle.State.DESTROYED) {
                lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_DESTROY)
            }
            super.onStop()
            onStopped(display.displayId)
        }

        override fun onSaveInstanceState(): Bundle {
            val state = super.onSaveInstanceState()
            if (lifecycleRegistry.currentState != Lifecycle.State.DESTROYED) {
                savedStateController.performSave(state)
            }
            return state
        }

        override fun onCreate(savedInstanceState: Bundle?) {
            super.onCreate(savedInstanceState)
            savedStateController.performAttach()
            savedStateController.performRestore(savedInstanceState)
            lifecycleRegistry.handleLifecycleEvent(Lifecycle.Event.ON_CREATE)
            window?.setBackgroundDrawableResource(android.R.color.black)
            val desktopView = ComposeView(getContext()).apply {
                isFocusable = true
                isFocusableInTouchMode = true
                setViewTreeLifecycleOwner(this@DesktopPresentation)
                setViewTreeSavedStateRegistryOwner(this@DesktopPresentation)
                setContent {
                    val liveContent = desktopContent
                    if (liveContent != null) {
                        liveContent()
                    } else {
                        MaterialTheme {
                            DesktopWorkspace(
                                snapshot = current,
                                onSection = { section ->
                                    current = current.copy(section = section)
                                    onSectionSelected(section)
                                },
                                onBlockStep = onBlockStep,
                                onAudioToggle = onAudioToggle,
                                onAudioPrevious = onAudioPrevious,
                                onAudioNext = onAudioNext
                            )
                        }
                    }
                }
            }
            setContentView(desktopView)
            desktopView.requestFocus()
        }

        override fun onKeyDown(keyCode: Int, event: KeyEvent): Boolean {
            return when (DesktopKeyPolicy.resolve(keyCode, event.isCtrlPressed)) {
                DesktopKeyAction.PREVIOUS_BLOCK -> { onBlockStep(-1); true }
                DesktopKeyAction.NEXT_BLOCK -> { onBlockStep(1); true }
                DesktopKeyAction.LIVE -> { onSectionSelected("Ao vivo"); current = current.copy(section = "Ao vivo"); true }
                DesktopKeyAction.LYRICS -> { onSectionSelected("Letras"); current = current.copy(section = "Letras"); true }
                DesktopKeyAction.NEXT -> { onSectionSelected("Próxima"); current = current.copy(section = "Próxima"); true }
                DesktopKeyAction.BIBLE -> { onSectionSelected("Bíblia"); current = current.copy(section = "Bíblia"); true }
                DesktopKeyAction.HELP -> { onSectionSelected("Ajuda"); current = current.copy(section = "Ajuda"); true }
                DesktopKeyAction.REQUESTS -> { onSectionSelected("Pedidos"); current = current.copy(section = "Pedidos"); true }
                DesktopKeyAction.AUDIO_TOGGLE -> { onAudioToggle(); true }
                DesktopKeyAction.AUDIO_PREVIOUS -> { onAudioPrevious(); true }
                DesktopKeyAction.AUDIO_NEXT -> { onAudioNext(); true }
                null -> super.onKeyDown(keyCode, event)
            }
        }

        fun update(value: DesktopSnapshot) {
            current = value
        }
    }
}

@Composable
internal fun DesktopWorkspace(
    snapshot: DesktopSnapshot,
    onSection: (String) -> Unit,
    onBlockStep: (Int) -> Unit,
    onAudioToggle: () -> Unit,
    onAudioPrevious: () -> Unit,
    onAudioNext: () -> Unit,
    installedApps: List<DesktopLaunchableApp> = emptyList(),
    onLaunchApp: (DesktopLaunchableApp) -> Unit = {},
    launchStatus: String = "",
    showAppLauncher: Boolean = false,
    appsLoading: Boolean = false,
    onRequestApps: () -> Unit = {},
    appIconLoader: suspend (DesktopLaunchableApp) -> Drawable? = { null },
    iconLoadingEnabled: Boolean = true,
    onDesktopAction: (ExternalDesktopCommand) -> Unit = { ExternalDesktopActionBus.dispatch(it) }
) {
    var showInstalledApps by remember { mutableStateOf(false) }
    var showStartMenu by remember { mutableStateOf(false) }
    var appSearch by remember { mutableStateOf("") }
    var showBibleVersionMenu by remember { mutableStateOf(false) }
    var showBibleBookMenu by remember { mutableStateOf(false) }
    val background = Color(0xFF071321)
    val surface = Color(0xFF102338)
    val raised = Color(0xFF18334D)
    val accent = Color(0xFF55D9E8)
    val primary = Color(0xFFF2F7FC)
    val muted = Color(0xFFA5B8CA)
    val sections = listOf(
        Triple("Ao vivo", "◉", "Palco"),
        Triple("Letras", "♫", "Letras"),
        Triple("Próxima", "▷", "Músicas"),
        Triple("Bíblia", "✧", "Bíblia"),
        Triple("Pedidos", "⌁", "Pedidos"),
        Triple("Biblioteca Offline", "▤", "Offline"),
        Triple("PhoneBox", "▣", "PhoneBox"),
        Triple("Ajuda", "?", "Ajuda")
    )
    val normalizedStartQuery = appSearch.trim()
    val matchingStartSections = remember(sections, normalizedStartQuery) {
        if (normalizedStartQuery.isBlank()) sections else sections.filter { (section, _, label) ->
            section.contains(normalizedStartQuery, ignoreCase = true) ||
                label.contains(normalizedStartQuery, ignoreCase = true)
        }
    }
    val matchingStartApps = remember(installedApps, normalizedStartQuery) {
        if (normalizedStartQuery.isBlank()) emptyList() else installedApps.filter { app ->
            app.label.contains(normalizedStartQuery, ignoreCase = true) ||
                app.packageName.contains(normalizedStartQuery, ignoreCase = true)
        }.take(8)
    }
    val content = when (snapshot.section) {
        "Letras" -> snapshot.blocks.getOrNull(snapshot.currentBlock) ?: snapshot.lyrics.ifBlank { "Selecione uma letra no telefone para começar." }
        "Bíblia" -> snapshot.bibleText.ifBlank { "Abra a Bíblia para preparar sua leitura." }
        "Ao vivo" -> snapshot.lyrics.ifBlank { "Seu espaço está pronto. Selecione uma música para começar." }
        "Próxima" -> snapshot.nextQuery.ifBlank { "Organize a próxima música da sua sequência." }
        "Pedidos" -> snapshot.requestStatus.ifBlank { "Os pedidos sincronizados aparecerão aqui." }
        "Biblioteca Offline" -> snapshot.offlineWarning.ifBlank { "Suas cópias locais e importadas aparecerão aqui." }
        "PhoneBox" -> "Central de armazenamento PhoneBox. Consulte cota, catálogo e conexões autorizadas."
        else -> snapshot.lyrics.ifBlank { "Escolha uma ferramenta no dock para começar." }
    }

    BoxWithConstraints(
        Modifier.fillMaxSize().background(background).onPreviewKeyEvent { event ->
            if (event.type == KeyEventType.KeyUp && event.key == Key.Escape) {
                when {
                    showStartMenu -> { showStartMenu = false; appSearch = ""; true }
                    showInstalledApps -> { showInstalledApps = false; appSearch = ""; true }
                    else -> false
                }
            } else false
        }
    ) {
        val compact = DesktopLayoutProfile.isCompact(maxWidth.value, maxHeight.value)
        val pad = if (compact) 8.dp else 20.dp
        Column(Modifier.fillMaxSize().padding(horizontal = pad, vertical = if (compact) 6.dp else 12.dp),
            verticalArrangement = Arrangement.spacedBy(if (compact) 7.dp else 12.dp)) {
            Row(Modifier.fillMaxWidth().background(surface, RoundedCornerShape(18.dp))
                .padding(horizontal = if (compact) 12.dp else 20.dp, vertical = if (compact) 8.dp else 12.dp),
                verticalAlignment = Alignment.CenterVertically) {
                Surface(color = accent, shape = RoundedCornerShape(10.dp), modifier = Modifier.size(if (compact) 30.dp else 38.dp)) {
                    Box(contentAlignment = Alignment.Center) {
                        Text("L", color = background, fontSize = 21.sp, fontWeight = FontWeight.Black)
                    }
                }
                Spacer(Modifier.width(10.dp))
                Column {
                    Text("LYRAVOXEN", color = primary, fontSize = if (compact) 14.sp else 17.sp, fontWeight = FontWeight.Black)
                    Text("DESKTOP SPACE", color = accent, fontSize = 8.sp, fontWeight = FontWeight.Bold)
                }
                Spacer(Modifier.weight(1f))
                Surface(color = raised, shape = RoundedCornerShape(50)) {
                    Text("●  " + snapshot.status, color = accent, fontSize = 9.sp,
                        modifier = Modifier.padding(horizontal = 12.dp, vertical = 7.dp), maxLines = 1)
                }
                Spacer(Modifier.width(12.dp))
                Text("ANDROID", color = muted, fontSize = 9.sp, fontWeight = FontWeight.Bold)
            }

            Row(Modifier.weight(1f).fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(if (compact) 8.dp else 14.dp)) {
                Column(Modifier.width(if (compact) 58.dp else 76.dp).fillMaxHeight()
                    .focusGroup()
                    .background(surface, RoundedCornerShape(18.dp)).padding(vertical = 8.dp, horizontal = 5.dp),
                    horizontalAlignment = Alignment.CenterHorizontally,
                    verticalArrangement = Arrangement.spacedBy(if (compact) 5.dp else 8.dp)) {
                    DesktopRailItem("⌂", "Início", !showInstalledApps && snapshot.section == "Ao vivo", accent, primary, muted) {
                        showInstalledApps = false
                        showStartMenu = false
                        onSection("Ao vivo")
                    }
                    if (showAppLauncher) DesktopRailItem("▦", "Apps", showInstalledApps, accent, primary, muted) {
                        showInstalledApps = true
                        showStartMenu = false
                        onRequestApps()
                    }
                    sections.forEach { (section, glyph, label) ->
                        DesktopRailItem(glyph, label, !showInstalledApps && snapshot.section == section, accent, primary, muted) {
                            showInstalledApps = false
                            showStartMenu = false
                            onSection(section)
                        }
                    }
                    Spacer(Modifier.weight(1f))
                    Text("●", color = accent, fontSize = 11.sp)
                    Text("LOCAL", color = muted, fontSize = 7.sp, fontWeight = FontWeight.Bold)
                }

                if (showInstalledApps) {
                    Column(Modifier.weight(1f).fillMaxHeight().background(Color(0xFF0C1D30), RoundedCornerShape(20.dp))
                        .padding(if (compact) 12.dp else 22.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
                        Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                            Column(Modifier.weight(1f)) {
                                Text("BIBLIOTECA DO DISPOSITIVO", color = accent, fontSize = 10.sp, fontWeight = FontWeight.Bold)
                                Text("Seus aplicativos", color = primary, fontSize = if (compact) 20.sp else 28.sp, fontWeight = FontWeight.Bold)
                            }
                            TextButton(onClick = { showInstalledApps = false }) { Text("Desktop", color = accent) }
                        }
                        OutlinedTextField(value = appSearch, onValueChange = { appSearch = it }, modifier = Modifier.fillMaxWidth(),
                            singleLine = true, placeholder = { Text("Buscar aplicativo...") },
                            colors = OutlinedTextFieldDefaults.colors(focusedTextColor = primary, unfocusedTextColor = primary,
                                focusedBorderColor = accent, unfocusedBorderColor = muted, cursorColor = accent))
                        val filteredApps = remember(installedApps, appSearch) {
                            installedApps.filter { it.label.contains(appSearch, ignoreCase = true) }
                        }
                        if (filteredApps.isEmpty()) {
                            Box(Modifier.weight(1f).fillMaxWidth(), contentAlignment = Alignment.Center) {
                                Text(when {
                                    appsLoading -> "Carregando aplicativos..."
                                    installedApps.isEmpty() -> "Nenhum aplicativo inicializável foi encontrado."
                                    else -> "Nenhum resultado para essa busca."
                                }, color = muted)
                            }
                        } else {
                            val appGridState = rememberLazyGridState()
                            LazyVerticalGrid(
                                columns = GridCells.Adaptive(minSize = if (compact) 92.dp else 118.dp),
                                state = appGridState,
                                modifier = Modifier.weight(1f).fillMaxWidth().focusGroup().testTag("desktop-app-grid")
                                    .pointerInput(appGridState) {
                                        awaitPointerEventScope {
                                            while (true) {
                                                val event = awaitPointerEvent(PointerEventPass.Initial)
                                                if (event.type == PointerEventType.Scroll) {
                                                    val deltaY = event.changes.firstOrNull()?.scrollDelta?.y ?: 0f

                                                    if (deltaY != 0f) {
                                                        appGridState.dispatchRawDelta(deltaY)
                                                        event.changes.forEach { it.consume() }
                                                    }
                                                }
                                            }
                                        }
                                    },
                                horizontalArrangement = Arrangement.spacedBy(10.dp),
                                verticalArrangement = Arrangement.spacedBy(10.dp)
                            ) {
                                items(filteredApps, key = { it.componentName }) { app ->
                                    val appIcon by produceState<Drawable?>(
                                        initialValue = null,
                                        key1 = app.componentName,
                                        key2 = iconLoadingEnabled
                                    ) {
                                        value = if (iconLoadingEnabled) appIconLoader(app) else null
                                    }
                                    val appInteraction = remember(app.componentName) { MutableInteractionSource() }
                                    val appHovered by appInteraction.collectIsHoveredAsState()
                                    var appFocused by remember(app.componentName) { mutableStateOf(false) }
                                    var appContextMenu by remember(app.componentName) { mutableStateOf(false) }
                                    Box {
                                        Surface(
                                            color = if (appHovered) raised else surface,
                                            shape = RoundedCornerShape(16.dp),
                                            modifier = Modifier
                                                .testTag("desktop-app-${app.componentName}")
                                                .onFocusChanged { appFocused = it.isFocused }
                                                .then(if (appFocused) Modifier.border(2.dp, accent, RoundedCornerShape(16.dp)) else Modifier)
                                                .focusable()
                                                .hoverable(appInteraction)
                                                .clickable(interactionSource = appInteraction, indication = null) { onLaunchApp(app) }
                                                .onDesktopSecondaryClick { appContextMenu = true }
                                        ) {
                                            Column(Modifier.fillMaxWidth().padding(12.dp), horizontalAlignment = Alignment.CenterHorizontally,
                                                verticalArrangement = Arrangement.spacedBy(8.dp)) {
                                                if (appIcon != null) {
                                                    Image(bitmap = remember(app.componentName, appIcon) { appIcon!!.toBitmap(96, 96).asImageBitmap() },
                                                        contentDescription = app.label, modifier = Modifier.size(42.dp), contentScale = ContentScale.Fit)
                                                } else {
                                                    Surface(color = raised, shape = RoundedCornerShape(12.dp), modifier = Modifier.size(42.dp)) {
                                                        Box(contentAlignment = Alignment.Center) {
                                                            Text(app.label.take(1).uppercase(), color = accent, fontWeight = FontWeight.Bold)
                                                        }
                                                    }
                                                }
                                                Text(app.label, color = primary, fontSize = 12.sp, fontWeight = FontWeight.SemiBold,
                                                    maxLines = 2, overflow = TextOverflow.Ellipsis)
                                            }
                                        }
                                        DropdownMenu(expanded = appContextMenu, onDismissRequest = { appContextMenu = false }) {
                                            DropdownMenuItem(
                                                text = { Text("Abrir aplicativo") },
                                                onClick = { appContextMenu = false; onLaunchApp(app) }
                                            )
                                        }
                                    }
                                }
                            }
                        }
                        if (launchStatus.isNotBlank()) Text(launchStatus, color = accent, fontSize = 10.sp, maxLines = 2)
                    }
                } else {
                    Column(Modifier.weight(1f).fillMaxHeight(), verticalArrangement = Arrangement.spacedBy(if (compact) 8.dp else 12.dp)) {
                        Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                            Column(Modifier.weight(1f)) {
                                Text("SEU ESPAÇO DE TRABALHO", color = accent, fontSize = 9.sp, fontWeight = FontWeight.Bold)
                                Text(if (snapshot.section == "Ao vivo") "Bem-vindo ao Desktop" else snapshot.section,
                                    color = primary, fontSize = if (compact) 21.sp else 30.sp, fontWeight = FontWeight.Bold)
                                Text("Um ambiente para trabalhar, organizar e projetar.", color = muted, fontSize = if (compact) 9.sp else 11.sp)
                            }
                            Surface(color = raised, shape = RoundedCornerShape(12.dp)) {
                                Column(Modifier.padding(horizontal = 12.dp, vertical = 8.dp), horizontalAlignment = Alignment.End) {
                                    Text("DISPLAY EXTERNO", color = accent, fontSize = 8.sp, fontWeight = FontWeight.Bold)
                                    Text("Workspace ativo", color = primary, fontSize = 10.sp)
                                }
                            }
                        }
                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                            sections.take(4).forEach { (section, glyph, label) ->
                                Surface(color = if (snapshot.section == section) Color(0xFF17445A) else surface,
                                    shape = RoundedCornerShape(14.dp), modifier = Modifier.weight(1f).clickable { onSection(section) }) {
                                    Column(Modifier.padding(vertical = if (compact) 8.dp else 12.dp, horizontal = 8.dp),
                                        horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.spacedBy(4.dp)) {
                                        Text(glyph, color = accent, fontSize = if (compact) 18.sp else 22.sp, fontWeight = FontWeight.Bold)
                                        Text(label, color = primary, fontSize = if (compact) 8.sp else 10.sp, fontWeight = FontWeight.SemiBold)
                                    }
                                }
                            }
                        }
                        Row(Modifier.weight(1f).fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(10.dp)) {
                            Column(Modifier.weight(1.7f).fillMaxHeight().background(Color(0xFF102A42), RoundedCornerShape(20.dp))
                                .padding(if (compact) 14.dp else 22.dp), verticalArrangement = Arrangement.spacedBy(if (compact) 8.dp else 12.dp)) {
                                Text("LYRAVOXEN  /  " + snapshot.section.uppercase(), color = accent, fontSize = 9.sp, fontWeight = FontWeight.Bold)
                                Text(when (snapshot.section) {
                                    "Letras" -> snapshot.title.ifBlank { "Apresentação de letras" }
                                    "Bíblia" -> snapshot.bibleReference.ifBlank { "Leitura bíblica" }
                                    "Próxima" -> "Próxima música"
                                    "Pedidos" -> "Pedidos recebidos"
                                    else -> "Tudo pronto para começar"
                                }, color = primary, fontSize = if (compact) 17.sp else 24.sp, fontWeight = FontWeight.Bold,
                                    maxLines = 2, overflow = TextOverflow.Ellipsis)
                                when (snapshot.section) {
                                    "Ao vivo" -> {
                                        val hasRemoteState = snapshot.remoteLiveState.isNotBlank() || snapshot.remoteLiveTitle.isNotBlank()
                                        Text(
                                            if (snapshot.remoteLiveTitle.isNotBlank()) {
                                                snapshot.remoteLiveTitle + if (snapshot.remoteLiveState.isNotBlank()) " · ${snapshot.remoteLiveState}" else ""
                                            } else "Estado remoto não atualizado",
                                            color = primary, fontSize = 11.sp, maxLines = 2, overflow = TextOverflow.Ellipsis
                                        )
                                        Text(
                                            if (hasRemoteState) snapshot.remoteProjectionLine.ifBlank {
                                                when (snapshot.remoteLiveState) {
                                                    "tocando" -> "Música tocando; sem frase projetada no momento."
                                                    "pausada" -> "Música pausada."
                                                    else -> "Nenhuma música tocando no computador."
                                                }
                                            } else snapshot.lyrics,
                                            color = primary, fontSize = 12.sp,
                                            maxLines = if (compact) 4 else 6, overflow = TextOverflow.Ellipsis,
                                            modifier = Modifier.testTag("desktop-remote-live-projection")
                                        )
                                        if (snapshot.remoteNextLine.isNotBlank()) {
                                            Text("Próxima frase: ${snapshot.remoteNextLine}", color = muted, fontSize = 9.sp,
                                                maxLines = 2, overflow = TextOverflow.Ellipsis)
                                        }
                                        Text(
                                            if (hasRemoteState) {
                                                (if (snapshot.remoteLiveManual) "Projeção manual" else "Projeção automática") +
                                                    " · Pedidos no PC: ${snapshot.remoteRequestCount}"
                                            } else snapshot.remoteStatus.ifBlank { "Aguardando endereço e PIN protegidos no celular." },
                                            color = muted, fontSize = 9.sp, maxLines = 2, overflow = TextOverflow.Ellipsis
                                        )
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.RefreshState)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-refresh")) {
                                                Text("Atualizar estado", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleLive)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-toggle")) {
                                                Text(if (snapshot.remoteBusy) "Enviando…" else "Play / Pausa", color = accent, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.EndLive)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-end")) {
                                                Text("Encerrar", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.PreviousLivePhrase)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-previous")) {
                                                Text("Frase anterior", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.NextLivePhrase)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-next")) {
                                                Text("Próxima frase", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ClearLiveProjection)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-clear")) {
                                                Text("Limpar telão", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ResumeAutomaticLive)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-live-auto")) {
                                                Text("Automático", color = accent, fontSize = 9.sp)
                                            }
                                        }
                                    }
                                    "Próxima" -> {
                                        val remoteNextUrl = snapshot.nextQuery.ifBlank {
                                            snapshot.remoteNextVideoId.takeIf(String::isNotBlank)?.let { "https://youtu.be/$it" }.orEmpty()
                                        }
                                        Text(
                                            snapshot.remoteNextTitle.ifBlank { snapshot.nextQuery.ifBlank { "Pesquise ou prepare a próxima música no celular." } },
                                            color = primary, fontSize = 11.sp, maxLines = 2, overflow = TextOverflow.Ellipsis
                                        )
                                        if (snapshot.remoteNextPreview.isNotEmpty()) {
                                            Text(snapshot.remoteNextPreview.joinToString("\n"), color = muted, fontSize = 10.sp,
                                                maxLines = 3, overflow = TextOverflow.Ellipsis)
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.PrepareNext(remoteNextUrl))) },
                                                enabled = !snapshot.remoteBusy && remoteNextUrl.isNotBlank(), modifier = Modifier.weight(1f).testTag("desktop-remote-next-prepare")) {
                                                Text("Preparar", color = accent, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ReplacePreparedNext(remoteNextUrl))) },
                                                enabled = !snapshot.remoteBusy && remoteNextUrl.isNotBlank(), modifier = Modifier.weight(1f).testTag("desktop-remote-next-replace")) {
                                                Text("Trocar", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.PlayNext)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-next-play")) {
                                                Text("Tocar", color = accent, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.AddNextToQueue(remoteNextUrl))) },
                                                enabled = !snapshot.remoteBusy && remoteNextUrl.isNotBlank(), modifier = Modifier.weight(1f).testTag("desktop-remote-next-queue")) {
                                                Text("Adicionar à fila", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleAutomaticAdvance)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-next-auto")) {
                                                Text(if (snapshot.remoteAutoAdvance) "Avanço automático: ligado" else "Avanço automático: desligado", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.SeekBackward)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-seek-back")) {
                                                Text("−10 s", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.SeekForward)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-seek-forward")) {
                                                Text("+10 s", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.VolumeDown)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-volume-down")) {
                                                Text("Vol −", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.VolumeUp)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-volume-up")) {
                                                Text("Vol +", color = primary, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleMute)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-volume-mute")) {
                                                Text("Mudo", color = accent, fontSize = 9.sp)
                                            }
                                        }
                                        Text(if (snapshot.remoteBusy) "Comando remoto em execução…" else snapshot.remoteStatus,
                                            color = muted, fontSize = 9.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
                                    }
                                    "Bíblia" -> {
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(6.dp),
                                            verticalAlignment = Alignment.CenterVertically) {
                                            TextButton(
                                                onClick = { onDesktopAction(ExternalDesktopCommand.LoadBibleBooks) },
                                                enabled = !snapshot.bibleBusy,
                                                modifier = Modifier.testTag("desktop-bible-load-books")
                                            ) { Text(if (snapshot.bibleBooks.isEmpty()) "Carregar livros" else "Atualizar livros", color = accent, fontSize = 9.sp) }
                                            Box {
                                                TextButton(
                                                    onClick = { showBibleVersionMenu = true },
                                                    enabled = !snapshot.bibleBusy,
                                                    modifier = Modifier.testTag("desktop-bible-version-selector")
                                                ) { Text("Versão: " + snapshot.bibleVersion, color = primary, fontSize = 9.sp) }
                                                DropdownMenu(expanded = showBibleVersionMenu, onDismissRequest = { showBibleVersionMenu = false }) {
                                                    snapshot.bibleVersions.forEach { version ->
                                                        DropdownMenuItem(
                                                            text = { Text(version.label) },
                                                            onClick = {
                                                                showBibleVersionMenu = false
                                                                onDesktopAction(ExternalDesktopCommand.SelectBibleVersion(version.id))
                                                            },
                                                            modifier = Modifier.testTag("desktop-bible-version-" + version.id)
                                                        )
                                                    }
                                                }
                                            }
                                        }
                                        val selectedBibleBook = snapshot.bibleBooks.getOrNull(snapshot.bibleBookIndex)
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp),
                                            verticalAlignment = Alignment.CenterVertically) {
                                            Box(Modifier.weight(1f)) {
                                                TextButton(
                                                    onClick = { showBibleBookMenu = true },
                                                    enabled = !snapshot.bibleBusy && snapshot.bibleBooks.isNotEmpty(),
                                                    modifier = Modifier.testTag("desktop-bible-book-selector")
                                                ) { Text(selectedBibleBook?.name ?: "Selecionar livro", color = primary, fontSize = 10.sp, maxLines = 1) }
                                                DropdownMenu(expanded = showBibleBookMenu, onDismissRequest = { showBibleBookMenu = false }) {
                                                    snapshot.bibleBooks.forEach { book ->
                                                        DropdownMenuItem(
                                                            text = { Text(book.name) },
                                                            onClick = {
                                                                showBibleBookMenu = false
                                                                onDesktopAction(ExternalDesktopCommand.LoadBibleChapter(book.slug, 1))
                                                            },
                                                            modifier = Modifier.testTag("desktop-bible-book-" + book.slug)
                                                        )
                                                    }
                                                }
                                            }
                                            TextButton(
                                                onClick = { selectedBibleBook?.let { onDesktopAction(ExternalDesktopCommand.LoadBibleChapter(it.slug, snapshot.bibleChapterNumber - 1)) } },
                                                enabled = !snapshot.bibleBusy && selectedBibleBook != null && snapshot.bibleChapterNumber > 1,
                                                modifier = Modifier.testTag("desktop-bible-previous-chapter")
                                            ) { Text("←", color = primary) }
                                            Text("${snapshot.bibleChapterNumber} / ${selectedBibleBook?.chapters ?: "—"}",
                                                color = accent, fontSize = 9.sp)
                                            TextButton(
                                                onClick = { selectedBibleBook?.let { onDesktopAction(ExternalDesktopCommand.LoadBibleChapter(it.slug, snapshot.bibleChapterNumber + 1)) } },
                                                enabled = !snapshot.bibleBusy && selectedBibleBook != null && snapshot.bibleChapterNumber < (selectedBibleBook?.chapters ?: 0),
                                                modifier = Modifier.testTag("desktop-bible-next-chapter")
                                            ) { Text("→", color = primary) }
                                        }
                                        Text(snapshot.bibleStatus.ifBlank { content }, color = muted, fontSize = 9.sp, maxLines = 2,
                                            overflow = TextOverflow.Ellipsis)
                                        val verses = snapshot.bibleText.lineSequence().filter { it.isNotBlank() }.toList()
                                        if (verses.isEmpty()) {
                                            Text("Selecione um livro e capítulo para carregar o texto.", color = muted, fontSize = 12.sp)
                                            Spacer(Modifier.weight(1f))
                                        } else {
                                            LazyColumn(Modifier.weight(1f).fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(5.dp)) {
                                                items(verses) { verse ->
                                                    Text(verse, color = primary, fontSize = 12.sp, lineHeight = 18.sp)
                                                }
                                            }
                                        }
                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ProjectBibleReference(snapshot.bibleReference))) },
                                                enabled = !snapshot.remoteBusy && snapshot.bibleReference.isNotBlank(), modifier = Modifier.weight(1f).testTag("desktop-remote-bible-project")) {
                                                Text("Projetar referência", color = accent, fontSize = 9.sp)
                                            }
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoteControl(RemoteControlAction.ClearBibleProjection)) },
                                                enabled = !snapshot.remoteBusy, modifier = Modifier.weight(1f).testTag("desktop-remote-bible-clear")) {
                                                Text("Limpar telão", color = primary, fontSize = 9.sp)
                                            }
                                        }
                                        Text(if (snapshot.remoteBusy) "Comando remoto em execução…" else snapshot.remoteStatus,
                                            color = muted, fontSize = 9.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
                                    }
                                    "Pedidos" -> {
                                        Text(snapshot.requestStatus.ifBlank { content }, color = muted, fontSize = 10.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
                                        if (snapshot.requests.isEmpty()) {
                                            Text("Nenhum pedido recebido neste aparelho.", color = muted, fontSize = 12.sp)
                                            Spacer(Modifier.weight(1f))
                                        } else {
                                            LazyColumn(Modifier.weight(1f).fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(6.dp)) {
                                                items(snapshot.requests, key = { it.id }) { request ->
                                                    Column(Modifier.fillMaxWidth().background(surface, RoundedCornerShape(12.dp)).padding(9.dp),
                                                        verticalArrangement = Arrangement.spacedBy(3.dp)) {
                                                        Text(request.name, color = primary, fontSize = 12.sp, fontWeight = FontWeight.SemiBold, maxLines = 1, overflow = TextOverflow.Ellipsis)
                                                        Text(request.url, color = muted, fontSize = 9.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.PrepareRequestAsNext(request.id)) },
                                                                enabled = !snapshot.requestBusy, modifier = Modifier.weight(1f).testTag("desktop-request-prepare-" + request.id)) { Text("Próxima", color = accent, fontSize = 9.sp, maxLines = 1) }
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.AddRequestToQueue(request.id)) },
                                                                enabled = !snapshot.requestBusy, modifier = Modifier.weight(1f).testTag("desktop-request-queue-" + request.id)) { Text("Fila", color = primary, fontSize = 9.sp, maxLines = 1) }
                                                        }
                                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.OpenRequest(request.id)) },
                                                                modifier = Modifier.weight(1f).testTag("desktop-request-open-" + request.id)) { Text("Abrir", color = primary, fontSize = 9.sp, maxLines = 1) }
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.SaveRequestOffline(request.id)) },
                                                                enabled = snapshot.offlineBusyId.isBlank(), modifier = Modifier.weight(1f).testTag("desktop-request-save-" + request.id)) { Text("Salvar offline", color = accent, fontSize = 9.sp, maxLines = 1) }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    "PhoneBox" -> {
                                        PhoneBoxDesktopPanel(primary = primary, muted = muted, accent = accent, surface = surface)
                                    }
                                    "Biblioteca Offline" -> {
                                        Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                                            Text(snapshot.offlineWarning.ifBlank { "Validade padrão: " + snapshot.offlineTtlDays + " dias" },
                                                color = muted, fontSize = 10.sp, modifier = Modifier.weight(1f), maxLines = 2)
                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RefreshOfflineLibrary) }) { Text("Atualizar", color = accent, fontSize = 9.sp) }
                                        }
                                        if (snapshot.offlineCopies.isEmpty()) {
                                            Text("Nenhuma cópia offline disponível.", color = muted, fontSize = 12.sp)
                                            Spacer(Modifier.weight(1f))
                                        } else {
                                            LazyColumn(Modifier.weight(1f).fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(6.dp)) {
                                                items(snapshot.offlineCopies, key = { it.requestId }) { copy ->
                                                    Column(Modifier.fillMaxWidth().background(surface, RoundedCornerShape(12.dp)).padding(9.dp),
                                                        verticalArrangement = Arrangement.spacedBy(3.dp)) {
                                                        Text(copy.title, color = primary, fontSize = 12.sp, fontWeight = FontWeight.SemiBold, maxLines = 1, overflow = TextOverflow.Ellipsis)
                                                        Text((copy.sizeBytes / 1024L).coerceAtLeast(1L).toString() + " KB • " + copy.ttlDays + " dias • " + if (copy.imported) "Importado" else "Download", color = muted, fontSize = 9.sp)
                                                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.PlayOfflineCopy(copy.requestId)) },
                                                                enabled = copy.requestId !in snapshot.offlineUnavailableIds, modifier = Modifier.testTag("desktop-offline-play-" + copy.requestId)) { Text("Reproduzir", color = accent, fontSize = 9.sp) }
                                                            TextButton(onClick = { onDesktopAction(ExternalDesktopCommand.RemoveOfflineCopy(copy.requestId)) },
                                                                enabled = snapshot.offlineBusyId != copy.requestId, modifier = Modifier.testTag("desktop-offline-remove-" + copy.requestId)) { Text("Remover", color = primary, fontSize = 9.sp) }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else -> {
                                        Text(content, color = primary, fontSize = if (compact) 14.sp else 19.sp,
                                            lineHeight = if (compact) 20.sp else 29.sp, maxLines = if (compact) 5 else 8, overflow = TextOverflow.Ellipsis)
                                        Spacer(Modifier.weight(1f))
                                    }
                                }
                                if (snapshot.section == "Letras" && snapshot.blocks.isNotEmpty()) {
                                    Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                                        TextButton(onClick = { onBlockStep(-1) }, enabled = snapshot.currentBlock > 0) { Text("← Anterior", color = primary) }
                                        Spacer(Modifier.weight(1f))
                                        Text((snapshot.currentBlock + 1).toString() + " / " + snapshot.blocks.size, color = accent, fontWeight = FontWeight.Bold)
                                        TextButton(onClick = { onBlockStep(1) }, enabled = snapshot.currentBlock < snapshot.blocks.lastIndex) { Text("Próximo →", color = primary) }
                                    }
                                }
                            }
                            Column(Modifier.weight(1f).fillMaxHeight().background(surface, RoundedCornerShape(20.dp))
                                .padding(if (compact) 12.dp else 18.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
                                Text("AGORA", color = accent, fontSize = 9.sp, fontWeight = FontWeight.Bold)
                                Text("Reprodução", color = primary, fontSize = if (compact) 15.sp else 19.sp, fontWeight = FontWeight.Bold)
                                Surface(color = raised, shape = RoundedCornerShape(16.dp), modifier = Modifier.fillMaxWidth()) {
                                    Box(Modifier.fillMaxWidth().padding(vertical = if (compact) 16.dp else 26.dp), contentAlignment = Alignment.Center) {
                                        Text("♫", color = accent, fontSize = if (compact) 30.sp else 42.sp)
                                    }
                                }
                                Text(snapshot.audioTitle.ifBlank { snapshot.title.ifBlank { "Nenhuma faixa selecionada" } },
                                    color = primary, fontSize = 12.sp, fontWeight = FontWeight.SemiBold, maxLines = 2, overflow = TextOverflow.Ellipsis)
                                Text(if (snapshot.audioPlaying) "Em reprodução" else "Aguardando reprodução", color = muted, fontSize = 9.sp)
                                Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceEvenly, verticalAlignment = Alignment.CenterVertically) {
                                    TextButton(onClick = onAudioPrevious, enabled = snapshot.audioQueueCount > 1) { Text("|◀", color = primary) }
                                    TextButton(onClick = onAudioToggle) { Text(if (snapshot.audioPlaying) "Ⅱ" else "▶", color = accent, fontSize = 20.sp) }
                                    TextButton(onClick = onAudioNext, enabled = snapshot.audioQueueCount > 1) { Text("▶|", color = primary) }
                                }
                                Text(snapshot.audioQueueCount.toString() + " faixa(s) na fila", color = muted, fontSize = 8.sp)
                            }
                        }
                    }
                }
            }

            Row(Modifier.fillMaxWidth().background(Color(0xF0182C42), RoundedCornerShape(18.dp))
                .padding(horizontal = if (compact) 7.dp else 12.dp, vertical = if (compact) 4.dp else 7.dp),
                verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(5.dp)) {
                Surface(color = if (showStartMenu) accent else raised, shape = RoundedCornerShape(12.dp),
                    modifier = Modifier.clickable {
                        val opening = !showStartMenu
                        showStartMenu = opening
                        if (opening && showAppLauncher) onRequestApps()
                    }) {
                    Text("✦", color = if (showStartMenu) background else accent, fontSize = 17.sp, fontWeight = FontWeight.Black,
                        modifier = Modifier.padding(horizontal = 14.dp, vertical = 8.dp))
                }
                sections.take(4).forEach { (section, glyph, _) ->
                    Surface(color = if (snapshot.section == section && !showInstalledApps) Color(0xFF244A61) else Color.Transparent,
                        shape = RoundedCornerShape(10.dp), modifier = Modifier.clickable { showInstalledApps = false; onSection(section) }) {
                        Text(glyph, color = if (snapshot.section == section) accent else muted, fontSize = 17.sp,
                            modifier = Modifier.padding(horizontal = 10.dp, vertical = 7.dp))
                    }
                }
                if (showAppLauncher) {
                    Surface(color = if (showInstalledApps) Color(0xFF244A61) else Color.Transparent,
                        shape = RoundedCornerShape(10.dp), modifier = Modifier.clickable {
                            showInstalledApps = true
                            showStartMenu = false
                            onRequestApps()
                        }) {
                        Text("▦", color = accent, fontSize = 17.sp, modifier = Modifier.padding(horizontal = 10.dp, vertical = 7.dp))
                    }
                }
                Spacer(Modifier.weight(1f))
                if (snapshot.audioTitle.isNotBlank()) Text(snapshot.audioTitle, color = muted, fontSize = 9.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                Column(horizontalAlignment = Alignment.End) {
                    Text("LYRAVOXEN", color = primary, fontSize = 8.sp, fontWeight = FontWeight.Bold)
                    Text(snapshot.status, color = accent, fontSize = 8.sp, maxLines = 1)
                }
            }
        }

        if (showStartMenu) {
            Surface(color = Color(0xF01A3048), shape = RoundedCornerShape(20.dp),
                modifier = Modifier.align(Alignment.BottomStart)
                    .padding(start = pad + if (compact) 60.dp else 78.dp, bottom = if (compact) 54.dp else 66.dp)
                    .width(if (compact) 230.dp else 310.dp)) {
                Column(Modifier.padding(14.dp), verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("LYRAVOXEN", color = accent, fontSize = 9.sp, fontWeight = FontWeight.Bold)
                    Text("Iniciar", color = primary, fontSize = 22.sp, fontWeight = FontWeight.Bold)
                    OutlinedTextField(value = appSearch, onValueChange = {
                        appSearch = it
                        if (it.isNotBlank() && showAppLauncher) onRequestApps()
                    }, singleLine = true,
                        modifier = Modifier.fillMaxWidth().testTag("desktop-start-search"), placeholder = { Text("Pesquisar") },
                        colors = OutlinedTextFieldDefaults.colors(focusedTextColor = primary, unfocusedTextColor = primary,
                            focusedBorderColor = accent, unfocusedBorderColor = muted, cursorColor = accent))
                    matchingStartSections.forEach { (section, glyph, label) ->
                        TextButton(onClick = {
                            showStartMenu = false
                            showInstalledApps = false
                            appSearch = ""
                            onSection(section)
                        }, modifier = Modifier.fillMaxWidth().testTag("desktop-start-section-$section")) {
                            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                                Text(glyph, color = accent, fontSize = 18.sp)
                                Spacer(Modifier.width(12.dp))
                                Text(label, color = primary)
                            }
                        }
                    }
                    matchingStartApps.forEach { app ->
                        TextButton(onClick = {
                            showStartMenu = false
                            appSearch = ""
                            onLaunchApp(app)
                        }, modifier = Modifier.fillMaxWidth().testTag("desktop-start-app-${app.componentName}")) {
                            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                                Text("▦", color = accent, fontSize = 16.sp)
                                Spacer(Modifier.width(12.dp))
                                Column {
                                    Text(app.label, color = primary, maxLines = 1)
                                    Text(app.packageName, color = muted, fontSize = 9.sp, maxLines = 1)
                                }
                            }
                        }
                    }
                    if (normalizedStartQuery.isNotBlank() && matchingStartSections.isEmpty() && matchingStartApps.isEmpty()) {
                        Text(
                            if (showAppLauncher && appsLoading) "Carregando aplicativos..."
                            else "Nenhum resultado encontrado.",
                            color = muted,
                            modifier = Modifier.fillMaxWidth().testTag("desktop-start-empty")
                        )
                    }
                    if (showAppLauncher) TextButton(onClick = {
                        showStartMenu = false
                        showInstalledApps = true
                        onRequestApps()
                    }, modifier = Modifier.fillMaxWidth()) { Text("▦  Todos os aplicativos", color = accent) }
                }
            }
        }
    }
}


@Composable
private fun PhoneBoxDesktopPanel(
    primary: Color,
    muted: Color,
    accent: Color,
    surface: Color
) {
    val context = androidx.compose.ui.platform.LocalContext.current
    val reader = remember(context) { PhoneBoxDesktopSnapshotReader(context) }
    val result by produceState<PhoneBoxDesktopSnapshot?>(initialValue = null, reader) {
        value = withContext(Dispatchers.IO) { reader.read(PhoneBoxPerformanceTier.LITE) }
    }
    Column(Modifier.fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("PHONEBOX LITE", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
        Text("Armazenamento interno com cota conservadora. O catálogo mostra metadados verificados; arquivos originais e permissões externas continuam protegidos.", color = muted, fontSize = 10.sp)
        if (result == null) {
            Text("Consultando armazenamento…", color = muted, fontSize = 12.sp)
        } else {
            val value = result!!
            Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Column(Modifier.weight(1f).background(surface, RoundedCornerShape(12.dp)).padding(10.dp)) {
                    Text("COTA RECOMENDADA", color = muted, fontSize = 8.sp)
                    Text(android.text.format.Formatter.formatShortFileSize(context, value.recommendedQuotaBytes), color = accent, fontSize = 17.sp, fontWeight = FontWeight.Bold)
                }
                Column(Modifier.weight(1f).background(surface, RoundedCornerShape(12.dp)).padding(10.dp)) {
                    Text("CÓPIAS CATALOGADAS", color = muted, fontSize = 8.sp)
                    Text(android.text.format.Formatter.formatShortFileSize(context, value.cataloguedManagedBytes), color = primary, fontSize = 17.sp, fontWeight = FontWeight.Bold)
                }
            }
            Text("Volume interno: ${android.text.format.Formatter.formatShortFileSize(context, value.totalBytes)} · Livre: ${android.text.format.Formatter.formatShortFileSize(context, value.availableBytes)}", color = primary, fontSize = 10.sp)
            Text("Reserva protegida: ${android.text.format.Formatter.formatShortFileSize(context, value.reservedFreeBytes)} · Itens no catálogo: ${value.catalogEntryCount}", color = muted, fontSize = 10.sp)
            Text(
                when (value.storageStatus) {
                    PhoneBoxStorageStatus.LOW_SPACE -> "Espaço livre baixo: novas cópias devem aguardar."
                    PhoneBoxStorageStatus.QUOTA_REACHED -> "A cota recomendada foi atingida."
                    PhoneBoxStorageStatus.INTERNAL -> "Armazenamento interno dentro da reserva."
                },
                color = if (value.storageStatus == PhoneBoxStorageStatus.LOW_SPACE || value.storageStatus == PhoneBoxStorageStatus.QUOTA_REACHED) MaterialTheme.colorScheme.error else accent,
                fontSize = 10.sp
            )
            Text(
                when (value.locationStatus) {
                    PhoneBoxLocationStatus.INTERNAL_ONLY -> "Conexões: somente armazenamento interno."
                    PhoneBoxLocationStatus.PROVIDER_AVAILABLE -> "Conexão externa: leitura e gravação autorizadas."
                    PhoneBoxLocationStatus.READ_ONLY -> "Conexão externa: somente leitura."
                    PhoneBoxLocationStatus.PERMISSION_REVOKED -> "Conexão externa perdeu a permissão; reconecte pelo celular."
                    PhoneBoxLocationStatus.TEMPORARILY_UNAVAILABLE -> "Unidade/provedor temporariamente indisponível; reconecte o SD/USB."
                },
                color = if (value.locationStatus == PhoneBoxLocationStatus.PERMISSION_REVOKED) MaterialTheme.colorScheme.error else muted,
                fontSize = 10.sp
            )
            if (!value.catalogValid) {
                Text("Catálogo indisponível: ${value.catalogWarning ?: "erro de leitura"}. Nenhum arquivo foi removido.", color = MaterialTheme.colorScheme.error, fontSize = 10.sp)
            }
        }
        Text("Ações de cópia, importação e exclusão continuam na Biblioteca Offline e no fluxo SAF do telefone. Esta área do DesktopWorkspace é somente de consulta nesta etapa.", color = muted, fontSize = 9.sp)
    }
}

@Composable
private fun DesktopRailItem(
    glyph: String,
    label: String,
    selected: Boolean,
    accent: Color,
    primary: Color,
    muted: Color,
    onClick: () -> Unit
) {
    val interactionSource = remember { MutableInteractionSource() }
    val hovered by interactionSource.collectIsHoveredAsState()
    var focused by remember { mutableStateOf(false) }
    var contextMenuOpen by remember { mutableStateOf(false) }
    Box {
        Surface(
            color = when {
                selected -> Color(0xFF21465C)
                hovered -> Color(0xFF18334D)
                else -> Color.Transparent
            },
            shape = RoundedCornerShape(12.dp),
            modifier = Modifier.fillMaxWidth()
                .testTag("desktop-rail-$label")
                .onFocusChanged { focused = it.isFocused }
                .then(if (focused) Modifier.border(2.dp, accent, RoundedCornerShape(12.dp)) else Modifier)
                .hoverable(interactionSource)
                // The explicit focus node receives RequestFocus. Handle Enter on key-up here:
                // the separate focusable node is not the clickable node, so clickable alone
                // cannot activate it when a hardware keyboard sends Enter.
                .onPreviewKeyEvent { event ->
                    if (event.type == KeyEventType.KeyUp && event.key == Key.Enter) {
                        onClick()
                        true
                    } else false
                }
                .focusable()
                .clickable(interactionSource = interactionSource, indication = null, onClick = onClick)
                .onDesktopSecondaryClick { contextMenuOpen = true }
        ) {
            Column(Modifier.padding(vertical = 7.dp, horizontal = 2.dp), horizontalAlignment = Alignment.CenterHorizontally,
                verticalArrangement = Arrangement.spacedBy(2.dp)) {
                Text(glyph, color = if (selected) accent else muted, fontSize = 19.sp, fontWeight = FontWeight.Bold)
                Text(label, color = if (selected) primary else muted, fontSize = 8.sp, maxLines = 1)
            }
        }
        DropdownMenu(expanded = contextMenuOpen, onDismissRequest = { contextMenuOpen = false }) {
            DropdownMenuItem(
                text = { Text("Abrir seção: $label") },
                onClick = { contextMenuOpen = false; onClick() }
            )
        }
    }
}

private fun Modifier.onDesktopSecondaryClick(onSecondaryClick: () -> Unit): Modifier =
    pointerInput(onSecondaryClick) {
        awaitPointerEventScope {
            while (true) {
                val event = awaitPointerEvent()
                if (event.type == PointerEventType.Press && event.buttons.isSecondaryPressed) {
                    onSecondaryClick()
                    event.changes.forEach { it.consume() }
                }
            }
        }
    }

@Composable
private fun DesktopTile(label: String, value: String, modifier: Modifier = Modifier) {
    Column(
        modifier.background(Color(0xFF102744), RoundedCornerShape(16.dp)).padding(16.dp),
        verticalArrangement = Arrangement.spacedBy(8.dp)
    ) {
        Text(label, color = Color(0xFF20D5E8), fontSize = 10.sp, fontWeight = FontWeight.Bold)
        Text(value, color = Color(0xFFEAF4FF), fontSize = 17.sp, fontWeight = FontWeight.SemiBold, maxLines = 2, overflow = TextOverflow.Ellipsis)
    }
}
