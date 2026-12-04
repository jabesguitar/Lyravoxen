package com.lyravoxen.android.data

import java.io.Closeable
import java.util.concurrent.atomic.AtomicBoolean

/**
 * Reference-counted lifecycle leases around a single process-wide monitor.
 * The monitor starts for the first owner and stops only after the last owner releases.
 */
internal class PowerMonitorLeaseCounter(
    private val onFirstLease: () -> Unit,
    private val onLastLeaseReleased: () -> Unit
) {
    private val lock = Any()
    private var activeLeases = 0

    fun acquire(): Closeable {
        synchronized(lock) {
            if (activeLeases == 0) onFirstLease()
            activeLeases += 1
        }

        val closed = AtomicBoolean(false)
        return Closeable {
            if (closed.compareAndSet(false, true)) {
                synchronized(lock) {
                    check(activeLeases > 0) { "Power monitor lease count underflow" }
                    activeLeases -= 1
                    if (activeLeases == 0) onLastLeaseReleased()
                }
            }
        }
    }

    internal fun activeLeaseCountForTest(): Int = synchronized(lock) { activeLeases }
}
