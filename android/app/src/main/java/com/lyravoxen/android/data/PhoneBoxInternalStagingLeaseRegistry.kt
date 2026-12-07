package com.lyravoxen.android.data

/**
 * Process-wide lease registry for PhoneBox's app-private partial files.
 * Process death clears these in-memory leases; the next process may sweep abandoned files.
 */
internal object PhoneBoxInternalStagingLeaseRegistry {
    private val lock = Any()
    private val activeUris = mutableSetOf<String>()

    fun <T> withLock(block: () -> T): T = synchronized(lock) { block() }

    /** Must be called inside withLock. */
    fun registerLocked(documentUri: String) { activeUris.add(documentUri) }

    /** Must be called inside withLock. */
    fun releaseLocked(documentUri: String) { activeUris.remove(documentUri) }

    /** Must be called inside withLock. */
    fun isActiveLocked(documentUri: String): Boolean = documentUri in activeUris
}
