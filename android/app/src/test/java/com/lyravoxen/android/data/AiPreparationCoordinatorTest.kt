package com.lyravoxen.android.data

import java.util.Collections
import java.util.concurrent.atomic.AtomicInteger
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.awaitCancellation
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class AiPreparationCoordinatorTest {
    private fun request(
        videoId: String,
        priority: AiPreparationPriority = AiPreparationPriority.Request,
        mode: AiPreparationMode = AiPreparationMode.Hybrid,
        revision: String = "lyrics-v1"
    ) = AiPreparationRequest(
        videoId = videoId,
        mode = mode,
        priority = priority,
        recordingFingerprint = "audio-fingerprint",
        lyricsRevision = revision,
        sourceKey = "youtube"
    )

    private fun ready(message: String = "ready") = AiPreparationOutcome(
        stage = AiPreparationStage.Ready,
        message = message
    )

    @Test
    fun duplicateRequestsShareOnePipelineExecutionAndStatusFeed() = runBlocking {
        val started = CompletableDeferred<Unit>()
        val release = CompletableDeferred<AiPreparationOutcome>()
        val calls = AtomicInteger()
        val feed = AiPreparationStatusFeed()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                calls.incrementAndGet()
                publishStage(AiPreparationStage.Aligning, "Aligning known lyrics.")
                started.complete(Unit)
                return release.await()
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, feed, maxConcurrentJobs = 1)
        val first = coordinator.submit(request("video-1"))
        var second: AiPreparationHandle? = null
        try {
            started.await()
            second = coordinator.submit(request("video-1"))
            assertEquals(
                AiPreparationStage.Aligning,
                feed.snapshot().single { it.videoId == "video-1" }.stage
            )
            release.complete(ready())
            assertEquals(ready(), first.await())
            assertEquals(ready(), second!!.await())
            assertEquals(1, calls.get())
            assertTrue(feed.snapshot().any { it.stage == AiPreparationStage.Ready })
        } finally {
            first.close()
            second?.close()
            coordinator.close()
        }
    }

    @Test
    fun releasingOneWaiterDoesNotCancelSharedExecution() = runBlocking {
        val started = CompletableDeferred<Unit>()
        val release = CompletableDeferred<AiPreparationOutcome>()
        val calls = AtomicInteger()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                calls.incrementAndGet()
                started.complete(Unit)
                return release.await()
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1)
        val first = coordinator.submit(request("video-2"))
        val second = coordinator.submit(request("video-2"))
        try {
            started.await()
            first.close()
            release.complete(ready())
            assertEquals(AiPreparationStage.Ready, second.await().stage)
            assertEquals(1, calls.get())
        } finally {
            first.close()
            second.close()
            coordinator.close()
        }
    }

    @Test
    fun releasingAllWaitersCancelsRunningPipeline() = runBlocking {
        val started = CompletableDeferred<Unit>()
        val cancelled = CompletableDeferred<Unit>()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                started.complete(Unit)
                try {
                    awaitCancellation()
                } finally {
                    cancelled.complete(Unit)
                }
            }
        }
        val feed = AiPreparationStatusFeed()
        val coordinator = AiPreparationCoordinator(this, pipeline, feed, 1)
        val handle = coordinator.submit(request("video-3"))
        try {
            started.await()
            handle.close()
            cancelled.await()
            assertTrue(feed.snapshot().any { it.stage == AiPreparationStage.Cancelled })
        } finally {
            handle.close()
            coordinator.close()
        }
    }

    @Test
    fun queuedPriorityCanBePromotedAndWorkersRespectPriorityOrder() = runBlocking {
        val blockerStarted = CompletableDeferred<Unit>()
        val releaseBlocker = CompletableDeferred<Unit>()
        val order = Collections.synchronizedList(mutableListOf<String>())
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                order += request.videoId
                if (request.videoId == "blocker") {
                    blockerStarted.complete(Unit)
                    releaseBlocker.await()
                }
                return ready(request.videoId)
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1)
        val blocker = coordinator.submit(request("blocker", AiPreparationPriority.Background))
        var promoted: AiPreparationHandle? = null
        var promotedAgain: AiPreparationHandle? = null
        var next: AiPreparationHandle? = null
        var requestHandle: AiPreparationHandle? = null
        try {
            blockerStarted.await()
            promoted = coordinator.submit(request("promoted", AiPreparationPriority.Background))
            requestHandle = coordinator.submit(request("request", AiPreparationPriority.Request))
            next = coordinator.submit(request("next", AiPreparationPriority.NextTrack))
            promotedAgain = coordinator.submit(request("promoted", AiPreparationPriority.CurrentPlayback))
            releaseBlocker.complete(Unit)

            blocker.await()
            promoted!!.await()
            promotedAgain!!.await()
            next!!.await()
            requestHandle!!.await()
            assertEquals(listOf("blocker", "promoted", "next", "request"), order.toList())
        } finally {
            blocker.close()
            promoted?.close()
            promotedAgain?.close()
            next?.close()
            requestHandle?.close()
            coordinator.close()
        }
    }

    @Test
    fun modeAndLyricsRevisionArePartOfDeduplicationKeyAndOfflinePolicyIsPassedThrough() = runBlocking {
        val calls = AtomicInteger()
        val observedPlans = Collections.synchronizedList(mutableListOf<AiPreparationLookupPlan>())
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                calls.incrementAndGet()
                observedPlans += lookupPlan
                return ready(request.mode.name)
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 2)
        val offline = coordinator.submit(request("same-video", mode = AiPreparationMode.Offline))
        val hybrid = coordinator.submit(request("same-video", mode = AiPreparationMode.Hybrid))
        val revised = coordinator.submit(request("same-video", mode = AiPreparationMode.Hybrid, revision = "lyrics-v2"))
        try {
            assertEquals(AiPreparationStage.Ready, offline.await().stage)
            assertEquals(AiPreparationStage.Ready, hybrid.await().stage)
            assertEquals(AiPreparationStage.Ready, revised.await().stage)
            assertEquals(3, calls.get())
            assertTrue(observedPlans.any { !it.allowNetworkLookup && it.allowLocalLyricsLookup })
            assertTrue(observedPlans.any { it.allowNetworkLookup && it.allowLocalProfileLookup })
            assertTrue(observedPlans.all { it.allowLocalProfileLookup })
        } finally {
            offline.close()
            hybrid.close()
            revised.close()
            coordinator.close()
        }
    }


    @Test
    fun cancelledRunningJobCanBeSubmittedAgainWithTheSameKey() = runBlocking {
        val firstStarted = CompletableDeferred<Unit>()
        val firstCancelled = CompletableDeferred<Unit>()
        val calls = AtomicInteger()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                if (calls.incrementAndGet() == 1) {
                    firstStarted.complete(Unit)
                    try {
                        awaitCancellation()
                    } finally {
                        firstCancelled.complete(Unit)
                    }
                }
                return ready("second attempt")
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1)
        val first = coordinator.submit(request("retry-video"))
        try {
            firstStarted.await()
            first.close()
            firstCancelled.await()
            val second = coordinator.submit(request("retry-video"))
            try {
                assertEquals("second attempt", second.await().message)
                assertEquals(2, calls.get())
            } finally {
                second.close()
            }
        } finally {
            first.close()
            coordinator.close()
        }
    }

    @Test
    fun queuedJobIsRemovedWhenItsLastWaiterCloses() = runBlocking {
        val blockerStarted = CompletableDeferred<Unit>()
        val releaseBlocker = CompletableDeferred<Unit>()
        val executed = Collections.synchronizedList(mutableListOf<String>())
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                executed += request.videoId
                if (request.videoId == "blocker") {
                    blockerStarted.complete(Unit)
                    releaseBlocker.await()
                }
                return ready()
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1)
        val blocker = coordinator.submit(request("blocker"))
        var queued: AiPreparationHandle? = null
        try {
            blockerStarted.await()
            queued = coordinator.submit(request("will-cancel"))
            assertEquals(1, coordinator.queuedJobCount())
            queued!!.close()
            assertEquals(0, coordinator.queuedJobCount())
            releaseBlocker.complete(Unit)
            blocker.await()
            assertEquals(listOf("blocker"), executed.toList())
        } finally {
            blocker.close()
            queued?.close()
            coordinator.close()
        }
    }


    @Test
    fun deduplicationKeyPreservesCaseSensitiveVideoIds() {
        assertFalse(request("AbCd").deduplicationKey == request("aBcD").deduplicationKey)
    }


    @Test
    fun pipelineExceptionBecomesFailureWithoutPoisoningCoordinatorScope() = runBlocking {
        val calls = AtomicInteger()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                if (calls.incrementAndGet() == 1) throw IllegalStateException("synthetic failure")
                return ready("recovered")
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 1)
        val failed = coordinator.submit(request("failure-video"))
        val recovered = coordinator.submit(request("recovery-video"))
        try {
            assertEquals(AiPreparationStage.Failed, failed.await().stage)
            assertEquals("recovered", recovered.await().message)
            assertEquals(2, calls.get())
        } finally {
            failed.close()
            recovered.close()
            coordinator.close()
        }
    }

    @Test
    fun coordinatorNeverExceedsConfiguredWorkerConcurrency() = runBlocking {
        val active = AtomicInteger()
        val maximum = AtomicInteger()
        val twoStarted = CompletableDeferred<Unit>()
        val release = CompletableDeferred<Unit>()
        val pipeline = object : AiPreparationPipeline {
            override suspend fun execute(
                request: AiPreparationRequest,
                lookupPlan: AiPreparationLookupPlan,
                publishStage: (AiPreparationStage, String?) -> Unit
            ): AiPreparationOutcome {
                val current = active.incrementAndGet()
                maximum.updateAndGet { previous -> maxOf(previous, current) }
                if (current >= 2) twoStarted.complete(Unit)
                try {
                    release.await()
                } finally {
                    active.decrementAndGet()
                }
                return ready()
            }
        }
        val coordinator = AiPreparationCoordinator(this, pipeline, AiPreparationStatusFeed(), 2)
        val handles = (1..4).map { coordinator.submit(request("concurrent-$it")) }
        try {
            twoStarted.await()
            assertEquals(2, maximum.get())
            release.complete(Unit)
            handles.forEach { it.await() }
            assertFalse(maximum.get() > 2)
        } finally {
            handles.forEach { it.close() }
            coordinator.close()
        }
    }
}
