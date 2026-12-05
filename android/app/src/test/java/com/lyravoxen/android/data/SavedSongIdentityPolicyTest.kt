package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class SavedSongIdentityPolicyTest {
    @Test
    fun editingExistingLocalSongKeepsIdWhenUrlIsBlank() {
        assertEquals("local-original", SavedSongIdentityPolicy.resolve("local-original", "", 100L))
    }

    @Test
    fun editingExistingSongKeepsIdWhenYoutubeUrlChanges() {
        assertEquals("old-video-id", SavedSongIdentityPolicy.resolve("old-video-id", "new-video-id", 100L))
    }

    @Test
    fun newYoutubeSongUsesVideoId() {
        assertEquals("video-id", SavedSongIdentityPolicy.resolve(null, "video-id", 100L))
    }

    @Test
    fun newLocalSongGetsDeterministicFallbackId() {
        assertEquals("local-100", SavedSongIdentityPolicy.resolve(null, "", 100L))
    }
    @Test
    fun savedSongDraftSnapshotKeepsAllFieldsFromOriginalDraftAfterSourceChanges() {
        val captured = SavedSongDraftSnapshot(
            id = "song-a",
            title = "Título A",
            artist = "Intérprete A",
            url = "https://youtu.be/aaaaaaaaaaa",
            lyrics = "Letra A",
            updatedAt = 100L,
            audioUris = "content://audio/A",
            author = "Autor A",
            timingCuesMs = listOf(0L, 12_000L),
            leadOffsetMs = 500L,
            folder = "Pasta A"
        )
        val laterDraft = SavedSongDraftSnapshot(
            id = "song-b",
            title = "Título B",
            artist = "Intérprete B",
            url = "https://youtu.be/bbbbbbbbbbb",
            lyrics = "Letra B",
            updatedAt = 200L,
            audioUris = "content://audio/B",
            author = "Autor B",
            timingCuesMs = listOf(1_000L),
            leadOffsetMs = 1_000L,
            folder = "Pasta B"
        )

        val persisted = captured.toSavedSong()
        assertEquals("song-a", persisted.id)
        assertEquals("Título A", persisted.title)
        assertEquals("Intérprete A", persisted.artist)
        assertEquals("Autor A", persisted.author)
        assertEquals("Letra A", persisted.lyrics)
        assertEquals("Pasta A", persisted.folder)
        assertEquals("content://audio/A", persisted.audioUris)
        assertEquals(listOf(0L, 12_000L), persisted.timingCuesMs)
        assertEquals(500L, persisted.leadOffsetMs)
        assertEquals("Título B", laterDraft.title)
    }

    @Test
    fun loadingPreparedQueueSongClearsPreviousEditingIdentity() {
        assertEquals(null, SavedSongIdentityPolicy.afterPreparedNextSongLoaded())
    }

    @Test
    fun deletingCurrentlyEditedSongClearsIdentity() {
        assertEquals(null, SavedSongIdentityPolicy.afterSongDeleted("song-a", "song-a"))
    }

    @Test
    fun deletingAnotherSongKeepsCurrentEditingIdentity() {
        assertEquals("song-a", SavedSongIdentityPolicy.afterSongDeleted("song-a", "song-b"))
    }

    @Test
    fun saveCompletionAppliesToSameDraftGeneration() {
        assertEquals(true, SavedSongIdentityPolicy.shouldApplySaveCompletion(4, 4))
    }

    @Test
    fun saveCompletionDoesNotReplaceNewerDraftAfterUserSwitchesSongs() {
        assertEquals(false, SavedSongIdentityPolicy.shouldApplySaveCompletion(4, 5))
    }

}
