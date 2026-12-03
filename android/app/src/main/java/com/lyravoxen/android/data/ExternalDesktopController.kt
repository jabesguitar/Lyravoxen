package com.lyravoxen.android.data

import android.app.Presentation
import android.content.Context
import android.hardware.display.DisplayManager
import android.os.Handler
import android.os.Looper
import android.view.Display
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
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
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

/** Snapshot shared by the phone workspace and the independent external-display shell. */
data class DesktopSnapshot(
    val section: String = "Ao vivo",
    val title: String = "Lyravoxen",
    val artist: String = "Área de trabalho Android",
    val lyrics: String = "Conecte um monitor compatível para abrir a área de trabalho Lyravoxen.",
    val status: String = "Modo independente",
    val blocks: List<String> = emptyList(),
    val currentBlock: Int = 0
)

/**
 * Opens a Lyravoxen-owned desktop surface when Android exposes a real secondary display.
 * This does not create HDMI capability: the phone, adapter or receiver must provide a display
 * that Android can enumerate.
 */
class ExternalDesktopController(
    context: Context,
    private val onSectionSelected: (String) -> Unit = {},
    private val onBlockStep: (Int) -> Unit = {}
) : DisplayManager.DisplayListener {
    private val appContext = context.applicationContext
    private val displayManager = appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
    private val mainHandler = Handler(Looper.getMainLooper())
    private var presentation: DesktopPresentation? = null
    private var started = false
    private var snapshot = DesktopSnapshot()

    fun start() {
        if (started) return
        started = true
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
        mainHandler.post {
            runCatching { presentation?.dismiss() }
            presentation = null
        }
    }

    private fun openIfAvailable() {
        if (presentation != null) return
        val display = displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
            .firstOrNull { it.state == Display.STATE_ON } ?: return
        runCatching {
            DesktopPresentation(appContext, display, snapshot, onSectionSelected, onBlockStep).also {
                presentation = it
                it.show()
            }
        }.onFailure { presentation = null }
    }

    override fun onDisplayAdded(displayId: Int) = openIfAvailable()
    override fun onDisplayRemoved(displayId: Int) {
        val currentId = presentation?.display?.displayId
        if (currentId == displayId) {
            runCatching { presentation?.dismiss() }
            presentation = null
            openIfAvailable()
        }
    }
    override fun onDisplayChanged(displayId: Int) = openIfAvailable()

    private class DesktopPresentation(
        private val presentationContext: Context,
        display: Display,
        initial: DesktopSnapshot,
        private val onSectionSelected: (String) -> Unit,
        private val onBlockStep: (Int) -> Unit
    ) : Presentation(presentationContext, display) {
        private var current by mutableStateOf(initial)

        override fun onCreate(savedInstanceState: android.os.Bundle?) {
            super.onCreate(savedInstanceState)
            window?.setBackgroundDrawableResource(android.R.color.black)
            setContentView(ComposeView(presentationContext).apply {
                setContent {
                    MaterialTheme {
                        DesktopWorkspace(
                            snapshot = current,
                            onSection = { section ->
                                current = current.copy(section = section)
                                onSectionSelected(section)
                            },
                            onBlockStep = onBlockStep
                        )
                    }
                }
            })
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
    onBlockStep: (Int) -> Unit
) {
    val navy = Color(0xFF07172E)
    val panel = Color(0xFF102744)
    val cyan = Color(0xFF20D5E8)
    val white = Color(0xFFEAF4FF)
    val sections = listOf("Ao vivo", "Letras", "Próxima", "Bíblia", "Ajuda")
    Row(Modifier.fillMaxSize().background(navy).padding(18.dp), horizontalArrangement = Arrangement.spacedBy(16.dp)) {
        Column(
            Modifier.weight(0.22f).background(panel, RoundedCornerShape(20.dp)).padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            Text("LYRAVOXEN", color = white, fontSize = 25.sp, fontWeight = FontWeight.Black)
            Text("DESKTOP ANDROID", color = cyan, fontSize = 11.sp, fontWeight = FontWeight.Bold)
            Spacer(Modifier.padding(4.dp))
            sections.forEach { section ->
                Surface(
                    color = if (snapshot.section == section) cyan.copy(alpha = .18f) else Color.Transparent,
                    shape = RoundedCornerShape(12.dp)
                ) {
                    TextButton(onClick = { onSection(section) }, modifier = Modifier.fillMaxWidth()) {
                        Text(section, color = white, modifier = Modifier.fillMaxWidth())
                    }
                }
            }
            Spacer(Modifier.weight(1f))
            Text("Modo autônomo • Android", color = cyan, fontSize = 11.sp)
        }
        Column(Modifier.weight(0.78f).fillMaxSize(), verticalArrangement = Arrangement.spacedBy(14.dp)) {
            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                Column(Modifier.weight(1f)) {
                    Text(snapshot.section.uppercase(), color = cyan, fontSize = 12.sp, fontWeight = FontWeight.Bold)
                    Text("Área de trabalho Lyravoxen", color = white, fontSize = 27.sp, fontWeight = FontWeight.Bold)
                }
                Text(snapshot.status, color = cyan, fontSize = 12.sp)
            }
            Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                DesktopTile("MÚSICA", snapshot.title.ifBlank { "Nenhuma música selecionada" }, Modifier.weight(1f))
                DesktopTile("INTÉRPRETE", snapshot.artist.ifBlank { "—" }, Modifier.weight(1f))
                DesktopTile("ESTADO", "Aplicativo Android independente", Modifier.weight(1f))
            }
            Column(
                Modifier.weight(1f).fillMaxWidth().background(panel, RoundedCornerShape(20.dp)).padding(22.dp),
                verticalArrangement = Arrangement.spacedBy(12.dp)
            ) {
                Text("PRÉVIA / CONTEÚDO ATUAL", color = cyan, fontSize = 12.sp, fontWeight = FontWeight.Bold)
                Text(
                    if (snapshot.section == "Letras") snapshot.blocks.getOrNull(snapshot.currentBlock)
                        ?: snapshot.lyrics.ifBlank { "Cadastre ou selecione uma letra no celular." }
                    else snapshot.lyrics.ifBlank { "O conteúdo selecionado aparecerá aqui." },
                    color = white,
                    fontSize = 24.sp,
                    lineHeight = 34.sp,
                    maxLines = 9,
                    overflow = TextOverflow.Ellipsis
                )
                if (snapshot.section == "Letras" && snapshot.blocks.isNotEmpty()) {
                    Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(12.dp), verticalAlignment = Alignment.CenterVertically) {
                        TextButton(onClick = { onBlockStep(-1) }, enabled = snapshot.currentBlock > 0) {
                            Text("◀ Bloco anterior", color = white)
                        }
                        Text("${snapshot.currentBlock + 1} / ${snapshot.blocks.size}", color = cyan, fontWeight = FontWeight.Bold)
                        TextButton(onClick = { onBlockStep(1) }, enabled = snapshot.currentBlock < snapshot.blocks.lastIndex) {
                            Text("Próximo bloco ▶", color = white)
                        }
                    }
                }
            }
            Text("Mouse e teclado • Layout externo independente do modo DeX do fabricante", color = Color(0xFF9CB2C9), fontSize = 11.sp)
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
