package com.lyravoxen.android.data

import java.io.ByteArrayOutputStream
import java.nio.ByteBuffer
import java.nio.charset.CodingErrorAction
import java.nio.charset.StandardCharsets
import java.security.MessageDigest
import java.util.Locale

object BenchmarkCorpusManifestValidator {
    private const val REQUIRED_SCHEMA_VERSION = 2
    private const val REQUIRED_LANGUAGE = "pt-BR"
    private const val MAXIMUM_LYRICS_BYTES = 4 * 1024 * 1024
    private val hashPattern = Regex("^[a-fA-F0-9]{64}$")

    fun validate(
        manifest: BenchmarkCorpusManifest?,
        resolver: CorpusDocumentResolver
    ): BenchmarkCorpusValidation {
        if (manifest == null) return invalid("Manifest is required.")
        if (!resolver.isLocalOnly) return invalid("Benchmark corpus must use a local-only document provider.")
        val errors = mutableListOf<String>()

        if (manifest.schemaVersion != REQUIRED_SCHEMA_VERSION)
            errors += "Unsupported corpus schema; schema 2 requires audio and lyric hashes."
        if (manifest.languageTag != REQUIRED_LANGUAGE)
            errors += "Corpus language must be pt-BR."
        if (manifest.owner.isBlank()) errors += "Corpus owner is required."
        if (manifest.createdAtUtcEpochMillis <= 0L) errors += "Creation time is required."
        if (manifest.recordings.size != 3) errors += "Exactly three recordings are required."
        if (manifest.recordings.map { it.recordingId }.distinct().size != manifest.recordings.size)
            errors += "Recording IDs must be unique."
        if (manifest.recordings.any { it.recordingId.isBlank() || it.lyricsRevision.isBlank() ||
                it.consentReference.isBlank() || it.rightsReference.isBlank() }
        ) errors += "Recording ID, lyric revision, consent and rights references are mandatory."

        if (errors.isNotEmpty()) return BenchmarkCorpusValidation(false, errors)

        val seenDocumentIdentities = mutableSetOf<String>()
        val seenAudioHashes = mutableSetOf<String>()

        for (recording in manifest.recordings) {
            if (!isSafeRelativePath(recording.relativeAudioPath)) {
                errors += "Audio path must be a safe non-empty relative path."
                continue
            }
            if (!isSafeRelativePath(recording.relativeLyricsPath)) {
                errors += "Lyrics path must be a safe non-empty relative path."
                continue
            }
            if (!hashPattern.matches(recording.audioSha256) ||
                !hashPattern.matches(recording.lyricsSha256)
            ) {
                errors += "Audio or lyrics SHA-256 is invalid."
                continue
            }

            val audioDocument = resolver.resolve(recording.relativeAudioPath)
            if (audioDocument == null || audioDocument.isDirectory || audioDocument.isSymbolicLink) {
                errors += "Audio file is missing or cannot be safely resolved."
                continue
            }
            val lyricsDocument = resolver.resolve(recording.relativeLyricsPath)
            if (lyricsDocument == null || lyricsDocument.isDirectory || lyricsDocument.isSymbolicLink) {
                errors += "Lyrics file is missing or cannot be safely resolved."
                continue
            }

            if (!seenDocumentIdentities.add(audioDocument.identity))
                errors += "Each recording must use a distinct audio/lyrics document."
            if (!seenDocumentIdentities.add(lyricsDocument.identity))
                errors += "Each recording must use a distinct audio/lyrics document."

            val audioHash = try {
                hashStream(resolver.openInputStream(audioDocument))
            } catch (_: Exception) {
                null
            }
            if (audioHash == null || audioHash.byteCount == 0L) {
                errors += "Audio file is empty or could not be read."
                continue
            }
            if (!audioHash.sha256.equals(recording.audioSha256, ignoreCase = true))
                errors += "Audio hash differs from manifest."
            if (!seenAudioHashes.add(audioHash.sha256.lowercase(Locale.ROOT)))
                errors += "Each recording must have a distinct audio SHA-256."

            val lyricsBytes = try {
                readBounded(resolver.openInputStream(lyricsDocument), MAXIMUM_LYRICS_BYTES)
            } catch (_: Exception) {
                null
            }
            if (lyricsBytes == null || lyricsBytes.isEmpty()) {
                errors += "Lyrics file must contain non-empty UTF-8 text."
                continue
            }
            val lyricsText = try {
                StandardCharsets.UTF_8.newDecoder()
                    .onMalformedInput(CodingErrorAction.REPORT)
                    .onUnmappableCharacter(CodingErrorAction.REPORT)
                    .decode(ByteBuffer.wrap(lyricsBytes))
                    .toString()
            } catch (_: Exception) {
                errors += "Lyrics file is not valid UTF-8."
                continue
            }
            if (lyricsText.isBlank()) errors += "Lyrics file must contain non-empty UTF-8 text."

            val lyricsHash = sha256(lyricsBytes)
            if (!lyricsHash.equals(recording.lyricsSha256, ignoreCase = true))
                errors += "Lyrics hash differs from manifest."
        }

        return BenchmarkCorpusValidation(errors.isEmpty(), errors)
    }

    fun isSafeRelativePath(path: String): Boolean {
        if (path.isBlank() || path.startsWith('/') || path.startsWith('\\') ||
            path.contains('\\') || path.contains('\u0000') ||
            Regex("^[A-Za-z]:").containsMatchIn(path)
        ) return false
        val segments = path.split('/')
        return segments.isNotEmpty() && segments.all { segment ->
            segment.isNotBlank() && segment != "." && segment != ".." &&
                !segment.contains(':') && !segment.contains('\u0000')
        }
    }

    private data class StreamHash(val sha256: String, val byteCount: Long)

    private fun hashStream(stream: java.io.InputStream?): StreamHash? {
        stream ?: return null
        stream.use { input ->
            val digest = MessageDigest.getInstance("SHA-256")
            val buffer = ByteArray(64 * 1024)
            var total = 0L
            while (true) {
                val read = input.read(buffer)
                if (read < 0) break
                if (read == 0) continue
                digest.update(buffer, 0, read)
                total += read
            }
            return StreamHash(digest.digest().toHex(), total)
        }
    }

    private fun readBounded(stream: java.io.InputStream?, maximumBytes: Int): ByteArray? {
        stream ?: return null
        stream.use { input ->
            val output = ByteArrayOutputStream()
            val buffer = ByteArray(16 * 1024)
            var total = 0
            while (true) {
                val read = input.read(buffer)
                if (read < 0) break
                if (read == 0) continue
                total += read
                if (total > maximumBytes) return null
                output.write(buffer, 0, read)
            }
            return output.toByteArray()
        }
    }

    private fun sha256(bytes: ByteArray): String =
        MessageDigest.getInstance("SHA-256").digest(bytes).toHex()

    private fun ByteArray.toHex(): String =
        joinToString("") { byte -> "%02x".format(byte.toInt() and 0xff) }

    private fun invalid(message: String) = BenchmarkCorpusValidation(false, listOf(message))
}
