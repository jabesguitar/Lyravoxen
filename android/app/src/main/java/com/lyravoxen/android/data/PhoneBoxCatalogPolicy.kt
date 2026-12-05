package com.lyravoxen.android.data

enum class PhoneBoxContentOwnership {
    APP_MANAGED_COPY,
    USER_ORIGINAL,
    PROVIDER_REFERENCE
}

data class PhoneBoxCatalogEntry(
    val id: String,
    val sha256: String,
    val sizeBytes: Long,
    val expiresAtEpochMs: Long,
    val pinned: Boolean,
    val ownership: PhoneBoxContentOwnership,
    val contentUri: String = "",
    val displayName: String = "",
    val mimeType: String = ""
)

/**
 * Pure catalog/expiry rules. It identifies eligible app-owned copies; it never deletes files.
 * Existing OfflineLibrary TTL remains authoritative for offline request copies.
 */
object PhoneBoxCatalogPolicy {
    private val allowedTtlDays = setOf(7, 14, 30)
    private const val MILLIS_PER_DAY = 86_400_000L

    fun expiryAt(savedAtEpochMs: Long, ttlDays: Int): Long {
        require(ttlDays in allowedTtlDays) { "TTL must be 7, 14 or 30 days" }
        require(savedAtEpochMs >= 0L)
        require(savedAtEpochMs <= Long.MAX_VALUE - ttlDays.toLong() * MILLIS_PER_DAY)
        return savedAtEpochMs + ttlDays.toLong() * MILLIS_PER_DAY
    }

    fun findDuplicate(
        candidate: PhoneBoxCatalogEntry,
        entries: List<PhoneBoxCatalogEntry>
    ): PhoneBoxCatalogEntry? {
        if (candidate.sha256.length != 64 || candidate.sizeBytes <= 0L) return null
        return entries.firstOrNull {
            it.id != candidate.id &&
                it.sizeBytes == candidate.sizeBytes &&
                it.sha256.equals(candidate.sha256, ignoreCase = true)
        }
    }

    fun eligibleForExpiry(
        entries: List<PhoneBoxCatalogEntry>,
        nowEpochMs: Long
    ): List<PhoneBoxCatalogEntry> = entries.filter { entry ->
        entry.ownership == PhoneBoxContentOwnership.APP_MANAGED_COPY &&
            !entry.pinned &&
            entry.expiresAtEpochMs > 0L &&
            entry.expiresAtEpochMs <= nowEpochMs
    }
}
