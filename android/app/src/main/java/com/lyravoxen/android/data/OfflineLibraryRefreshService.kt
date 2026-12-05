package com.lyravoxen.android.data

import android.net.Uri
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
 * Process-owned refresh and mutation pipeline for the offline request library.
 *
 * Every accepted operation is launched in the Application graph scope. Cancelling an Activity's
 * waiter therefore does not cancel a download/import already accepted by this service.
 */
data class OfflineLibrarySnapshot(
    val copies: List<OfflineRequestCopy> = emptyList(),
    val unavailableIds: Set<String> = emptySet(),
    val storageWarning: String? = null,
    val refreshedAtMillis: Long? = null,
    val expiredRemovedCount: Int = 0
)

sealed interface OfflineMutationResult {
    data class Saved(
        val copy: OfflineRequestCopy,
        val snapshot: OfflineLibrarySnapshot
    ) : OfflineMutationResult

    data class Failed(val reason: String) : OfflineMutationResult

    /**
     * The Store committed the new bytes/record, but strict readback did not finish.
     * The caller must not retry the transfer blindly; a later refresh can recover the entry.
     */
    data class RecoveryRequired(
        val copy: OfflineRequestCopy,
        val reason: String
    ) : OfflineMutationResult
}

class OfflineLibraryRefreshService(
    private val store: OfflineRequestStore,
    private val processScope: CoroutineScope,
    private val ioDispatcher: kotlinx.coroutines.CoroutineDispatcher = Dispatchers.IO,
    private val phoneBoxCatalogBridge: PhoneBoxOfflineLibraryCatalogBridge? = null
) {
    private val refreshMutex = Mutex()
    private val mutableSnapshots = MutableStateFlow(OfflineLibrarySnapshot())
    val snapshots: StateFlow<OfflineLibrarySnapshot> = mutableSnapshots.asStateFlow()

    /**
     * A waiter may be cancelled with its Activity, but the actual refresh belongs to processScope
     * and continues. Failures are rethrown so command consumers cannot ACK a failed refresh.
     */
    suspend fun refresh(): OfflineLibrarySnapshot = processScope.async {
        refreshMutex.withLock {
            try {
                val refresh = withContext(ioDispatcher) {
                    store.refreshResult().also { result ->
                        phoneBoxCatalogBridge?.sync(result.copies)
                    }
                }
                publish(refresh.copies, refresh.expiredRemovedCount)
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

    /** Download a direct HTTPS audio file under the process scope and refresh after commit. */
    suspend fun saveDirectAudio(
        requestId: String,
        title: String,
        sourceUrl: String,
        ttlDays: Int
    ): OfflineMutationResult = processScope.async {
        mutate {
            store.saveDirectAudio(requestId, title, sourceUrl, ttlDays).getOrThrow()
        }
    }.await()

    /** Import a SAF URI only after the UI has confirmed a persistable read grant. */
    suspend fun importAudio(
        requestId: String,
        title: String,
        uri: Uri,
        ttlDays: Int
    ): OfflineMutationResult = processScope.async {
        mutate {
            store.importAudio(requestId, title, uri, ttlDays).getOrThrow()
        }
    }.await()

    private suspend fun mutate(operation: suspend () -> OfflineRequestCopy): OfflineMutationResult =
        refreshMutex.withLock {
            val saved = try {
                withContext(ioDispatcher) { operation() }
            } catch (cancelled: CancellationException) {
                throw cancelled
            } catch (error: Exception) {
                mutableSnapshots.value = mutableSnapshots.value.copy(
                    storageWarning = store.storageWarning() ?: error.message
                )
                return@withLock OfflineMutationResult.Failed(
                    error.message ?: "Não foi possível concluir a operação offline."
                )
            }

            try {
                val refresh = withContext(ioDispatcher) {
                    store.refreshResult().also { result ->
                        phoneBoxCatalogBridge?.sync(result.copies)
                    }
                }
                val snapshot = publish(refresh.copies, refresh.expiredRemovedCount)
                val visibleCopy = snapshot.copies.firstOrNull { it.requestId == saved.requestId }
                    ?: return@withLock OfflineMutationResult.RecoveryRequired(
                        saved,
                        "A cópia foi gravada, mas ainda não apareceu na leitura estrita. Atualize a biblioteca antes de tentar novamente."
                    )
                OfflineMutationResult.Saved(visibleCopy, snapshot)
            } catch (cancelled: CancellationException) {
                throw cancelled
            } catch (error: Exception) {
                mutableSnapshots.value = mutableSnapshots.value.copy(
                    storageWarning = store.storageWarning()
                        ?: error.message
                        ?: "A cópia foi gravada, mas a leitura de confirmação falhou."
                )
                OfflineMutationResult.RecoveryRequired(
                    saved,
                    "A cópia foi gravada, mas a confirmação do catálogo falhou. Os bytes foram preservados; atualize a biblioteca antes de tentar novamente."
                )
            }
        }

    private fun publish(
        copies: List<OfflineRequestCopy>,
        expiredRemovedCount: Int
    ): OfflineLibrarySnapshot = OfflineLibrarySnapshot(
        copies = copies.toList(),
        // refreshResult/allStrict only exposes files that passed existence/size/SHA-256 checks.
        unavailableIds = emptySet(),
        storageWarning = store.storageWarning(),
        refreshedAtMillis = System.currentTimeMillis(),
        expiredRemovedCount = expiredRemovedCount
    ).also { mutableSnapshots.value = it }
}
