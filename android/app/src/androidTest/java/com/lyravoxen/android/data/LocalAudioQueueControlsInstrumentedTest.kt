package com.lyravoxen.android.data

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.performClick
import androidx.media3.common.Player
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.LocalAudioQueueControls
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LocalAudioQueueControlsInstrumentedTest {
    @get:Rule
    val composeRule = createComposeRule()

    @Test
    fun queueButtonsDispatchAddRemoveReorderRepeatAndPlaybackActions() {
        val removed = mutableListOf<Int>()
        val moved = mutableListOf<Pair<Int, Int>>()
        var addCount = 0
        var previousCount = 0
        var playPauseCount = 0
        var nextCount = 0
        var repeatCount = 0
        var autoAdvanceCount = 0

        composeRule.setContent {
            MaterialTheme {
                LocalAudioQueueControls(
                    fg = androidx.compose.ui.graphics.Color.Black,
                    accent = androidx.compose.ui.graphics.Color.Blue,
                    queueItems = listOf("Faixa A", "Faixa B"),
                    audioQueueCount = 2,
                    audioPlaying = false,
                    audioRepeatMode = Player.REPEAT_MODE_OFF,
                    audioAutoAdvance = true,
                    audioPlaybackStatus = "",
                    onPickAudio = {},
                    onAddAudio = { addCount++ },
                    onPreviousAudio = { previousCount++ },
                    onToggleAudio = { playPauseCount++ },
                    onNextAudio = { nextCount++ },
                    onCycleRepeatMode = { repeatCount++ },
                    onToggleAudioAutoAdvance = { autoAdvanceCount++ },
                    onRemoveAudio = { removed += it },
                    onMoveAudio = { from, to -> moved.add(from to to) }
                )
            }
        }

        composeRule.onNodeWithTag("audio-queue-add").assertIsDisplayed().performClick()
        composeRule.onNodeWithTag("audio-previous").performClick()
        composeRule.onNodeWithTag("audio-play-pause").performClick()
        composeRule.onNodeWithTag("audio-next").performClick()
        composeRule.onNodeWithTag("audio-repeat-mode").performClick()
        composeRule.onNodeWithTag("audio-auto-advance").performClick()
        composeRule.onNodeWithTag("audio-queue-toggle").performClick()
        composeRule.onNodeWithTag("audio-queue-down-0").performClick()
        composeRule.onNodeWithTag("audio-queue-remove-1").performClick()

        composeRule.runOnIdle {
            assertEquals(1, addCount)
            assertEquals(1, previousCount)
            assertEquals(1, playPauseCount)
            assertEquals(1, nextCount)
            assertEquals(1, repeatCount)
            assertEquals(1, autoAdvanceCount)
            assertEquals(listOf(0 to 1), moved)
            assertEquals(listOf(1), removed)
        }
    }
}
