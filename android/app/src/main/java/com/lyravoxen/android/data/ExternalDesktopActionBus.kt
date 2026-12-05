package com.lyravoxen.android.data

import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.Job
import kotlinx.coroutines.channels.Channel
import java.util.ArrayDeque
import java.util.concurrent.atomic.AtomicLong

sealed interface ExternalDesktopAction {
    data class SelectWorkspace(val section: String) : ExternalDesktopAction
    data class StepLyricsBlock(val delta: Int) : ExternalDesktopAction
    data class SetNextQuery(val value: String) : ExternalDesktopAction
    data class MovePhonePointer(val deltaX: Float, val deltaY: Float) : ExternalDesktopAction
    data object ClickPhonePointer : ExternalDesktopAction
}

sealed interface ExternalDesktopCommand {
    data class OpenRequest(val requestId: String) : ExternalDesktopCommand
    data class PrepareRequestAsNext(val requestId: String) : ExternalDesktopCommand
    data class AddRequestToQueue(val requestId: String) : ExternalDesktopCommand
    data class SaveRequestOffline(val requestId: String) : ExternalDesktopCommand
    data class PlayOfflineCopy(val requestId: String) : ExternalDesktopCommand
    data class RemoveOfflineCopy(val requestId: String) : ExternalDesktopCommand
    data object RefreshOfflineLibrary : ExternalDesktopCommand
    data object LoadBibleBooks : ExternalDesktopCommand
    data class LoadBibleChapter(val bookSlug: String, val chapter: Int) : ExternalDesktopCommand
    data class SelectBibleVersion(val versionId: String) : ExternalDesktopCommand
    data class RemoteControl(val action: RemoteControlAction) : ExternalDesktopCommand
}

data class ExternalDesktopCommandEnvelope internal constructor(val id: Long, val command: ExternalDesktopCommand)

/**
 * Process-lifetime at-least-once delivery. Commands remain pending until complete(); Activity
 * cancellation releases the claim for a recreated collector. Process death is not covered.
 */
object ExternalDesktopActionBus {
    private val lock = Any()
    private val pending = ArrayDeque<ExternalDesktopCommandEnvelope>()
    private val sequence = AtomicLong(1L)
    private var claimedId: Long? = null
    private val wakeups = Channel<Unit>(Channel.CONFLATED)

    fun dispatch(action: ExternalDesktopAction): Boolean {
        DesktopRepository.reduce(action)
        return true
    }

    fun dispatch(command: ExternalDesktopCommand): Boolean {
        synchronized(lock) { pending.addLast(ExternalDesktopCommandEnvelope(sequence.getAndIncrement(), command)) }
        wakeups.trySend(Unit)
        return true
    }

    suspend fun receive(): ExternalDesktopCommandEnvelope {
        while (true) {
            val item = synchronized(lock) {
                if (claimedId == null) pending.firstOrNull()?.also { claimedId = it.id } else null
            }
            if (item != null) return item
            wakeups.receive()
        }
    }

    fun complete(envelope: ExternalDesktopCommandEnvelope): Boolean {
        val removed = synchronized(lock) {
            if (claimedId != envelope.id || pending.firstOrNull()?.id != envelope.id) false
            else {
                pending.removeFirst()
                claimedId = null
                true
            }
        }
        if (removed) wakeups.trySend(Unit)
        return removed
    }

    fun release(envelope: ExternalDesktopCommandEnvelope): Boolean {
        val released = synchronized(lock) {
            if (claimedId == envelope.id) { claimedId = null; true } else false
        }
        if (released) wakeups.trySend(Unit)
        return released
    }

    suspend fun acknowledgeAfter(envelope: ExternalDesktopCommandEnvelope, operation: Job?): Boolean {
        operation?.join()
        // Job.join() waits but does not rethrow handler failure. Never ACK a cancelled/failed Job.
        if (operation?.isCancelled == true) return false
        return complete(envelope)
    }

    internal fun pendingCountForTest(): Int = synchronized(lock) { pending.size }

    suspend fun consumeNext(
        readiness: ExternalDesktopCommandReadiness,
        handler: (ExternalDesktopCommand) -> Job?
    ): Boolean {
        val envelope = receive()
        var acknowledged = false
        try {
            readiness.await(envelope.command)
            acknowledged = acknowledgeAfter(envelope, handler(envelope.command))
            return acknowledged
        } finally {
            if (!acknowledged) release(envelope)
        }
    }
}

class ExternalDesktopCommandReadiness {
    private val lock = Any()
    private var generation = 0L
    private var requestsReady = CompletableDeferred<Unit>()
    private var offlineReady = CompletableDeferred<Unit>()
    private var remoteReady = CompletableDeferred<Unit>()

    /** Start a fresh Activity data-loading session without stranding existing waiters. */
    fun beginActivitySession() {
        synchronized(lock) {
            generation += 1L
            requestsReady.complete(Unit)
            offlineReady.complete(Unit)
            remoteReady.complete(Unit)
            requestsReady = CompletableDeferred()
            offlineReady = CompletableDeferred()
            remoteReady = CompletableDeferred()
        }
    }

    fun markRequestsReady() { synchronized(lock) { requestsReady.complete(Unit) } }
    fun markOfflineReady() { synchronized(lock) { offlineReady.complete(Unit) } }
    fun markRemoteReady() { synchronized(lock) { remoteReady.complete(Unit) } }

    suspend fun await(command: ExternalDesktopCommand) {
        val gate = when (command) {
            is ExternalDesktopCommand.OpenRequest,
            is ExternalDesktopCommand.PrepareRequestAsNext,
            is ExternalDesktopCommand.AddRequestToQueue,
            is ExternalDesktopCommand.SaveRequestOffline -> Gate.REQUESTS
            is ExternalDesktopCommand.PlayOfflineCopy,
            is ExternalDesktopCommand.RemoveOfflineCopy,
            ExternalDesktopCommand.RefreshOfflineLibrary -> Gate.OFFLINE
            ExternalDesktopCommand.LoadBibleBooks,
            is ExternalDesktopCommand.LoadBibleChapter,
            is ExternalDesktopCommand.SelectBibleVersion -> return
            is ExternalDesktopCommand.RemoteControl -> Gate.REMOTE
        }
        while (true) {
            val (observedGeneration, deferred) = synchronized(lock) {
                generation to when (gate) {
                    Gate.REQUESTS -> requestsReady
                    Gate.OFFLINE -> offlineReady
                    Gate.REMOTE -> remoteReady
                }
            }
            deferred.await()
            if (synchronized(lock) { generation == observedGeneration }) return
        }
    }

    private enum class Gate { REQUESTS, OFFLINE, REMOTE }
}


class ExternalDesktopCommandConsumer(
    private val readiness: ExternalDesktopCommandReadiness
) {
    suspend fun consumeNext(handler: (ExternalDesktopCommand) -> Job?): Boolean =
        ExternalDesktopActionBus.consumeNext(readiness, handler)
}
