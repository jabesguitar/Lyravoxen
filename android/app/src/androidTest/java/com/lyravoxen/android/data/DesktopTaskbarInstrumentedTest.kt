package com.lyravoxen.android.data

import androidx.compose.material3.MaterialTheme
import androidx.compose.runtime.mutableStateOf
import androidx.compose.ui.test.assertDoesNotExist
import androidx.compose.ui.test.assertExists
import androidx.compose.ui.test.assertIsSelected
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithContentDescription
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performKeyInput
import androidx.compose.ui.test.performMouseInput
import androidx.compose.ui.test.rightClick
import androidx.compose.ui.test.pressKey
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test

class DesktopTaskbarInstrumentedTest {
    @get:Rule
    val compose = createComposeRule()

    @Test
    fun selectedWorkspaceIsExposedThroughAccessibleSemantics() {
        compose.setContent {
            MaterialTheme {
                DesktopRailItem(
                    glyph = "♫",
                    label = "Letras",
                    selected = true,
                    accent = androidx.compose.ui.graphics.Color.Cyan,
                    primary = androidx.compose.ui.graphics.Color.White,
                    muted = androidx.compose.ui.graphics.Color.Gray,
                    onClick = {}
                )
            }
        }
        compose.onNodeWithContentDescription("Letras").assertIsSelected()
    }

    @Test
    fun enterActivatesFocusedWorkspaceAndPointerClickRemainsFunctional() {
        var clicks = 0
        val selectedState = mutableStateOf(false)
        compose.setContent {
            MaterialTheme {
                DesktopRailItem(
                    glyph = "♫",
                    label = "Letras",
                    selected = selectedState.value,
                    accent = androidx.compose.ui.graphics.Color.Cyan,
                    primary = androidx.compose.ui.graphics.Color.White,
                    muted = androidx.compose.ui.graphics.Color.Gray,
                    onClick = { clicks++; selectedState.value = true }
                )
            }
        }

        val rail = compose.onNodeWithTag("desktop-rail-Letras")
        rail.performClick()
        compose.runOnIdle { assertEquals(1, clicks) }
        rail.performKeyInput {
            pressKey(androidx.compose.ui.input.key.Key.Tab)
        }
        compose.onNodeWithTag("desktop-rail-Letras").assertIsSelected()
        rail.performKeyInput { pressKey(androidx.compose.ui.input.key.Key.Enter) }
        compose.runOnIdle { assertEquals(2, clicks) }
    }

    @Test
    fun trailingClickLambdaRemainsSourceCompatibleWithOptionalRailCallbacks() {
        var clicks = 0
        compose.setContent {
            MaterialTheme {
                DesktopRailItem(
                    glyph = "⌂",
                    label = "Início",
                    selected = false,
                    accent = androidx.compose.ui.graphics.Color.Cyan,
                    primary = androidx.compose.ui.graphics.Color.White,
                    muted = androidx.compose.ui.graphics.Color.Gray,
                    onFocusChanged = {},
                    onContextMenu = {}
                ) {
                    clicks++
                }
            }
        }

        compose.onNodeWithTag("desktop-rail-Início").performClick()
        compose.runOnIdle { assertEquals(1, clicks) }
    }

    @Test
    fun secondaryMouseClickOpensContextMenuAndInvokesCallback() {
        var contextMenuCalls = 0
        var openCalls = 0
        compose.setContent {
            MaterialTheme {
                DesktopRailItem(
                    glyph = "♫",
                    label = "Letras",
                    selected = false,
                    accent = androidx.compose.ui.graphics.Color.Cyan,
                    primary = androidx.compose.ui.graphics.Color.White,
                    muted = androidx.compose.ui.graphics.Color.Gray,
                    onClick = { openCalls++ },
                    onContextMenu = { contextMenuCalls++ }
                )
            }
        }

        compose.onNodeWithTag("desktop-rail-Letras").performMouseInput {
            rightClick()
        }
        compose.runOnIdle {
            assertEquals(1, contextMenuCalls)
        }
        val contextAction = compose.onNodeWithText("Abrir seção: Letras")
        contextAction.assertExists()
        contextAction.performClick()
        compose.runOnIdle {
            assertEquals(1, openCalls)
        }
        contextAction.assertDoesNotExist()
    }
    
}
