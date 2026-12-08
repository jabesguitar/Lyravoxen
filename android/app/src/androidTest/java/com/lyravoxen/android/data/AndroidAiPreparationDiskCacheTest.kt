package com.lyravoxen.android.data

import android.content.Context
import android.content.ContextWrapper
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import java.io.File
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertNotNull
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidAiPreparationDiskCacheTest {
    private fun isolatedContext(): Pair<Context, File> {
        val target = InstrumentationRegistry.getInstrumentation().targetContext
        val root = File(target.cacheDir, "ai-cache-test-${System.nanoTime()}")
        check(root.mkdirs())
        val isolated = object : ContextWrapper(target) {
            override fun getApplicationContext(): Context = this
            override fun getFilesDir(): File = root
        }
        return isolated to root
    }

    private fun request(
        mode: AiPreparationMode = AiPreparationMode.Hybrid,
        revision: String = "lyrics-r1"
    ) = AiPreparationRequest(
        videoId = "VideoABC",
        mode = mode,
        priority = AiPreparationPriority.CurrentPlayback,
        recordingFingerprint = "audio-sha256",
        lyricsRevision = revision,
        sourceKey = "youtube"
    )

    private fun ready() = AiPreparationOutcome(
        stage = AiPreparationStage.Ready,
        wordCues = listOf(
            WordCue(
                startSeconds = 1.0,
                endSeconds = 1.4,
                text = "Glória",
                confidence = 1.0,
                alignmentScore = -0.12,
                sectionId = "chorus",
                occurrenceId = "chorus-2",
                layer = "lead"
            )
        ),
        profileKey = "profile-123",
        message = "Validated local result.",
        lyricsText = "Glória eterna",
        title = "Glória",
        artist = "Coral",
        source = "local-library"
    )

    @Test
    fun roundTripsWordCuesAndKeepsModeAndRevisionIsolated() = runBlocking {
        val (context, root) = isolatedContext()
        try {
            val cache = AndroidAiPreparationDiskCache(context, "engine-3")
            cache.write(request(), ready(), "hybrid-lookup")

            val loaded = cache.read(request())
            assertNotNull(loaded)
            assertEquals(AiPreparationStage.Ready, loaded!!.stage)
            assertEquals(ready().wordCues, loaded.wordCues)
            assertEquals("profile-123", loaded.profileKey)
            assertEquals("Glória eterna", loaded.lyricsText)
            assertEquals("Glória", loaded.title)
            assertEquals("Coral", loaded.artist)
            assertEquals("local-library", loaded.source)
            assertNull(cache.read(request(mode = AiPreparationMode.Offline)))
            assertNull(cache.read(request(revision = "lyrics-r2")))
            assertNull(AndroidAiPreparationDiskCache(context, "engine-4").read(request()))
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun expiredAndNonPositiveResultsAreNeverReturnedFromCache() = runBlocking {
        val (context, root) = isolatedContext()
        try {
            var now = 10_000L
            val cache = AndroidAiPreparationDiskCache(
                context = context,
                engineVersion = "engine-3",
                ttlMillis = 500L,
                clock = { now }
            )
            cache.write(request(), ready(), "local-library")
            assertNotNull(cache.read(request()))
            now += 501L
            assertNull(cache.read(request()))

            cache.write(
                request(revision = "failed-revision"),
                AiPreparationOutcome(stage = AiPreparationStage.Failed, message = "no match"),
                "online-catalog"
            )
            assertNull(cache.read(request(revision = "failed-revision")))
        } finally {
            root.deleteRecursively()
        }
    }
}
