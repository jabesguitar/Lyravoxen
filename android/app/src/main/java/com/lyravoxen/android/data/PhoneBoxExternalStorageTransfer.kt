package com.lyravoxen.android.data

import android.content.Context
import android.net.Uri
import android.provider.DocumentsContract
import java.io.File
import java.io.IOException

data class PhoneBoxExternalTransferResult(
    val contentUri: Uri,
    val displayName: String,
    val bytesCopied: Long,
    val sha256: String,
    val reusedExisting: Boolean
)

/**
 * Copies an already verified OfflineLibrary file into a user-authorized SAF tree.
 * The source is never moved/deleted. Destination is removed if streaming, SHA validation or
 * catalog commit fails.
 */
class PhoneBoxExternalStorageTransfer(context: Context) {
    private val appContext = context.applicationContext
    private val resolver = appContext.contentResolver
    private val locationStore = PhoneBoxLocationStore(appContext)
    private val catalog = PhoneBoxCatalogStore(appContext)
    private val managedRoot = File(appContext.filesDir, "offline-requests").canonicalFile

    fun exportManagedCopy(
        copy: OfflineRequestCopy,
        maxBytes: Long = DEFAULT_MAX_EXPORT_BYTES
    ): Result<PhoneBoxExternalTransferResult> = runCatching {
        require(maxBytes > 0L)
        val source = File(copy.localPath).canonicalFile
        require(source.path.startsWith(managedRoot.path + File.separator) && source.isFile) {
            "A origem não pertence à biblioteca Offline gerenciada pelo aplicativo."
        }
        require(copy.sizeBytes > 0L && copy.sizeBytes <= maxBytes && source.length() == copy.sizeBytes) {
            "Tamanho da cópia offline inválido ou acima do limite."
        }
        require(copy.sha256.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "SHA-256 da cópia offline inválido."
        }

        val location = locationStore.probe()
        require(location.status == PhoneBoxLocationStatus.PROVIDER_AVAILABLE && location.canRead && location.canWrite) {
            when (location.status) {
                PhoneBoxLocationStatus.INTERNAL_ONLY -> "Conecte uma pasta SD/USB com permissão de gravação."
                PhoneBoxLocationStatus.READ_ONLY -> "A pasta selecionada permite somente leitura."
                PhoneBoxLocationStatus.PERMISSION_REVOKED -> "A permissão SAF foi revogada. Reconecte a pasta."
                PhoneBoxLocationStatus.TEMPORARILY_UNAVAILABLE -> "A unidade/provedor está temporariamente indisponível."
                PhoneBoxLocationStatus.PROVIDER_AVAILABLE -> "A pasta não permite gravação."
            }
        }
        val treeUri = locationStore.selectedTreeUri() ?: error("Nenhuma pasta SAF selecionada.")
        val treeId = DocumentsContract.getTreeDocumentId(treeUri)
        val rootDocument = DocumentsContract.buildDocumentUriUsingTree(treeUri, treeId)
        val catalogId = CATALOG_ID_PREFIX + copy.requestId
        val existingCatalog = catalog.read()
        if (!existingCatalog.isValid) throw IOException("Catálogo PhoneBox corrompido; exportação bloqueada.")
        val existing = existingCatalog.entries.firstOrNull { it.id == catalogId }
        if (existing != null) {
            require(existing.sha256.equals(copy.sha256, true) && existing.sizeBytes == copy.sizeBytes) {
                "Já existe uma cópia SAF diferente para este pedido; remova-a pelo gerenciador antes de exportar novamente."
            }
            return@runCatching PhoneBoxExternalTransferResult(
                Uri.parse(existing.contentUri), existing.displayName, existing.sizeBytes, existing.sha256, true
            )
        }

        val displayName = safeDisplayName(copy.title, copy.mimeType)
        val destination = DocumentsContract.createDocument(resolver, rootDocument, copy.mimeType, displayName)
            ?: throw IOException("O provedor SAF não conseguiu criar o arquivo de destino.")
        try {
            val output = resolver.openOutputStream(destination, "w")
                ?: throw IOException("O provedor SAF não abriu o arquivo para gravação.")
            val result = source.inputStream().use { input ->
                output.use { stream ->
                    PhoneBoxStreamTransfer.copyAndVerify(input, stream, copy.sha256, maxBytes)
                }
            }
            check(result.bytesCopied == copy.sizeBytes) { "O tamanho exportado não corresponde à cópia original." }
            catalog.upsert(
                PhoneBoxCatalogEntry(
                    id = catalogId,
                    sha256 = result.sha256,
                    sizeBytes = result.bytesCopied,
                    expiresAtEpochMs = copy.expiresAt,
                    pinned = false,
                    ownership = PhoneBoxContentOwnership.APP_MANAGED_COPY,
                    contentUri = destination.toString(),
                    displayName = displayName,
                    mimeType = copy.mimeType
                )
            )
            PhoneBoxExternalTransferResult(destination, displayName, result.bytesCopied, result.sha256, false)
        } catch (failure: Throwable) {
            runCatching { DocumentsContract.deleteDocument(resolver, destination) }
            throw failure
        }
    }

    private fun safeDisplayName(title: String, mimeType: String): String {
        val safe = OfflineRequestPolicy.safeFileName(title)
        if (safe.substringAfterLast('.', "").matches(Regex("[A-Za-z0-9]{2,5}"))) return safe
        val extension = when (mimeType.substringBefore(';').lowercase()) {
            "audio/mpeg" -> "mp3"
            "audio/wav", "audio/x-wav" -> "wav"
            "audio/mp4", "audio/x-m4a" -> "m4a"
            "audio/aac" -> "aac"
            "audio/ogg" -> "ogg"
            "audio/flac" -> "flac"
            else -> "bin"
        }
        return "$safe.$extension"
    }

    companion object {
        const val CATALOG_ID_PREFIX = "saf-copy:"
        const val DEFAULT_MAX_EXPORT_BYTES = 100L * 1024L * 1024L
    }
}
