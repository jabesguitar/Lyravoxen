package com.lyravoxen.android.data

import java.net.URI

enum class AiModelEngine { CTC_ONNX, MCFL_ONNX, WHISPER_CPP }

data class AiModelDescriptor(
    val modelId: String,
    val engine: AiModelEngine,
    val languages: Set<String>,
    val modelUrl: String,
    val sha256: String,
    val sizeBytes: Long,
    val licenseId: String,
    val licenseUrl: String,
    val sampleRateHz: Int,
    val frameStepMillis: Int,
    val minimumSdk: Int = 23,
    val recommendedRamBytes: Long,
    val quantized: Boolean,
    val vocabularyFingerprint: String? = null,
    val classCount: Int? = null,
    val blankId: Int = 0,
    /** True only after singing PT-BR benchmarks, redistribution review and human validation. */
    val productionApproved: Boolean = false
)

data class AiModelManifestValidation(
    val isValid: Boolean,
    val errors: List<String>
)

object AiModelManifestValidator {
    const val MIB = 1024L * 1024L
    const val GIB = 1024L * MIB
    const val MAX_MODEL_BYTES = 4L * GIB

    private val redistributableLicenses = setOf(
        "MIT", "Apache-2.0", "BSD-2-Clause", "BSD-3-Clause", "CC-BY-4.0", "CC0-1.0"
    )

    fun validate(model: AiModelDescriptor?): AiModelManifestValidation {
        if (model == null) return AiModelManifestValidation(false, listOf("Model descriptor is required."))
        val errors = mutableListOf<String>()
        if (!Regex("^[a-z0-9][a-z0-9._-]{1,80}$").matches(model.modelId))
            errors += "Model ID is invalid."
        if (model.languages.isEmpty() || model.languages.any { it.isBlank() })
            errors += "At least one valid language tag is required."
        if (model.languages.none { it.equals("pt-BR", true) || it.equals("pt", true) })
            errors += "A PT-BR/Portuguese language tag is required for this product."
        if (model.modelUrl.isNotHttps()) errors += "Model URL must use HTTPS."
        if (model.licenseUrl.isNotHttps()) errors += "License URL must use HTTPS."
        if (!Regex("^[a-fA-F0-9]{64}$").matches(model.sha256))
            errors += "A complete SHA-256 digest is required."
        if (model.sizeBytes !in 1L..MAX_MODEL_BYTES)
            errors += "Model size is outside the permitted range."
        if (model.licenseId !in redistributableLicenses)
            errors += "Model license is not approved for redistribution."
        if (model.sampleRateHz !in 8_000..96_000)
            errors += "Model sample rate is unsupported."
        if (model.frameStepMillis !in 1..100)
            errors += "Model frame step is unsupported."
        if (model.minimumSdk < 23)
            errors += "Model cannot lower the application's minimum API level."
        if (model.recommendedRamBytes !in 64L * MIB..8L * GIB)
            errors += "Model RAM requirement is outside the supported range."
        if (model.engine == AiModelEngine.CTC_ONNX) {
            if (model.vocabularyFingerprint == null ||
                !Regex("^[a-fA-F0-9]{64}$").matches(model.vocabularyFingerprint)
            ) errors += "CTC model requires the exact vocabulary SHA-256 fingerprint."
            if (model.classCount == null || model.classCount <= 1 ||
                model.blankId !in 0 until (model.classCount ?: 0)
            ) errors += "CTC model requires a valid class count and blank ID."
        }
        return AiModelManifestValidation(errors.isEmpty(), errors)
    }

    private fun String.isNotHttps(): Boolean {
        val uri = runCatching { URI(this) }.getOrNull() ?: return true
        return !uri.scheme.equals("https", ignoreCase = true) ||
            uri.host.isNullOrBlank() || uri.userInfo != null
    }

}

enum class AiRuntimeBackend { CPU, XNNPACK, NNAPI }
enum class AiRuntimePlanStatus { READY, MODEL_NOT_APPROVED, API_UNSUPPORTED, INSUFFICIENT_MEMORY }

data class AiDeviceCapabilities(
    val apiLevel: Int,
    val availableMemoryBytes: Long,
    val supportsXnnpack: Boolean,
    val supportsNnapi: Boolean,
    val cpuCores: Int
)

data class AiModelRuntimePlan(
    val status: AiRuntimePlanStatus,
    val backend: AiRuntimeBackend?,
    val intraOpThreads: Int,
    val maxConcurrentSessions: Int = 1,
    val reason: String
)

object AiModelRuntimePolicy {
    fun select(
        model: AiModelDescriptor,
        device: AiDeviceCapabilities,
        nnapiValidatedForModel: Boolean = false
    ): AiModelRuntimePlan {
        if (!model.productionApproved) {
            return AiModelRuntimePlan(
                AiRuntimePlanStatus.MODEL_NOT_APPROVED, null, 1,
                reason = "Modelo ainda não aprovado para canto PT-BR e distribuição."
            )
        }
        if (device.apiLevel < model.minimumSdk || device.apiLevel < 23) {
            return AiModelRuntimePlan(
                AiRuntimePlanStatus.API_UNSUPPORTED, null, 1,
                reason = "API Android abaixo do mínimo exigido pelo modelo."
            )
        }
        if (device.availableMemoryBytes < model.recommendedRamBytes) {
            return AiModelRuntimePlan(
                AiRuntimePlanStatus.INSUFFICIENT_MEMORY, null, 1,
                reason = "Memória disponível abaixo do requisito do modelo."
            )
        }

        val backend = when (model.engine) {
            AiModelEngine.WHISPER_CPP -> AiRuntimeBackend.CPU
            AiModelEngine.CTC_ONNX, AiModelEngine.MCFL_ONNX -> when {
                model.quantized -> AiRuntimeBackend.CPU
                nnapiValidatedForModel && device.apiLevel >= 27 && device.supportsNnapi ->
                    AiRuntimeBackend.NNAPI
                device.supportsXnnpack -> AiRuntimeBackend.XNNPACK
                else -> AiRuntimeBackend.CPU
            }
        }
        val threads = when {
            device.availableMemoryBytes < 2L * AiModelManifestValidator.GIB -> 1
            device.cpuCores <= 2 -> device.cpuCores.coerceAtLeast(1)
            else -> device.cpuCores.coerceAtMost(4)
        }
        return AiModelRuntimePlan(
            status = AiRuntimePlanStatus.READY,
            backend = backend,
            intraOpThreads = threads,
            reason = when (backend) {
                AiRuntimeBackend.CPU -> "CPU estável; caminho de compatibilidade para API 23+."
                AiRuntimeBackend.XNNPACK -> "XNNPACK habilitado após capacidade local detectada."
                AiRuntimeBackend.NNAPI -> "NNAPI habilitado somente após validação específica deste modelo."
            }
        )
    }
}

/** No model is production-approved until the singing PT-BR corpus and license gates pass. */
object AiModelCatalog {
    val productionModels: List<AiModelDescriptor> = emptyList()
}
