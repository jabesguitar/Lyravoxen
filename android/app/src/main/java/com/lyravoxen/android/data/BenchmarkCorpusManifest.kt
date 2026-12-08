package com.lyravoxen.android.data

data class BenchmarkCorpusRecording(
    val recordingId: String,
    val relativeAudioPath: String,
    val audioSha256: String,
    val lyricsRevision: String,
    val consentReference: String,
    val rightsReference: String,
    val relativeLyricsPath: String,
    val lyricsSha256: String
)

data class BenchmarkCorpusManifest(
    val schemaVersion: Int,
    val languageTag: String,
    val owner: String,
    val createdAtUtcEpochMillis: Long,
    val recordings: List<BenchmarkCorpusRecording>
)

data class BenchmarkCorpusValidation(
    val isValid: Boolean,
    val errors: List<String>
)

/** A resolved file inside a user-selected SAF tree or another explicitly scoped local provider. */
data class CorpusDocument(
    val identity: String,
    val displayName: String,
    val isDirectory: Boolean,
    val isSymbolicLink: Boolean = false
)

/**
 * Abstraction keeps validation independent from storage provider and makes all security gates
 * testable without uploading or placing audio/lyrics in the repository.
 */
interface CorpusDocumentResolver {
    /** True only when this resolver is guaranteed not to fetch documents over a network. */
    val isLocalOnly: Boolean
    fun resolve(relativePath: String): CorpusDocument?
    fun openInputStream(document: CorpusDocument): java.io.InputStream?
}
