package com.lyravoxen.android.data

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.input.key.Key
import androidx.compose.ui.semantics.SemanticsActions
import androidx.compose.ui.test.MouseButton
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.assertIsFocused
import androidx.compose.ui.test.click
import androidx.compose.ui.test.junit4.ComposeContentTestRule
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performKeyInput
import androidx.compose.ui.test.performMouseInput
import androidx.compose.ui.test.performTextInput
import androidx.compose.ui.test.performSemanticsAction
import androidx.compose.ui.test.pressKey
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test

class DesktopWorkspaceInteractionInstrumentedTest {
    @get:Rule
    val composeRule = createComposeRule()

    @Test
    fun railItemSupportsKeyboardFocusAndEnterActivation() {
        var selectedSection = ""
        composeRule.setDesktop { selectedSection = it }

        val lyrics = composeRule.onNodeWithTag("desktop-rail-Letras")
        lyrics.assertIsDisplayed()
        lyrics.performSemanticsAction(SemanticsActions.RequestFocus) { requestFocus -> requestFocus() }
        lyrics.assertIsFocused()
        lyrics.performKeyInput { pressKey(Key.Enter) }

        composeRule.runOnIdle { assertEquals("Letras", selectedSection) }
    }

    @Test
    fun startSearchFiltersSectionsAndLaunchesMatchingInstalledApp() {
        val app = DesktopLaunchableApp(
            packageName = "example.music",
            activityName = "MusicActivity",
            componentName = "example.music/MusicActivity",
            label = "Music Player"
        )
        var selectedSection = ""
        var launchedPackage = ""
        var requestedApps = 0
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(),
                    onSection = { selectedSection = it },
                    onBlockStep = {},
                    onAudioToggle = {},
                    onAudioPrevious = {},
                    onAudioNext = {},
                    installedApps = listOf(app),
                    onLaunchApp = { launchedPackage = it.packageName },
                    showAppLauncher = true,
                    onRequestApps = { requestedApps++ }
                )
            }
        }
        composeRule.onNodeWithText("✦").performClick()
        composeRule.runOnIdle { assertEquals(1, requestedApps) }
        composeRule.onNodeWithTag("desktop-start-search").performTextInput("Bíblia")
        composeRule.onNodeWithTag("desktop-start-section-Bíblia").performClick()
        composeRule.runOnIdle { assertEquals("Bíblia", selectedSection) }

        composeRule.onNodeWithText("✦").performClick()
        composeRule.onNodeWithTag("desktop-start-search").performTextInput("Music")
        composeRule.onNodeWithTag("desktop-start-app-${app.componentName}").performClick()
        composeRule.runOnIdle {
            assertEquals("example.music", launchedPackage)
            assert(requestedApps > 0)
        }
    }

    @Test
    fun railItemOpensContextMenuOnSecondaryPointerClick() {
        composeRule.setDesktop()
        composeRule.onNodeWithTag("desktop-rail-Letras").performMouseInput {
            click(button = MouseButton.Secondary)
        }
        composeRule.onNodeWithText("Abrir seção: Letras").assertIsDisplayed()
    }

    @Test
    fun appLauncherItemExposesStableTargetAndContextAction() {
        val app = DesktopLaunchableApp(
            packageName = "example.test",
            activityName = "ExampleActivity",
            componentName = "example.test/ExampleActivity",
            label = "Aplicativo de teste"
        )
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(),
                    onSection = {},
                    onBlockStep = {},
                    onAudioToggle = {},
                    onAudioPrevious = {},
                    onAudioNext = {},
                    installedApps = listOf(app),
                    onLaunchApp = {},
                    showAppLauncher = true,
                    onRequestApps = {},
                    appIconLoader = { null }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-rail-Apps").performClick()
        val appNode = composeRule.onNodeWithTag("desktop-app-${app.componentName}")
        appNode.assertIsDisplayed()
        appNode.performMouseInput { click(button = MouseButton.Secondary) }
        composeRule.onNodeWithText("Abrir aplicativo").assertIsDisplayed()
    }

    private fun ComposeContentTestRule.setDesktop(onSection: (String) -> Unit = {}) {
        setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(),
                    onSection = onSection,
                    onBlockStep = {},
                    onAudioToggle = {},
                    onAudioPrevious = {},
                    onAudioNext = {}
                )
            }
        }
    }
}
