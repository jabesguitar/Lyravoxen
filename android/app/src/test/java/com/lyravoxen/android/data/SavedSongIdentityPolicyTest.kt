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
