package com.lyravoxen.android.data

import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ProcessExitDiagnosticsTest {
    @Test
    fun mapsAllPlatformExitReasonsWithoutExposingUnknownValues() {
        val expected = listOf(
            "unknown",
            "self-exit",
            "signaled",
            "low-memory",
            "crash",
            "native-crash",
            "anr",
            "initialization-failure",
            "permission-change",
            "excessive-resource-usage",
            "user-requested",
            "user-stopped",
            "dependency-died",
            "other"
        )
        expected.forEachIndexed { code, label ->
            assertEquals("reason code $code", label, ProcessExitDiagnostics.reasonLabel(code))
        }
        assertEquals("unrecognized", ProcessExitDiagnostics.reasonLabel(-1))
        assertEquals("unrecognized", ProcessExitDiagnostics.reasonLabel(99))
    }

    @Test
    fun cancellationIsPropagatedInsteadOfConvertedToEmptyDiagnostics() = runBlocking {
        val failure = runCatching {
            ProcessExitDiagnostics.queryOrFallback(emptyList<Int>()) {
                throw CancellationException("caller stopped collecting")
            }
        }.exceptionOrNull()
        assertTrue(failure is CancellationException)
    }

    @Test
    fun ordinaryQueryFailureUsesTheSafeFallback() = runBlocking {
        val result = ProcessExitDiagnostics.queryOrFallback(listOf("fallback")) {
            throw IllegalStateException("diagnostics unavailable")
        }
        assertEquals(listOf("fallback"), result)
    }

    @Test
    fun safeLogLineContainsOnlyBoundedDiagnosticFields() {
        val diagnostic = ProcessExitDiagnostic(
            timestampMs = 1234L,
            reasonCode = 6,
            reasonLabel = "anr",
            status = 0,
            pssKb = 1024L,
            rssKb = 2048L,
            importance = 100
        )
        val line = diagnostic.toSafeLogLine()

        assertTrue(line.contains("reason=anr"))
        assertTrue(line.contains("pssKb=1024"))
        assertTrue(line.contains("rssKb=2048"))
        assertFalse(line.contains("description"))
        assertFalse(line.contains("trace"))
        assertFalse(line.contains("token"))
        assertFalse(line.contains("lyrics"))
    }
}
