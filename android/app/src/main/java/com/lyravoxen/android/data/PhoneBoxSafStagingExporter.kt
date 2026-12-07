package com.lyravoxen.android.data

import android.content.ContentResolver
import android.net.Uri
import android.provider.DocumentsContract
import java.io.OutputStream

/** Narrow adapter around SAF so staging lifecycle can be unit-tested without deleting documents. */
internal interface PhoneBoxDocumentProvider {
    fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String?
    fun openOutputStream(documentUri: String): OutputStream?
    fun renameDocument(documentUri: String, newDisplayName: String): String?

    /** SAF providers intentionally do not delete user-owned staging documents. */
    fun deleteDocument(documentUri: String): Boolean = false
}

/** Android SAF implementation. All writes stay in the user-selected tree. */
internal class AndroidSafPhoneBoxDocumentProvider(
    private val resolver: ContentResolver
) : PhoneBoxDocumentProvider {
    override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String? {
        val tree = Uri.parse(parentTreeUri)
        require(DocumentsContract.isTreeUri(tree)) { "A SAF tree URI is required" }
        val parentId = DocumentsContract.getTreeDocumentId(tree)
        val parent = DocumentsContract.buildDocumentUriUsingTree(tree, parentId)
        return DocumentsContract.createDocument(resolver, parent, mimeType, displayName)?.toString()
    }

    override fun openOutputStream(documentUri: String): OutputStream? =
        resolver.openOutputStream(Uri.parse(documentUri), "wt")

    override fun renameDocument(documentUri: String, newDisplayName: String): String? =
        DocumentsContract.renameDocument(resolver, Uri.parse(documentUri), newDisplayName)?.toString()
}

sealed class PhoneBoxStagingOutcome {
    /** Cancellation during preflight hashing, before a SAF staging document exists. */
    object PreflightCancelled : PhoneBoxStagingOutcome()
    data class Promoted(val documentUri: String) : PhoneBoxStagingOutcome()
    data class IntegrityRejected(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class RenameUnavailable(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class WriteFailed(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class Incomplete(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class ProtocolRejected(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class Cancelled(val stagingUri: String) : PhoneBoxStagingOutcome()
    data class PeerRejected(val reason: String) : PhoneBoxStagingOutcome()
}

/** Strategy contract for a validated, authorized PhoneBox destination. */
internal interface PhoneBoxTransferStagingExporter {
    fun beginAuthorized(grant: PhoneBoxTransferGrant): PhoneBoxStagingSession
}

/**
 * SAF staging writer. It never deletes the source or staging document. Promotion is a
 * same-provider rename request; SAF providers do not guarantee filesystem-level atomicity.
 */
internal class PhoneBoxSafStagingExporter(
    private val provider: PhoneBoxDocumentProvider
) : PhoneBoxTransferStagingExporter {

    override fun beginAuthorized(grant: PhoneBoxTransferGrant): PhoneBoxStagingSession {
        val request = grant.request
        return begin(
            request.destinationTreeUri,
            request.finalName,
            request.transferId,
            request.mimeType,
            request.expectedBytes,
            request.expectedSha256,
            request.maxBytes
        )
    }

    fun begin(
        parentTreeUri: String,
        finalName: String,
        transferId: String,
        mimeType: String,
        expectedBytes: Long,
        expectedSha256: String,
        maxBytes: Long
    ): PhoneBoxStagingSession {
        require(parentTreeUri.isNotBlank()) { "A user-selected SAF tree is required" }
        require(mimeType.isNotBlank() && !mimeType.contains('\r') && !mimeType.contains('\n')) {
            "Invalid MIME type"
        }
        val stagingName = PhoneBoxTransferIntegrityVerifier.stagingName(finalName, transferId)
            ?: throw IllegalArgumentException("Unsafe staging or final filename")
        val stagingUri = provider.createDocument(parentTreeUri, mimeType, stagingName)
            ?: throw IllegalStateException("SAF provider could not create a staging document")
        val stream = provider.openOutputStream(stagingUri)
            ?: throw IllegalStateException("SAF provider could not open the staging document")
        val verifier = PhoneBoxTransferIntegrityVerifier(expectedBytes, expectedSha256, maxBytes)
        return PhoneBoxStagingSession(provider, stagingUri, finalName, stream, verifier)
    }
}

internal class PhoneBoxStagingSession(
    private val provider: PhoneBoxDocumentProvider,
    private val stagingUri: String,
    private val finalName: String,
    private val output: OutputStream,
    private val verifier: PhoneBoxTransferIntegrityVerifier,
    private val cleanupOnAbort: Boolean = false
) : AutoCloseable {
    private var finished = false
    private var failed = false

    @Synchronized
    fun write(buffer: ByteArray, offset: Int = 0, length: Int = buffer.size - offset) {
        check(!finished) { "Staging session already finalized" }
        check(!failed) { "Staging session is in failed state" }
        try {
            verifier.update(buffer, offset, length)
            output.write(buffer, offset, length)
        } catch (error: Exception) {
            failed = true
            runCatching { output.close() }
            cleanupAbortedStaging()
            throw error
        }
    }

    @Synchronized
    fun finish(): PhoneBoxStagingOutcome {
        check(!finished) { "Staging session already finalized" }
        finished = true
        if (failed) {
            runCatching { output.close() }
            cleanupAbortedStaging()
            return PhoneBoxStagingOutcome.WriteFailed(stagingUri)
        }
        try {
            output.flush()
            output.close()
        } catch (_: Exception) {
            failed = true
            runCatching { output.close() }
            cleanupAbortedStaging()
            return PhoneBoxStagingOutcome.WriteFailed(stagingUri)
        }
        if (!verifier.finish()) {
            cleanupAbortedStaging()
            return PhoneBoxStagingOutcome.IntegrityRejected(stagingUri)
        }
        val promoted = runCatching { provider.renameDocument(stagingUri, finalName) }.getOrNull()
        return if (promoted != null) PhoneBoxStagingOutcome.Promoted(promoted)
        else {
            cleanupAbortedStaging()
            PhoneBoxStagingOutcome.RenameUnavailable(stagingUri)
        }
    }

    @Synchronized
    fun cancel(): PhoneBoxStagingOutcome {
        check(!finished) { "Staging session already finalized" }
        finished = true
        runCatching { output.close() }
        cleanupAbortedStaging()
        return PhoneBoxStagingOutcome.Cancelled(stagingUri)
    }

    @Synchronized
    fun rejectIncomplete(): PhoneBoxStagingOutcome {
        check(!finished) { "Staging session already finalized" }
        finished = true
        runCatching { output.close() }
        cleanupAbortedStaging()
        return PhoneBoxStagingOutcome.Incomplete(stagingUri)
    }

    @Synchronized
    fun rejectProtocol(): PhoneBoxStagingOutcome {
        check(!finished) { "Staging session already finalized" }
        finished = true
        runCatching { output.close() }
        cleanupAbortedStaging()
        return PhoneBoxStagingOutcome.ProtocolRejected(stagingUri)
    }

    @Synchronized
    fun failWrite(): PhoneBoxStagingOutcome {
        if (!finished) {
            finished = true
            failed = true
            runCatching { output.close() }
            cleanupAbortedStaging()
        }
        return PhoneBoxStagingOutcome.WriteFailed(stagingUri)
    }

    /** Deletes only when the exporter explicitly opted into app-private staging cleanup. */
    private fun cleanupAbortedStaging() {
        if (cleanupOnAbort) runCatching { provider.deleteDocument(stagingUri) }
    }

    /** SAF sessions remain non-destructive; internal sessions opt into cleanupOnAbort. */
    @Synchronized
    override fun close() {
        if (!finished) {
            finished = true
            runCatching { output.close() }
            cleanupAbortedStaging()
        }
    }
}
