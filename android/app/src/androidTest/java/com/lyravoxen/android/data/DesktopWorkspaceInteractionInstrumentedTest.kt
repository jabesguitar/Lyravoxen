package com.lyravoxen.android.data

import androidx.compose.foundation.layout.Column
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.ui.input.key.Key
import androidx.compose.ui.geometry.Offset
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
import androidx.test.core.app.ApplicationProvider
import com.lyravoxen.android.LyravoxenApplication
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.launch
import kotlinx.coroutines.withTimeout
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test

class DesktopWorkspaceInteractionInstrumentedTest {
    @After
    fun resetRepositoryAfterEachTest() { DesktopRepository.replace(DesktopUiState()) }

    @get:Rule
    val composeRule = createComposeRule()



    @Test
    fun phoneAndExternalDesktopObserversReceiveTheSameRepositoryState() {
        DesktopRepository.replace(DesktopUiState(section = "Ao vivo", audioTitle = "Faixa inicial"))
        composeRule.setContent {
            val phoneState by DesktopRepository.state.collectAsState()
            val externalState by DesktopRepository.state.collectAsState()
            MaterialTheme {
                Column {
                    Text("PHONE ${phoneState.section} · ${phoneState.bibleReference}")
                    Text("EXTERNAL ${externalState.section} · ${externalState.audioTitle}")
                }
            }
        }
        DesktopRepository.updateWorkspace(
            DesktopUiState(section = "Bíblia", bibleReference = "João 3:16", bibleText = "Texto compartilhado")
        )
        DesktopRepository.updateAudioState(title = "Louvor em reprodução", playing = true, queueCount = 3)
        composeRule.waitForIdle()
        composeRule.onNodeWithText("PHONE Bíblia · João 3:16").assertIsDisplayed()
        composeRule.onNodeWithText("EXTERNAL Bíblia · Louvor em reprodução").assertIsDisplayed()
        composeRule.runOnIdle {
            assertEquals(true, DesktopRepository.state.value.audioPlaying)
            assertEquals(3, DesktopRepository.state.value.audioQueueCount)
        }
    }

    @Test
    fun tabTraversalKeepsRailOrderAndEscapeClosesStartAndAppSurfaces() {
        composeRule.setDesktop()
        val home = composeRule.onNodeWithTag("desktop-rail-Início")
        home.performSemanticsAction(SemanticsActions.RequestFocus) { requestFocus -> requestFocus() }
        home.assertIsFocused()
        home.performKeyInput { pressKey(Key.Tab) }
        val stage = composeRule.onNodeWithTag("desktop-rail-Palco")
        stage.assertIsFocused()
        stage.performKeyInput {
            keyDown(Key.ShiftLeft)
            pressKey(Key.Tab)
            keyUp(Key.ShiftLeft)
        }
        home.assertIsFocused()
        home.performKeyInput { pressKey(Key.DirectionDown) }
        stage.assertIsFocused()

        composeRule.onNodeWithText("✦").performClick()
        val search = composeRule.onNodeWithTag("desktop-start-search")
        search.assertIsDisplayed()
        search.performSemanticsAction(SemanticsActions.RequestFocus) { requestFocus -> requestFocus() }
        search.performKeyInput { pressKey(Key.Escape) }
        composeRule.waitForIdle()
        search.assertDoesNotExist()
    }

    @Test
    fun tabTraversalMovesFromAppSearchToFocusableAppCard() {
        val app = DesktopLaunchableApp(
            packageName = "example.focus",
            activityName = "FocusActivity",
            componentName = "example.focus/FocusActivity",
            label = "Aplicativo focável"
        )
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(), onSection = {}, onBlockStep = {},
                    onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    installedApps = listOf(app), onLaunchApp = {}, showAppLauncher = true,
                    onRequestApps = {}, appIconLoader = { null }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-rail-Apps").performClick()
        val search = composeRule.onNodeWithText("Buscar aplicativo...")
        search.performSemanticsAction(SemanticsActions.RequestFocus) { requestFocus -> requestFocus() }
        search.performKeyInput { pressKey(Key.Tab) }
        composeRule.onNodeWithTag("desktop-app-${app.componentName}").assertIsFocused()
    }


    @Test
    fun mouseWheelScrollsTheInstalledAppGrid() {
        val apps = (0 until 48).map { index ->
            DesktopLaunchableApp(
                packageName = "example.scroll$index",
                activityName = "MainActivity",
                componentName = "example.scroll$index/MainActivity",
                label = if (index == 47) "ZZZ Último aplicativo" else "Aplicativo $index"
            )
        }
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(), onSection = {}, onBlockStep = {},
                    onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    installedApps = apps, onLaunchApp = {}, showAppLauncher = true,
                    onRequestApps = {}, appIconLoader = { null }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-rail-Apps").performClick()
        val grid = composeRule.onNodeWithTag("desktop-app-grid")
        val lastApp = composeRule.onNodeWithTag("desktop-app-${apps.last().componentName}")
        // A single 40px wheel event cannot traverse a 48-item grid. Send enough
        // realistic wheel input to reach the final row, then try the opposite direction
        // only if the platform reports the sign convention in reverse.
        grid.performMouseInput {
            moveTo(Offset(50f, 50f))
            // 48 apps span more than twelve wheel steps on the compact emulator viewport.
            // Keep scrolling in the confirmed forward direction instead of reversing progress.
            repeat(32) { scroll(delta = 120f) }
        }
        composeRule.waitForIdle()
        lastApp.assertIsDisplayed()
    }


    @Test
    fun escapeClosesAppDrawerAndKeepsDesktopRailAvailable() {
        val app = DesktopLaunchableApp(
            packageName = "example.escape",
            activityName = "MainActivity",
            componentName = "example.escape/MainActivity",
            label = "App para fechar"
        )
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(), onSection = {}, onBlockStep = {},
                    onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    installedApps = listOf(app), onLaunchApp = {}, showAppLauncher = true,
                    onRequestApps = {}, appIconLoader = { null }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-rail-Apps").performClick()
        val search = composeRule.onNodeWithText("Buscar aplicativo...")
        search.assertIsDisplayed()
        search.performSemanticsAction(SemanticsActions.RequestFocus) { requestFocus -> requestFocus() }
        search.performKeyInput { pressKey(Key.Escape) }
        composeRule.waitForIdle()
        search.assertDoesNotExist()
        composeRule.onNodeWithTag("desktop-rail-Apps").assertIsDisplayed()
    }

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

    @Test
    fun requestsWorkspaceDispatchesExistingRequestCommands() {
        val request = DesktopRequestItem("request-1", "Canção solicitada", "https://youtu.be/example", 1L)
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(section = "Pedidos", requests = listOf(request)),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-request-prepare-request-1").performClick()
        composeRule.onNodeWithTag("desktop-request-queue-request-1").performClick()
        composeRule.onNodeWithTag("desktop-request-open-request-1").performClick()
        composeRule.onNodeWithTag("desktop-request-save-request-1").performClick()
        composeRule.runOnIdle {
            assertEquals(listOf(
                ExternalDesktopCommand.PrepareRequestAsNext("request-1"),
                ExternalDesktopCommand.AddRequestToQueue("request-1"),
                ExternalDesktopCommand.OpenRequest("request-1"),
                ExternalDesktopCommand.SaveRequestOffline("request-1")
            ), dispatched)
        }
    }

    @Test
    fun offlineSaveCommandIsDeliveredToTheProcessConsumerAndAcknowledged() = runBlocking {
        val application = ApplicationProvider.getApplicationContext<LyravoxenApplication>()
        val graph = application.graph
        graph.desktopCommandReadiness.markRequestsReady()
        graph.desktopCommandCoordinator.start()
        val command = ExternalDesktopCommand.SaveRequestOffline("request-1")

        assertEquals(true, ExternalDesktopActionBus.dispatch(command))
        val pending = withTimeout(2_000L) {
            graph.desktopCommandCoordinator.pendingCommands.first { it.command == command }
        }

        assertEquals(command, pending.command)
        assertEquals(true, pending.respond(null))
    }

    @Test
    fun offlineWorkspaceDispatchesPlaybackRemovalAndRefreshCommands() {
        val copy = DesktopOfflineItem("offline-1", "Cópia local", "/private/offline.mp3", 4096L, 999999L, 14, true)
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(section = "Biblioteca Offline", offlineCopies = listOf(copy)),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-offline-play-offline-1").performClick()
        composeRule.onNodeWithTag("desktop-offline-remove-offline-1").performClick()
        composeRule.onNodeWithText("Atualizar").performClick()
        composeRule.runOnIdle {
            assertEquals(listOf(
                ExternalDesktopCommand.PlayOfflineCopy("offline-1"),
                ExternalDesktopCommand.RemoveOfflineCopy("offline-1"),
                ExternalDesktopCommand.RefreshOfflineLibrary
            ), dispatched)
        }
    }

    @Test
    fun liveWorkspaceDispatchesTypedRemoteCommandsAndShowsRemoteProjection() {
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(
                        section = "Ao vivo",
                        remoteStatus = "Conectado",
                        remoteLiveTitle = "Louvor remoto",
                        remoteLiveState = "tocando",
                        remoteProjectionLine = "Linha projetada no computador"
                    ),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-remote-live-projection").assertIsDisplayed()
        composeRule.onNodeWithText("Linha projetada no computador").assertIsDisplayed()
        composeRule.onNodeWithTag("desktop-remote-live-refresh").performClick()
        composeRule.onNodeWithTag("desktop-remote-live-toggle").performClick()
        composeRule.onNodeWithTag("desktop-remote-live-previous").performClick()
        composeRule.onNodeWithTag("desktop-remote-live-next").performClick()
        composeRule.onNodeWithTag("desktop-remote-live-clear").performClick()
        composeRule.onNodeWithTag("desktop-remote-live-end").performClick()
        composeRule.runOnIdle {
            assertEquals(
                listOf(
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.RefreshState),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleLive),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.PreviousLivePhrase),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.NextLivePhrase),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ClearLiveProjection),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.EndLive)
                ),
                dispatched
            )
        }
    }

    @Test
    fun nextWorkspaceUsesRefreshedRemoteVideoWhenLocalSearchIsEmpty() {
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(
                        section = "Próxima",
                        remoteNextTitle = "Próxima música no PC",
                        remoteNextVideoId = "abc123def45",
                        remoteNextPreview = listOf("Primeira frase", "Segunda frase")
                    ),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-remote-next-prepare").performClick()
        composeRule.onNodeWithTag("desktop-remote-next-replace").performClick()
        composeRule.onNodeWithTag("desktop-remote-next-play").performClick()
        composeRule.onNodeWithTag("desktop-remote-next-queue").performClick()
        composeRule.onNodeWithTag("desktop-remote-next-auto").performClick()
        composeRule.onNodeWithTag("desktop-remote-seek-forward").performClick()
        composeRule.onNodeWithTag("desktop-remote-volume-up").performClick()
        composeRule.runOnIdle {
            assertEquals(
                listOf(
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.PrepareNext("https://youtu.be/abc123def45")),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ReplacePreparedNext("https://youtu.be/abc123def45")),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.PlayNext),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.AddNextToQueue("https://youtu.be/abc123def45")),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ToggleAutomaticAdvance),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.SeekForward),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.VolumeUp)
                ),
                dispatched
            )
        }
    }

    @Test
    fun bibleWorkspaceDispatchesTypedProjectionAndClearCommands() {
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(section = "Bíblia", bibleReference = "João 3", bibleText = "1. Texto"),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-remote-bible-project").performClick()
        composeRule.onNodeWithTag("desktop-remote-bible-clear").performClick()
        composeRule.runOnIdle {
            assertEquals(
                listOf(
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ProjectBibleReference("João 3")),
                    ExternalDesktopCommand.RemoteControl(RemoteControlAction.ClearBibleProjection)
                ),
                dispatched
            )
        }
    }

    @Test
    fun bibleWorkspaceDispatchesBookVersionAndChapterCommands() {
        val book = DesktopBibleBook("João", "joao", 21)
        val versions = listOf(
            DesktopBibleVersion("alm1911", "Almeida 1911"),
            DesktopBibleVersion("bpm", "Bíblia Portuguesa Mundial")
        )
        val dispatched = mutableListOf<ExternalDesktopCommand>()
        composeRule.setContent {
            MaterialTheme {
                DesktopWorkspace(
                    snapshot = DesktopSnapshot(
                        section = "Bíblia",
                        bibleReference = "João 2",
                        bibleVersion = "alm1911",
                        bibleBooks = listOf(book),
                        bibleBookIndex = 0,
                        bibleChapterNumber = 2,
                        bibleStatus = "Texto carregado",
                        bibleVersions = versions,
                        bibleText = "1. No princípio\n2. O verbo"
                    ),
                    onSection = {}, onBlockStep = {}, onAudioToggle = {}, onAudioPrevious = {}, onAudioNext = {},
                    onDesktopAction = { dispatched += it }
                )
            }
        }
        composeRule.onNodeWithTag("desktop-bible-load-books").performClick()
        composeRule.onNodeWithTag("desktop-bible-version-selector").performClick()
        composeRule.onNodeWithTag("desktop-bible-version-bpm").performClick()
        composeRule.onNodeWithTag("desktop-bible-book-selector").performClick()
        composeRule.onNodeWithTag("desktop-bible-book-joao").performClick()
        composeRule.onNodeWithTag("desktop-bible-next-chapter").performClick()
        composeRule.runOnIdle {
            assertEquals(
                listOf(
                    ExternalDesktopCommand.LoadBibleBooks,
                    ExternalDesktopCommand.SelectBibleVersion("bpm"),
                    ExternalDesktopCommand.LoadBibleChapter("joao", 1),
                    ExternalDesktopCommand.LoadBibleChapter("joao", 3)
                ),
                dispatched
            )
        }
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
