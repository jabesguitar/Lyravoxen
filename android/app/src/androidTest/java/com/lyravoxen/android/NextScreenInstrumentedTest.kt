package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onAllNodesWithText
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.assertIsEnabled
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextInput
import androidx.compose.ui.test.performScrollTo
import androidx.compose.ui.test.performScrollToNode
import androidx.compose.ui.test.hasTestTag
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test
import com.lyravoxen.android.data.PreparedNextSong

class NextScreenInstrumentedTest {
    @get:Rule
    val composeRule = createComposeRule()

    @Test
    fun localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands() {
        var enqueued: Triple<String, String, String>? = null
        var removedId: String? = null
        var moved: Pair<Int, Int>? = null
        var loaded: PreparedNextSong? = null
        val songs = listOf(
            PreparedNextSong("first", "Primeira", "Intérprete 1", "https://youtu.be/abcdefghijk", 1L),
            PreparedNextSong("second", "Segunda", "Intérprete 2", "https://youtu.be/lmnopqrstuv", 2L)
        )

        composeRule.setContent {
            MaterialTheme {
                NextScreen(
                    wide = false,
                    fg = Color.White,
                    surface = Color.DarkGray,
                    accent = Color.Cyan,
                    search = "https://youtu.be/zzzzzzzzzzz",
                    onSearch = {},
                    onCommand = { _, _ -> throw AssertionError("A fila local não pode depender dos comandos Windows.") },
                    preparedSongs = songs,
                    onEnqueuePreparedSong = { title, artist, url -> enqueued = Triple(title, artist, url) },
                    onRemovePreparedSong = { removedId = it },
                    onMovePreparedSong = { from, to -> moved = Pair(from, to) },
                    onLoadPreparedSong = { loaded = it }
                )
            }
        }

        composeRule.onNodeWithText("Título informado por você").performTextInput("  Louvor manual  ")
        composeRule.onNodeWithText("Intérprete (opcional)").performTextInput("Cantor informado")
        composeRule.onNodeWithTag("prepared-next-enqueue").performClick()
        composeRule.runOnIdle {
            assertEquals(Triple("  Louvor manual  ", "Cantor informado", "https://youtu.be/zzzzzzzzzzz"), enqueued)
        }

        // Primeiro traz a LazyColumn inteira para dentro da janela da Column externa.
        // Depois rola a lista interna até o controle da linha desejada.
        composeRule.onNodeWithTag("prepared-next-list")
            .performScrollTo()
            .assertIsDisplayed()
        composeRule.onNodeWithTag("prepared-next-list")
            .performScrollToNode(hasTestTag("prepared-next-move-down-0"))
        composeRule.onNodeWithTag("prepared-next-move-down-0")
            .assertIsDisplayed()
            .assertIsEnabled()
            .performClick()
        composeRule.runOnIdle { assertEquals(Pair(0, 1), moved) }

        composeRule.onNodeWithTag("prepared-next-list")
            .performScrollToNode(hasTestTag("prepared-next-load-1"))
        composeRule.onNodeWithTag("prepared-next-load-1").assertIsDisplayed().performClick()
        composeRule.runOnIdle { assertEquals(songs.last(), loaded) }

        composeRule.onNodeWithTag("prepared-next-list")
            .performScrollToNode(hasTestTag("prepared-next-remove-0"))
        composeRule.onNodeWithTag("prepared-next-remove-0").assertIsDisplayed().performClick()
        composeRule.runOnIdle { assertEquals("first", removedId) }
    }
}
