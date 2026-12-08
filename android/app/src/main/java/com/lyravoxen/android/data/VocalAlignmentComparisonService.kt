package com.lyravoxen.android.data

import java.text.Normalizer
import java.util.Locale

data class VocalAlignmentWordDelta(
    val token: String,
    val originalIndex: Int,
    val vocalIndex: Int,
    val startDeltaMilliseconds: Double,
    val endDeltaMilliseconds: Double
)

data class VocalAlignmentComparisonReport(
    val isComparable: Boolean,
    val originalWordCount: Int,
    val vocalWordCount: Int,
    val matchedWordCount: Int,
    val missingFromVocalCount: Int,
    val extraInVocalCount: Int,
    val medianBoundaryDeltaMilliseconds: Double?,
    val p95BoundaryDeltaMilliseconds: Double?,
    val maximumBoundaryDeltaMilliseconds: Double?,
    val initialStartOffsetMilliseconds: Double?,
    val finalStartOffsetMilliseconds: Double?,
    val cumulativeDriftMilliseconds: Double?,
    val wordDeltas: List<VocalAlignmentWordDelta>,
    val issues: List<String>
) {
    /** Diagnostic comparison never authorizes automatic profile approval or cue application. */
    val requiresHumanReview: Boolean get() = true
}

/**
 * Compares already-produced word timelines; it does not align audio or modify cues.
 * Occurrence identity is all-or-nothing across both timelines. With no identity, legacy
 * token-only comparison remains available. The one-byte direction matrix bounds memory.
 */
object VocalAlignmentComparisonService {
    const val MAXIMUM_CUE_COUNT = 2_500
    private const val MATCH: Byte = 1
    private const val SKIP_ORIGINAL: Byte = 2
    private const val SKIP_VOCAL: Byte = 3
    private val nonAsciiAlphaNumeric = Regex("[^a-z0-9]+")

    fun compare(
        originalCues: List<WordCue>?,
        vocalCues: List<WordCue>?
    ): VocalAlignmentComparisonReport {
        val original = originalCues.orEmpty()
        val vocal = vocalCues.orEmpty()
        val issues = mutableListOf<String>()

        if (originalCues == null || vocalCues == null ||
            original.isEmpty() || original.size > MAXIMUM_CUE_COUNT ||
            vocal.isEmpty() || vocal.size > MAXIMUM_CUE_COUNT
        ) issues += "Timeline is empty or exceeds the comparison safety limit."

        if (issues.isEmpty() && !WordCueTimelineValidator.isValid(original))
            issues += "Original-mix timeline is invalid or out of order."
        if (issues.isEmpty() && !WordCueTimelineValidator.isValid(vocal))
            issues += "Vocal-stem timeline is invalid or out of order."

        val originalTokens = original.map { normalizeToken(it.text) }
        val vocalTokens = vocal.map { normalizeToken(it.text) }
        if (issues.isEmpty() &&
            (originalTokens.withIndex().any { (index, token) ->
                token.isEmpty() || token.contains(' ') || original[index].text.trim().any { it.isWhitespace() }
            } || vocalTokens.withIndex().any { (index, token) ->
                token.isEmpty() || token.contains(' ') || vocal[index].text.trim().any { it.isWhitespace() }
            })
        ) issues += "Each cue must contain exactly one normalizable word."

        val usesOccurrenceIdentity =
            original.any(::hasAnyOccurrenceIdentity) || vocal.any(::hasAnyOccurrenceIdentity)
        if (issues.isEmpty() && usesOccurrenceIdentity &&
            (original.any { !hasCompleteOccurrenceIdentity(it) } ||
                vocal.any { !hasCompleteOccurrenceIdentity(it) })
        ) issues += "When occurrence identity is used, every cue must include section_id, occurrence_id and layer."

        if (issues.isNotEmpty()) return notComparable(original.size, vocal.size, issues)

        val originalKeys = if (usesOccurrenceIdentity) {
            original.mapIndexed { index, cue -> buildOccurrenceKey(cue, originalTokens[index]) }
        } else originalTokens
        val vocalKeys = if (usesOccurrenceIdentity) {
            vocal.mapIndexed { index, cue -> buildOccurrenceKey(cue, vocalTokens[index]) }
        } else vocalTokens

        val n = original.size
        val m = vocal.size
        val directions = ByteArray(n * m)
        var nextRow = IntArray(m + 1)
        var currentRow = IntArray(m + 1)

        for (i in n - 1 downTo 0) {
            currentRow[m] = 0
            for (j in m - 1 downTo 0) {
                val cell = i * m + j
                if (originalKeys[i] == vocalKeys[j]) {
                    currentRow[j] = nextRow[j + 1] + 1
                    directions[cell] = MATCH
                } else if (nextRow[j] >= currentRow[j + 1]) {
                    currentRow[j] = nextRow[j]
                    directions[cell] = SKIP_ORIGINAL
                } else {
                    currentRow[j] = currentRow[j + 1]
                    directions[cell] = SKIP_VOCAL
                }
            }
            val previous = nextRow
            nextRow = currentRow
            currentRow = previous
        }

        val deltas = ArrayList<VocalAlignmentWordDelta>(nextRow[0])
        var originalIndex = 0
        var vocalIndex = 0
        while (originalIndex < n && vocalIndex < m) {
            when (directions[originalIndex * m + vocalIndex]) {
                MATCH -> {
                    val originalCue = original[originalIndex]
                    val vocalCue = vocal[vocalIndex]
                    deltas += VocalAlignmentWordDelta(
                        token = originalTokens[originalIndex],
                        originalIndex = originalIndex,
                        vocalIndex = vocalIndex,
                        startDeltaMilliseconds = kotlin.math.abs(vocalCue.startSeconds - originalCue.startSeconds) * 1_000.0,
                        endDeltaMilliseconds = kotlin.math.abs(vocalCue.endSeconds - originalCue.endSeconds) * 1_000.0
                    )
                    originalIndex++
                    vocalIndex++
                }
                SKIP_ORIGINAL -> originalIndex++
                SKIP_VOCAL -> vocalIndex++
                else -> return notComparable(n, m, listOf("No matching word occurrences were found between timelines."))
            }
        }

        if (deltas.isEmpty())
            return notComparable(n, m, listOf("No matching word occurrences were found between timelines."))

        val boundaryDeltas = deltas
            .flatMap { listOf(it.startDeltaMilliseconds, it.endDeltaMilliseconds) }
            .sorted()
        val offsets = deltas.map { delta ->
            (vocal[delta.vocalIndex].startSeconds - original[delta.originalIndex].startSeconds) * 1_000.0
        }
        val missing = n - deltas.size
        val extra = m - deltas.size
        if (missing > 0) issues += "$missing original word occurrence(s) are missing from the vocal timeline."
        if (extra > 0) issues += "$extra extra word occurrence(s) exist in the vocal timeline."

        return VocalAlignmentComparisonReport(
            isComparable = true,
            originalWordCount = n,
            vocalWordCount = m,
            matchedWordCount = deltas.size,
            missingFromVocalCount = missing,
            extraInVocalCount = extra,
            medianBoundaryDeltaMilliseconds = percentile(boundaryDeltas, 0.50),
            p95BoundaryDeltaMilliseconds = percentile(boundaryDeltas, 0.95),
            maximumBoundaryDeltaMilliseconds = boundaryDeltas.last(),
            initialStartOffsetMilliseconds = offsets.first(),
            finalStartOffsetMilliseconds = offsets.last(),
            cumulativeDriftMilliseconds = kotlin.math.abs(offsets.last() - offsets.first()),
            wordDeltas = deltas,
            issues = issues
        )
    }

    fun normalizeToken(value: String): String {
        val decomposed = Normalizer.normalize(value, Normalizer.Form.NFD)
        return decomposed
            .filterNot { Character.getType(it) == Character.NON_SPACING_MARK.toInt() }
            .lowercase(Locale.ROOT)
            .let { nonAsciiAlphaNumeric.replace(it, " ").trim() }
    }

    private fun hasAnyOccurrenceIdentity(cue: WordCue) =
        cue.sectionId.isNotBlank() || cue.occurrenceId.isNotBlank() || cue.layer.isNotBlank()

    private fun hasCompleteOccurrenceIdentity(cue: WordCue) =
        cue.sectionId.isNotBlank() && cue.occurrenceId.isNotBlank() && cue.layer.isNotBlank()

    private fun buildOccurrenceKey(cue: WordCue, normalizedWord: String): String {
        val section = cue.sectionId.trim()
        val occurrence = cue.occurrenceId.trim()
        val layer = cue.layer.trim()
        return "${section.length}:$section${occurrence.length}:$occurrence${layer.length}:$layer${normalizedWord.length}:$normalizedWord"
    }

    private fun notComparable(
        originalCount: Int,
        vocalCount: Int,
        issues: List<String>
    ) = VocalAlignmentComparisonReport(
        isComparable = false,
        originalWordCount = originalCount,
        vocalWordCount = vocalCount,
        matchedWordCount = 0,
        missingFromVocalCount = originalCount,
        extraInVocalCount = vocalCount,
        medianBoundaryDeltaMilliseconds = null,
        p95BoundaryDeltaMilliseconds = null,
        maximumBoundaryDeltaMilliseconds = null,
        initialStartOffsetMilliseconds = null,
        finalStartOffsetMilliseconds = null,
        cumulativeDriftMilliseconds = null,
        wordDeltas = emptyList(),
        issues = issues
    )

    private fun percentile(sortedValues: List<Double>, percentile: Double): Double {
        if (sortedValues.isEmpty()) return 0.0
        val position = (sortedValues.size - 1) * percentile
        val lower = kotlin.math.floor(position).toInt()
        val upper = kotlin.math.ceil(position).toInt()
        if (lower == upper) return sortedValues[lower]
        val fraction = position - lower
        return sortedValues[lower] + (sortedValues[upper] - sortedValues[lower]) * fraction
    }
}
