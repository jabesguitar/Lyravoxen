package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import kotlin.math.ln

class CtcViterbiAlignerTest {
    private fun row(vararg probabilities: Double) = probabilities.map { ln(it).toFloat() }.toFloatArray()

    @Test
    fun alignsOrderedTokensAndUsesHeldVowelProbability() {
        val emissions = row(0.01, 0.98, 0.01) +
            row(0.98, 0.01, 0.01) +
            row(0.01, 0.01, 0.98)

        val result = CtcViterbiAligner.align(emissions, 3, 3, intArrayOf(1, 2))

        assertNotNull(result)
        assertEquals(2, result!!.spans.size)
        assertEquals(0, result.spans[0].startFrame)
        assertEquals(2, result.spans[0].endFrameExclusive)
        assertEquals(2, result.spans[1].startFrame)
        assertEquals(3, result.spans[1].endFrameExclusive)
        assertTrue(result.spans.all { it.meanPathProbability in 0.0f..1.0f })
    }

    @Test
    fun wildcardAbsorbsUnmatchedAdlibsAndInstrumentalFrames() {
        val emissions = row(0.01, 0.01, 0.90, 0.08) +
            row(0.01, 0.90, 0.05, 0.04) +
            row(0.01, 0.02, 0.95, 0.02) +
            row(0.01, 0.01, 0.90, 0.08)

        val result = CtcViterbiAligner.align(
            emissions,
            frameCount = 4,
            classCount = 4,
            tokens = intArrayOf(CtcViterbiAligner.STAR_TOKEN_ID, 1, CtcViterbiAligner.STAR_TOKEN_ID)
        )

        assertNotNull(result)
        assertEquals(3, result!!.spans.size)
        assertEquals(0, result.spans.first().startFrame)
        assertEquals(1, result.spans[1].startFrame)
        assertEquals(2, result.spans.last().startFrame)
        assertEquals(4, result.spans.last().endFrameExclusive)
    }

    @Test
    fun keepsRepeatedTokensInSeparateOrderedSpans() {
        val emissions = row(0.01, 0.99) +
            row(0.99, 0.01) +
            row(0.01, 0.99)

        val result = CtcViterbiAligner.align(emissions, 3, 2, intArrayOf(1, 1))

        assertNotNull(result)
        assertEquals(0, result!!.spans[0].startFrame)
        assertEquals(2, result.spans[0].endFrameExclusive)
        assertEquals(2, result.spans[1].startFrame)
        assertTrue(result.spans[0].endFrameExclusive <= result.spans[1].startFrame)
    }

    @Test
    fun repeatedCtcLabelsRequireAnInterveningBlankFrame() {
        val noBlank = row(0.01, 0.99) + row(0.01, 0.99)
        assertNull(CtcViterbiAligner.align(noBlank, 2, 2, intArrayOf(1, 1)))

        val withBlank = row(0.01, 0.99) +
            row(0.99, 0.01) +
            row(0.01, 0.99)
        val result = CtcViterbiAligner.align(withBlank, 3, 2, intArrayOf(1, 1))
        assertNotNull(result)
        assertEquals(0, result!!.spans[0].startFrame)
        assertEquals(2, result.spans[0].endFrameExclusive)
        assertEquals(2, result.spans[1].startFrame)
        assertEquals(3, result.spans[1].endFrameExclusive)
    }

    @Test
    fun rejectsMalformedInputsAndSequencesThatCannotFit() {
        assertNull(CtcViterbiAligner.align(floatArrayOf(0f), 0, 1, intArrayOf(0)))
        assertNull(CtcViterbiAligner.align(floatArrayOf(0f), 1, 2, intArrayOf(0)))
        assertNull(CtcViterbiAligner.align(row(0.5, 0.5), 1, 2, intArrayOf(0, 1)))
        assertNull(CtcViterbiAligner.align(row(0.5, 0.5), 1, 2, intArrayOf(2)))
        assertNull(CtcViterbiAligner.align(row(0.5, 0.5), 1, 2, intArrayOf(0)))
        assertNull(CtcViterbiAligner.align(floatArrayOf(3f, 1f), 1, 2, intArrayOf(1)))
    }

    @Test
    fun bitPacksBackpointersToOneBitPerCell() {
        val frameCount = 1_000
        val classCount = frameCount + 1
        val tokens = IntArray(frameCount) { it + 1 }
        val emissions = FloatArray(frameCount * classCount) { ln(0.000001).toFloat() }
        for (frame in 0 until frameCount) {
            emissions[frame * classCount + frame + 1] = ln(0.999).toFloat()
        }

        val result = CtcViterbiAligner.align(emissions, frameCount, classCount, tokens)

        assertNotNull(result)
        assertEquals((frameCount * tokens.size + 7) / 8, result!!.backpointerBytes)
    }

    @Test
    fun enforcesBackpointerMemoryBudgetBeforeAllocation() {
        val frameCount = 20_000
        val tokenCount = 10_000
        val emissions = FloatArray(frameCount * 2)
        assertNull(
            CtcViterbiAligner.align(
                emissions,
                frameCount,
                2,
                IntArray(tokenCount) { 1 }
            )
        )
    }

    @Test
    fun rejectsNaNAndPositiveInfinityButAllowsLogProbabilityZeros() {
        val invalid = floatArrayOf(Float.NaN, 0f)
        assertNull(CtcViterbiAligner.align(invalid, 1, 2, intArrayOf(1)))
        val positiveInfinity = floatArrayOf(0f, Float.POSITIVE_INFINITY)
        assertNull(CtcViterbiAligner.align(positiveInfinity, 1, 2, intArrayOf(1)))
        val negativeInfinity = floatArrayOf(Float.NEGATIVE_INFINITY, 0f)
        assertNotNull(CtcViterbiAligner.align(negativeInfinity, 1, 2, intArrayOf(1)))
    }
}
