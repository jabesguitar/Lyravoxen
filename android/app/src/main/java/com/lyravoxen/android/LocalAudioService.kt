package com.lyravoxen.android

import android.os.Bundle
import androidx.media3.common.AudioAttributes
import androidx.media3.common.C
import androidx.media3.common.Player
import androidx.media3.common.util.UnstableApi
import androidx.media3.exoplayer.ExoPlayer
import androidx.media3.session.MediaSession
import androidx.media3.session.MediaSessionService
import androidx.media3.session.SessionCommand
import androidx.media3.session.SessionResult
import com.google.common.util.concurrent.Futures
import com.google.common.util.concurrent.ListenableFuture
import com.lyravoxen.android.data.DevicePowerRepository
import java.io.Closeable

/** Stable custom command shared only by this app's controller and its existing MediaSession. */
object LocalAudioSessionCommands {
    const val ACTION_SET_AUTO_ADVANCE = "com.lyravoxen.android.audio.SET_AUTO_ADVANCE"
    const val EXTRA_ENABLED = "enabled"
    const val EXTRA_AUTO_ADVANCE_STATE = "lyravoxen.autoAdvance"
    val setAutoAdvance = SessionCommand(ACTION_SET_AUTO_ADVANCE, Bundle.EMPTY)
}

/**
 * Device-local audio playback. MediaSessionService keeps playback and system media controls
 * alive independently from the Compose screen; the app only opens user-selected audio URIs.
 */
@OptIn(UnstableApi::class)
class LocalAudioService : MediaSessionService() {
    private var player: ExoPlayer? = null
    private var mediaSession: MediaSession? = null
    private var powerLease: Closeable? = null

    private val sessionCallback = object : MediaSession.Callback {
        override fun onConnectAsync(
            session: MediaSession,
            controller: MediaSession.ControllerInfo
        ): ListenableFuture<MediaSession.ConnectionResult> {
            val accepted = MediaSession.ConnectionResult.AcceptedResultBuilder(session, controller)
            if (controller.packageName == packageName) {
                val commands = MediaSession.ConnectionResult.DEFAULT_SESSION_COMMANDS
                    .buildUpon()
                    .add(LocalAudioSessionCommands.setAutoAdvance)
                    .build()
                accepted.setAvailableSessionCommands(commands)
            }
            return Futures.immediateFuture(accepted.build())
        }

        override fun onCustomCommand(
            session: MediaSession,
            controller: MediaSession.ControllerInfo,
            customCommand: SessionCommand,
            args: Bundle
        ): ListenableFuture<SessionResult> {
            if (controller.packageName != packageName) {
                return Futures.immediateFuture(SessionResult(SessionResult.RESULT_ERROR_PERMISSION_DENIED))
            }
            if (customCommand.customAction != LocalAudioSessionCommands.ACTION_SET_AUTO_ADVANCE) {
                return Futures.immediateFuture(SessionResult(SessionResult.RESULT_ERROR_NOT_SUPPORTED))
            }
            val activePlayer = session.player as? ExoPlayer
                ?: return Futures.immediateFuture(SessionResult(SessionResult.RESULT_ERROR_INVALID_STATE))
            val enabled = args.getBoolean(LocalAudioSessionCommands.EXTRA_ENABLED, true)
            activePlayer.setPauseAtEndOfMediaItems(!enabled)
            session.setSessionExtras(Bundle().apply {
                putBoolean(LocalAudioSessionCommands.EXTRA_AUTO_ADVANCE_STATE, enabled)
            })
            return Futures.immediateFuture(SessionResult(SessionResult.RESULT_SUCCESS))
        }
    }

    override fun onCreate() {
        super.onCreate()
        val audioPlayer = ExoPlayer.Builder(this).build().apply {
            setAudioAttributes(
                AudioAttributes.Builder().setUsage(C.USAGE_MEDIA).setContentType(C.AUDIO_CONTENT_TYPE_MUSIC).build(),
                true
            )
            setHandleAudioBecomingNoisy(true)
        }
        player = audioPlayer
        audioPlayer.addListener(object : Player.Listener {
            override fun onIsPlayingChanged(isPlaying: Boolean) {
                if (isPlaying) {
                    if (powerLease == null) {
                        powerLease = DevicePowerRepository.get(applicationContext).acquire()
                    }
                } else {
                    releasePowerLease()
                }
            }
        })
        mediaSession = MediaSession.Builder(this, audioPlayer)
            .setCallback(sessionCallback)
            .build()
            .also { session ->
                session.setSessionExtras(Bundle().apply {
                    putBoolean(LocalAudioSessionCommands.EXTRA_AUTO_ADVANCE_STATE, true)
                })
            }
    }

    override fun onGetSession(controllerInfo: MediaSession.ControllerInfo): MediaSession? = mediaSession

    private fun releasePowerLease() {
        powerLease?.close()
        powerLease = null
    }

    override fun onDestroy() {
        releasePowerLease()
        mediaSession?.release()
        mediaSession = null
        player?.release()
        player = null
        super.onDestroy()
    }
}
