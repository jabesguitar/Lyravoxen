package com.lyravoxen.android.data


import android.app.Presentation
import android.content.Context
import android.content.ContextWrapper
import android.hardware.display.DisplayManager
import android.os.Build
import android.os.Handler
import android.os.Looper
import android.view.Display
import android.view.KeyEvent
import android.view.WindowManager
import androidx.compose.foundation.background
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
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.ComposeView
import androidx.lifecycle.LifecycleOwner
import androidx.lifecycle.ViewTreeLifecycleOwner
import androidx.lifecycle.ViewModelStoreOwner
import androidx.lifecycle.ViewTreeViewModelStoreOwner
import androidx.savedstate.SavedStateRegistryOwner
import androidx.savedstate.ViewTreeSavedStateRegistryOwner
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

private fun Context.findLifecycleOwner(): LifecycleOwner? {
    var current: Context? = this
    while (current != null) {
        if (current is LifecycleOwner) return current
        current = (current as? ContextWrapper)?.baseContext
    }
    return null
}

private fun Context.findSavedStateRegistryOwner(): SavedStateRegistryOwner? {
    var current: Context? = this
    while (current != null) {
        if (current is SavedStateRegistryOwner) return current
        current = (current as? ContextWrapper)?.baseContext
    }
    return null
}

private fun Context.findViewModelStoreOwner(): ViewModelStoreOwner? {
    var current: Context? = this
    while (current != null) {
        if (current is ViewModelStoreOwner) return current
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
    private val hostSavedStateRegistryOwner = context.findSavedStateRegistryOwner()
    private val hostViewModelStoreOwner = context.findViewModelStoreOwner()
    private val displayManager = appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
    private val mainHandler = Handler(Looper.getMainLooper())
    private var presentation: DesktopPresentation? = null
    private var started = false
    private var manuallyHidden = false
    private var snapshot = DesktopSnapshot()

    fun start() {
        if (started) return
        started = true
        manuallyHidden = false
        displayManager.registerDisplayListener(this, mainHandler)
        openIfAvailable()
    }

    fun update(value: DesktopSnapshot) {
        snapshot = value
        mainHandler.post { presentation?.update(value) }
    }

    fun close() {
        if (started) {
            runCatching { displayManager.unregisterDisplayListener(this) }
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
        presentation = null
        // Android can dismiss a Presentation itself when focus/eligibility changes.
        // Clear the stale reference and recover if the display is still available.
        if (PresentationRecoveryPolicy.shouldReopen(started, manuallyHidden)) {
            mainHandler.post { openIfAvailable() }
        }
    }

    private fun dismissPresentation() {
        val old = presentation
        presentation = null
        runCatching { old?.dismiss() }
    }

    private fun openIfAvailable() {
        if (!started || manuallyHidden) return
        val connected = findPresentationDisplay()
        val current = presentation
        if (current != null) {
            val currentDisplayId = runCatching { current.display.displayId }.getOrNull()
            val liveDisplay = currentDisplayId?.let { displayManager.getDisplay(it) }
            val stillConnected = liveDisplay?.let {
                it.isValid && it.state == Display.STATE_ON && connected?.displayId == it.displayId
            } ?: false
            if (stillConnected) return
            dismissPresentation()
        }
        val display = connected ?: return
        runCatching {
            DesktopPresentation(appContext, display, snapshot, onSectionSelected, onBlockStep, onAudioToggle, onAudioPrevious, onAudioNext, ::handlePresentationStopped, desktopContent, hostLifecycleOwner, hostSavedStateRegistryOwner, hostViewModelStoreOwner).also {
                presentation = it
                it.show()
            }
        }.onFailure {
            dismissPresentation()
        }
    }

    /** Toggles the single Lyravoxen desktop surface; avoids stacking a second Presentation on the same monitor. */
    fun toggle(): String {
        if (presentation != null) {
            manuallyHidden = true
            runCatching { presentation?.dismiss() }
            presentation = null
            return "Desktop Lyravoxen fechado no monitor externo."
        }
        manuallyHidden = false
        val display = findPresentationDisplay()
            ?: return "Nenhum monitor externo foi detectado. Verifique HDMI/DisplayLink, USB Host/OTG e se o Android reconheceu a tela."
        return runCatching {
            DesktopPresentation(appContext, display, snapshot, onSectionSelected, onBlockStep, onAudioToggle, onAudioPrevious, onAudioNext, ::handlePresentationStopped, desktopContent, hostLifecycleOwner, hostSavedStateRegistryOwner, hostViewModelStoreOwner).also {
                presentation = it
                it.show()
            }
            "Desktop Lyravoxen aberto no monitor externo."
        }.getOrElse {
            presentation = null
            "Não foi possível abrir o desktop externo: ${it.message}"
        }
    }

    override fun onDisplayAdded(displayId: Int) {
        mainHandler.post { openIfAvailable() }
    }

    override fun onDisplayRemoved(displayId: Int) {
        mainHandler.post {
            if (presentation?.display?.displayId == displayId) dismissPresentation()
            // A dock may expose another eligible screen after one panel disappears.
            openIfAvailable()
        }
    }

    override fun onDisplayChanged(displayId: Int) {
        mainHandler.post {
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
        private val lifecycleOwner: LifecycleOwner?,
        private val savedStateRegistryOwner: SavedStateRegistryOwner?,
        private val viewModelStoreOwner: ViewModelStoreOwner?
    ) : Presentation(appContext, display) {
        private var current by mutableStateOf(initial)

        override fun onStop() {
            super.onStop()
            onStopped(display.displayId)
        }

        override fun onCreate(savedInstanceState: android.os.Bundle?) {
            super.onCreate(savedInstanceState)
            window?.setBackgroundDrawableResource(android.R.color.black)
            val desktopView = ComposeView(getContext()).apply {
                isFocusable = true
                isFocusableInTouchMode = true
                ViewTreeLifecycleOwner.set(this, requireNotNull(lifecycleOwner) {
                    "External desktop requires a LifecycleOwner from the host Activity"
                })
                ViewTreeSavedStateRegistryOwner.set(this, requireNotNull(savedStateRegistryOwner) {
                    "External desktop requires a SavedStateRegistryOwner from the host Activity"
                })
                viewModelStoreOwner?.let { ViewTreeViewModelStoreOwner.set(this, it) }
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
            when (keyCode) {
                KeyEvent.KEYCODE_PAGE_UP -> {
                    onBlockStep(-1)
                    return true
                }
                KeyEvent.KEYCODE_PAGE_DOWN -> {
                    onBlockStep(1)
                    return true
                }
                KeyEvent.KEYCODE_DPAD_LEFT -> {
                    if (event.isCtrlPressed) {
                        onBlockStep(-1)
                        return true
                    }
                    return super.onKeyDown(keyCode, event)
                }
                KeyEvent.KEYCODE_DPAD_RIGHT -> {
                    if (event.isCtrlPressed) {
                        onBlockStep(1)
                        return true
                    }
                    return super.onKeyDown(keyCode, event)
                }
                KeyEvent.KEYCODE_F1 -> { onSectionSelected("Ao vivo"); current = current.copy(section = "Ao vivo"); return true }
                KeyEvent.KEYCODE_F2 -> { onSectionSelected("Letras"); current = current.copy(section = "Letras"); return true }
                KeyEvent.KEYCODE_F3 -> { onSectionSelected("Próxima"); current = current.copy(section = "Próxima"); return true }
                KeyEvent.KEYCODE_F4 -> { onSectionSelected("Bíblia"); current = current.copy(section = "Bíblia"); return true }
                KeyEvent.KEYCODE_F5 -> { onSectionSelected("Ajuda"); current = current.copy(section = "Ajuda"); return true }
                KeyEvent.KEYCODE_MEDIA_PLAY_PAUSE -> { onAudioToggle(); return true }
                KeyEvent.KEYCODE_MEDIA_PREVIOUS -> { onAudioPrevious(); return true }
                KeyEvent.KEYCODE_MEDIA_NEXT -> { onAudioNext(); return true }
            }
            return super.onKeyDown(keyCode, event)
        }

        fun update(value: DesktopSnapshot) {
            current = value
        }
    }
}

@Composable
private fun DesktopWorkspace(
    snapshot: DesktopSnapshot,
    onSection: (String) -> Unit,
    onBlockStep: (Int) -> Unit,
    onAudioToggle: () -> Unit,
    onAudioPrevious: () -> Unit,
    onAudioNext: () -> Unit
) {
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
