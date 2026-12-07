package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayOutputStream
import java.io.OutputStream
import java.security.MessageDigest

class PhoneBoxSafStagingExporterTest {
    private class FakeProvider(
        var renameResult: String? = "saf://tree/final"
    ) : PhoneBoxDocumentProvider {
        var createdName: String? = null
        var renamedTo: String? = null
        var deleted = false
        val bytes = ByteArrayOutputStream()

        override fun createDocument(parentTreeUri: String, mimeType: String, displayName: String): String {
            createdName = displayName
            return "saf://tree/$displayName"
        }
        override fun openOutputStream(documentUri: String): OutputStream = bytes
        override fun renameDocument(documentUri: String, newDisplayName: String): String? {
            renamedTo = newDisplayName
            return renameResult
        }
        override fun deleteDocument(documentUri: String): Boolean {
            deleted = true
            return true
        }
    }

    private fun sha256(data: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(data).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    @Test fun verifiedTransferPromotesOnlyBySameProviderRename() {
        val provider = FakeProvider()
        val data = "verified transfer".toByteArray()
        val session = PhoneBoxSafStagingExporter(provider).begin(
            "saf://tree/root", "Louvor.mp3", "tx_77", "audio/mpeg",
            data.size.toLong(), sha256(data), 1024
        )
        session.write(data)
        val result = session.finish()
        assertEquals(PhoneBoxStagingOutcome.Promoted("saf://tree/final"), result)
        assertEquals(".Louvor.mp3.tx_77.partial", provider.createdName)
        assertEquals("Louvor.mp3", provider.renamedTo)
        assertArrayEquals(data, provider.bytes.toByteArray())
        assertFalse(provider.deleted)
    }

    @Test fun hashMismatchLeavesStagingDocumentAndDoesNotPromote() {
        val provider = FakeProvider()
        val expected = "correct".toByteArray()
        val session = PhoneBoxSafStagingExporter(provider).begin(
            "saf://tree/root", "file.bin", "tx_78", "application/octet-stream",
            expected.size.toLong(), sha256(expected), 1024
        )
        session.write("tampered".toByteArray().copyOf(expected.size))
        val result = session.finish()
        assertEquals(PhoneBoxStagingOutcome.IntegrityRejected("saf://tree/.file.bin.tx_78.partial"), result)
        assertNull(provider.renamedTo)
        assertFalse(provider.deleted)
    }

    @Test fun unavailableRenameRetainsVerifiedStagingDocument() {
        val provider = FakeProvider(renameResult = null)
        val data = byteArrayOf(1, 2, 3)
        val session = PhoneBoxSafStagingExporter(provider).begin(
            "saf://tree/root", "file.bin", "tx_79", "application/octet-stream",
            data.size.toLong(), sha256(data), 1024
        )
        session.write(data)
        val result = session.finish()
        assertEquals(PhoneBoxStagingOutcome.RenameUnavailable("saf://tree/.file.bin.tx_79.partial"), result)
        assertEquals("file.bin", provider.renamedTo)
        assertFalse(provider.deleted)
    }

    @Test(expected = IllegalArgumentException::class)
    fun unsafeFinalNameIsRejectedBeforeDocumentCreation() {
        val provider = FakeProvider()
        PhoneBoxSafStagingExporter(provider).begin(
            "saf://tree/root", "../original.bin", "tx_80", "application/octet-stream",
            0, sha256(byteArrayOf()), 100
        )
    }

    @Test fun closingAbandonedSessionDoesNotDeleteStagingOrOriginal() {
        val provider = FakeProvider()
        val data = "partial".toByteArray()
        val session = PhoneBoxSafStagingExporter(provider).begin(
            "saf://tree/root", "file.bin", "tx_81", "application/octet-stream",
            100, sha256(data), 200
        )
        session.write(data)
        session.close()
        assertNull(provider.renamedTo)
        assertFalse(provider.deleted)
        assertEquals(data.size, provider.bytes.size())
    }

    @Test fun authorizedGrantIsRequiredPathForPinnedPeerStaging() {
        val provider = FakeProvider()
        val data = "PhoneBox authorized".toByteArray()
        val certificate = byteArrayOf(4, 2, 4, 2)
        val fingerprint = PhoneBoxTlsPolicy.sha256Fingerprint(certificate)
        val request = PhoneBoxTransferRequest(
            destinationTreeUri = "content://com.example.documents/tree/primary%3ADownload",
            finalName = "PhoneBox.bin",
            transferId = "tx_authorized",
            mimeType = "application/octet-stream",
            expectedBytes = data.size.toLong(),
            expectedSha256 = sha256(data),
            maxBytes = 1024
        )
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(
            request,
            PhoneBoxTransferPeerEvidence("TLSv1.3", true, certificate, fingerprint),
            userConsented = true
        )
        val grant = (result as PhoneBoxTransferAuthorizationResult.Authorized).grant
        val session = PhoneBoxSafStagingExporter(provider).beginAuthorized(grant)
        session.write(data)
        assertTrue(session.finish() is PhoneBoxStagingOutcome.Promoted)
        assertEquals("PhoneBox.bin", provider.renamedTo)
        assertArrayEquals(data, provider.bytes.toByteArray())
        assertFalse(provider.deleted)
    }

}
