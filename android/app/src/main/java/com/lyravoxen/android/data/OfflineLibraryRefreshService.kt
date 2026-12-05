package com.lyravoxen.android.data

import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

/**
 * Process-owned refresh pipeline for the offline request library.
 *
 * Refresh work is launched in the Application graph scope, not the caller's Activity scope.
 * Cancelling an Activity's waiter therefore does not cancel the catalog verification/cleanup.
 * The same OfflineRequestStore instance is used by saves, imports, removals and playback.
 */
data class OfflineLibrarySnapshot(
    val copies: List<OfflineRequestCopy> = emptyList(),
    val unavailableIds: Set<String> = emptySet(),
    val storageWarning: String? = null,
    val refreshedAtMillis: Long? = null,
    val expiredRemovedCount: Int = 0
)

class OfflineLibraryRefreshService(
    private val store: OfflineRequestStore,
    private val processScope: CoroutineScope,
    private val ioDispatcher: kotlinx.coroutines.CoroutineDispatcher = Dispatchers.IO
) {
    private val refreshMutex = Mutex()
    private val mutableSnapshots = MutableStateFlow(OfflineLibrarySnapshot())
    val snapshots: StateFlow<OfflineLibrarySnapshot> = mutableSnapshots.asStateFlow()

    /**
     * A waiter may be cancelled with its Activity, but the actual refresh belongs to processScope
     * and continues. Failures are rethrown so DesktopCommandCoordinator never ACKs a failed refresh.
     */
    suspend fun refresh(): OfflineLibrarySnapshot = processScope.async {
        refreshMutex.withLock {
            try {
                val refresh = withContext(ioDispatcher) { store.refreshResult() }
                OfflineLibrarySnapshot(
                    copies = refresh.copies.toList(),
                    // allStrict() only exposes files that passed existence/size/SHA-256 checks.
                    unavailableIds = emptySet(),
                    storageWarning = store.storageWarning(),
                    refreshedAtMillis = System.currentTimeMillis(),
                    expiredRemovedCount = refresh.expiredRemovedCount
                ).also { mutableSnapshots.value = it }
            } catch (cancelled: CancellationException) {
                throw cancelled
            } catch (error: Exception) {
                // Preserve the last known-good list; never publish a false empty library on I/O failure.
                mutableSnapshots.value = mutableSnapshots.value.copy(
                    storageWarning = store.storageWarning()
                        ?: error.message
                        ?: "Não foi possível atualizar a biblioteca offline."
                )
                throw error
            }
        }
    }.await()
}
