package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.File
import java.io.IOException
import java.io.InputStream
import java.security.MessageDigest
import java.util.concurrent.CancellationException

class PhoneBoxTransferSourceStagerTest {
    private fun tempDirectory(): File =
        File.createTempFile("phonebox-stage-test-", ".dir").apply {
            assertTrue(delete())
            assertTrue(mkdir())
        }

    private fun sha(bytes: ByteArray) =
        MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    @Test fun stagesBoundedSourceWithNameMimeSizeAndShaAndDeletesOnlyPrivateCopy() {
        val directory = tempDirectory()
        val payload = "user-selected SAF source".toByteArray()
        val progress = mutableListOf<Long>()
        val prepared = PhoneBoxTransferSourceStager(directory, bufferSize = 4).stage(
            ByteArrayInputStream(payload), "song.mp3", "audio/mpeg", 4096,
            onProgress = { progress += it }
        )
        assertEquals("song.mp3", prepared.displayName)
        assertEquals("audio/mpeg", prepared.mimeType)
        assertEquals(payload.size.toLong(), prepared.expectedBytes)
        assertEquals(sha(payload), prepared.expectedSha256)
        assertArrayEquals(payload, prepared.file.readBytes())
        assertTrue(progress.last() == payload.size.toLong())
        assertEquals(1, directory.listFiles()!!.size)
        prepared.close()
        assertFalse(prepared.file.exists())
        assertEquals(0, directory.listFiles()!!.size)
        directory.delete()
    }

    @Test fun rejectsOverLimitAndRemovesPartialCacheFile() {
        val directory = tempDirectory()
        assertThrows(IOException::class.java) {
            PhoneBoxTransferSourceStager(directory, bufferSize = 3).stage(
                ByteArrayInputStream("too large".toByteArray()), "large.bin", "application/octet-stream", 4
            )
        }
        assertEquals(0, directory.listFiles()!!.size)
        directory.delete()
    }

    @Test fun rejectsUnsafeNamesAndMimeBeforeCreatingCacheArtifacts() {
        val directory = tempDirectory()
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferSourceStager(directory).stage(
                ByteArrayInputStream(byteArrayOf(1)), "../escape.bin", "application/octet-stream", 10
            )
        }
        assertThrows(IllegalArgumentException::class.java) {
            PhoneBoxTransferSourceStager(directory).stage(
                ByteArrayInputStream(byteArrayOf(1)), "safe.bin", "application/octet-stream\r\nX: y", 10
            )
        }
        assertEquals(0, directory.listFiles()!!.size)
        directory.delete()
    }

    @Test fun cancellationAndReadFailureRemovePartialFiles() {
        val directory = tempDirectory()
        assertThrows(CancellationException::class.java) {
            PhoneBoxTransferSourceStager(directory, bufferSize = 2).stage(
                ByteArrayInputStream("cancel".toByteArray()), "cancel.bin", "application/octet-stream", 20,
                isCancelled = { true }
            )
        }
        var brokenStreamClosed = false
        val broken = object : InputStream() {
            override fun read(): Int = throw IOException("source failed")
            override fun read(buffer: ByteArray, offset: Int, length: Int): Int = throw IOException("source failed")
            override fun close() {
                brokenStreamClosed = true
            }
        }
        assertThrows(IOException::class.java) {
            PhoneBoxTransferSourceStager(directory).stage(
                broken, "broken.bin", "application/octet-stream", 20
            )
        }
        assertTrue("SAF source stream must close after read failure", brokenStreamClosed)
        assertEquals(0, directory.listFiles()!!.size)
        directory.delete()
    }

    @Test fun emptySourceProducesValidEmptyShaAndPreparedCopy() {
        val directory = tempDirectory()
        val prepared = PhoneBoxTransferSourceStager(directory).stage(
            ByteArrayInputStream(byteArrayOf()), "empty.bin", "application/octet-stream", 0
        )
        assertEquals(0L, prepared.expectedBytes)
        assertEquals(sha(byteArrayOf()), prepared.expectedSha256)
        assertEquals(0, prepared.file.length())
        prepared.close()
        directory.delete()
    }
    @Test fun closesUserSelectedStreamOnSuccessAndCancellation() {
        val directory = tempDirectory()
        class TrackingInput(bytes: ByteArray) : ByteArrayInputStream(bytes) {
            var wasClosed = false
            override fun close() {
                wasClosed = true
                super.close()
            }
        }

        val successfulInput = TrackingInput("staged bytes".toByteArray())
        val prepared = PhoneBoxTransferSourceStager(directory, bufferSize = 3).stage(
            successfulInput,
            "success.bin",
            "application/octet-stream",
            128
        )
        assertTrue("SAF source stream must close after successful staging", successfulInput.wasClosed)
        assertTrue("Prepared private copy exists until the caller closes it", prepared.file.exists())
        prepared.close()
        assertFalse("Closing the prepared source removes only the app-private copy", prepared.file.exists())

        val cancelledInput = TrackingInput("cancel me".toByteArray())
        assertThrows(CancellationException::class.java) {
            PhoneBoxTransferSourceStager(directory, bufferSize = 2).stage(
                cancelledInput,
                "cancel.bin",
                "application/octet-stream",
                128,
                isCancelled = { true }
            )
        }
        assertTrue("SAF source stream must close when staging is cancelled", cancelledInput.wasClosed)
        assertEquals(0, directory.listFiles()!!.size)
        directory.delete()
    }

}
