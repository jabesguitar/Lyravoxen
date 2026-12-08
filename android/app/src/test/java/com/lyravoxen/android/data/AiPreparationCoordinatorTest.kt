package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.SupervisorJob
import kotlinx.coroutines.async
import kotlinx.coroutines.cancel
import kotlinx.coroutines.runBlocking
import kotlinx.coroutines.withTimeout
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.util.concurrent.atomic.AtomicInteger

class AiPreparationCoordinatorTest {
    @Test
    fun offlineModeNeverCallsNetworkAndStillChecksLocalProfiles() = runBlocking {
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val networkCalls = AtomicInteger()
        val profileCalls = AtomicInteger()
        val coordinator = AiPreparationCoordinator(
            scope = scope,
            localLyricsLookup = { null },
            onlineLyricsLookup = { networkCalls.incrementAndGet(); AiPreparationResolution("online") },
            localProfileLookup = { profileCalls.incrementAndGet() }
        )
        try {
            assertNull(coordinator.prepare("song-1", AiPreparationPriority.CurrentPlayback, AiPreparationMode.Offline))
            assertEquals(0, networkCalls.get())
            assertEquals(1, profileCalls.get())
            assertEquals(AiPreparationStage.NeedsReview, coordinator.statusSnapshot().first().stage)
        } finally {
            coordinator.close()
            scope.cancel()
        }
    }

    @Test
    fun hybridUsesLocalFirstThenNetworkOnlyWhenLocalMisses() = runBlocking {
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val calls = mutableListOf<String>()
        val coordinator = AiPreparationCoordinator(
            scope = scope,
            localLyricsLookup = { calls += "local"; null },
            onlineLyricsLookup = { calls += "online"; AiPreparationResolution("found") },
            localProfileLookup = { calls += "profiles" }
        )
        try {
            assertEquals("found", coordinator.prepare("song-2", mode = AiPreparationMode.Hybrid))
            assertEquals(listOf("local", "profiles", "online"), calls)
            assertEquals(AiPreparationStage.Ready, coordinator.statusSnapshot().first().stage)
        } finally {
            coordinator.close()
            scope.cancel()
        }
    }

    @Test
    fun onlineSkipsLocalLyricDiscoveryButKeepsLocalValidatedProfileLookup() = runBlocking {
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val calls = mutableListOf<String>()
        val coordinator = AiPreparationCoordinator(
            scope = scope,
            localLyricsLookup = { calls += "local-lyrics"; null },
            onlineLyricsLookup = { calls += "online"; AiPreparationResolution("online-result") },
            localProfileLookup = { calls += "local-profiles" }
        )
        try {
            assertEquals("online-result", coordinator.prepare("song-3", mode = AiPreparationMode.Online))
            assertEquals(listOf("local-profiles", "online"), calls)
        } finally {
            coordinator.close()
            scope.cancel()
        }
    }

    @Test
    fun concurrentRequestsForSameModeAndVideoShareOneLookup() = runBlocking {
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val lookupStarted = CompletableDeferred<Unit>()
        val releaseLookup = CompletableDeferred<Unit>()
        val calls = AtomicInteger()
        val coordinator = AiPreparationCoordinator(
            scope = scope,
            localLyricsLookup = {
                calls.incrementAndGet()
                lookupStarted.complete(Unit)
                releaseLookup.await()
                AiPreparationResolution("shared")
            },
            onlineLyricsLookup = { null }
        )
        try {
            val first = async { coordinator.prepare("same-video", mode = AiPreparationMode.Hybrid) }
            withTimeout(2_000) { lookupStarted.await() }
            val second = async { coordinator.prepare("SAME-VIDEO", mode = AiPreparationMode.Hybrid) }
            releaseLookup.complete(Unit)
            assertEquals("shared", first.await())
            assertEquals("shared", second.await())
            assertEquals(1, calls.get())
        } finally {
            coordinator.close()
            scope.cancel()
        }
    }

    @Test
    fun forceRequestBypassesPersistentCache() = runBlocking {
        val scope = CoroutineScope(SupervisorJob() + Dispatchers.Default)
        val cacheReads = AtomicInteger()
        val cache = object : AiPreparationResultCache<String> {
            override suspend fun read(videoId: String, mode: AiPreparationMode): AiPreparationResolution<String>? {
                cacheReads.incrementAndGet()
                return AiPreparationResolution("cached")
            }
            override suspend fun write(
                videoId: String,
                mode: AiPreparationMode,
                resolution: AiPreparationResolution<String>,
                source: String
            ) = Unit
        }
        val coordinator = AiPreparationCoordinator(
            scope = scope,
            localLyricsLookup = { null },
            onlineLyricsLookup = { AiPreparationResolution("fresh") },
            cache = cache
        )
        try {
            assertEquals("cached", coordinator.prepare("cache-video", mode = AiPreparationMode.Online))
            assertEquals("fresh", coordinator.prepare("force-video", mode = AiPreparationMode.Online, force = true))
            assertEquals(1, cacheReads.get())
        } finally {
            coordinator.close()
            scope.cancel()
        }
    }
}
