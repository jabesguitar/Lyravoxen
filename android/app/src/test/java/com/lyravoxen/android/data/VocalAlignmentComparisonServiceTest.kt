package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test

class VocalAlignmentComparisonServiceTest {
    private fun cue(
        start: Double,
        text: String,
        section: String = "",
        occurrence: String = "",
        layer: String = "lead"
    ) = WordCue(
        startSeconds = start,
        endSeconds = start + 0.3,
        text = text,
        sectionId = section,
        occurrenceId = occurrence,
        layer = if (section.isBlank() && occurrence.isBlank()) "" else layer
    )

    @Test
    fun matchesSecondRepeatedChorusByOccurrenceInsteadOfFirstIdenticalWord() {
        val original = listOf(
            cue(10.0, "Amém", "chorus", "chorus_01"),
            cue(40.0, "Amém", "chorus", "chorus_02")
        )
        val vocal = listOf(cue(40.1, "Amém", "chorus", "chorus_02"))
        val report = VocalAlignmentComparisonService.compare(original, vocal)
        assertTrue(report.isComparable)
        assertEquals(1, report.matchedWordCount)
        assertEquals(1, report.missingFromVocalCount)
        assertEquals(1, report.wordDeltas.single().originalIndex)
        assertEquals(0, report.wordDeltas.single().vocalIndex)
        assertTrue(report.requiresHumanReview)
    }

    @Test
    fun doesNotCrossMatchLeadAndBackingLayers() {
        val original = listOf(cue(40.0, "Amém", "chorus", "chorus_02", "lead"))
        val vocal = listOf(cue(40.1, "Amém", "chorus", "chorus_02", "backing_1"))
        val report = VocalAlignmentComparisonService.compare(original, vocal)
        assertFalse(report.isComparable)
        assertEquals(0, report.matchedWordCount)
        assertEquals(1, report.missingFromVocalCount)
        assertEquals(1, report.extraInVocalCount)
    }

    @Test
    fun keepsLegacyTokenOnlyComparisonWhenNoOccurrenceIdentityExists() {
        val original = listOf(cue(1.0, "Glória"), cue(2.0, "Amém"))
        val vocal = listOf(cue(1.1, "Gloria"), cue(2.1, "Amém"))
        val report = VocalAlignmentComparisonService.compare(original, vocal)
        assertTrue(report.isComparable)
        assertEquals(2, report.matchedWordCount)
        assertEquals(100.0, report.wordDeltas.first().startDeltaMilliseconds, 0.0001)
    }

    @Test
    fun rejectsIncompleteIdentityAcrossEitherTimeline() {
        val original = listOf(cue(1.0, "Glória", "verse", "verse_01"))
        val vocal = listOf(WordCue(1.1, 1.4, "Gloria", sectionId = "verse", occurrenceId = "", layer = "lead"))
        val report = VocalAlignmentComparisonService.compare(original, vocal)
        assertFalse(report.isComparable)
        assertTrue(report.issues.single().contains("every cue"))
    }

    @Test
    fun rejectsInvalidTimelineAndEmptyOrOversizedInputs() {
        val overlapping = listOf(
            WordCue(1.0, 2.0, "Glória"),
            WordCue(1.5, 1.8, "Amém")
        )
        assertFalse(VocalAlignmentComparisonService.compare(overlapping, overlapping).isComparable)
        assertFalse(VocalAlignmentComparisonService.compare(emptyList(), listOf(cue(1.0, "Amém"))).isComparable)
        val oversized = List(VocalAlignmentComparisonService.MAXIMUM_CUE_COUNT + 1) {
            cue(it.toDouble(), "Amém")
        }
        assertFalse(VocalAlignmentComparisonService.compare(oversized, oversized).isComparable)
    }

    @Test
    fun calculatesBoundaryPercentilesAndDriftWithoutApprovingAutomatically() {
        val original = listOf(cue(1.0, "Glória"), cue(2.0, "Amém"))
        val vocal = listOf(cue(1.1, "Gloria"), cue(2.2, "Amém"))
        val report = VocalAlignmentComparisonService.compare(original, vocal)
        assertTrue(report.isComparable)
        assertNotNull(report.medianBoundaryDeltaMilliseconds)
        assertNotNull(report.p95BoundaryDeltaMilliseconds)
        assertEquals(200.0, report.maximumBoundaryDeltaMilliseconds!!, 0.0001)
        assertEquals(100.0, report.initialStartOffsetMilliseconds!!, 0.0001)
        assertEquals(200.0, report.finalStartOffsetMilliseconds!!, 0.0001)
        assertEquals(100.0, report.cumulativeDriftMilliseconds!!, 0.0001)
        assertTrue(report.requiresHumanReview)
    }

    @Test
    fun validatorAllowsOnlyConfiguredSmallOverlap() {
        val smallOverlap = listOf(
            WordCue(1.0, 2.0, "Glória"),
            WordCue(1.95, 2.3, "Amém")
        )
        val largeOverlap = listOf(
            WordCue(1.0, 2.0, "Glória"),
            WordCue(1.80, 2.3, "Amém")
        )
        assertTrue(WordCueTimelineValidator.isValid(smallOverlap))
        assertFalse(WordCueTimelineValidator.isValid(largeOverlap))
        assertFalse(WordCueTimelineValidator.isValid(smallOverlap, 0.6))
    }

    @Test
    fun normalizesAccentedPortugueseAndRejectsMultipleWords() {
        assertEquals("gloria", VocalAlignmentComparisonService.normalizeToken("Glória!"))
        val multiword = listOf(WordCue(1.0, 1.5, "Glória eterna"))
        val punctuationSeparated = listOf(WordCue(1.0, 1.5, "Glória-eterna"))
        assertFalse(VocalAlignmentComparisonService.compare(multiword, multiword).isComparable)
        assertFalse(VocalAlignmentComparisonService.compare(punctuationSeparated, punctuationSeparated).isComparable)
    }

    @Test
    fun preservesOccurrenceNumbersAndStanzaBoundaries() {
        val occurrences = LyricOccurrenceIndexer.index("Amém, amém!\n\nGlória\nLuz")
        assertEquals(4, occurrences.size)
        assertEquals(1, occurrences[0].occurrenceNumber)
        assertEquals(2, occurrences[1].occurrenceNumber)
        assertEquals(0, occurrences[0].stanzaIndex)
        assertEquals(1, occurrences[2].stanzaIndex)
        assertEquals(1, occurrences[3].stanzaIndex)
        assertEquals("amem", occurrences[0].normalizedText)
    }
}
