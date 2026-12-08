package com.lyravoxen.android.data

import java.io.File
import java.io.FileInputStream
import java.io.FileOutputStream
import java.io.InputStream
import java.security.MessageDigest
import java.util.concurrent.atomic.AtomicLong
import org.json.JSONObject
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.currentCoroutineContext
import kotlinx.coroutines.ensureActive
import kotlinx.coroutines.withContext

enum class AiModelInstallStatus {
    INSTALLED,
    INVALID_MANIFEST,
    MODEL_NOT_APPROVED,
    INVALID_MODEL_ID,
    ROOT_UNAVAILABLE,
    STAGING_UNAVAILABLE,
    SIZE_MISMATCH,
    HASH_MISMATCH,
    PROMOTION_BLOCKED,
    PROMOTION_FAILED
}

data class AiModelInstallResult(
    val status: AiModelInstallStatus,
    val modelId: String,
    val activeModelPath: String? = null,
    val preservedStagingPath: String? = null,
    val promotionStatus: RuntimePromotionStatus? = null,
    val detail: String
) {
    val isSuccess: Boolean get() = status == AiModelInstallStatus.INSTALLED
}

/**
 * Installs a previously obtained model stream into app-private storage.
 * Network/SAF acquisition stays outside this class; all sources pass through the same byte-count,
 * SHA-256, manifest, runtime-lease and rollback gates before becoming active.
 */
class AiModelArtifactInstaller(
    private val root: File,
    private val leaseRegistry: EngineRuntimeLeaseRegistry,
    private val clock: () -> Long = System::currentTimeMillis
) {
    private val promotion = AtomicEngineRuntimePromotion(root, leaseRegistry)

    suspend fun install(
        descriptor: AiModelDescriptor,
        source: InputStream,
        sourceDescription: String,
        onProgress: (copiedBytes: Long, expectedBytes: Long) -> Unit = { _, _ -> }
    ): AiModelInstallResult = withContext(Dispatchers.IO) {
        val manifestValidation = AiModelManifestValidator.validate(descriptor)
        if (!manifestValidation.isValid) {
            return@withContext result(
                AiModelInstallStatus.INVALID_MANIFEST, descriptor.modelId,
                detail = manifestValidation.errors.joinToString("; ")
            )
        }
        if (!descriptor.productionApproved) {
            return@withContext result(
                AiModelInstallStatus.MODEL_NOT_APPROVED, descriptor.modelId,
                detail = "Modelo ainda não passou pelos gates de canto PT-BR, licença e validação humana."
            )
        }
        if (!Regex("^[a-z0-9][a-z0-9._-]{1,80}$").matches(descriptor.modelId)) {
            return@withContext result(
                AiModelInstallStatus.INVALID_MODEL_ID, descriptor.modelId,
                detail = "Model ID inválido para armazenamento."
            )
        }
        if (!root.exists() && !root.mkdirs()) {
            return@withContext result(
                AiModelInstallStatus.ROOT_UNAVAILABLE, descriptor.modelId,
                detail = "Não foi possível criar o diretório privado de modelos."
            )
        }
        if (!root.isDirectory || root.absoluteFile.path != root.canonicalFile.path) {
            return@withContext result(
                AiModelInstallStatus.ROOT_UNAVAILABLE, descriptor.modelId,
                detail = "Raiz de modelos inválida ou vinculada por symlink."
            )
        }

        val modelHome = File(root, descriptor.modelId)
        if (!modelHome.exists() && !modelHome.mkdirs()) {
            return@withContext result(
                AiModelInstallStatus.STAGING_UNAVAILABLE, descriptor.modelId,
                detail = "Não foi possível preparar a pasta privada do modelo."
            )
        }
        if (EngineRuntimePathGuard.resolve(root, descriptor.modelId, true, true) == null) {
            return@withContext result(
                AiModelInstallStatus.STAGING_UNAVAILABLE, descriptor.modelId,
                detail = "O caminho do modelo não passou pela proteção canônica."
            )
        }

        val stagingName = "staging-${clock()}-${sequence.incrementAndGet()}"
        val staging = File(modelHome, stagingName)
        if (!staging.mkdir()) {
            return@withContext result(
                AiModelInstallStatus.STAGING_UNAVAILABLE, descriptor.modelId,
                detail = "Não foi possível criar uma pasta de staging exclusiva."
            )
        }

        val modelFile = File(staging, MODEL_FILE_NAME)
        val digest = MessageDigest.getInstance("SHA-256")
        var copied = 0L
        try {
            source.use { input ->
                FileOutputStream(modelFile).use { output ->
                    val buffer = ByteArray(COPY_BUFFER_BYTES)
                    while (true) {
                        currentCoroutineContext().ensureActive()
                        val count = input.read(buffer)
                        if (count < 0) break
                        copied += count
                        if (copied > descriptor.sizeBytes ||
                            copied > AiModelManifestValidator.MAX_MODEL_BYTES
                        ) {
                            return@withContext result(
                                AiModelInstallStatus.SIZE_MISMATCH, descriptor.modelId,
                                preservedStagingPath = staging.absolutePath,
                                detail = "O arquivo recebido excede o tamanho declarado; o staging foi preservado."
                            )
                        }
                        digest.update(buffer, 0, count)
                        output.write(buffer, 0, count)
                        onProgress(copied, descriptor.sizeBytes)
                    }
                    output.flush()
                    output.fd.sync()
                }
            }
        } catch (cancelled: kotlinx.coroutines.CancellationException) {
            throw cancelled
        } catch (error: Exception) {
            return@withContext result(
                AiModelInstallStatus.STAGING_UNAVAILABLE, descriptor.modelId,
                preservedStagingPath = staging.absolutePath,
                detail = "Falha durante a cópia; staging preservado: ${error.message ?: error.javaClass.simpleName}"
            )
        }

        if (copied != descriptor.sizeBytes) {
            return@withContext result(
                AiModelInstallStatus.SIZE_MISMATCH, descriptor.modelId,
                preservedStagingPath = staging.absolutePath,
                detail = "Tamanho recebido $copied bytes; esperado ${descriptor.sizeBytes}. Staging preservado."
            )
        }

        val actualHash = digest.digest().joinToString("") {
            (it.toInt() and 0xff).toString(16).padStart(2, '0')
        }
        if (!actualHash.equals(descriptor.sha256, ignoreCase = true)) {
            return@withContext result(
                AiModelInstallStatus.HASH_MISMATCH, descriptor.modelId,
                preservedStagingPath = staging.absolutePath,
                detail = "SHA-256 divergente; o modelo não foi ativado e o staging foi preservado."
            )
        }

        val manifest = JSONObject()
            .put("schemaVersion", INSTALL_MANIFEST_SCHEMA)
            .put("modelId", descriptor.modelId)
            .put("engine", descriptor.engine.name)
            .put("languages", org.json.JSONArray(descriptor.languages.toList()))
            .put("sha256", actualHash)
            .put("sizeBytes", copied)
            .put("licenseId", descriptor.licenseId)
            .put("licenseUrl", descriptor.licenseUrl)
            .put("modelUrl", descriptor.modelUrl)
            .put("sampleRateHz", descriptor.sampleRateHz)
            .put("frameStepMillis", descriptor.frameStepMillis)
            .put("engineVersion", descriptor.modelId)
            .put("sourceDescription", sourceDescription.take(256))
            .put("installedAtUtcEpochMillis", clock())
        File(staging, INSTALL_MANIFEST_FILE).writeText(manifest.toString(), Charsets.UTF_8)

        val stagingRelative = "${descriptor.modelId}/$stagingName"
        val activeRelative = "${descriptor.modelId}/active"
        val backupRelative = "${descriptor.modelId}/backup"
        val validator = EngineRuntimeValidator { directory ->
            val file = File(directory, MODEL_FILE_NAME)
            val metadata = File(directory, INSTALL_MANIFEST_FILE)
            file.isFile && metadata.isFile &&
                file.length() == descriptor.sizeBytes &&
                sha256(file).equals(descriptor.sha256, ignoreCase = true) &&
                runCatching {
                    val parsed = JSONObject(metadata.readText())
                    parsed.optString("modelId") == descriptor.modelId &&
                        parsed.optString("sha256").equals(descriptor.sha256, ignoreCase = true) &&
                        parsed.optLong("sizeBytes") == descriptor.sizeBytes &&
                        parsed.optInt("schemaVersion") == INSTALL_MANIFEST_SCHEMA
                }.getOrDefault(false)
        }
        val promoted = promotion.promote(
            runtimeId = "ai-model:${descriptor.modelId}",
            stagingRelativePath = stagingRelative,
            activeRelativePath = activeRelative,
            backupRelativePath = backupRelative,
            validator = validator
        )
        when (promoted.status) {
            RuntimePromotionStatus.PROMOTED -> AiModelInstallResult(
                AiModelInstallStatus.INSTALLED,
                descriptor.modelId,
                activeModelPath = File(root, activeRelative + "/" + MODEL_FILE_NAME).absolutePath,
                promotionStatus = promoted.status,
                detail = "Modelo verificado por tamanho e SHA-256, instalado e ativado com sucesso."
            )
            RuntimePromotionStatus.BLOCKED_BY_ACTIVE_LEASE -> result(
                AiModelInstallStatus.PROMOTION_BLOCKED, descriptor.modelId,
                preservedStagingPath = staging.absolutePath,
                promotionStatus = promoted.status,
                detail = "Modelo está em uso; staging e runtime ativo foram preservados."
            )
            else -> result(
                AiModelInstallStatus.PROMOTION_FAILED, descriptor.modelId,
                preservedStagingPath = staging.absolutePath,
                promotionStatus = promoted.status,
                detail = promoted.detail
            )
        }
    }

    private fun sha256(file: File): String {
        val digest = MessageDigest.getInstance("SHA-256")
        FileInputStream(file).use { input ->
            val buffer = ByteArray(COPY_BUFFER_BYTES)
            while (true) {
                val count = input.read(buffer)
                if (count < 0) break
                digest.update(buffer, 0, count)
            }
        }
        return digest.digest().joinToString("") {
            (it.toInt() and 0xff).toString(16).padStart(2, '0')
        }
    }

    private fun result(
        status: AiModelInstallStatus,
        modelId: String,
        activeModelPath: String? = null,
        preservedStagingPath: String? = null,
        promotionStatus: RuntimePromotionStatus? = null,
        detail: String
    ) = AiModelInstallResult(
        status, modelId, activeModelPath, preservedStagingPath, promotionStatus, detail
    )

    companion object {
        const val MODEL_FILE_NAME = "model.bin"
        const val INSTALL_MANIFEST_FILE = "install-manifest.json"
        const val INSTALL_MANIFEST_SCHEMA = 1
        private const val COPY_BUFFER_BYTES = 64 * 1024
        private val sequence = AtomicLong(0)
    }
}
