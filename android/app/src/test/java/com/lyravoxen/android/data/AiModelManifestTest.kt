package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class AiModelManifestTest {
    private fun model(
        license: String = "MIT",
        modelUrl: String = "https://models.example.org/ptbr.onnx",
        language: Set<String> = setOf("pt-BR"),
        quantized: Boolean = false,
        approved: Boolean = true,
        engine: AiModelEngine = AiModelEngine.CTC_ONNX,
        minimumSdk: Int = 23,
        sizeBytes: Long = 32L * AiModelManifestValidator.MIB,
        ramBytes: Long = 512L * AiModelManifestValidator.MIB
    ) = AiModelDescriptor(
        modelId = "ptbr-ctc-test",
        engine = engine,
        languages = language,
        modelUrl = modelUrl,
        sha256 = "a".repeat(64),
        sizeBytes = sizeBytes,
        licenseId = license,
        licenseUrl = "https://models.example.org/LICENSE",
        sampleRateHz = 16_000,
        frameStepMillis = 20,
        minimumSdk = minimumSdk,
        recommendedRamBytes = ramBytes,
        quantized = quantized,
        vocabularyFingerprint = "b".repeat(64),
        classCount = 500,
        blankId = 0,
        productionApproved = approved
    )

    @Test
    fun acceptsOnlyCompleteHttpsPortugueseRedistributableManifest() {
        assertTrue(AiModelManifestValidator.validate(model()).isValid)

        val nonCommercial = AiModelManifestValidator.validate(model(license = "CC-BY-NC-4.0"))
        assertFalse(nonCommercial.isValid)
        assertTrue(nonCommercial.errors.any { it.contains("license") })

        val insecure = AiModelManifestValidator.validate(model(modelUrl = "http://models.example.org/model.onnx"))
        assertFalse(insecure.isValid)

        val noPortuguese = AiModelManifestValidator.validate(model(language = setOf("en")))
        assertFalse(noPortuguese.isValid)

        val invalidHash = model().copy(sha256 = "abc")
        assertFalse(AiModelManifestValidator.validate(invalidHash).isValid)
    }

    @Test
    fun refusesModelsThatRaiseApplicationMinimumApiOrExceedMemoryBudget() {
        val unsupported = AiModelManifestValidator.validate(model(minimumSdk = 26))
        assertTrue(unsupported.isValid) // The descriptor is valid; this particular device may not run it.

        val device = AiDeviceCapabilities(
            apiLevel = 23,
            availableMemoryBytes = 2L * AiModelManifestValidator.GIB,
            supportsXnnpack = true,
            supportsNnapi = false,
            cpuCores = 4
        )
        assertEquals(
            AiRuntimePlanStatus.API_UNSUPPORTED,
            AiModelRuntimePolicy.select(model(minimumSdk = 26), device).status
        )
        assertEquals(
            AiRuntimePlanStatus.INSUFFICIENT_MEMORY,
            AiModelRuntimePolicy.select(
                model(ramBytes = 3L * AiModelManifestValidator.GIB),
                device.copy(apiLevel = 35)
            ).status
        )
    }

    @Test
    fun requiresExplicitApprovalBeforeAnyModelCanRun() {
        val device = AiDeviceCapabilities(35, 4L * AiModelManifestValidator.GIB, true, true, 8)
        val plan = AiModelRuntimePolicy.select(model(approved = false), device)
        assertEquals(AiRuntimePlanStatus.MODEL_NOT_APPROVED, plan.status)
        assertEquals(null, plan.backend)
    }

    @Test
    fun quantizedOnnxStartsOnCpuAndUnquantizedUsesXnnpackByDefault() {
        val device = AiDeviceCapabilities(35, 4L * AiModelManifestValidator.GIB, true, true, 8)
        val quantized = AiModelRuntimePolicy.select(model(quantized = true), device)
        val floating = AiModelRuntimePolicy.select(model(quantized = false), device)

        assertEquals(AiRuntimeBackend.CPU, quantized.backend)
        assertEquals(AiRuntimeBackend.XNNPACK, floating.backend)
        assertEquals(1, floating.maxConcurrentSessions)
        assertEquals(4, floating.intraOpThreads)
    }

    @Test
    fun nnapiRequiresApi27AndModelSpecificValidation() {
        val api23 = AiDeviceCapabilities(23, 4L * AiModelManifestValidator.GIB, true, true, 8)
        val api27 = api23.copy(apiLevel = 27)

        assertEquals(
            AiRuntimeBackend.XNNPACK,
            AiModelRuntimePolicy.select(model(), api23, nnapiValidatedForModel = true).backend
        )
        assertEquals(
            AiRuntimeBackend.NNAPI,
            AiModelRuntimePolicy.select(model(), api27, nnapiValidatedForModel = true).backend
        )
        assertEquals(
            AiRuntimeBackend.XNNPACK,
            AiModelRuntimePolicy.select(model(), api27, nnapiValidatedForModel = false).backend
        )
    }

    @Test
    fun whisperCppRemainsCpuAndCatalogHasNoUnapprovedProductionWeights() {
        val device = AiDeviceCapabilities(35, 4L * AiModelManifestValidator.GIB, true, true, 8)
        val plan = AiModelRuntimePolicy.select(
            model(engine = AiModelEngine.WHISPER_CPP),
            device
        )
        assertEquals(AiRuntimeBackend.CPU, plan.backend)
        assertTrue(AiModelCatalog.productionModels.isEmpty())
    }
}
