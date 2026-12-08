package com.lyravoxen.android.data

import java.util.Locale
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

enum class AiPreparationPriority(val weight: Int) {
    CurrentPlayback(0),
    NextTrack(10),
    Request(20),
    Background(30)
}

enum class AiPreparationStage {
    Received,
    Queued,
    Identifying,
    LookingUpProfile,
    FindingLyrics,
    Aligning,
    Saving,
    SavingProfile,
    Ready,
    NeedsReview,
    Failed,
    Cancelled
}

data class AiPreparationStatus(
    val jobKey: String,
    val videoId: String,
    val mode: AiPreparationMode,
    val priority: AiPreparationPriority,
    val stage: AiPreparationStage,
    val updatedAtUtcEpochMillis: Long,
    val message: String? = null
)

/** Thread-safe, process-local status feed with bounded retention and observable snapshots. */
class AiPreparationStatusFeed(
    private val maximumRetainedStatuses: Int = DEFAULT_MAXIMUM_RETAINED_STATUSES
) {
    private val lock = Any()
    private val items = linkedMapOf<String, AiPreparationStatus>()
    private val mutableStatuses = MutableStateFlow<List<AiPreparationStatus>>(emptyList())
    val statuses: StateFlow<List<AiPreparationStatus>> = mutableStatuses.asStateFlow()

    init {
        require(maximumRetainedStatuses > 0)
    }

    fun snapshot(): List<AiPreparationStatus> = mutableStatuses.value

    fun publish(status: AiPreparationStatus) {
        require(status.jobKey.isNotBlank()) { "Preparation job key is required." }
        val key = status.jobKey.trim().lowercase(Locale.ROOT)
        synchronized(lock) {
            items[key] = status.copy(jobKey = status.jobKey.trim())
            if (items.size > maximumRetainedStatuses) {
                val excess = items.entries
                    .sortedBy { it.value.updatedAtUtcEpochMillis }
                    .take(items.size - maximumRetainedStatuses)
                    .map { it.key }
                excess.forEach(items::remove)
            }
            mutableStatuses.value = items.values
                .sortedWith(
                    compareBy<AiPreparationStatus> { it.priority.weight }
                        .thenByDescending { it.updatedAtUtcEpochMillis }
                )
                .toList()
        }
    }

    fun remove(jobKey: String) {
        if (jobKey.isBlank()) return
        synchronized(lock) {
            items.remove(jobKey.trim().lowercase(Locale.ROOT))
            mutableStatuses.value = items.values
                .sortedWith(
                    compareBy<AiPreparationStatus> { it.priority.weight }
                        .thenByDescending { it.updatedAtUtcEpochMillis }
                )
                .toList()
        }
    }

    companion object {
        const val DEFAULT_MAXIMUM_RETAINED_STATUSES = 200
    }
}
