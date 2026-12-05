package com.lyravoxen.android.data

import android.content.Context
import com.lyravoxen.android.LyravoxenApplication
import androidx.work.CoroutineWorker
import androidx.work.ExistingPeriodicWorkPolicy
import androidx.work.PeriodicWorkRequestBuilder
import androidx.work.WorkManager
import androidx.work.WorkerParameters
import androidx.work.workDataOf
import kotlinx.coroutines.CancellationException
import java.util.concurrent.TimeUnit

/**
 * Performs local expiry cleanup independently of the UI and network connection.
 * OfflineRequestStore remains the source of truth and confines deletion to app-private storage.
 */
class OfflineRequestCleanupWorker(
    appContext: Context,
    params: WorkerParameters
) : CoroutineWorker(appContext, params) {
    override suspend fun doWork(): Result {
        return try {
            // Reuse the Application-owned service/store so scheduled cleanup and UI refresh
            // serialize through the same process scope, mutex and StateFlow snapshot.
            val graph = (applicationContext.applicationContext as LyravoxenApplication).graph
            val snapshot = graph.offlineLibraryRefreshService.refresh()
            Result.success(workDataOf(KEY_REMOVED_COUNT to snapshot.expiredRemovedCount))
        } catch (cancelled: CancellationException) {
            throw cancelled
        } catch (_: Exception) {
            // Storage may be temporarily unavailable. Keep the catalog and retry safely.
            Result.retry()
        }
    }

    companion object {
        const val WORK_NAME = "lyravoxen_offline_request_cleanup"
        const val KEY_REMOVED_COUNT = "removed_count"
        const val REPEAT_INTERVAL_HOURS = 24L
    }
}

/** Idempotent scheduler. KEEP prevents duplicate periodic jobs across app launches. */
object OfflineRequestCleanupScheduler {
    fun ensureScheduled(context: Context) {
        val request = PeriodicWorkRequestBuilder<OfflineRequestCleanupWorker>(
            OfflineRequestCleanupWorker.REPEAT_INTERVAL_HOURS,
            TimeUnit.HOURS
        ).build()
        WorkManager.getInstance(context.applicationContext).enqueueUniquePeriodicWork(
            OfflineRequestCleanupWorker.WORK_NAME,
            ExistingPeriodicWorkPolicy.KEEP,
            request
        )
    }
}
