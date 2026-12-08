package com.lyravoxen.android.data

data class CtcAlignmentQualityThresholds(
    val calibrationId: String,
    val evaluatedClipCount: Int,
    val heldOutSingerCount: Int,
    val toleranceMillis: Int,
    val minimumMeanTokenLogProbability: Double,
    val minimumPerTokenLogProbability: Double,
    val maximumLowScoreTokenRatio: Double,
    val minimumNonWildcardFrameCoverage: Double
) {
    fun isValid(): Boolean =
        calibrationId.isNotBlank() &&
            evaluatedClipCount > 0 &&
            heldOutSingerCount > 0 &&
            toleranceMillis > 0 &&
            minimumMeanTokenLogProbability.isFinite() &&
            minimumMeanTokenLogProbability <= 0.0 &&
            minimumPerTokenLogProbability.isFinite() &&
            minimumPerTokenLogProbability <= 0.0 &&
            maximumLowScoreTokenRatio.isFinite() &&
            maximumLowScoreTokenRatio in 0.0..1.0 &&
            minimumNonWildcardFrameCoverage.isFinite() &&
            minimumNonWildcardFrameCoverage in 0.0..1.0
}

enum class CtcAlignmentQualityStatus {
    INVALID_INPUT,
    NEEDS_REVIEW,
    ACCEPTED_FOR_HUMAN_REVIEW
}

data class CtcAlignmentQualityMetrics(
    val meanTokenLogProbability: Double,
    val worstTokenLogProbability: Double,
    val lowScoreTokenRatio: Double,
    val nonWildcardFrameCoverage: Double
)

data class CtcAlignmentQualityResult(
    val status: CtcAlignmentQualityStatus,
    val metrics: CtcAlignmentQualityMetrics?,
    val reasons: List<String>,
    val calibrationId: String?
) {
    /** Even a passing acoustic gate never bypasses human review. */
    val requiresHumanReview: Boolean = true
}

object CtcAlignmentQualityGate {
    fun evaluate(
        alignment: CtcAlignmentResult?,
        frameCount: Int,
        thresholds: CtcAlignmentQualityThresholds
    ): CtcAlignmentQualityResult {
        if (!thresholds.isValid()) return invalid("Calibration thresholds are missing or invalid.")
        if (alignment == null || frameCount <= 0 || alignment.spans.isEmpty()) {
            return invalid("Alignment or frame count is empty.")
        }
        if (!alignment.totalLogProbability.isFinite() || alignment.totalLogProbability > 1.0e-3f) {
            return invalid("Total CTC log probability is invalid.")
        }

        var previousEnd = 0
        var nonWildcardFrames = 0
        val tokenScores = mutableListOf<Double>()
        for (span in alignment.spans) {
            if (span.startFrame < previousEnd ||
                span.startFrame < 0 ||
                span.endFrameExclusive <= span.startFrame ||
                span.endFrameExclusive > frameCount ||
                !span.meanPathProbability.isFinite() ||
                span.meanPathProbability !in 0.0f..1.0f ||
                !span.meanPathLogProbability.isFinite() ||
                span.meanPathLogProbability > 1.0e-3f
            ) return invalid("Alignment contains invalid, overlapping or out-of-range spans.")
            previousEnd = span.endFrameExclusive
            if (span.tokenId != CtcViterbiAligner.STAR_TOKEN_ID) {
                nonWildcardFrames += span.endFrameExclusive - span.startFrame
                tokenScores += span.meanPathLogProbability.toDouble()
            }
        }
        if (tokenScores.isEmpty()) return invalid("Alignment contains no lyric tokens.")

        val mean = tokenScores.average()
        val worst = tokenScores.minOrNull() ?: return invalid("Token scores are unavailable.")
        val lowRatio = tokenScores.count { it < thresholds.minimumPerTokenLogProbability }.toDouble() /
            tokenScores.size
        val coverage = nonWildcardFrames.toDouble() / frameCount
        val metrics = CtcAlignmentQualityMetrics(mean, worst, lowRatio, coverage)
        val reasons = mutableListOf<String>()
        if (mean < thresholds.minimumMeanTokenLogProbability)
            reasons += "Média de alinhamento abaixo do limite calibrado."
        if (worst < thresholds.minimumPerTokenLogProbability)
            reasons += "Uma ou mais palavras ficaram abaixo do limite individual."
        if (lowRatio > thresholds.maximumLowScoreTokenRatio)
            reasons += "Proporção de palavras com score baixo excedeu o limite."
        if (coverage < thresholds.minimumNonWildcardFrameCoverage)
            reasons += "Cobertura de frames vocais/letra abaixo do limite."

        return CtcAlignmentQualityResult(
            status = if (reasons.isEmpty()) CtcAlignmentQualityStatus.ACCEPTED_FOR_HUMAN_REVIEW
                else CtcAlignmentQualityStatus.NEEDS_REVIEW,
            metrics = metrics,
            reasons = reasons,
            calibrationId = thresholds.calibrationId
        )
    }

    private fun invalid(reason: String) = CtcAlignmentQualityResult(
        status = CtcAlignmentQualityStatus.INVALID_INPUT,
        metrics = null,
        reasons = listOf(reason),
        calibrationId = null
    )
}
