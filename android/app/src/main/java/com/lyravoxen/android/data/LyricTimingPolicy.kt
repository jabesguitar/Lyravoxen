package com.lyravoxen.android.data

object LyricTimingPolicy {
    const val MAX_LEAD_OFFSET_MS = 3_000L

    fun normalize(cueTimesMs: List<Long>, blockCount: Int): List<Long> =
        List(blockCount.coerceAtLeast(0)) { index ->
            cueTimesMs.getOrNull(index)?.takeIf { it >= 0L } ?: -1L
        }

    fun normalizeLeadOffset(leadOffsetMs: Long): Long =
        leadOffsetMs.coerceIn(0L, MAX_LEAD_OFFSET_MS)

    fun activeBlock(
        cueTimesMs: List<Long>,
        positionMs: Long,
        blockCount: Int,
        leadOffsetMs: Long = 0L
    ): Int? {
        if (positionMs < 0L || blockCount <= 0) return null
        val effectivePosition = positionMs + normalizeLeadOffset(leadOffsetMs)
        val validCues = normalize(cueTimesMs, blockCount)
            .withIndex()
            .filter { it.value >= 0L }
        if (validCues.isEmpty()) return null
        return validCues
            .filter { it.value <= effectivePosition }
            .maxByOrNull { it.value }
            ?.index ?: 0
    }

    fun formatTimestamp(positionMs: Long): String {
        val totalSeconds = positionMs.coerceAtLeast(0L) / 1_000L
        return "%02d:%02d".format(totalSeconds / 60L, totalSeconds % 60L)
    }
}
