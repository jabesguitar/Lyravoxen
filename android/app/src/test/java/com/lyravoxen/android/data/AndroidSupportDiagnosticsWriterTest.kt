package com.lyravoxen.android.data

import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.ByteArrayOutputStream
import java.io.IOException
import java.io.OutputStream

class AndroidSupportDiagnosticsWriterTest {
    @Test
    fun writesUtf8AndClosesTheSelectedDestination() = runBlocking {
        val output = TrackingOutputStream()
        AndroidSupportDiagnosticsWriter.write("diagnóstico ç", { output })
        assertEquals("diagnóstico ç", output.toString(Charsets.UTF_8.name()))
        assertTrue(output.closed)
    }

    @Test
    fun missingDestinationStreamIsReportedAsIoFailure() = runBlocking {
        val failure = runCatching {
            AndroidSupportDiagnosticsWriter.write("{}", { null })
        }.exceptionOrNull()
        assertTrue(failure is IOException)
    }

    @Test
    fun providerWriteFailureIsPropagated() = runBlocking {
        val failure = runCatching {
            AndroidSupportDiagnosticsWriter.write("{}", {
                object : OutputStream() {
                    override fun write(value: Int) { throw IOException("provider failed") }
                }
            })
        }.exceptionOrNull()
        assertTrue(failure is IOException)
        assertEquals("provider failed", failure?.message)
    }

    @Test
    fun cancellationIsNotConvertedIntoAnOrdinaryExportFailure() = runBlocking {
        val failure = runCatching {
            AndroidSupportDiagnosticsWriter.write("{}", {
                throw CancellationException("cancelled")
            })
        }.exceptionOrNull()
        assertTrue(failure is CancellationException)
    }

    private class TrackingOutputStream : ByteArrayOutputStream() {
        var closed = false
        override fun close() {
            closed = true
            super.close()
        }
    }
}
