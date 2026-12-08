package com.lyravoxen.android.data

import java.text.Normalizer
import java.util.Locale

data class LyricWordOccurrence(
    val wordIndex: Int,
    val occurrenceNumber: Int,
    val text: String,
    val normalizedText: String,
    val characterStart: Int,
    val characterLength: Int,
    val lineIndex: Int = 0,
    val stanzaIndex: Int = 0,
    val sectionIndex: Int = 0,
    val sectionLabel: String? = null
)

/** Stable lexical indexing only; it does not infer audio timestamps or acoustic confidence. */
object LyricOccurrenceIndexer {
    private val wordPattern = Regex("[\\p{L}\\p{N}]+")
    private val nonAsciiAlphaNumeric = Regex("[^a-z0-9]+")

    fun index(lyrics: String?): List<LyricWordOccurrence> {
        if (lyrics.isNullOrEmpty()) return emptyList()

        val counts = mutableMapOf<String, Int>()
        val occurrences = mutableListOf<LyricWordOccurrence>()
        val lineStarts = mutableListOf(0)
        lyrics.forEachIndexed { index, character ->
            if (character == '\n') lineStarts += index + 1
        }

        var lineIndex = 0
        var stanzaIndex = 0
        var insideBlankLineRun = false
        for (match in wordPattern.findAll(lyrics)) {
            while (lineIndex + 1 < lineStarts.size && lineStarts[lineIndex + 1] <= match.range.first) {
                val previousLineStart = lineStarts[lineIndex]
                val previousLineEnd = lineStarts[lineIndex + 1]
                val isBlankLine = lyrics.substring(previousLineStart, previousLineEnd).isBlank()
                if (isBlankLine && !insideBlankLineRun) stanzaIndex++
                insideBlankLineRun = isBlankLine
                lineIndex++
            }

            val normalized = normalize(match.value)
            if (normalized.isEmpty()) continue
            val occurrenceNumber = (counts[normalized] ?: 0) + 1
            counts[normalized] = occurrenceNumber
            occurrences += LyricWordOccurrence(
                wordIndex = occurrences.size,
                occurrenceNumber = occurrenceNumber,
                text = match.value,
                normalizedText = normalized,
                characterStart = match.range.first,
                characterLength = match.value.length,
                lineIndex = lineIndex,
                stanzaIndex = stanzaIndex
            )
        }
        return occurrences
    }

    private fun normalize(value: String): String {
        val decomposed = Normalizer.normalize(value, Normalizer.Form.NFD)
        val withoutMarks = decomposed.filterNot {
            Character.getType(it) == Character.NON_SPACING_MARK.toInt()
        }.lowercase(Locale.ROOT)
        return nonAsciiAlphaNumeric.replace(withoutMarks, "")
    }
}
