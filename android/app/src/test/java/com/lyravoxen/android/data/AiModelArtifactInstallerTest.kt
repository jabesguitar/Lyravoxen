package com.lyravoxen.android.data

import java.io.ByteArrayInputStream
import java.io.File
import java.nio.file.Files
import java.security.MessageDigest
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class AiModelArtifactInstallerTest {
    private fun sha(bytes: ByteArray) = MessageDigest.getInstance("SHA-256")
        .digest(bytes).joinToString("") { (it.toInt() and 0xff).toString(16).padStart(2, '0') }

    private fun descriptor(
        bytes: ByteArray,
        approved: Boolean = true,
        hash: String = sha(bytes)
    ) = AiModelDescriptor(
        modelId = "ptbr-ctc-model",
        engine = AiModelEngine.CTC_ONNX,
        languages = setOf("pt-BR"),
        modelUrl = "https://models.example.org/model.onnx",
        sha256 = hash,
        sizeBytes = bytes.size.toLong(),
        licenseId = "MIT",
        licenseUrl = "https://models.example.org/LICENSE",
        sampleRateHz = 16_000,
        frameStepMillis = 20,
        minimumSdk = 23,
        recommendedRamBytes = 256L * AiModelManifestValidator.MIB,
        quantized = true,
        vocabularyFingerprint = "c".repeat(64),
        classCount = 500,
        blankId = 0,
        productionApproved = approved
    )

    private fun root() = Files.createTempDirectory("lyravoxen-ai-model-installer").toFile()

    @Test
    fun installsOnlyAfterExactSizeAndSha256Verification() = runBlocking {
        val root = root()
        val bytes = "model-bytes-ptbr".toByteArray()
        try {
            val installer = AiModelArtifactInstaller(root, EngineRuntimeLeaseRegistry())
            val result = installer.install(descriptor(bytes), ByteArrayInputStream(bytes), "instrumented-test")

            assertEquals(AiModelInstallStatus.INSTALLED, result.status)
            assertNotNull(result.activeModelPath)
            assertEquals(bytes.toList(), File(result.activeModelPath!!).readBytes().toList())
            assertTrue(File(root, "ptbr-ctc-model/active/install-manifest.json").isFile)
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun hashMismatchPreservesStagingAndNeverActivatesModel() = runBlocking {
        val root = root()
        val bytes = "tampered-model".toByteArray()
        try {
            val installer = AiModelArtifactInstaller(root, EngineRuntimeLeaseRegistry())
            val result = installer.install(
                descriptor(bytes, hash = "b".repeat(64)),
                ByteArrayInputStream(bytes),
                "tamper-test"
            )

            assertEquals(AiModelInstallStatus.HASH_MISMATCH, result.status)
            assertNotNull(result.preservedStagingPath)
            assertTrue(File(result.preservedStagingPath!!, AiModelArtifactInstaller.MODEL_FILE_NAME).isFile)
            assertFalse(File(root, "ptbr-ctc-model/active").exists())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun unapprovedModelIsRejectedBeforeReadingSource() = runBlocking {
        val root = root()
        val bytes = "unapproved".toByteArray()
        var readCalls = 0
        val source = object : ByteArrayInputStream(bytes) {
            override fun read(buffer: ByteArray, offset: Int, length: Int): Int {
                readCalls++
                return super.read(buffer, offset, length)
            }
        }
        try {
            val result = AiModelArtifactInstaller(root, EngineRuntimeLeaseRegistry())
                .install(descriptor(bytes, approved = false), source, "unapproved-test")

            assertEquals(AiModelInstallStatus.MODEL_NOT_APPROVED, result.status)
            assertEquals(0, readCalls)
            assertFalse(File(root, "ptbr-ctc-model").exists())
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun activeRuntimeLeaseBlocksPromotionWithoutReplacingCurrentModel() = runBlocking {
        val root = root()
        val bytes = "blocked-model".toByteArray()
        val registry = EngineRuntimeLeaseRegistry()
        try {
            val installer = AiModelArtifactInstaller(root, registry)
            val lease = registry.acquire("ai-model:ptbr-ctc-model")
            val result = installer.install(descriptor(bytes), ByteArrayInputStream(bytes), "lease-test")

            assertEquals(AiModelInstallStatus.PROMOTION_BLOCKED, result.status)
            assertEquals(RuntimePromotionStatus.BLOCKED_BY_ACTIVE_LEASE, result.promotionStatus)
            assertFalse(File(root, "ptbr-ctc-model/active").exists())
            assertNotNull(result.preservedStagingPath)
            lease.close()
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun existingRollbackBackupIsNeverOverwrittenOnNextUpgrade() = runBlocking {
        val root = root()
        val registry = EngineRuntimeLeaseRegistry()
        val firstBytes = "model-version-one".toByteArray()
        val secondBytes = "model-version-two".toByteArray()
        try {
            val installer = AiModelArtifactInstaller(root, registry)
            val first = installer.install(descriptor(firstBytes), ByteArrayInputStream(firstBytes), "v1")
            assertTrue(first.isSuccess)

            val second = installer.install(descriptor(secondBytes), ByteArrayInputStream(secondBytes), "v2")
            assertEquals(AiModelInstallStatus.INSTALLED, second.status)

            val thirdBytes = "model-version-three".toByteArray()
            val third = installer.install(descriptor(thirdBytes), ByteArrayInputStream(thirdBytes), "v3")
            assertEquals(AiModelInstallStatus.PROMOTION_FAILED, third.status)
            assertEquals(RuntimePromotionStatus.BACKUP_ALREADY_EXISTS, third.promotionStatus)
            assertEquals(
                firstBytes.toList(),
                File(root, "ptbr-ctc-model/backup/model.bin").readBytes().toList()
            )
            assertEquals(
                secondBytes.toList(),
                File(root, "ptbr-ctc-model/active/model.bin").readBytes().toList()
            )
        } finally {
            root.deleteRecursively()
        }
    }

    @Test
    fun declaredSizeMismatchNeverPromotesPartialModel() = runBlocking {
        val root = root()
        val bytes = "short-model".toByteArray()
        try {
            val result = AiModelArtifactInstaller(root, EngineRuntimeLeaseRegistry())
                .install(
                    descriptor(bytes).copy(sizeBytes = bytes.size.toLong() + 10),
                    ByteArrayInputStream(bytes),
                    "short-file-test"
                )

            assertEquals(AiModelInstallStatus.SIZE_MISMATCH, result.status)
            assertFalse(File(root, "ptbr-ctc-model/active").exists())
        } finally {
            root.deleteRecursively()
        }
    }
}
