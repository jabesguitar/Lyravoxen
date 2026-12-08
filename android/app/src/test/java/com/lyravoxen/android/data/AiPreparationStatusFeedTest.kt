package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class AiPreparationStatusFeedTest {
    private fun status(
        key: String,
        priority: AiPreparationPriority,
        updated: Long,
        stage: AiPreparationStage = AiPreparationStage.Queued
    ) = AiPreparationStatus(
        jobKey = key,
        videoId = "video-$key",
        mode = AiPreparationMode.Hybrid,
        priority = priority,
        stage = stage,
        updatedAtUtcEpochMillis = updated
    )

    @Test
    fun snapshotOrdersByPriorityThenNewestAndUpdatesExistingJob() {
        val feed = AiPreparationStatusFeed()
        feed.publish(status("background", AiPreparationPriority.Background, 100))
        feed.publish(status("request", AiPreparationPriority.Request, 200))
        feed.publish(status("next", AiPreparationPriority.NextTrack, 150))
        feed.publish(status("current", AiPreparationPriority.CurrentPlayback, 50))
        feed.publish(status("CURRENT", AiPreparationPriority.CurrentPlayback, 250, AiPreparationStage.Ready))

        val snapshot = feed.snapshot()
        assertEquals(4, snapshot.size)
        assertEquals(listOf("CURRENT", "next", "request", "background"), snapshot.map { it.jobKey })
        assertEquals(AiPreparationStage.Ready, snapshot.first().stage)
    }

    @Test
    fun feedEvictsOldestEntriesAfterRetentionLimit() {
        val feed = AiPreparationStatusFeed(maximumRetainedStatuses = 3)
        feed.publish(status("one", AiPreparationPriority.Background, 1))
        feed.publish(status("two", AiPreparationPriority.Background, 2))
        feed.publish(status("three", AiPreparationPriority.Background, 3))
        feed.publish(status("four", AiPreparationPriority.Background, 4))

        assertEquals(3, feed.snapshot().size)
        assertTrue(feed.snapshot().none { it.jobKey == "one" })
        assertTrue(feed.snapshot().any { it.jobKey == "four" })
    }

    @Test
    fun removeIsCaseInsensitiveAndEmptyKeysAreIgnored() {
        val feed = AiPreparationStatusFeed()
        feed.publish(status("job-1", AiPreparationPriority.Request, 1))
        feed.remove("JOB-1")
        feed.remove(" ")
        assertTrue(feed.snapshot().isEmpty())
    }
}
