package com.lyravoxen.android.data

import kotlin.math.exp
import kotlin.math.max

data class CtcTokenSpan(
    val tokenId: Int,
    val startFrame: Int,
    val endFrameExclusive: Int,
    val meanPathProbability: Float,
    val meanPathLogProbability: Float
)

data class CtcAlignmentResult(
    val spans: List<CtcTokenSpan>,
    val totalLogProbability: Float,
    val backpointerBytes: Int
)

/**
 * Memory-bounded CTC Viterbi for already-computed frame log-probabilities.
 *
 * Algorithm reference: https://github.com/LoggeL/turbo-lyrics (MIT, Copyright (c) 2026 LoggeL).
 * This is an independently written Kotlin implementation of the documented recurrence, not bundled Python code.
 * The recurrence follows the singing-oriented turbo-lyrics reference implementation:
 * entering a token uses its emission; holding it scores max(blank, token), preserving long sung vowels.
 * STAR_TOKEN_ID is a wildcard that consumes arbitrary frames such as instrumental gaps/ad-libs.
 *
 * Backpointers are bit-packed (one bit per frame/token cell), not one byte or Int per cell. Model inference
 * and audio decoding are deliberately separate; callers provide log-softmax emissions at the model frame rate.
 */
object CtcViterbiAligner {
    const val STAR_TOKEN_ID = -1
    const val MAXIMUM_BACKPOINTER_BYTES = 16 * 1024 * 1024
    private const val NEGATIVE_SENTINEL = -1.0e30f

    fun align(
        logProbabilities: FloatArray,
        frameCount: Int,
        classCount: Int,
        tokens: IntArray,
        blankId: Int = 0
    ): CtcAlignmentResult? {
        if (frameCount <= 0 || classCount <= 0 || tokens.isEmpty() ||
            tokens.size > frameCount || blankId !in 0 until classCount
        ) return null

        val emissionCount = frameCount.toLong() * classCount.toLong()
        if (emissionCount != logProbabilities.size.toLong() || emissionCount > Int.MAX_VALUE) return null
        if (tokens.any { it != STAR_TOKEN_ID && (it !in 0 until classCount || it == blankId) }) return null

        val cellCount = frameCount.toLong() * tokens.size.toLong()
        val requiredBytes = (cellCount + 7L) / 8L
        if (requiredBytes > MAXIMUM_BACKPOINTER_BYTES) return null

        for (value in logProbabilities) {
            if (value.isNaN() || value == Float.POSITIVE_INFINITY || value > 1.0e-3f) return null
        }

        val tokenCount = tokens.size
        val starScores = FloatArray(frameCount)
        val blankScores = FloatArray(frameCount)
        for (frame in 0 until frameCount) {
            val offset = frame * classCount
            var best = Float.NEGATIVE_INFINITY
            for (classIndex in 0 until classCount) {
                best = max(best, logProbabilities[offset + classIndex])
            }
            starScores[frame] = best
            blankScores[frame] = logProbabilities[offset + blankId]
        }

        val backPointers = ByteArray(requiredBytes.toInt())
        var current = FloatArray(tokenCount) { NEGATIVE_SENTINEL }
        var next = FloatArray(tokenCount)
        // Tracks paths whose latest frame is blank. Adjacent repeated CTC labels must
        // transition through this state or the decoder would collapse them into one token.
        var currentBlank = FloatArray(tokenCount) { NEGATIVE_SENTINEL }
        var nextBlank = FloatArray(tokenCount)
        val firstToken = tokens[0]
        current[0] = if (firstToken == STAR_TOKEN_ID) {
            starScores[0]
        } else {
            logProbabilities[firstToken]
        }
        setBackPointer(backPointers, 0)

        var leadingBlankScore = blankScores[0]
        for (frame in 1 until frameCount) {
            val rowOffset = frame * classCount
            val blankScore = blankScores[frame]
            val wildcardScore = starScores[frame]
            for (tokenIndex in 0 until tokenCount) {
                val tokenId = tokens[tokenIndex]
                val emission = if (tokenId == STAR_TOKEN_ID) {
                    wildcardScore
                } else {
                    logProbabilities[rowOffset + tokenId]
                }
                val hold = current[tokenIndex] + max(emission, blankScore)
                val previous = when {
                    tokenIndex == 0 -> leadingBlankScore
                    tokenId != STAR_TOKEN_ID && tokenId == tokens[tokenIndex - 1] ->
                        currentBlank[tokenIndex - 1]
                    else -> current[tokenIndex - 1]
                }
                val enter = previous + emission
                val entered = enter > hold
                next[tokenIndex] = if (entered) enter else hold
                nextBlank[tokenIndex] = current[tokenIndex] + blankScore
                if (entered) {
                    val cell = frame.toLong() * tokenCount + tokenIndex
                    setBackPointer(backPointers, cell.toInt())
                }
            }
            leadingBlankScore += blankScore
            val previous = current
            current = next
            next = previous
            val previousBlank = currentBlank
            currentBlank = nextBlank
            nextBlank = previousBlank
        }

        val totalScore = current[tokenCount - 1]
        if (totalScore <= NEGATIVE_SENTINEL / 2.0f) return null

        val starts = IntArray(tokenCount)
        val ends = IntArray(tokenCount)
        var tokenIndex = tokenCount - 1
        var frame = frameCount - 1
        ends[tokenIndex] = frameCount
        while (tokenIndex >= 0) {
            while (frame > 0 && !hasBackPointer(
                    backPointers,
                    (frame.toLong() * tokenCount + tokenIndex).toInt()
                )
            ) {
                frame--
            }
            starts[tokenIndex] = frame
            if (tokenIndex > 0) ends[tokenIndex - 1] = frame
            tokenIndex--
            frame--
            if (frame < 0 && tokenIndex >= 0) return null
        }

        val spans = ArrayList<CtcTokenSpan>(tokenCount)
        for (index in 0 until tokenCount) {
            val start = starts[index]
            val end = ends[index]
            if (start < 0 || end <= start || end > frameCount) return null
            val tokenId = tokens[index]
            var probabilitySum = 0.0
            var logProbabilitySum = 0.0
            for (at in start until end) {
                val pathLogProbability = if (tokenId == STAR_TOKEN_ID) {
                    starScores[at]
                } else if (at == start) {
                    logProbabilities[at * classCount + tokenId]
                } else {
                    max(logProbabilities[at * classCount + tokenId], blankScores[at])
                }
                probabilitySum += exp(pathLogProbability.toDouble())
                logProbabilitySum += pathLogProbability.toDouble()
            }
            spans += CtcTokenSpan(
                tokenId = tokenId,
                startFrame = start,
                endFrameExclusive = end,
                meanPathProbability = (probabilitySum / (end - start)).toFloat(),
                meanPathLogProbability = (logProbabilitySum / (end - start)).toFloat()
            )
        }

        return CtcAlignmentResult(
            spans = spans,
            totalLogProbability = totalScore,
            backpointerBytes = backPointers.size
        )
    }

    private fun setBackPointer(backPointers: ByteArray, cellIndex: Int) {
        val byteIndex = cellIndex ushr 3
        val mask = 1 shl (cellIndex and 7)
        backPointers[byteIndex] = (backPointers[byteIndex].toInt() or mask).toByte()
    }

    private fun hasBackPointer(backPointers: ByteArray, cellIndex: Int): Boolean {
        val byteIndex = cellIndex ushr 3
        val mask = 1 shl (cellIndex and 7)
        return (backPointers[byteIndex].toInt() and mask) != 0
    }
}
