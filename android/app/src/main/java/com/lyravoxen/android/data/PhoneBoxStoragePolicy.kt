package com.lyravoxen.android.data

enum class PhoneBoxPerformanceTier { LITE, BALANCED, PREMIUM }
enum class PhoneBoxStorageStatus { INTERNAL, LOW_SPACE, QUOTA_REACHED }

data class PhoneBoxQuotaRecommendation(
    val totalBytes: Long,
    val availableBytes: Long,
    val reservedFreeBytes: Long,
    val maximumSafeQuotaBytes: Long,
    val recommendedQuotaBytes: Long
)

data class PhoneBoxImportDecision(
    val allowed: Boolean,
    val remainingQuotaBytes: Long,
    val reason: String
)

/**
 * Conservative budget policy only. It does not allocate, scan, copy or delete storage.
 * Critical metadata remains in app-private internal storage.
 */
object PhoneBoxStoragePolicy {
    const val MIB: Long = 1024L * 1024L
    const val GIB: Long = 1024L * MIB
    private const val MINIMUM_RESERVE_BYTES: Long = 512L * MIB

    fun recommendQuota(
        totalBytes: Long,
        availableBytes: Long,
        tier: PhoneBoxPerformanceTier
    ): PhoneBoxQuotaRecommendation {
        require(totalBytes >= 0L)
        require(availableBytes >= 0L && availableBytes <= totalBytes)
        val reserve = maxOf(MINIMUM_RESERVE_BYTES, totalBytes / 8L)
        val spaceAboveReserve = (availableBytes - reserve).coerceAtLeast(0L)
        val volumeCap = totalBytes / 5L
        val maximumSafe = minOf(volumeCap, spaceAboveReserve)
        val tierCap = when (tier) {
            PhoneBoxPerformanceTier.LITE -> 512L * MIB
            PhoneBoxPerformanceTier.BALANCED -> 2L * GIB
            PhoneBoxPerformanceTier.PREMIUM -> 4L * GIB
        }
        return PhoneBoxQuotaRecommendation(
            totalBytes, availableBytes, reserve, maximumSafe, minOf(maximumSafe, tierCap)
        )
    }

    fun clampUserQuota(requestedBytes: Long, recommendation: PhoneBoxQuotaRecommendation): Long =
        requestedBytes.coerceAtLeast(0L).coerceAtMost(recommendation.maximumSafeQuotaBytes)

    fun status(
        availableBytes: Long,
        usedBytes: Long,
        quotaBytes: Long,
        reservedFreeBytes: Long
    ): PhoneBoxStorageStatus {
        require(availableBytes >= 0L && usedBytes >= 0L && quotaBytes >= 0L)
        require(reservedFreeBytes >= 0L)
        return when {
            availableBytes <= reservedFreeBytes -> PhoneBoxStorageStatus.LOW_SPACE
            quotaBytes > 0L && usedBytes >= quotaBytes -> PhoneBoxStorageStatus.QUOTA_REACHED
            else -> PhoneBoxStorageStatus.INTERNAL
        }
    }

    fun decideImport(
        requestedBytes: Long,
        availableBytes: Long,
        usedBytes: Long,
        quotaBytes: Long,
        reservedFreeBytes: Long
    ): PhoneBoxImportDecision {
        require(requestedBytes >= 0L && availableBytes >= 0L && usedBytes >= 0L)
        require(quotaBytes >= 0L && reservedFreeBytes >= 0L)
        val remaining = (quotaBytes - usedBytes).coerceAtLeast(0L)
        val freeAboveReserve = (availableBytes - reservedFreeBytes).coerceAtLeast(0L)
        val allowedBytes = minOf(remaining, freeAboveReserve)
        val allowed = requestedBytes > 0L && requestedBytes <= allowedBytes
        val reason = when {
            requestedBytes == 0L -> "Selecione um arquivo com tamanho válido."
            remaining == 0L -> "A cota do PhoneBox foi atingida."
            freeAboveReserve == 0L -> "Espaço livre reservado para o funcionamento do aparelho."
            requestedBytes > remaining -> "O arquivo ultrapassa a cota disponível do PhoneBox."
            requestedBytes > freeAboveReserve -> "O aparelho precisa manter espaço livre reservado."
            else -> "Importação permitida dentro da cota e do espaço livre."
        }
        return PhoneBoxImportDecision(allowed, remaining, reason)
    }
}
