package com.lyravoxen.android.data

import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class CtcVocabularyContractTest {
    private val fingerprint = "a".repeat(64)
    private val contract = CtcVocabularyContract(fingerprint, 500, 0)

    private fun tokenizer(
        fingerprintValue: String = fingerprint,
        ids: IntArray? = intArrayOf(17, 23)
    ) = object : CtcTextTokenizer {
        override val vocabularyFingerprint: String = fingerprintValue
        override fun encode(text: String): IntArray? = ids
    }

    private fun descriptor() = AiModelDescriptor(
        modelId = "ptbr-ctc",
        engine = AiModelEngine.CTC_ONNX,
        languages = setOf("pt-BR"),
        modelUrl = "https://models.example.org/model.onnx",
        sha256 = "b".repeat(64),
        sizeBytes = 1024,
        licenseId = "Apache-2.0",
        licenseUrl = "https://models.example.org/LICENSE",
        sampleRateHz = 16_000,
        frameStepMillis = 20,
        recommendedRamBytes = 256L * AiModelManifestValidator.MIB,
        quantized = true,
        vocabularyFingerprint = fingerprint,
        classCount = 500,
        blankId = 0,
        productionApproved = false
    )

    @Test
    fun modelManifestCreatesVocabularyContractWithExactFingerprint() {
        val model = descriptor()
        assertTrue(AiModelManifestValidator.validate(model).isValid)
        val result = CtcVocabularyContract.from(model)
        assertNotNull(result)
        assertEquals(fingerprint, result!!.fingerprint)
        assertEquals(500, result.classCount)
        assertEquals(0, result.blankId)
    }

    @Test
    fun refusesCtcManifestWithoutVocabularyFingerprintOrBlankContract() {
        val missingFingerprint = descriptor().copy(vocabularyFingerprint = null)
        val missingBlank = descriptor().copy(classCount = null)
        assertFalse(AiModelManifestValidator.validate(missingFingerprint).isValid)
        assertFalse(AiModelManifestValidator.validate(missingBlank).isValid)
        assertNull(CtcVocabularyContract.from(missingFingerprint))
    }

    @Test
    fun tokenSequenceUsesOnlyTokenizerWhoseFingerprintMatchesModel() {
        val encoded = CtcTokenSequenceEncoder.encode("  Glória   eterna  ", contract, tokenizer())
        assertTrue(encoded.isSuccess)
        assertEquals("Glória eterna", encoded.sequence!!.normalizedText)
        assertArrayEquals(intArrayOf(17, 23), encoded.sequence.tokenIds)

        val mismatch = CtcTokenSequenceEncoder.encode(
            "Glória eterna", contract, tokenizer(fingerprintValue = "c".repeat(64))
        )
        assertFalse(mismatch.isSuccess)
        assertTrue(mismatch.error!!.contains("Fingerprint"))
    }

    @Test
    fun refusesBlankOutOfRangeAndEmptyTokenSequences() {
        assertFalse(
            CtcTokenSequenceEncoder.encode("letra", contract, tokenizer(ids = intArrayOf(0, 2))).isSuccess
        )
        assertFalse(
            CtcTokenSequenceEncoder.encode("letra", contract, tokenizer(ids = intArrayOf(2, 500))).isSuccess
        )
        assertFalse(
            CtcTokenSequenceEncoder.encode("letra", contract, tokenizer(ids = intArrayOf())).isSuccess
        )
        assertFalse(
            CtcTokenSequenceEncoder.encode("   ", contract, tokenizer()).isSuccess
        )
    }

    @Test
    fun vocabularyContractRejectsInvalidFingerprintAndBlankId() {
        assertFalse(CtcVocabularyContract("not-a-hash", 500, 0).isValid())
        assertFalse(CtcVocabularyContract(fingerprint, 500, 500).isValid())
    }
}
