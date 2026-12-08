package com.lyravoxen.android.data

import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class AiPreparationCoordinatorCacheTest {
    private fun request(force: Boolean = false) = AiPreparationRequest(
        videoId = "cache-video",
        mode = AiPreparationMode.Hybrid,
        priority = AiPreparationPriority.CurrentPlayback,
        recordingFingerprint = "audio-hash",
        lyricsRevision = "lyrics-r1",
        sourceKey = "local-file",
        force = force
    )

    private class MemoryCache(
        var cached: AiPreparationOutcome? = null
    ) : AiPreparationOutcomeCache {
        var reads = 0
        var writes = 0
        var lastSource: String? = null

        override suspend fun read(request: AiPreparationRequest): AiPreparationOutcome? {
            reads++
            return cached
        }

        override suspend fun write(
            request: AiPreparationRequest,
            outcome: AiPreparationOutcome,
            source: String
        ) {
            writes++
            lastSource = source
            cached = outcome
        }
    }

    @Test
    fun validCachedOutcomeSkipsPipelineAndIsReturned() = runBlocking {
        val cached = AiPreparationOutcome(
            stage = AiPreparationStage.Ready,
            wordCues = emptyList(),
            profileKey = "cached-profile"
        )
        val cache = MemoryCache(cached)
        var pipelineCalls = 0
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                pipelineCalls++
                return AiPreparationOutcome(AiPreparationStage.Failed)
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1, cache)
        val handle = coordinator.submit(request())
        try {
            assertEquals(cached, handle.await())
            assertEquals(1, cache.reads)
            assertEquals(0, cache.writes)
            assertEquals(0, pipelineCalls)
            assertTrue(coordinator.activeJobCount() >= 0)
        } finally {
            handle.close()
            coordinator.close()
        }
    }

    @Test
    fun forceRefreshBypassesCacheAndWritesOnlyPositiveOutcome() = runBlocking {
        val cache = MemoryCache(AiPreparationOutcome(AiPreparationStage.Ready, profileKey = "old"))
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ) = AiPreparationOutcome(AiPreparationStage.NeedsReview, profileKey = "fresh")
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1, cache)
        val handle = coordinator.submit(request(force = true))
        try {
            assertEquals("fresh", handle.await().profileKey)
            assertEquals(0, cache.reads)
            assertEquals(1, cache.writes)
            assertEquals("hybrid-lookup", cache.lastSource)
        } finally {
            handle.close()
            coordinator.close()
        }
    }

    @Test
    fun failedPipelineOutcomeIsNotCached() = runBlocking {
        val cache = MemoryCache()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ) = AiPreparationOutcome(AiPreparationStage.Failed, message = "not found")
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1, cache)
        val handle = coordinator.submit(request())
        try {
            assertEquals(AiPreparationStage.Failed, handle.await().stage)
            assertEquals(1, cache.reads)
            assertEquals(0, cache.writes)
        } finally {
            handle.close()
            coordinator.close()
        }
    }
}
