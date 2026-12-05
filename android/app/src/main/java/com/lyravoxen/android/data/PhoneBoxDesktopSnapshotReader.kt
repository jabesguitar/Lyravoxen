package com.lyravoxen.android.data

import android.content.Context

data class PhoneBoxDesktopSnapshot(
    val totalBytes: Long,
    val availableBytes: Long,
    val reservedFreeBytes: Long,
    val recommendedQuotaBytes: Long,
    val cataloguedManagedBytes: Long,
    val catalogEntryCount: Int,
    val catalogValid: Boolean,
    val catalogWarning: String?,
    val storageStatus: PhoneBoxStorageStatus,
    val locationStatus: PhoneBoxLocationStatus,
    val externalCanRead: Boolean,
    val externalCanWrite: Boolean
)

/** Read-only aggregate used by DesktopWorkspace; OfflineLibrary remains the content authority. */
class PhoneBoxDesktopSnapshotReader(context: Context) {
    private val appContext = context.applicationContext
    private val storageReader = PhoneBoxStorageSnapshotReader(appContext)
    private val catalogStore = PhoneBoxCatalogStore(appContext)
    private val locationStore = PhoneBoxLocationStore(appContext)

    fun read(tier: PhoneBoxPerformanceTier = PhoneBoxPerformanceTier.LITE): PhoneBoxDesktopSnapshot {
        val storage = storageReader.read(tier)
        val catalog = catalogStore.read()
        val entries = if (catalog.isValid) catalog.entries else emptyList()
        val managedBytes = entries.asSequence()
            .filter { it.ownership == PhoneBoxContentOwnership.APP_MANAGED_COPY }
            .fold(0L) { total, entry ->
                if (Long.MAX_VALUE - total < entry.sizeBytes) Long.MAX_VALUE else total + entry.sizeBytes
            }
        val status = PhoneBoxStoragePolicy.status(
            availableBytes = storage.availableBytes,
            usedBytes = managedBytes,
            quotaBytes = storage.recommendation.recommendedQuotaBytes,
            reservedFreeBytes = storage.recommendation.reservedFreeBytes
        )
        val location = locationStore.current()
        return PhoneBoxDesktopSnapshot(
            totalBytes = storage.totalBytes,
            availableBytes = storage.availableBytes,
            reservedFreeBytes = storage.recommendation.reservedFreeBytes,
            recommendedQuotaBytes = storage.recommendation.recommendedQuotaBytes,
            cataloguedManagedBytes = managedBytes,
            catalogEntryCount = entries.size,
            catalogValid = catalog.isValid,
            catalogWarning = catalog.error,
            storageStatus = status,
            locationStatus = location.status,
            externalCanRead = location.canRead,
            externalCanWrite = location.canWrite
        )
    }
}
