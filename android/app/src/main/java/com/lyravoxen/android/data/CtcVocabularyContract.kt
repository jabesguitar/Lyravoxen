package com.lyravoxen.android.data

data class CtcVocabularyContract(
    val fingerprint: String,
    val classCount: Int,
    val blankId: Int
) {
    fun isValid(): Boolean =
        Regex("^[a-fA-F0-9]{64}$").matches(fingerprint) &&
            classCount > 1 && blankId in 0 until classCount

    companion object {
        fun from(model: AiModelDescriptor): CtcVocabularyContract? {
            if (model.engine != AiModelEngine.CTC_ONNX) return null
            val fingerprint = model.vocabularyFingerprint ?: return null
            val classCount = model.classCount ?: return null
            return CtcVocabularyContract(fingerprint, classCount, model.blankId)
                .takeIf(CtcVocabularyContract::isValid)
        }
    }
}

/**
 * The actual tokenizer is model-specific (e.g. SentencePiece/BPE). Never replace it with
 * whitespace splitting or a guessed longest-match tokenizer: that can emit plausible but wrong IDs.
 */
interface CtcTextTokenizer {
    val vocabularyFingerprint: String
    fun encode(text: String): IntArray?
}

data class CtcTokenSequence(
    val normalizedText: String,
    val tokenIds: IntArray,
    val vocabularyFingerprint: String
)

data class CtcTokenEncodingResult(
    val sequence: CtcTokenSequence?,
    val error: String?
) {
    val isSuccess: Boolean get() = sequence != null && error == null
}

object CtcTokenSequenceEncoder {
    fun encode(
        text: String,
        contract: CtcVocabularyContract,
        tokenizer: CtcTextTokenizer
    ): CtcTokenEncodingResult {
        if (!contract.isValid()) return failure("Manifesto CTC inválido.")
        val normalized = text.trim().replace(Regex("\\s+"), " ")
        if (normalized.isBlank()) return failure("Letra vazia.")
        if (!tokenizer.vocabularyFingerprint.equals(contract.fingerprint, ignoreCase = true)) {
            return failure("Fingerprint do tokenizer não corresponde ao vocabulário do modelo.")
        }

        val ids = try {
            tokenizer.encode(normalized)
        } catch (error: Exception) {
            return failure("Falha ao tokenizar: ${error.message ?: error.javaClass.simpleName}")
        } ?: return failure("Tokenizer não conseguiu codificar a letra.")

        if (ids.isEmpty()) return failure("Tokenizer retornou sequência vazia.")
        if (ids.any { it !in 0 until contract.classCount || it == contract.blankId }) {
            return failure("Sequência contém ID fora do vocabulário ou o blank CTC.")
        }
        return CtcTokenEncodingResult(
            CtcTokenSequence(normalized, ids.copyOf(), contract.fingerprint),
            null
        )
    }

    private fun failure(message: String) = CtcTokenEncodingResult(null, message)
}
