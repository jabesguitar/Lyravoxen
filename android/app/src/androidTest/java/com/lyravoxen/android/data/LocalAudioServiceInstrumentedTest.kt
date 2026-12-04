package com.lyravoxen.android.data

import android.content.ComponentName
import android.os.Bundle
import android.os.SystemClock
import androidx.media3.common.Player
import androidx.media3.session.MediaController
import androidx.media3.session.SessionResult
import androidx.media3.session.SessionToken
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import com.google.common.util.concurrent.ListenableFuture
import com.lyravoxen.android.LocalAudioService
import com.lyravoxen.android.LocalAudioSessionCommands
import java.util.concurrent.TimeUnit
import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.atomic.AtomicInteger
import java.util.concurrent.atomic.AtomicReference
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LocalAudioServiceInstrumentedTest {
    @Test
    fun existingMediaSessionAcceptsAutoAdvanceAndRepeatControls() {
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        val context = instrumentation.targetContext
        val future = MediaController.Builder(
            context,
            SessionToken(context, ComponentName(context, LocalAudioService::class.java))
        ).buildAsync()
        try {
            val controller = future.get(20, TimeUnit.SECONDS)
            val repeatMode = AtomicInteger(Player.REPEAT_MODE_OFF)
            instrumentation.runOnMainSync {
                controller.repeatMode = Player.REPEAT_MODE_ALL
                repeatMode.set(controller.repeatMode)
            }
            assertEquals(Player.REPEAT_MODE_ALL, repeatMode.get())

            val disabledFuture = AtomicReference<ListenableFuture<SessionResult>>()
            instrumentation.runOnMainSync {
                disabledFuture.set(
                    controller.sendCustomCommand(
                        LocalAudioSessionCommands.setAutoAdvance,
                        Bundle().apply { putBoolean(LocalAudioSessionCommands.EXTRA_ENABLED, false) }
                    )
                )
            }
            assertEquals(SessionResult.RESULT_SUCCESS, disabledFuture.get().get(10, TimeUnit.SECONDS).resultCode)
            awaitAutoAdvanceState(instrumentation, controller, expected = false)

            val enabledFuture = AtomicReference<ListenableFuture<SessionResult>>()
            instrumentation.runOnMainSync {
                enabledFuture.set(
                    controller.sendCustomCommand(
                        LocalAudioSessionCommands.setAutoAdvance,
                        Bundle().apply { putBoolean(LocalAudioSessionCommands.EXTRA_ENABLED, true) }
                    )
                )
            }
            assertEquals(SessionResult.RESULT_SUCCESS, enabledFuture.get().get(10, TimeUnit.SECONDS).resultCode)
            awaitAutoAdvanceState(instrumentation, controller, expected = true)
        } finally {
            instrumentation.runOnMainSync { MediaController.releaseFuture(future) }
        }
    }
    private fun awaitAutoAdvanceState(
        instrumentation: android.app.Instrumentation,
        controller: MediaController,
        expected: Boolean
    ) {
        val actual = AtomicBoolean(!expected)
        val deadline = SystemClock.elapsedRealtime() + 2_000L
        while (SystemClock.elapsedRealtime() < deadline && actual.get() != expected) {
            instrumentation.runOnMainSync {
                actual.set(controller.sessionExtras.getBoolean(LocalAudioSessionCommands.EXTRA_AUTO_ADVANCE_STATE))
            }
            if (actual.get() != expected) SystemClock.sleep(50L)
        }
        assertEquals(expected, actual.get())
    }
}
