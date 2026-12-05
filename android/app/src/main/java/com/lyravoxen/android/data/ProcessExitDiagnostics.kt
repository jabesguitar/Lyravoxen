package com.lyravoxen.android.data

import android.app.ActivityManager
import android.app.ApplicationExitInfo
import android.content.Context
import android.os.Build
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

/**
 * Minimal, local-only view of historical process exits.
 *
 * Descriptions, trace streams, package arguments and other potentially sensitive payloads are
 * deliberately excluded. The query is bounded and runs on Dispatchers.IO.
 */
internal data class ProcessExitDiagnostic(
    val timestampMs: Long,
    val reasonCode: Int,
    val reasonLabel: String,
    val status: Int,
    val pssKb: Long,
    val rssKb: Long,
    val importance: Int
) {
    fun toSafeLogLine(): String =
        "timestampMs=$timestampMs reason=$reasonLabel status=$status pssKb=$pssKb rssKb=$rssKb importance=$importance"
}

internal object ProcessExitDiagnostics {
    const val DEFAULT_MAX_ENTRIES = 5
    const val MAX_ENTRIES = 10

    suspend fun readLatest(
        context: Context,
        maxEntries: Int = DEFAULT_MAX_ENTRIES
    ): List<ProcessExitDiagnostic> {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.R) return emptyList()
        val limit = maxEntries.coerceIn(1, MAX_ENTRIES)
        val appContext = context.applicationContext
        return withContext(Dispatchers.IO) {
            queryOrFallback(emptyList()) {
                val activityManager = appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
                activityManager.getHistoricalProcessExitReasons(appContext.packageName, 0, limit)
                    .take(limit)
                    .map { info ->
                        ProcessExitDiagnostic(
                            timestampMs = info.timestamp.coerceAtLeast(0L),
                            reasonCode = info.reason,
                            reasonLabel = reasonLabel(info.reason),
                            status = info.status,
                            pssKb = info.pss.coerceAtLeast(0L),
                            rssKb = info.rss.coerceAtLeast(0L),
                            importance = info.importance
                        )
                    }
            }
        }
    }

    internal suspend fun <T> queryOrFallback(fallback: T, query: suspend () -> T): T =
        try {
            query()
        } catch (cancelled: CancellationException) {
            throw cancelled
        } catch (_: Exception) {
            fallback
        }

    internal fun reasonLabel(reason: Int): String = when (reason) {
        0 -> "unknown"
        1 -> "self-exit"
        2 -> "signaled"
        3 -> "low-memory"
        4 -> "crash"
        5 -> "native-crash"
        6 -> "anr"
        7 -> "initialization-failure"
        8 -> "permission-change"
        9 -> "excessive-resource-usage"
        10 -> "user-requested"
        11 -> "user-stopped"
        12 -> "dependency-died"
        13 -> "other"
        else -> "unrecognized"
    }
}
