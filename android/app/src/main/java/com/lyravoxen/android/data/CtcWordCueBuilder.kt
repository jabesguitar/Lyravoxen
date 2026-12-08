package com.lyravoxen.android.data

data class CtcWordCueBuildResult(
    val isValid: Boolean,
    val cues: List<WordCue>,
    val errors: List<String>
)

/**
 * Converts character/subword token spans into word-level cues without changing lyric text.
 * Confidence remains 1.0 because the lyric text is supplied; alignmentScore stores raw mean CTC
 * log-likelihood, not a probability, matching the Windows WordCue contract.
 */
object CtcWordCueBuilder {
    fun build(
        alignment: CtcAlignmentResult,
        tokenSymbols: Map<Int, String>,
        wordDelimiterId: Int,
        frameDurationSeconds: Double,
        sectionId: String,
        occurrenceId: String,
        layer: String,
        timeOffsetSeconds: Double = 0.0,
        specialTokenIds: Set<Int> = emptySet()
    ): CtcWordCueBuildResult {
        val errors = mutableListOf<String>()
        if (!frameDurationSeconds.isFinite() || frameDurationSeconds <= 0.0)
            errors += "Frame duration must be positive and finite."
        if (!timeOffsetSeconds.isFinite() || timeOffsetSeconds < 0.0)
            errors += "Time offset must be non-negative and finite."
        if (sectionId.isBlank() || occurrenceId.isBlank() || layer.isBlank())
            errors += "Section, occurrence and vocal layer identity are required."
        if (errors.isNotEmpty()) return CtcWordCueBuildResult(false, emptyList(), errors)

        val cues = mutableListOf<WordCue>()
        val word = StringBuilder()
        var wordStartFrame = -1
        var wordEndFrame = -1
        var scoreTotal = 0.0
        var scoreCount = 0
        var previousEndFrame = -1

        fun flushWord() {
            if (word.isEmpty()) return
            val start = timeOffsetSeconds + wordStartFrame * frameDurationSeconds
            val end = timeOffsetSeconds + wordEndFrame * frameDurationSeconds
            val alignmentScore = scoreTotal / scoreCount
            cues += WordCue(
                startSeconds = start,
                endSeconds = end,
                text = word.toString(),
                confidence = 1.0,
                alignmentScore = alignmentScore,
                sectionId = sectionId,
                occurrenceId = occurrenceId,
                layer = layer
            )
            word.setLength(0)
            wordStartFrame = -1
            wordEndFrame = -1
            scoreTotal = 0.0
            scoreCount = 0
        }

        for (span in alignment.spans) {
            if (span.startFrame < 0 || span.startFrame < previousEndFrame ||
                span.endFrameExclusive <= span.startFrame ||
                !span.meanPathProbability.isFinite() ||
                span.meanPathProbability !in 0.0f..1.0f ||
                !span.meanPathLogProbability.isFinite() ||
                span.meanPathLogProbability > 1.0e-3f
            ) {
                errors += "Alignment contains an invalid token span or score."
                return CtcWordCueBuildResult(false, emptyList(), errors)
            }

            previousEndFrame = span.endFrameExclusive

            if (span.tokenId == CtcViterbiAligner.STAR_TOKEN_ID ||
                span.tokenId == wordDelimiterId ||
                span.tokenId in specialTokenIds
            ) {
                flushWord()
                continue
            }

            val symbol = tokenSymbols[span.tokenId]
            if (symbol.isNullOrEmpty() || symbol.any { it.isWhitespace() }) {
                errors += "Token " + span.tokenId + " has no valid single-word symbol."
                return CtcWordCueBuildResult(false, emptyList(), errors)
            }

            if (wordStartFrame < 0) wordStartFrame = span.startFrame
            wordEndFrame = span.endFrameExclusive
            word.append(symbol)
            scoreTotal += span.meanPathLogProbability.toDouble()
            scoreCount++
        }
        flushWord()

        if (!WordCueTimelineValidator.isValid(cues)) {
            errors += "Generated word cues do not form a valid monotonic timeline."
            return CtcWordCueBuildResult(false, emptyList(), errors)
        }
        return CtcWordCueBuildResult(true, cues, emptyList())
    }
}
