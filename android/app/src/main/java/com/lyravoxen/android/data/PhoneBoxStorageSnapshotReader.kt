package com.lyravoxen.android.data

import android.content.Context
import android.os.StatFs

data class PhoneBoxStorageSnapshot(
    val totalBytes: Long,
    val availableBytes: Long,
    val recommendation: PhoneBoxQuotaRecommendation,
    val status: PhoneBoxStorageStatus
)

/** Reads the app's internal volume only; no external volume scan or storage permission is needed. */
class PhoneBoxStorageSnapshotReader(context: Context) {
    private val appContext = context.applicationContext

    fun read(tier: PhoneBoxPerformanceTier = PhoneBoxPerformanceTier.LITE): PhoneBoxStorageSnapshot {
        val stats = StatFs(appContext.filesDir.absolutePath)
        val total = stats.totalBytes.coerceAtLeast(0L)
        val available = stats.availableBytes.coerceIn(0L, total)
        val recommendation = PhoneBoxStoragePolicy.recommendQuota(total, available, tier)
        val status = PhoneBoxStoragePolicy.status(
            availableBytes = available,
            usedBytes = 0L,
            quotaBytes = 0L,
            reservedFreeBytes = recommendation.reservedFreeBytes
        )
        return PhoneBoxStorageSnapshot(total, available, recommendation, status)
    }
}
