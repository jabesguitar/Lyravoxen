package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class CtcWordCueBuilderTest {
    private fun spans(tokens: IntArray) = tokens.mapIndexed { index, token ->
        CtcTokenSpan(token, index, index + 1, 0.8f, -0.2f)
    }

    @Test
    fun groupsPortugueseCharactersIntoIdentityAwareWordCues() {
        val tokenIds = intArrayOf(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13)
        val symbols = mapOf(
            1 to "g", 2 to "l", 3 to "o", 4 to "r", 5 to "i", 6 to "a",
            8 to "e", 9 to "t", 10 to "e", 11 to "r", 12 to "n", 13 to "a"
        )
        val alignment = CtcAlignmentResult(spans(tokenIds), -2.0f, 3)

        val result = CtcWordCueBuilder.build(
            alignment = alignment,
            tokenSymbols = symbols,
            wordDelimiterId = 7,
            frameDurationSeconds = 0.02,
            timeOffsetSeconds = 0.5,
            sectionId = "chorus",
            occurrenceId = "chorus-2",
            layer = "lead"
        )

        assertTrue(result.errors.joinToString(), result.isValid)
        assertEquals(listOf("gloria", "eterna"), result.cues.map { it.text })
        assertEquals(0.5, result.cues[0].startSeconds, 0.0001)
        assertEquals(0.62, result.cues[0].endSeconds, 0.0001)
        assertEquals(0.64, result.cues[1].startSeconds, 0.0001)
        assertEquals("chorus-2", result.cues[1].occurrenceId)
        assertEquals("lead", result.cues[1].layer)
        assertEquals(-0.2, result.cues[0].alignmentScore!!, 0.0001)
    }

    @Test
    fun wildcardFlushesPartialWordsAndNeverBecomesLyricText() {
        val alignment = CtcAlignmentResult(
            spans = listOf(
                CtcTokenSpan(1, 0, 1, 0.9f, -0.1f),
                CtcTokenSpan(2, 1, 2, 0.8f, -0.2f),
                CtcTokenSpan(CtcViterbiAligner.STAR_TOKEN_ID, 2, 5, 0.7f, -0.3f),
                CtcTokenSpan(3, 5, 6, 0.9f, -0.1f),
                CtcTokenSpan(4, 6, 7, 0.8f, -0.2f)
            ),
            totalLogProbability = -1.0f,
            backpointerBytes = 1
        )
        val result = CtcWordCueBuilder.build(
            alignment,
            tokenSymbols = mapOf(1 to "g", 2 to "l", 3 to "e", 4 to "t"),
            wordDelimiterId = 9,
            frameDurationSeconds = 0.02,
            sectionId = "verse",
            occurrenceId = "verse-1",
            layer = "lead"
        )

        assertTrue(result.isValid)
        assertEquals(listOf("gl", "et"), result.cues.map { it.text })
        assertEquals(0.10, result.cues[1].startSeconds, 0.0001)
    }

    @Test
    fun rejectsUnknownOrMultiwordSymbolsAndMissingIdentity() {
        val alignment = CtcAlignmentResult(spans(intArrayOf(1)), -0.1f, 1)
        val base = CtcWordCueBuilder.build(
            alignment, emptyMap(), 9, 0.02, "verse", "verse-1", "lead"
        )
        assertFalse(base.isValid)

        val multiword = CtcWordCueBuilder.build(
            alignment, mapOf(1 to "gloria eterna"), 9, 0.02, "verse", "verse-1", "lead"
        )
        assertFalse(multiword.isValid)

        val noIdentity = CtcWordCueBuilder.build(
            alignment, mapOf(1 to "gloria"), 9, 0.02, "", "verse-1", "lead"
        )
        assertFalse(noIdentity.isValid)
    }

    @Test
    fun rejectsInvalidFrameDurationAndOverlappingTokenTimeline() {
        val alignment = CtcAlignmentResult(
            spans = listOf(CtcTokenSpan(1, 0, 10, 0.8f, -0.2f), CtcTokenSpan(2, 2, 12, 0.8f, -0.2f)),
            totalLogProbability = -1.0f,
            backpointerBytes = 1
        )
        assertFalse(
            CtcWordCueBuilder.build(alignment, mapOf(1 to "a", 2 to "b"), 9, 0.0, "v", "v1", "lead").isValid
        )
        assertFalse(
            CtcWordCueBuilder.build(alignment, mapOf(1 to "a", 2 to "b"), 9, 0.02, "v", "v1", "lead").isValid
        )
    }
}
