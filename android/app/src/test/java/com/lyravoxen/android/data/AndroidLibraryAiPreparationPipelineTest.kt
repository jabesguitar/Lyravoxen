package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class AndroidLibraryAiPreparationPipelineTest {
    private fun request(mode: AiPreparationMode = AiPreparationMode.Hybrid) = AiPreparationRequest(
        videoId = "abcdefghijk",
        mode = mode,
        priority = AiPreparationPriority.CurrentPlayback,
        recordingFingerprint = "audio-hash",
        lyricsRevision = "lyrics-hash",
        sourceKey = "youtube"
    )

    private fun song(
        id: String = "saved-song",
        url: String = "https://www.youtube.com/watch?v=abcdefghijk",
        lyrics: String = "Glória eterna"
    ) = SavedSong(
        id = id,
        title = "Glória",
        artist = "Coral",
        url = url,
        lyrics = lyrics,
        updatedAt = 100L
    )

    private fun exactProfile() = AiPreparationProfileMatch(
        profileKey = "profile-exact",
        recordingFingerprint = "audio-hash",
        lyricsRevision = "lyrics-hash",
        wordCues = listOf(
            WordCue(1.0, 1.4, "Glória", 1.0, -0.12, "chorus", "chorus-2", "lead")
        ),
        validated = true
    )

    @Test
    fun youtubeIdParserSupportsWatchShortEmbedAndRejectsForeignHosts() {
        assertEquals("abcdefghijk", SavedSongLookupPolicy.extractVideoId(
            "https://www.youtube.com/watch?v=abcdefghijk"
        ))
        assertEquals("abcdefghijk", SavedSongLookupPolicy.extractVideoId(
            "https://youtu.be/abcdefghijk?t=20"
        ))
        assertEquals("abcdefghijk", SavedSongLookupPolicy.extractVideoId(
            "https://youtube.com/embed/abcdefghijk"
        ))
        assertEquals("abcdefghijk", SavedSongLookupPolicy.extractVideoId(
            "https://m.youtube.com/shorts/abcdefghijk"
        ))
        assertNull(SavedSongLookupPolicy.extractVideoId("https://evil.example/watch?v=abcdefghijk"))
        assertNull(SavedSongLookupPolicy.extractVideoId("https://youtu.be/short"))
    }

    @Test
    fun duplicateLocalLibraryMatchesFailClosedInsteadOfChoosingArbitrarily() {
        val first = song(id = "one")
        val second = song(id = "two")
        assertNull(SavedSongLookupPolicy.findByVideoId(listOf(first, second), "abcdefghijk"))
        assertEquals(first, SavedSongLookupPolicy.findByVideoId(listOf(first), "abcdefghijk"))
    }

    @Test
    fun offlineReturnsLocalLyricsAsNeedsReviewWhenNoExactValidatedProfileExists() {
        var onlineCalls = 0
        val pipeline = AndroidLibraryAiPreparationPipeline(
            loadLibrary = { listOf(song()) },
            loadPreparedQueue = { emptyList() },
            findLocalProfile = { null },
            findOnlineLyrics = { onlineCalls++; null }
        )
        val stages = mutableListOf<AiPreparationStage>()
        val result = kotlinx.coroutines.runBlocking {
            pipeline.execute(request(AiPreparationMode.Offline), AiPreparationModePolicy.plan(AiPreparationMode.Offline)) {
                    stage, _ -> stages += stage
            }
        }

        assertEquals(AiPreparationStage.NeedsReview, result.stage)
        assertEquals("Glória eterna", result.lyricsText)
        assertEquals("local-library", result.source)
        assertEquals(0, onlineCalls)
        assertTrue(stages.contains(AiPreparationStage.LookingUpProfile))
    }

    @Test
    fun exactValidatedProfileRequiresMatchingAudioAndLyricsRevision() {
        val pipeline = AndroidLibraryAiPreparationPipeline(
            loadLibrary = { listOf(song()) },
            loadPreparedQueue = { emptyList() },
            findLocalProfile = { exactProfile() },
            findOnlineLyrics = { null }
        )
        val result = kotlinx.coroutines.runBlocking {
            pipeline.execute(request(), AiPreparationModePolicy.plan(AiPreparationMode.Hybrid)) { _, _ -> }
        }

        assertEquals(AiPreparationStage.Ready, result.stage)
        assertEquals("profile-exact", result.profileKey)
        assertEquals(1, result.wordCues.size)
        assertEquals("local-library", result.source)
    }

    @Test
    fun onlineModeSkipsLocalLyricsButStillChecksLocalProfileAndUsesQueueMetadata() {
        val calls = mutableListOf<String>()
        val pipeline = AndroidLibraryAiPreparationPipeline(
            loadLibrary = { calls += "library"; listOf(song()) },
            loadPreparedQueue = {
                calls += "queue"
                listOf(PreparedNextSong("queue-id", "Fila título", "Fila artista",
                    "https://youtu.be/abcdefghijk", 100L))
            },
            findLocalProfile = { calls += "profile"; null },
            findOnlineLyrics = {
                calls += "online"
                AiPreparationOutcome(AiPreparationStage.Ready, lyricsText = "Texto online")
            }
        )
        val result = kotlinx.coroutines.runBlocking {
            pipeline.execute(request(AiPreparationMode.Online), AiPreparationModePolicy.plan(AiPreparationMode.Online)) {
                _, _ -> Unit
            }
        }

        assertEquals(listOf("profile", "queue", "online"), calls)
        assertEquals(AiPreparationStage.Ready, result.stage)
        assertEquals("Texto online", result.lyricsText)
        assertEquals("Fila título", result.title)
        assertEquals("Fila artista", result.artist)
    }

    @Test
    fun hybridUsesLocalLibraryBeforeOnlineProvider() {
        val calls = mutableListOf<String>()
        val pipeline = AndroidLibraryAiPreparationPipeline(
            loadLibrary = { calls += "library"; listOf(song()) },
            loadPreparedQueue = { calls += "queue"; emptyList() },
            findLocalProfile = { calls += "profile"; null },
            findOnlineLyrics = { calls += "online"; null }
        )
        val result = kotlinx.coroutines.runBlocking {
            pipeline.execute(request(AiPreparationMode.Hybrid), AiPreparationModePolicy.plan(AiPreparationMode.Hybrid)) {
                _, _ -> Unit
            }
        }

        assertEquals(listOf("library", "profile"), calls)
        assertEquals(AiPreparationStage.NeedsReview, result.stage)
        assertEquals("local-library", result.source)
    }

    @Test
    fun offlineMissNeverReadsNextQueueAsLyricsOrCallsNetwork() {
        val calls = mutableListOf<String>()
        val pipeline = AndroidLibraryAiPreparationPipeline(
            loadLibrary = { calls += "library"; emptyList() },
            loadPreparedQueue = { calls += "queue"; emptyList() },
            findLocalProfile = { calls += "profile"; null },
            findOnlineLyrics = { calls += "online"; null }
        )
        val result = kotlinx.coroutines.runBlocking {
            pipeline.execute(request(AiPreparationMode.Offline), AiPreparationModePolicy.plan(AiPreparationMode.Offline)) {
                _, _ -> Unit
            }
        }

        assertEquals(listOf("library", "profile", "queue"), calls)
        assertEquals(AiPreparationStage.NeedsReview, result.stage)
        assertEquals("offline-miss", result.source)
    }
}
