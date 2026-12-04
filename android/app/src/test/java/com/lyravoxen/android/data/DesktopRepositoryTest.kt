package com.lyravoxen.android.data

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertSame
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopRepositoryTest {
    @After
    fun resetRepositoryAfterEachTest() { DesktopRepository.replace(DesktopUiState()) }

    @Test
    fun workspacePatchPreservesMediaSessionOwnedAudioFields() {
        DesktopRepository.replace(DesktopUiState(audioTitle = "Canção", audioPlaying = true, audioQueueCount = 3))
        DesktopRepository.updateWorkspace(DesktopUiState(section = "Bíblia", title = "Estudo", lyrics = "Texto"))
        val state = DesktopRepository.state.value
        assertEquals("Bíblia", state.section)
        assertEquals("Estudo", state.title)
        assertEquals("Canção", state.audioTitle)
        assertEquals(true, state.audioPlaying)
        assertEquals(3, state.audioQueueCount)
        DesktopRepository.replace(DesktopUiState())
    }

    @Test
    fun audioPatchPreservesWorkspaceAndRequestDomains() {
        DesktopRepository.replace(
            DesktopUiState(section = "Pedidos", title = "Canção", requests = listOf(DesktopRequestItem("r1", "Pedido", "https://example.org", 1L)))
        )
        DesktopRepository.updateAudioState(title = "Ao vivo", playing = true, queueCount = 7)
        val state = DesktopRepository.state.value
        assertEquals("Pedidos", state.section)
        assertEquals("Canção", state.title)
        assertEquals("r1", state.requests.single().id)
        assertEquals("Ao vivo", state.audioTitle)
        assertEquals(true, state.audioPlaying)
        assertEquals(7, state.audioQueueCount)
        DesktopRepository.replace(DesktopUiState())
    }

    @Test
    fun workspaceCollectionsAreCopiedBeforePublishing() {
        val blocks = mutableListOf("Verso")
        val requests = mutableListOf(DesktopRequestItem("r1", "Pedido", "https://example.org", 1L))
        DesktopRepository.updateWorkspace(DesktopUiState(blocks = blocks, requests = requests))
        blocks += "Refrão"
        requests.clear()
        val state = DesktopRepository.state.value
        assertEquals(listOf("Verso"), state.blocks)
        assertEquals(1, state.requests.size)
        DesktopRepository.replace(DesktopUiState())
    }

    @Test
    fun reducerAndWorkspacePatchesShareTheSameStateFlow() {
        DesktopRepository.replace(DesktopUiState(blocks = listOf("Verso", "Refrão"), currentBlock = 0, lyrics = "Verso"))
        DesktopRepository.reduce(ExternalDesktopAction.StepLyricsBlock(1))
        assertEquals(1, DesktopRepository.state.value.currentBlock)
        assertEquals("Refrão", DesktopRepository.state.value.lyrics)
        DesktopRepository.reduce(ExternalDesktopAction.SelectWorkspace("Bíblia"))
        assertEquals("Bíblia", DesktopRepository.state.value.section)
        DesktopRepository.replace(DesktopUiState())
    }

    @Test
    fun sessionFacadeAndDesktopRepositoryExposeTheSameStateFlow() {
        assertSame(DesktopRepository.state, ExternalDesktopSessionStore.snapshot)
    }

    @Test
    fun bibleCatalogDoesNotInventASelectedBookWhenIndexIsUnset() {
        DesktopRepository.updateWorkspace(
            DesktopUiState(
                bibleBooks = listOf(DesktopBibleBook("João", "joao", 21)),
                bibleBookIndex = -1
            )
        )
        assertEquals(-1, DesktopRepository.state.value.bibleBookIndex)
    }

    @Test
    fun bibleCatalogCollectionsAreCopiedBeforePublishing() {
        val books = mutableListOf(DesktopBibleBook("João", "joao", 21))
        val versions = mutableListOf(DesktopBibleVersion("alm1911", "Almeida 1911"))
        DesktopRepository.updateWorkspace(
            DesktopUiState(bibleBooks = books, bibleVersions = versions, bibleBookIndex = 0, bibleChapterNumber = 3)
        )
        books.clear()
        versions.clear()
        val state = DesktopRepository.state.value
        assertEquals(listOf(DesktopBibleBook("João", "joao", 21)), state.bibleBooks)
        assertEquals(listOf(DesktopBibleVersion("alm1911", "Almeida 1911")), state.bibleVersions)
        assertEquals(0, state.bibleBookIndex)
        assertEquals(3, state.bibleChapterNumber)
    }

    @Test
    fun concurrentWorkspaceAndAudioPatchesDoNotOverwriteEachOther() = runBlocking {
        DesktopRepository.replace(DesktopUiState())
        coroutineScope {
            repeat(100) { index ->
                launch(Dispatchers.Default) {
                    DesktopRepository.updateWorkspace(DesktopUiState(title = "Workspace-$index"))
                }
                launch(Dispatchers.Default) {
                    DesktopRepository.updateAudioState(title = "Audio-$index", playing = true, queueCount = index)
                }
            }
        }
        val state = DesktopRepository.state.value
        assertTrue(state.title.startsWith("Workspace-"))
        assertTrue(state.audioTitle.startsWith("Audio-"))
        assertEquals(true, state.audioPlaying)
        DesktopRepository.replace(DesktopUiState())
    }
}
