package com.lyravoxen.android.data

import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.locks.ReentrantLock
import kotlin.concurrent.withLock

/**
 * Process-wide lease registry for model/runtime directories. Promotion and recovery use the same
 * lock as acquire(), so a new inference lease cannot race a directory rename.
 */
class EngineRuntimeLeaseRegistry {
    private val lock = ReentrantLock()
    private val activeLeases = mutableMapOf<String, Int>()

    fun acquire(runtimeId: String): Lease {
        require(runtimeId.isNotBlank()) { "Runtime ID is required." }
        lock.withLock {
            activeLeases[runtimeId] = (activeLeases[runtimeId] ?: 0) + 1
        }
        return Lease(this, runtimeId)
    }

    fun activeLeaseCount(runtimeId: String): Int = lock.withLock {
        activeLeases[runtimeId] ?: 0
    }

    fun isLeased(runtimeId: String): Boolean = activeLeaseCount(runtimeId) > 0

    /**
     * Executes a short filesystem mutation only while no runtime lease exists.
     * The lock remains held throughout the mutation, preventing acquire() from racing it.
     */
    fun <T : Any> withExclusiveMutation(runtimeId: String, action: () -> T): T? {
        require(runtimeId.isNotBlank()) { "Runtime ID is required." }
        return lock.withLock {
            if ((activeLeases[runtimeId] ?: 0) > 0) null else action()
        }
    }

    private fun release(runtimeId: String) {
        lock.withLock {
            val count = activeLeases[runtimeId] ?: return
            if (count <= 1) activeLeases.remove(runtimeId)
            else activeLeases[runtimeId] = count - 1
        }
    }

    class Lease internal constructor(
        private val registry: EngineRuntimeLeaseRegistry,
        private val runtimeId: String
    ) : AutoCloseable {
        private val closed = AtomicBoolean(false)

        override fun close() {
            if (closed.compareAndSet(false, true)) registry.release(runtimeId)
        }
    }
}
