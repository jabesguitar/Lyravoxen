package com.lyravoxen.android

import androidx.media3.common.AudioAttributes
import androidx.media3.common.C
import androidx.media3.common.Player
import androidx.media3.exoplayer.ExoPlayer
import androidx.media3.session.MediaSession
import androidx.media3.session.MediaSessionService
import com.lyravoxen.android.data.DevicePowerRepository
import java.io.Closeable

/**
 * Device-local audio playback. MediaSessionService keeps playback and system media controls
 * alive independently from the Compose screen; the app only opens user-selected audio URIs.
 */
class LocalAudioService : MediaSessionService() {
    private var player: ExoPlayer? = null
    private var mediaSession: MediaSession? = null
    private var powerLease: Closeable? = null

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
        mediaSession = MediaSession.Builder(this, audioPlayer).build()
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
