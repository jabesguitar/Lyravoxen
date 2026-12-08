package com.lyravoxen.android.data

/** Validates monotonic word timing and limits overlap. */
object WordCueTimelineValidator {
    const val MAXIMUM_OVERLAP_SECONDS = 0.08

    fun isValid(
        cues: List<WordCue>?,
        maximumOverlapSeconds: Double = MAXIMUM_OVERLAP_SECONDS
    ): Boolean {
        if (cues.isNullOrEmpty() ||
            !maximumOverlapSeconds.isFinite() ||
            maximumOverlapSeconds < 0.0 ||
            maximumOverlapSeconds > 0.5
        ) return false

        var previous: WordCue? = null
        for (cue in cues) {
            if (!cue.isValid) return false
            val prior = previous
            if (prior != null &&
                (cue.startSeconds < prior.startSeconds ||
                    cue.startSeconds < prior.endSeconds - maximumOverlapSeconds)
            ) return false
            previous = cue
        }
        return true
    }
}
