package com.lyravoxen.android.data

import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.CompletableDeferred
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.ExperimentalCoroutinesApi
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.MutableSharedFlow
import kotlinx.coroutines.flow.asSharedFlow
import kotlinx.coroutines.isActive
import kotlinx.coroutines.launch
import kotlinx.coroutines.currentCoroutineContext

/**
 * One process-owned consumer for external-desktop commands.
 *
 * The coordinator owns claiming/acknowledging the process queue, but does not retain an Activity
 * or UI callback. A currently resumed MainActivity subscribes to pendingCommands and responds with
 * the operation Job. If that Activity is destroyed, its Job is cancelled, the envelope is released,
 * and the next Activity can receive it again.
 *
 * At most one envelope is in flight. replay=1 is therefore sufficient while no UI collector exists.
 */
class PendingDesktopCommand internal constructor(
    val envelope: ExternalDesktopCommandEnvelope,
    private val response: CompletableDeferred<Job?>
) {
    val command: ExternalDesktopCommand get() = envelope.command

    internal fun respond(operation: Job?): Boolean = response.complete(operation)
    internal fun fail(error: Throwable): Boolean = response.completeExceptionally(error)
}

class DesktopCommandCoordinator(
    private val readiness: ExternalDesktopCommandReadiness,
    private val processScope: CoroutineScope
) {
    private val mutablePending = MutableSharedFlow<PendingDesktopCommand>(replay = 1)
    val pendingCommands = mutablePending.asSharedFlow()

    private val startLock = Any()
    private var consumerJob: Job? = null

    internal val isRunning: Boolean
        get() = synchronized(startLock) { consumerJob?.isActive == true }

    fun start() {
        synchronized(startLock) {
            if (consumerJob?.isActive == true) return
            consumerJob = processScope.launch { consumeLoop() }
        }
    }

    @OptIn(ExperimentalCoroutinesApi::class)
    private suspend fun consumeLoop() {
        var failures = 0
        while (currentCoroutineContext().isActive) {
            val envelope = ExternalDesktopActionBus.receive()
            var acknowledged = false
            try {
                readiness.await(envelope.command)
                val response = CompletableDeferred<Job?>()
                mutablePending.emit(PendingDesktopCommand(envelope, response))
                val operation = response.await()
                acknowledged = ExternalDesktopActionBus.acknowledgeAfter(envelope, operation)
                failures = if (acknowledged) 0 else failures + 1
            } catch (cancelled: CancellationException) {
                throw cancelled
            } catch (_: Throwable) {
                failures += 1
            } finally {
                mutablePending.resetReplayCache()
                if (!acknowledged) ExternalDesktopActionBus.release(envelope)
            }
            if (!acknowledged) delay((250L shl (failures - 1).coerceIn(0, 4)).coerceAtMost(4_000L))
        }
    }
}
