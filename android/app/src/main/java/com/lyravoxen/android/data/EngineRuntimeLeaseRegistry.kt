package com.lyravoxen.android.data

import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.atomic.AtomicInteger
import kotlinx.coroutines.sync.Semaphore

/**
 * Cancellation-safe runtime leases. acquire() suspends without blocking a worker thread; if a
 * coroutine is cancelled while waiting, it never releases a permit owned by another operation.
 * Promotion uses tryAcquireForMutation() and fails closed while any inference lease is active.
 */
class EngineRuntimeLeaseRegistry {
    private val semaphores = mutableMapOf<String, Semaphore>()
    private val activeLeaseCounts = mutableMapOf<String, AtomicInteger>()

    suspend fun acquire(runtimeId: String): Lease {
        require(runtimeId.isNotBlank()) { "Runtime ID is required." }
        val semaphore = semaphoreFor(runtimeId)
        semaphore.acquire()
        return createLease(runtimeId, semaphore)
    }

    fun tryAcquireForMutation(runtimeId: String): Lease? {
        require(runtimeId.isNotBlank()) { "Runtime ID is required." }
        val semaphore = semaphoreFor(runtimeId)
        if (!semaphore.tryAcquire()) return null
        return createLease(runtimeId, semaphore)
    }

    fun activeLeaseCount(runtimeId: String): Int =
        synchronized(activeLeaseCounts) { activeLeaseCounts[runtimeId]?.get() ?: 0 }

    fun isLeased(runtimeId: String): Boolean = activeLeaseCount(runtimeId) > 0

    /** Runs a short filesystem mutation while holding the exclusive runtime permit. */
    fun <T : Any> withExclusiveMutation(runtimeId: String, action: () -> T): T? {
        val lease = tryAcquireForMutation(runtimeId) ?: return null
        return try {
            action()
        } finally {
            lease.close()
        }
    }

    private fun semaphoreFor(runtimeId: String): Semaphore = synchronized(semaphores) {
        semaphores.getOrPut(runtimeId) { Semaphore(1) }
    }

    private fun createLease(runtimeId: String, semaphore: Semaphore): Lease {
        val count = synchronized(activeLeaseCounts) {
            activeLeaseCounts.getOrPut(runtimeId) { AtomicInteger(0) }
        }
        count.incrementAndGet()
        return Lease {
            count.decrementAndGet()
            semaphore.release()
        }
    }

    class Lease internal constructor(
        private val releaseAction: () -> Unit
    ) : AutoCloseable {
        private val closed = AtomicBoolean(false)

        override fun close() {
            if (closed.compareAndSet(false, true)) releaseAction()
        }
    }
}
