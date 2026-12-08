package com.lyravoxen.android.data

import java.util.PriorityQueue
import java.util.concurrent.atomic.AtomicLong
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.launch
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock

data class AiPreparationResolution<T>(
    val value: T,
    val cacheable: Boolean = true,
    val needsReview: Boolean = false,
    val message: String? = null
)

interface AiPreparationResultCache<T> {
    suspend fun read(videoId: String, mode: AiPreparationMode): AiPreparationResolution<T>?
    suspend fun write(
        videoId: String,
        mode: AiPreparationMode,
        resolution: AiPreparationResolution<T>,
        source: String
    )
}

/**
 * Android port of the Windows single-flight, priority-aware AI preparation coordinator.
 *
 * Local lyric discovery is controlled by mode. Local validated-profile lookup is always available,
 * including Online mode, matching the Windows behavior. Cache entries are isolated by mode.
 * A caller cancelling its await never cancels work shared by other callers.
 */
class AiPreparationCoordinator<T>(
    private val scope: CoroutineScope,
    private val localLyricsLookup: suspend (String) -> AiPreparationResolution<T>?,
    private val onlineLyricsLookup: suspend (String) -> AiPreparationResolution<T>?,
    private val localProfileLookup: suspend (String) -> Unit = {},
    private val cache: AiPreparationResultCache<T>? = null,
    private val statusFeed: AiPreparationStatusFeed = AiPreparationStatusFeed(),
    workerCount: Int = 2
) : AutoCloseable {
    private data class QueueEntry<T>(
        val job: PreparationJob<T>,
        val revision: Long,
        val priority: AiPreparationPriority,
        val sequence: Long
    )

    private class PreparationJob<T>(
        val key: String,
        val videoId: String,
        val mode: AiPreparationMode,
        var priority: AiPreparationPriority,
        var force: Boolean,
        val completion: CompletableDeferred<T?> = CompletableDeferred(),
        var revision: Long = 0,
        var running: Boolean = false,
        var references: Int = 0
    )

    private val workerLimit = workerCount.also {
        require(it > 0) { "At least one preparation worker is required." }
    }.coerceAtMost(2)
    private val lock = Mutex()
    private val queue = PriorityQueue<QueueEntry<T>>(
        compareBy<QueueEntry<T>> { it.priority.weight }.thenBy { it.sequence }
    )
    private val signal = Channel<Unit>(Channel.UNLIMITED)
    private val inFlight = mutableMapOf<String, PreparationJob<T>>()
    private val sequence = AtomicLong(0)
    private val workers = List(workerLimit) {
        scope.launch { workerLoop() }
    }

    fun statuses() = statusFeed.statuses
    fun statusSnapshot() = statusFeed.snapshot()

    /** Stops accepting work and lets worker loops exit after queued signals are drained. */
    override fun close() {
        signal.close()
    }

    suspend fun prepare(
        videoId: String,
        priority: AiPreparationPriority = AiPreparationPriority.Background,
        mode: AiPreparationMode = AiPreparationMode.Hybrid,
        force: Boolean = false
    ): T? {
        require(videoId.isNotBlank()) { "Video ID obrigatório." }
        val normalizedId = videoId.trim()
        val key = mode.name.lowercase() + ":" + normalizedId.lowercase()
        val (selected, queuedStatus) = lock.withLock {
            val existing = inFlight[key]
            if (existing != null) {
                existing.force = existing.force || force
                if (!existing.running && priority.weight < existing.priority.weight) {
                    existing.priority = priority
                    existing.revision++
                    enqueue(existing)
                }
                existing.references++
                existing to status(existing, if (existing.running)
                    AiPreparationStage.FindingLyrics else AiPreparationStage.Queued)
            } else {
                val created = PreparationJob<T>(key, normalizedId, mode, priority, force)
                created.references = 1
                inFlight[key] = created
                enqueue(created)
                created to status(created, AiPreparationStage.Queued)
            }
        }

        statusFeed.publish(queuedStatus)
        try {
            return selected.completion.await()
        } finally {
            releaseReference(selected)
        }
    }

    private suspend fun releaseReference(job: PreparationJob<T>) {
        var cancelled: AiPreparationStatus? = null
        lock.withLock {
            if (job.references > 0) job.references--
            if (job.references == 0 && !job.running && !job.completion.isCompleted &&
                inFlight[job.key] === job
            ) {
                inFlight.remove(job.key)
                cancelled = status(job, AiPreparationStage.Cancelled,
                    "Todos os solicitantes cancelaram; tarefa removida antes de iniciar.")
            }
        }
        cancelled?.let(statusFeed::publish)
    }

    /** Called only while holding lock; trySend is non-blocking and safe for concurrent callers. */
    private fun enqueue(job: PreparationJob<T>) {
        queue.add(QueueEntry(job, job.revision, job.priority, sequence.incrementAndGet()))
        signal.trySend(Unit)
    }

    private suspend fun workerLoop() {
        for (ignored in signal) {
            val job = lock.withLock {
                var selected: PreparationJob<T>? = null
                while (queue.isNotEmpty()) {
                    val entry = queue.remove()
                    val current = inFlight[entry.job.key]
                    if (current === entry.job && current.revision == entry.revision &&
                        !current.running && !current.completion.isCompleted
                    ) {
                        current.running = true
                        selected = current
                        break
                    }
                }
                selected
            } ?: continue

            try {
                statusFeed.publish(status(job, AiPreparationStage.Identifying))
                val plan = AiPreparationModePolicy.plan(job.mode)

                if (plan.allowLocalLyricsLookup) {
                    statusFeed.publish(status(job, AiPreparationStage.FindingLyrics,
                        "Consultando biblioteca e fontes locais."))
                    val local = localLyricsLookup(job.videoId)
                    if (local != null) {
                        statusFeed.publish(status(job, AiPreparationStage.LookingUpProfile))
                        localProfileLookup(job.videoId)
                        complete(job, local, "local-library")
                        continue
                    }
                }

                if (!job.force && cache != null) {
                    val cached = cache.read(job.videoId, job.mode)
                    if (cached != null) {
                        statusFeed.publish(status(job, AiPreparationStage.LookingUpProfile))
                        localProfileLookup(job.videoId)
                        complete(job, cached, "cache-local")
                        continue
                    }
                }

                statusFeed.publish(status(job, AiPreparationStage.LookingUpProfile))
                        localProfileLookup(job.videoId)
                        complete(job, cached, "cache-local")
                        continue
                    }
                }

                if (plan.allowLocalLyricsLookup) {
                    statusFeed.publish(status(job, AiPreparationStage.FindingLyrics,
                        "Consultando biblioteca e fontes locais."))
                    val local = localLyricsLookup(job.videoId)
                    if (local != null) {
                        statusFeed.publish(status(job, AiPreparationStage.LookingUpProfile))
                        localProfileLookup(job.videoId)
                        complete(job, local, "local-library")
                        continue
                    }
                }

                statusFeed.publish(status(job, AiPreparationStage.LookingUpProfile))
                localProfileLookup(job.videoId)

                val result = if (plan.allowNetworkLookup) {
                    statusFeed.publish(status(job, AiPreparationStage.FindingLyrics,
                        if (plan.localFirst) "Busca local sem resultado; consultando a rede." else
                            "Modo online: consultando a rede; perfis locais validados foram preservados."))
                    onlineLyricsLookup(job.videoId)
                } else null

                if (result == null) {
                    statusFeed.publish(status(job, AiPreparationStage.NeedsReview,
                        "Nenhuma letra encontrada nas fontes permitidas pelo modo selecionado."))
                    job.completion.complete(null)
                } else {
                    complete(job, result, if (job.mode == AiPreparationMode.Online)
                        "online-catalog" else "hybrid-lookup")
                }
            } catch (error: Throwable) {
                statusFeed.publish(status(job, AiPreparationStage.Failed, error.message))
                job.completion.completeExceptionally(error)
            } finally {
                lock.withLock {
                    if (inFlight[job.key] === job) inFlight.remove(job.key)
                }
            }
        }
    }

    private suspend fun complete(
        job: PreparationJob<T>,
        resolution: AiPreparationResolution<T>,
        source: String
    ) {
        if (resolution.cacheable && resolution.value != null) {
            statusFeed.publish(status(job, AiPreparationStage.Saving,
                "Salvando resultado positivo no cache local."))
            cache?.write(job.videoId, job.mode, resolution, source)
        }
        statusFeed.publish(
            status(
                job,
                if (resolution.needsReview) AiPreparationStage.NeedsReview else AiPreparationStage.Ready,
                resolution.message
            )
        )
        job.completion.complete(resolution.value)
    }

    private fun status(
        job: PreparationJob<T>,
        stage: AiPreparationStage,
        message: String? = null
    ) = AiPreparationStatus(
        jobKey = job.key,
        videoId = job.videoId,
        mode = job.mode,
        priority = job.priority,
        stage = stage,
        updatedAtUtcEpochMillis = System.currentTimeMillis(),
        message = message
    )
}
