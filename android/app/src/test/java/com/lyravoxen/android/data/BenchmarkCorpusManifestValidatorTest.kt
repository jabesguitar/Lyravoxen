package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.ByteArrayInputStream
import java.security.MessageDigest

class BenchmarkCorpusManifestValidatorTest {
    private class FakeResolver(
        private val files: Map<String, ByteArray>
    ) : CorpusDocumentResolver {
        override val isLocalOnly: Boolean = true
        override fun resolve(relativePath: String): CorpusDocument? {
            val bytes = files[relativePath] ?: return null
            return CorpusDocument(
                identity = "fake://root/$relativePath",
                displayName = relativePath.substringAfterLast('/'),
                isDirectory = false
            )
        }

        override fun openInputStream(document: CorpusDocument) =
            files[document.identity.removePrefix("fake://root/")]?.let(::ByteArrayInputStream)
    }

    private fun hash(bytes: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    private fun manifest(
        files: Map<String, ByteArray>,
        audioPaths: List<String> = listOf("audio/one.wav", "audio/two.wav", "audio/three.wav"),
        lyricsPaths: List<String> = listOf("lyrics/one.txt", "lyrics/two.txt", "lyrics/three.txt")
    ): BenchmarkCorpusManifest {
        val audio = audioPaths.mapIndexed { index, path ->
            val bytes = files[path] ?: byteArrayOf()
            BenchmarkCorpusRecording(
                recordingId = "recording-$index",
                relativeAudioPath = path,
                audioSha256 = hash(bytes),
                lyricsRevision = "revision-$index",
                consentReference = "consent-$index",
                rightsReference = "rights-$index",
                relativeLyricsPath = lyricsPaths[index],
                lyricsSha256 = hash(files[lyricsPaths[index]] ?: byteArrayOf())
            )
        }
        return BenchmarkCorpusManifest(
            schemaVersion = 2,
            languageTag = "pt-BR",
            owner = "local-user",
            createdAtUtcEpochMillis = 1_765_000_000_000,
            recordings = audio
        )
    }

    private fun validFiles() = mapOf(
        "audio/one.wav" to byteArrayOf(1, 2, 3),
        "audio/two.wav" to byteArrayOf(4, 5, 6),
        "audio/three.wav" to byteArrayOf(7, 8, 9),
        "lyrics/one.txt" to "Glória".toByteArray(),
        "lyrics/two.txt" to "Amém".toByteArray(),
        "lyrics/three.txt" to "Aleluia".toByteArray()
    )

    @Test
    fun acceptsThreeDistinctAuthorizedAudioAndLyricsFiles() {
        val files = validFiles()
        val result = BenchmarkCorpusManifestValidator.validate(manifest(files), FakeResolver(files))
        assertTrue(result.errors.joinToString() , result.isValid)
    }


    @Test
    fun rejectsNonLocalProvidersBeforeReadingAnyDocuments() {
        val files = validFiles()
        val remoteResolver = object : CorpusDocumentResolver {
            override val isLocalOnly: Boolean = false
            override fun resolve(relativePath: String): CorpusDocument? =
                CorpusDocument("remote://$relativePath", relativePath, false)
            override fun openInputStream(document: CorpusDocument) =
                ByteArrayInputStream(files.values.first())
        }
        val result = BenchmarkCorpusManifestValidator.validate(manifest(files), remoteResolver)
        assertFalse(result.isValid)
        assertTrue(result.errors.single().contains("local-only"))
    }

    @Test
    fun rejectsDuplicateAudioHashesEvenWhenPathsDiffer() {
        val files = validFiles().toMutableMap()
        files["audio/two.wav"] = files.getValue("audio/one.wav")
        val result = BenchmarkCorpusManifestValidator.validate(manifest(files), FakeResolver(files))
        assertFalse(result.isValid)
        assertTrue(result.errors.any { it.contains("distinct audio SHA-256") })
    }

    @Test
    fun rejectsRepeatedDocumentPathsAndPathTraversal() {
        val files = validFiles()
        val repeated = manifest(
            files,
            audioPaths = listOf("audio/one.wav", "audio/one.wav", "audio/three.wav")
        )
        assertFalse(BenchmarkCorpusManifestValidator.validate(repeated, FakeResolver(files)).isValid)
        assertFalse(BenchmarkCorpusManifestValidator.isSafeRelativePath("../outside.wav"))
        assertFalse(BenchmarkCorpusManifestValidator.isSafeRelativePath("/outside.wav"))
        assertFalse(BenchmarkCorpusManifestValidator.isSafeRelativePath("C:/outside.wav"))
    }

    @Test
    fun rejectsHashMismatchAndMissingConsentOrRights() {
        val files = validFiles()
        val base = manifest(files)
        val badHash = base.copy(recordings = base.recordings.toMutableList().also {
            it[0] = it[0].copy(audioSha256 = "0".repeat(64))
        })
        assertFalse(BenchmarkCorpusManifestValidator.validate(badHash, FakeResolver(files)).isValid)
        val noRights = base.copy(recordings = base.recordings.toMutableList().also {
            it[0] = it[0].copy(rightsReference = "")
        })
        assertFalse(BenchmarkCorpusManifestValidator.validate(noRights, FakeResolver(files)).isValid)
    }

    @Test
    fun rejectsEmptyOrInvalidUtf8LyricsAndEmptyAudio() {
        val files = validFiles().toMutableMap()
        files["lyrics/two.txt"] = byteArrayOf(0xc3.toByte(), 0x28)
        files["audio/three.wav"] = byteArrayOf()
        val result = BenchmarkCorpusManifestValidator.validate(manifest(files), FakeResolver(files))
        assertFalse(result.isValid)
        assertTrue(result.errors.any { it.contains("valid UTF-8") })
        assertTrue(result.errors.any { it.contains("Audio file is empty") })
    }

    @Test
    fun rejectsMissingOrWrongSchemaAndNonPtBrManifest() {
        val files = validFiles()
        val base = manifest(files)
        assertFalse(BenchmarkCorpusManifestValidator.validate(null, FakeResolver(files)).isValid)
        assertFalse(BenchmarkCorpusManifestValidator.validate(base.copy(schemaVersion = 1), FakeResolver(files)).isValid)
        assertFalse(BenchmarkCorpusManifestValidator.validate(base.copy(languageTag = "en-US"), FakeResolver(files)).isValid)
    }
}
