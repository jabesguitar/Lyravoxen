package com.lyravoxen.android

import android.hardware.display.DisplayManager
import android.os.Bundle
import android.view.Display
import android.view.KeyEvent
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.material3.MaterialTheme
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.lifecycle.lifecycleScope
import com.lyravoxen.android.data.DesktopKeyAction
import com.lyravoxen.android.data.DesktopKeyPolicy
import com.lyravoxen.android.data.DesktopWorkspace
import com.lyravoxen.android.data.ExternalDesktopAudioBridge
import com.lyravoxen.android.data.ExternalDesktopSessionStore
import com.lyravoxen.android.data.FrameHealthMonitor
import kotlinx.coroutines.launch

/**
 * Independent external-display window. It consumes immutable process-scoped snapshots and sends
 * typed user intents through the bridge; it never owns or creates an audio player/session.
 */
class ExternalDesktopActivity : ComponentActivity(), DisplayManager.DisplayListener {
    private val displayManager by lazy {
        getSystemService(DISPLAY_SERVICE) as DisplayManager
    }
    private var frameHealthMonitor: FrameHealthMonitor? = null
    private var externalDisplayId: Int = Display.INVALID_DISPLAY

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        externalDisplayId = display?.displayId ?: Display.INVALID_DISPLAY
        if (externalDisplayId == Display.INVALID_DISPLAY || externalDisplayId == Display.DEFAULT_DISPLAY) {
            finish()
            return
        }
        ExternalDesktopSessionStore.markActivityOpened(externalDisplayId)
        displayManager.registerDisplayListener(this, null)
        window.setBackgroundDrawableResource(android.R.color.black)

        setContent {
            val snapshot by ExternalDesktopSessionStore.snapshot.collectAsState()
            LaunchedEffect(Unit) {
                ExternalDesktopSessionStore.closeRequests.collect {
                    finish()
                }
            }
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = snapshot,
                    onSection = { section -> ExternalDesktopAudioBridge.onSectionSelected?.invoke(section) },
                    onBlockStep = { delta -> ExternalDesktopAudioBridge.onBlockStep?.invoke(delta) },
                    onAudioToggle = { ExternalDesktopAudioBridge.onToggle?.invoke() },
                    onAudioPrevious = { ExternalDesktopAudioBridge.onPrevious?.invoke() },
                    onAudioNext = { ExternalDesktopAudioBridge.onNext?.invoke() }
                )
            }
        }
        window.decorView.post {
            val monitor = FrameHealthMonitor()
            if (monitor.start(window)) frameHealthMonitor = monitor else monitor.close()
        }
    }

    override fun onNewIntent(intent: android.content.Intent) {
        super.onNewIntent(intent)
        setIntent(intent)
    }

    override fun onKeyDown(keyCode: Int, event: KeyEvent): Boolean {
        return when (DesktopKeyPolicy.resolve(keyCode, event.isCtrlPressed)) {
            DesktopKeyAction.PREVIOUS_BLOCK -> { ExternalDesktopAudioBridge.onBlockStep?.invoke(-1); true }
            DesktopKeyAction.NEXT_BLOCK -> { ExternalDesktopAudioBridge.onBlockStep?.invoke(1); true }
            DesktopKeyAction.LIVE -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Ao vivo"); true }
            DesktopKeyAction.LYRICS -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Letras"); true }
            DesktopKeyAction.NEXT -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Próxima"); true }
            DesktopKeyAction.BIBLE -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Bíblia"); true }
            DesktopKeyAction.HELP -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Ajuda"); true }
            DesktopKeyAction.REQUESTS -> { ExternalDesktopAudioBridge.onSectionSelected?.invoke("Pedidos"); true }
            DesktopKeyAction.AUDIO_TOGGLE -> { ExternalDesktopAudioBridge.onToggle?.invoke(); true }
            DesktopKeyAction.AUDIO_PREVIOUS -> { ExternalDesktopAudioBridge.onPrevious?.invoke(); true }
            DesktopKeyAction.AUDIO_NEXT -> { ExternalDesktopAudioBridge.onNext?.invoke(); true }
            null -> super.onKeyDown(keyCode, event)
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
        runCatching { displayManager.unregisterDisplayListener(this) }
        frameHealthMonitor?.let { monitor ->
            monitor.stop()
            monitor.close()
        }
        frameHealthMonitor = null
        if (externalDisplayId != Display.INVALID_DISPLAY) {
            ExternalDesktopSessionStore.markActivityClosed(externalDisplayId)
        }
        super.onDestroy()
    }
}
