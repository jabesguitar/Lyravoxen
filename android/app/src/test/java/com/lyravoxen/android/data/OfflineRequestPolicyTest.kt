package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class OfflineRequestPolicyTest {
    @Test
    fun supportsOnlySevenFourteenAndThirtyDayRetention() {
        val day = 24L * 60L * 60L * 1000L
        assertEquals(10_000L + 7L * day, OfflineRequestPolicy.expiresAt(10_000L, 7))
        assertEquals(10_000L + 14L * day, OfflineRequestPolicy.expiresAt(10_000L, 14))
        assertEquals(10_000L + 30L * day, OfflineRequestPolicy.expiresAt(10_000L, 30))
        assertFalse(runCatching { OfflineRequestPolicy.expiresAt(10_000L, 3) }.isSuccess)
    }

    @Test
    fun expiryBoundaryIsDeterministic() {
        assertFalse(OfflineRequestPolicy.isExpired(200L, 199L))
        assertTrue(OfflineRequestPolicy.isExpired(200L, 200L))
        assertTrue(OfflineRequestPolicy.isExpired(200L, 201L))
    }

    @Test
    fun onlyDirectHttpAudioCandidatesAreAccepted() {
        assertEquals("https://files.example.org/music.mp3",
            OfflineRequestPolicy.validateDirectDownloadUrl("https://files.example.org/music.mp3"))
        assertEquals("", OfflineRequestPolicy.validateDirectDownloadUrl("javascript:alert(1)"))
        assertEquals("", OfflineRequestPolicy.validateDirectDownloadUrl("https://youtu.be/abcdefghijk"))
        assertEquals("", OfflineRequestPolicy.validateDirectDownloadUrl("https://www.youtube.com/watch?v=abcdefghijk"))
        assertEquals("", OfflineRequestPolicy.validateDirectDownloadUrl("https://user:pass@files.example.org/a.mp3"))
    }

    @Test
    fun rejectsUnsafeMimeTypesAndSanitizesFileNames() {
        assertTrue(OfflineRequestPolicy.isAudioMime("audio/mpeg"))
        assertTrue(OfflineRequestPolicy.isAudioMime("application/octet-stream"))
        assertFalse(OfflineRequestPolicy.isAudioMime("text/html"))
        assertEquals("Louvor___", OfflineRequestPolicy.safeFileName("Louvor:/?"))
        assertEquals("pedido-audio", OfflineRequestPolicy.safeFileName("..."))
    }
}
