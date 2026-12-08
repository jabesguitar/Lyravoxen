package com.lyravoxen.android.data

/** Word-level lyric cue; identity metadata disambiguates repeated choruses and vocal layers. */
data class WordCue(
    val startSeconds: Double,
    val endSeconds: Double,
    val text: String,
    val confidence: Double = 1.0,
    val alignmentScore: Double? = null,
    val sectionId: String = "",
    val occurrenceId: String = "",
    val layer: String = ""
) {
    val isValid: Boolean
        get() = startSeconds.isFinite() &&
            endSeconds.isFinite() &&
            startSeconds >= 0.0 &&
            endSeconds > startSeconds &&
            confidence.isFinite() &&
            confidence in 0.0..1.0 &&
            text.isNotBlank()
}
