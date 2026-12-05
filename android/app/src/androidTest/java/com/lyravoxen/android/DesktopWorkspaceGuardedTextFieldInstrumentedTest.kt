package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.getValue
import androidx.compose.runtime.setValue
import androidx.compose.ui.test.assertIsFocused
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextInput
import com.lyravoxen.android.data.DesktopWorkspaceTextField
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test

class DesktopWorkspaceGuardedTextFieldInstrumentedTest {
    @get:Rule
    val composeRule = createComposeRule()

    @Test
    fun activeFocusedFieldPreservesUnicodeAndWhitespaceExactly() {
        var value by mutableStateOf("")
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspaceGuardedTextField(
                    value = value,
                    onValueChange = { value = it },
                    field = DesktopWorkspaceTextField.SONG_TITLE,
                    workspaceActive = true,
                    label = "Título",
                    testTag = "guarded-title",
                    singleLine = true
                )
            }
        }

        val field = composeRule.onNodeWithTag("guarded-title")
        field.performClick()
        field.performTextInput("  Música Á 🎵  ")
        composeRule.waitForIdle()
        field.assertIsFocused()
        composeRule.runOnIdle { assertEquals("  Música Á 🎵  ", value) }
    }

    @Test
    fun inactiveWorkspaceRejectsTextEvenWhenFieldReceivesFocus() {
        var value by mutableStateOf("")
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspaceGuardedTextField(
                    value = value,
                    onValueChange = { value = it },
                    field = DesktopWorkspaceTextField.SONG_TITLE,
                    workspaceActive = false,
                    label = "Título",
                    testTag = "inactive-title",
                    singleLine = true
                )
            }
        }

        val field = composeRule.onNodeWithTag("inactive-title")
        field.performClick()
        field.performTextInput("não deve entrar")
        composeRule.waitForIdle()
        field.assertIsFocused()
        composeRule.runOnIdle { assertEquals("", value) }
    }

    @Test
    fun fieldSpecificLengthLimitRejectsOverlongLibraryFolder() {
        var value by mutableStateOf("")
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspaceGuardedTextField(
                    value = value,
                    onValueChange = { value = it },
                    field = DesktopWorkspaceTextField.LIBRARY_FOLDER,
                    workspaceActive = true,
                    label = "Pasta / playlist",
                    testTag = "guarded-folder",
                    singleLine = true
                )
            }
        }

        val field = composeRule.onNodeWithTag("guarded-folder")
        field.performClick()
        field.performTextInput("x".repeat(DesktopWorkspaceTextField.LIBRARY_FOLDER.maxCharacters + 1))
        composeRule.waitForIdle()
        field.assertIsFocused()
        composeRule.runOnIdle { assertEquals("", value) }
    }
}
