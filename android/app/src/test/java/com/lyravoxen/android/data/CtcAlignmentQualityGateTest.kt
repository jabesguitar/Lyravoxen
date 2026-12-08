package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test

class CtcAlignmentQualityGateTest {
    private fun thresholds(
        mean: Double = -0.5,
        perToken: Double = -1.0,
        lowRatio: Double = 0.25,
        coverage: Double = 0.7
    ) = CtcAlignmentQualityThresholds(
        calibrationId = "ptbr-singing-heldout-v1",
        evaluatedClipCount = 120,
        heldOutSingerCount = 12,
        toleranceMillis = 50,
        minimumMeanTokenLogProbability = mean,
        minimumPerTokenLogProbability = perToken,
        maximumLowScoreTokenRatio = lowRatio,
        minimumNonWildcardFrameCoverage = coverage
    )

    private fun goodAlignment() = CtcAlignmentResult(
        spans = listOf(
            CtcTokenSpan(1, 0, 4, 0.9f, -0.1f),
            CtcTokenSpan(CtcViterbiAligner.STAR_TOKEN_ID, 4, 6, 0.8f, -0.2f),
            CtcTokenSpan(2, 6, 10, 0.8f, -0.2f)
        ),
        totalLogProbability = -0.3f,
        backpointerBytes = 2
    )

    @Test
    fun passingAcousticGateStillRequiresHumanReview() {
        val result = CtcAlignmentQualityGate.evaluate(goodAlignment(), 10, thresholds())

        assertEquals(CtcAlignmentQualityStatus.ACCEPTED_FOR_HUMAN_REVIEW, result.status)
        assertNotNull(result.metrics)
        assertEquals(0.8, result.metrics!!.nonWildcardFrameCoverage, 0.0001)
        assertTrue(result.requiresHumanReview)
        assertTrue(result.reasons.isEmpty())
        assertEquals("ptbr-singing-heldout-v1", result.calibrationId)
    }

    @Test
    fun lowMeanAndWeakIndividualTokensRemainNeedsReview() {
        val alignment = goodAlignment().copy(
            spans = listOf(
                CtcTokenSpan(1, 0, 4, 0.2f, -2.0f),
                CtcTokenSpan(2, 4, 10, 0.2f, -1.5f)
            )
        )
        val result = CtcAlignmentQualityGate.evaluate(alignment, 10, thresholds())

        assertEquals(CtcAlignmentQualityStatus.NEEDS_REVIEW, result.status)
        assertTrue(result.reasons.size >= 2)
        assertTrue(result.requiresHumanReview)
    }

    @Test
    fun lowNonWildcardCoverageIsRejectedForReview() {
        val alignment = goodAlignment().copy(
            spans = listOf(
                CtcTokenSpan(1, 0, 1, 0.9f, -0.1f),
                CtcTokenSpan(CtcViterbiAligner.STAR_TOKEN_ID, 1, 9, 0.9f, -0.1f),
                CtcTokenSpan(2, 9, 10, 0.9f, -0.1f)
            )
        )
        val result = CtcAlignmentQualityGate.evaluate(alignment, 10, thresholds(coverage = 0.5))

        assertEquals(CtcAlignmentQualityStatus.NEEDS_REVIEW, result.status)
        assertTrue(result.reasons.any { it.contains("Cobertura") })
    }

    @Test
    fun overlappingOutOfRangeOrMissingTokenSpansAreInvalid() {
        val overlapping = goodAlignment().copy(
            spans = listOf(
                CtcTokenSpan(1, 0, 6, 0.9f, -0.1f),
                CtcTokenSpan(2, 5, 10, 0.9f, -0.1f)
            )
        )
        val outOfRange = goodAlignment().copy(
            spans = listOf(CtcTokenSpan(1, 0, 11, 0.9f, -0.1f))
        )
        val wildcardOnly = goodAlignment().copy(
            spans = listOf(CtcTokenSpan(CtcViterbiAligner.STAR_TOKEN_ID, 0, 10, 0.9f, -0.1f))
        )

        assertEquals(
            CtcAlignmentQualityStatus.INVALID_INPUT,
            CtcAlignmentQualityGate.evaluate(overlapping, 10, thresholds()).status
        )
        assertEquals(
            CtcAlignmentQualityStatus.INVALID_INPUT,
            CtcAlignmentQualityGate.evaluate(outOfRange, 10, thresholds()).status
        )
        assertEquals(
            CtcAlignmentQualityStatus.INVALID_INPUT,
            CtcAlignmentQualityGate.evaluate(wildcardOnly, 10, thresholds()).status
        )
    }

    @Test
    fun refusesUncalibratedOrInvalidThresholds() {
        val uncalibrated = thresholds().copy(evaluatedClipCount = 0)
        val invalidRatios = thresholds().copy(maximumLowScoreTokenRatio = 1.2)
        assertFalse(uncalibrated.isValid())
        assertFalse(invalidRatios.isValid())
        assertEquals(
            CtcAlignmentQualityStatus.INVALID_INPUT,
            CtcAlignmentQualityGate.evaluate(goodAlignment(), 10, uncalibrated).status
        )
    }
}
