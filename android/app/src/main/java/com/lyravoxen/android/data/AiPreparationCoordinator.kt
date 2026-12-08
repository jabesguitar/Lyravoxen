package com.lyravoxen.android.data

import java.security.MessageDigest
import java.util.PriorityQueue
import java.util.concurrent.atomic.AtomicBoolean
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Deferred
import kotlinx.coroutines.Job
import kotlinx.coroutines.async
import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.launch

data class AiPreparationRequest(
    val videoId: String,
    val mode: AiPreparationMode,
    val priority: AiPreparationPriority,
    val recordingFingerprint: String? = null,
    val lyricsRevision: String? = null,
    val sourceKey: String? = null,
    /** Bypasses the persistent cache without creating a separate single-flight identity. */
    val force: Boolean = false
) {
    init {
        require(videoId.isNotBlank()) { "Video ID is required." }
    }

    /** Video IDs remain case-sensitive; mode and content revisions are part of the single-flight key. */
    val deduplicationKey: String
        get() {
            val parts = listOf(
                mode.name,
                videoId.trim(),
                recordingFingerprint.orEmpty().trim(),
                lyricsRevision.orEmpty().trim(),
                sourceKey.orEmpty().trim()
            )
            val canonical = buildString {
                parts.forEach { part ->
                    append(part.length)
                    append(':')
                    append(part)
                }
            }
            return MessageDigest.getInstance("SHA-256")
                .digest(canonical.toByteArray(Charsets.UTF_8))
                .joinToString("") { byte ->
                    (byte.toInt() and 0xff).toString(16).padStart(2, '0')
                }
        }
}

data class AiPreparationOutcome(
    val stage: AiPreparationStage,
    val wordCues: List<WordCue> = emptyList(),
    val profileKey: String? = null,
    val message: String? = null,
    val lyricsText: String = "",
    val title: String = "",
    val artist: String = "",
    val source: String = ""
)

interface AiPreparationPipeline {
    suspend fun execute(
        request: AiPreparationRequest,
        lookupPlan: AiPreparationLookupPlan,
        publishStage: (AiPreparationStage, String?) -> Unit
    ): AiPreparationOutcome
}

/**
 * Single-flight, priority-aware preparation coordinator.
 * Multiple callers for the same recording/mode/revision share one pipeline execution. Each caller
 * owns a waiter handle; only the last released waiter cancels queued/running work.
 */
class AiPreparationCoordinator(
    private val scope: CoroutineScope,
    private val pipeline: AiPreparationPipeline,
    private val statusFeed: AiPreparationStatusFeed,
    private val maxConcurrentJobs: Int = 2,
    private val cache: AiPreparationOutcomeCache? = null
) : AutoCloseable {
    private enum class JobState { Queued, Running }

    private class SharedJob(
        val key: String,
        var request: AiPreparationRequest,
        val sequence: Long,
        var waiters: Int
    ) {
        var state: JobState = JobState.Queued
        var execution: Deferred<AiPreparationOutcome>? = null
        val completion = CompletableDeferred<AiPreparationOutcome>()
        val priority: AiPreparationPriority get() = request.priority
    }

    private val lock = Any()
    private val queue = PriorityQueue<SharedJob>(
        compareBy<SharedJob> { it.priority.weight }.thenBy { it.sequence }
    )
    private val pending = mutableMapOf<String, SharedJob>()
    private val signal = Channel<Unit>(Channel.UNLIMITED)
    private val workers: List<Job>
    private var nextSequence = 0L
    private var closed = false

    init {
        require(maxConcurrentJobs > 0) { "At least one worker is required." }
        workers = List(maxConcurrentJobs) { scope.launch { workerLoop() } }
    }

    fun submit(request: AiPreparationRequest): AiPreparationHandle {
        val key = request.deduplicationKey
        synchronized(lock) {
            check(!closed) { "Preparation coordinator is closed." }
            val existing = pending[key]
            if (existing != null) {
                existing.waiters++
                val shouldPromote = request.priority.weight < existing.priority.weight
                val promotedPriority = if (shouldPromote) request.priority else existing.priority
                existing.request = existing.request.copy(
                    priority = promotedPriority,
                    force = existing.request.force || request.force
                )
                if (existing.state == JobState.Queued) {
                    if (shouldPromote) {
                        queue.remove(existing)
                        queue.add(existing)
                    }
                    publishStatus(existing, AiPreparationStage.Queued, "Preparation request joined the queued shared job.")
                }
                return handleFor(existing)
            }

            val shared = SharedJob(
                key = key,
                request = request,
                sequence = nextSequence++,
                waiters = 1
            )
            pending[key] = shared
            queue.add(shared)
            publishStatus(shared, AiPreparationStage.Queued, "Preparation queued.")
            signal.trySend(Unit)
            return handleFor(shared)
        }
    }

    fun queuedJobCount(): Int = synchronized(lock) { queue.size }

    fun activeJobCount(): Int = synchronized(lock) {
        pending.values.count { it.state == JobState.Running }
    }

    private fun handleFor(shared: SharedJob) = AiPreparationHandle(shared.completion) {
        releaseWaiter(shared)
    }

    private fun releaseWaiter(shared: SharedJob) {
        synchronized(lock) {
            if (shared.waiters > 0) shared.waiters--
            if (shared.waiters != 0 || shared.completion.isCompleted) return

            when (shared.state) {
                JobState.Queued -> {
                    queue.remove(shared)
                    if (pending[shared.key] === shared) pending.remove(shared.key)
                    shared.completion.cancel(CancellationException("All preparation waiters released."))
                    publishStatus(shared, AiPreparationStage.Cancelled, "Queued job cancelled; no waiters remain.")
                }
                JobState.Running -> {
                    if (pending[shared.key] === shared) pending.remove(shared.key)
                    shared.execution?.cancel(CancellationException("All preparation waiters released."))
                    if (shared.execution == null) {
                        shared.completion.cancel(CancellationException("All preparation waiters released."))
                    }
                    publishStatus(shared, AiPreparationStage.Cancelled, "Running job cancellation requested; no waiters remain.")
                }
            }
        }
    }

    private suspend fun workerLoop() {
        for (ignored in signal) {
            val shared = synchronized(lock) {
                if (closed) null
                else queue.poll()?.also {
                    it.state = JobState.Running
                    publishStatus(it, AiPreparationStage.Identifying, "Preparation worker started.")
                }
            } ?: continue

            val cachedOutcome = if (shared.request.force) null else try {
                cache?.read(shared.request)
            } catch (_: Exception) {
                null
            }
            val execution = scope.async {
                try {
                    if (cachedOutcome != null) {
                        publishStatus(shared, AiPreparationStage.LookingUpProfile,
                            "Resultado recuperado do cache privado local.")
                        cachedOutcome
                    } else {
                        pipeline.execute(
                            shared.request,
                            AiPreparationModePolicy.plan(shared.request.mode)
                        ) { stage, message ->
                            publishStatus(shared, stage, message)
                        }
                    }
                } catch (cancelled: CancellationException) {
                    throw cancelled
                } catch (error: Exception) {
                    AiPreparationOutcome(
                        stage = AiPreparationStage.Failed,
                        message = error.message ?: error.javaClass.simpleName
                    )
                }
            }
            synchronized(lock) {
                shared.execution = execution
                if (shared.waiters == 0) {
                    execution.cancel(CancellationException("All preparation waiters released before execution started."))
                }
            }

            try {
                val outcome = execution.await()
                val terminalOutcome = if (outcome.stage in TERMINAL_STAGES) {
                    outcome
                } else {
                    AiPreparationOutcome(
                        stage = AiPreparationStage.Failed,
                        message = "Preparation pipeline returned a non-terminal stage."
                    )
                }
                if (cachedOutcome == null &&
                    terminalOutcome.stage in setOf(AiPreparationStage.Ready, AiPreparationStage.NeedsReview)
                ) {
                    publishStatus(shared, AiPreparationStage.Saving, "Salvando resultado positivo no cache privado.")
                    try {
                        cache?.write(
                            shared.request,
                            terminalOutcome,
                            when (shared.request.mode) {
                                AiPreparationMode.Offline -> "local-library"
                                AiPreparationMode.Online -> "online-catalog"
                                AiPreparationMode.Hybrid -> "hybrid-lookup"
                            }
                        )
                    } catch (cacheError: Exception) {
                        publishStatus(shared, AiPreparationStage.Saving,
                            "Preparação concluída; cache não foi atualizado: " +
                                (cacheError.message ?: cacheError.javaClass.simpleName))
                    }
                }
                shared.completion.complete(terminalOutcome)
                publishStatus(shared, terminalOutcome.stage, terminalOutcome.message)
            } catch (cancelled: CancellationException) {
                shared.completion.cancel(cancelled)
                publishStatus(shared, AiPreparationStage.Cancelled, "Preparation was cancelled.")
            } catch (error: Exception) {
                val failure = AiPreparationOutcome(
                    stage = AiPreparationStage.Failed,
                    message = error.message ?: error.javaClass.simpleName
                )
                shared.completion.complete(failure)
                publishStatus(shared, AiPreparationStage.Failed, failure.message)
            } finally {
                synchronized(lock) {
                    if (pending[shared.key] === shared) pending.remove(shared.key)
                    queue.remove(shared)
                }
                signal.trySend(Unit)
            }
        }
    }

    private fun publishStatus(
        shared: SharedJob,
        stage: AiPreparationStage,
        message: String?
    ) {
        statusFeed.publish(
            AiPreparationStatus(
                jobKey = shared.key,
                videoId = shared.request.videoId,
                mode = shared.request.mode,
                priority = shared.priority,
                stage = stage,
                updatedAtUtcEpochMillis = System.currentTimeMillis(),
                message = message
            )
        )
    }

    override fun close() {
        val executions = mutableListOf<Deferred<AiPreparationOutcome>>()
        synchronized(lock) {
            if (closed) return
            closed = true
            pending.values.toList().forEach { shared ->
                shared.waiters = 0
                shared.completion.cancel(CancellationException("Preparation coordinator closed."))
                shared.execution?.let(executions::add)
                publishStatus(shared, AiPreparationStage.Cancelled, "Coordinator closed.")
            }
            pending.clear()
            queue.clear()
        }
        signal.close()
        executions.forEach { it.cancel() }
        workers.forEach { it.cancel() }
    }

    private companion object {
        val TERMINAL_STAGES = setOf(
            AiPreparationStage.Ready,
            AiPreparationStage.NeedsReview,
            AiPreparationStage.Failed,
            AiPreparationStage.Cancelled
        )
    }
}

class AiPreparationHandle internal constructor(
    private val completion: Deferred<AiPreparationOutcome>,
    private val releaseAction: () -> Unit
) : AutoCloseable {
    private val released = AtomicBoolean(false)

    suspend fun await(): AiPreparationOutcome = completion.await()

    override fun close() {
        if (released.compareAndSet(false, true)) releaseAction()
    }
}
