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
import androidx.compose.foundation.layout.Arrangement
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
import androidx.compose.foundation.lazy.grid.items
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.OutlinedTextFieldDefaults
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.ComposeView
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

/** Snapshot shared by the phone workspace and the independent external-display shell. */
data class DesktopSnapshot(
    val section: String = "Ao vivo",
    val title: String = "Lyravoxen",
    val artist: String = "Área de trabalho Android",
    val lyrics: String = "Conecte um monitor compatível para abrir a área de trabalho Lyravoxen.",
    val status: String = "Modo independente",
    val blocks: List<String> = emptyList(),
    val currentBlock: Int = 0,
    val audioTitle: String = "",
    val audioPlaying: Boolean = false,
    val audioQueueCount: Int = 0,
    val bibleReference: String = "",
    val bibleVersion: String = "",
    val bibleText: String = "",
    val nextQuery: String = "",
    val remoteStatus: String = ""
)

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
    private var snapshot = DesktopSnapshot()

    fun start() {
        if (started) return
        started = true
        manuallyHidden = ExternalDesktopSessionStore.userDismissed
        hostLifecycleOwner?.lifecycle?.addObserver(hostLifecycleObserver)
        displayManager.registerDisplayListener(this, mainHandler)
        openIfAvailable()
    }

    fun update(value: DesktopSnapshot) {
        snapshot = value
        ExternalDesktopSessionStore.update(value)
        mainHandler.post { presentation?.update(value) }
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
                PresentationDisplayCandidate(
                    displayId = display.displayId,
                    isValid = display.isValid,
                    isOn = display.state == Display.STATE_ON,
                    isHostDisplay = display.displayId == hostDisplayId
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
    onRequestApps: () -> Unit = {}
) {
    var showInstalledApps by remember { mutableStateOf(false) }
    var appSearch by remember { mutableStateOf("") }
    val navy = Color(0xFF07172E)
    val panel = Color(0xFF102744)
    val panelRaised = Color(0xFF163657)
    val cyan = Color(0xFF20D5E8)
    val white = Color(0xFFEAF4FF)
    val muted = Color(0xFF9CB2C9)
    val sections = listOf(
        "Ao vivo" to "●",
        "Letras" to "♫",
        "Próxima" to "▶",
        "Bíblia" to "✝",
        "Pedidos" to "⌁",
        "Ajuda" to "?"
    )

    BoxWithConstraints(Modifier.fillMaxSize().background(navy)) {
        val compact = DesktopLayoutProfile.isCompact(maxWidth.value, maxHeight.value)
        Column(
            Modifier.fillMaxSize().padding(if (compact) 8.dp else 14.dp),
            verticalArrangement = Arrangement.spacedBy(if (compact) 6.dp else 10.dp)
        ) {
        Row(
            Modifier.fillMaxWidth().background(panel, RoundedCornerShape(14.dp)).padding(horizontal = if (compact) 12.dp else 20.dp, vertical = if (compact) 8.dp else 12.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            Text("LYRAVOXEN", color = white, fontSize = if (compact) 18.sp else 22.sp, fontWeight = FontWeight.Black)
            Text("  DESKTOP", color = cyan, fontSize = if (compact) 9.sp else 11.sp, fontWeight = FontWeight.Bold)
            Spacer(Modifier.weight(1f))
            Text("AMBIENTE ANDROID INDEPENDENTE", color = muted, fontSize = if (compact) 9.sp else 11.sp, fontWeight = FontWeight.SemiBold)
            Spacer(Modifier.padding(horizontal = 10.dp))
            Text("●  ${snapshot.status}", color = cyan, fontSize = if (compact) 9.sp else 11.sp)
        }

        Row(
            Modifier.weight(1f).fillMaxWidth(),
            horizontalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            Column(
                Modifier.width(if (compact) 148.dp else 190.dp).fillMaxHeight().background(panel, RoundedCornerShape(16.dp)).padding(12.dp),
                verticalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                Text("APLICATIVOS", color = muted, fontSize = 10.sp, fontWeight = FontWeight.Bold)
                if (showAppLauncher) {
                    Surface(color = panelRaised, shape = RoundedCornerShape(11.dp)) {
                        TextButton(
                            onClick = {
                                showInstalledApps = true
                                onRequestApps()
                            },
                            modifier = Modifier.fillMaxWidth()
                        ) {
                            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                                Text("▦", color = cyan, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                                Spacer(Modifier.width(12.dp))
                                Text("Todos os apps", color = white, fontSize = if (compact) 12.sp else 14.sp)
                            }
                        }
                    }
                }
                sections.forEach { (section, glyph) ->
                    Surface(
                        color = if (snapshot.section == section) cyan.copy(alpha = .16f) else Color.Transparent,
                        shape = RoundedCornerShape(11.dp)
                    ) {
                        TextButton(onClick = { onSection(section) }, modifier = Modifier.fillMaxWidth()) {
                            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                                Text(glyph, color = cyan, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                                Text(section, color = white, fontSize = if (compact) 12.sp else 14.sp, fontWeight = if (snapshot.section == section) FontWeight.Bold else FontWeight.Medium)
                            }
                        }
                    }
                }
                Spacer(Modifier.weight(1f))
                Text("Lyravoxen Android", color = white, fontSize = 12.sp, fontWeight = FontWeight.SemiBold)
                Text("Controle local • sem PC", color = muted, fontSize = 10.sp)
            }

            if (showInstalledApps) {
                Column(
                    Modifier.weight(1f).fillMaxHeight(),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                        Column(Modifier.weight(1f)) {
                            Text("BIBLIOTECA DO DISPOSITIVO", color = cyan, fontSize = 11.sp, fontWeight = FontWeight.Bold)
                            Text("Aplicativos instalados", color = white, fontSize = if (compact) 20.sp else 26.sp, fontWeight = FontWeight.Bold)
                        }
                        TextButton(onClick = { showInstalledApps = false }) {
                            Text("Voltar", color = cyan)
                        }
                    }
                    OutlinedTextField(
                        value = appSearch,
                        onValueChange = { appSearch = it },
                        modifier = Modifier.fillMaxWidth(),
                        singleLine = true,
                        placeholder = { Text("Buscar aplicativo...") },
                        colors = OutlinedTextFieldDefaults.colors(
                            focusedTextColor = white,
                            unfocusedTextColor = white,
                            focusedBorderColor = cyan,
                            unfocusedBorderColor = muted,
                            cursorColor = cyan
                        )
                    )
                    val filteredApps = remember(installedApps, appSearch) {
                        installedApps.filter { it.label.contains(appSearch, ignoreCase = true) }
                    }
                    if (filteredApps.isEmpty()) {
                        Column(
                            Modifier.weight(1f).fillMaxWidth().background(panel, RoundedCornerShape(16.dp)).padding(24.dp),
                            verticalArrangement = Arrangement.Center,
                            horizontalAlignment = Alignment.CenterHorizontally
                        ) {
                            Text(
                                when {
                                    appsLoading -> "Carregando aplicativos..."
                                    installedApps.isEmpty() -> "Nenhum aplicativo inicializável foi encontrado."
                                    else -> "Nenhum resultado para essa busca."
                                },
                                color = muted
                            )
                        }
                    } else {
                        LazyVerticalGrid(
                            columns = GridCells.Adaptive(minSize = if (compact) 104.dp else 124.dp),
                            modifier = Modifier.weight(1f).fillMaxWidth(),
                            horizontalArrangement = Arrangement.spacedBy(10.dp),
                            verticalArrangement = Arrangement.spacedBy(10.dp)
                        ) {
                            items(filteredApps, key = { it.componentName }) { app ->
                                Surface(
                                    color = panel,
                                    shape = RoundedCornerShape(14.dp),
                                    modifier = Modifier.clickable { onLaunchApp(app) }
                                ) {
                                    Column(
                                        Modifier.fillMaxWidth().padding(12.dp),
                                        horizontalAlignment = Alignment.CenterHorizontally,
                                        verticalArrangement = Arrangement.spacedBy(8.dp)
                                    ) {
                                        Image(
                                            bitmap = remember(app.componentName) {
                                                app.icon.toBitmap(96, 96).asImageBitmap()
                                            },
                                            contentDescription = app.label,
                                            modifier = Modifier.size(44.dp),
                                            contentScale = ContentScale.Fit
                                        )
                                        Text(
                                            app.label,
                                            color = white,
                                            fontSize = 12.sp,
                                            fontWeight = FontWeight.SemiBold,
                                            maxLines = 2,
                                            overflow = TextOverflow.Ellipsis
                                        )
                                    }
                                }
                            }
                        }
                    }
                    if (launchStatus.isNotBlank()) {
                        Text(launchStatus, color = cyan, fontSize = 11.sp, maxLines = 2, overflow = TextOverflow.Ellipsis)
                    }
                }
            } else {
            Column(
                Modifier.weight(1f).fillMaxHeight(),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                    Column(Modifier.weight(1f)) {
                        Text(snapshot.section.uppercase(), color = cyan, fontSize = 11.sp, fontWeight = FontWeight.Bold)
                        Text("Área de trabalho", color = white, fontSize = if (compact) 20.sp else 26.sp, fontWeight = FontWeight.Bold)
                    }
                    Surface(color = panelRaised, shape = RoundedCornerShape(10.dp)) {
                        Text("TELA EXTERNA", color = cyan, fontSize = 10.sp, fontWeight = FontWeight.Bold, modifier = Modifier.padding(horizontal = 12.dp, vertical = 8.dp))
                    }
                }

                Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(10.dp)) {
                    DesktopTile("MÚSICA", snapshot.title.ifBlank { "Nenhuma música selecionada" }, Modifier.weight(1f))
                    DesktopTile("INTÉRPRETE", snapshot.artist.ifBlank { "—" }, Modifier.weight(1f))
                    DesktopTile("AMBIENTE", "Lyravoxen Android", Modifier.weight(1f))
                }

                Column(
                    Modifier.weight(1f).fillMaxWidth().background(panel, RoundedCornerShape(16.dp)).padding(if (compact) 14.dp else 22.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Text(
                        when (snapshot.section) {
                            "Letras" -> "LETRA EM EXIBIÇÃO"
                            "Bíblia" -> "LEITURA BÍBLICA"
                            "Ao vivo" -> "CONTROLE AO VIVO"
                            "Próxima" -> "PRÓXIMA MÚSICA"
                            "Pedidos" -> "CENTRAL DE PEDIDOS"
                            else -> "CONTEÚDO ATUAL"
                        },
                        color = cyan, fontSize = 11.sp, fontWeight = FontWeight.Bold
                    )
                    if (snapshot.section == "Bíblia" && snapshot.bibleReference.isNotBlank()) {
                        Text(
                            "${snapshot.bibleReference} • ${snapshot.bibleVersion}",
                            color = cyan, fontSize = if (compact) 14.sp else 17.sp, fontWeight = FontWeight.SemiBold
                        )
                    }
                    Text(
                        when (snapshot.section) {
                            "Letras" -> snapshot.blocks.getOrNull(snapshot.currentBlock)
                                ?: snapshot.lyrics.ifBlank { "Cadastre ou selecione uma letra no celular." }
                            "Bíblia" -> snapshot.bibleText.ifBlank { "Carregue um livro e capítulo na aba Bíblia do celular." }
                            "Ao vivo" -> snapshot.lyrics.ifBlank { "Selecione uma letra ou um bloco na aba Letras para exibir o conteúdo ao vivo." }
                            "Próxima" -> snapshot.nextQuery.ifBlank { "Pesquise ou cole o link de uma música na aba Próxima do celular." }
                            "Pedidos" -> snapshot.remoteStatus.ifBlank { "Os pedidos sincronizados serão apresentados aqui." }
                            else -> snapshot.lyrics.ifBlank { "Selecione uma área no menu para começar." }
                        },
                        color = white,
                        fontSize = if (compact) 18.sp else 25.sp,
                        lineHeight = if (compact) 26.sp else 36.sp,
                        maxLines = if (snapshot.section == "Bíblia") 12 else 9,
                        overflow = TextOverflow.Ellipsis
                    )
                    if (snapshot.section == "Ao vivo" && snapshot.remoteStatus.isNotBlank()) {
                        Text(
                            "Conexão com computador: ${snapshot.remoteStatus}",
                            color = muted, fontSize = 10.sp, maxLines = 2, overflow = TextOverflow.Ellipsis
                        )
                    }
                    if (snapshot.section == "Letras" && snapshot.blocks.isNotEmpty()) {
                        Spacer(Modifier.weight(1f))
                        Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(14.dp), verticalAlignment = Alignment.CenterVertically) {
                            TextButton(onClick = { onBlockStep(-1) }, enabled = snapshot.currentBlock > 0) {
                                Text("◀  Bloco anterior", color = white)
                            }
                            Text("${snapshot.currentBlock + 1} / ${snapshot.blocks.size}", color = cyan, fontWeight = FontWeight.Bold)
                            TextButton(onClick = { onBlockStep(1) }, enabled = snapshot.currentBlock < snapshot.blocks.lastIndex) {
                                Text("Próximo bloco  ▶", color = white)
                            }
                        }
                    }
                }
            }
            }
        }

        Row(
            Modifier.fillMaxWidth().background(panel, RoundedCornerShape(14.dp)).padding(horizontal = 12.dp, vertical = 6.dp),
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.spacedBy(4.dp)
        ) {
            Text("✦  Início", color = cyan, fontSize = 12.sp, fontWeight = FontWeight.Bold, modifier = Modifier.padding(horizontal = 10.dp))
            Spacer(Modifier.weight(1f))
            Text("F1–F5  •  PageUp/PageDown para navegar", color = muted, fontSize = 10.sp)
            Spacer(Modifier.weight(1f))
            if (snapshot.audioTitle.isNotBlank()) {
                Text(snapshot.audioTitle, color = white, fontSize = 10.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
                TextButton(onClick = onAudioPrevious, enabled = snapshot.audioQueueCount > 1) { Text("Anterior", color = white, fontSize = 11.sp) }
                TextButton(onClick = onAudioToggle) {
                    Text(if (snapshot.audioPlaying) "Pausar áudio" else "Tocar áudio", color = cyan, fontSize = 11.sp)
                }
                TextButton(onClick = onAudioNext, enabled = snapshot.audioQueueCount > 1) { Text("Próxima", color = white, fontSize = 11.sp) }
            }
            Text("Mouse • Teclado • USB / HDMI", color = muted, fontSize = 10.sp, modifier = Modifier.padding(horizontal = 8.dp))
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
