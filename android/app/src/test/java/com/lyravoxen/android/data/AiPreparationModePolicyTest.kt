package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class AiPreparationModePolicyTest {
    @Test
    fun offlineNeverAllowsNetworkAndHybridUsesLocalFirst() {
        val offline = AiPreparationModePolicy.plan(AiPreparationMode.Offline)
        assertTrue(offline.allowLocalLyricsLookup)
        assertTrue(offline.allowLocalProfileLookup)
        assertFalse(offline.allowNetworkLookup)
        assertTrue(offline.localFirst)

        val hybrid = AiPreparationModePolicy.plan(AiPreparationMode.Hybrid)
        assertTrue(hybrid.allowLocalLyricsLookup)
        assertTrue(hybrid.allowLocalProfileLookup)
        assertTrue(hybrid.allowNetworkLookup)
        assertTrue(hybrid.localFirst)
    }

    @Test
    fun onlineModeUsesOnlyOnlineLookup() {
        val online = AiPreparationModePolicy.plan(AiPreparationMode.Online)
        assertFalse(online.allowLocalLyricsLookup)
        assertTrue(online.allowLocalProfileLookup)
        assertTrue(online.allowNetworkLookup)
        assertFalse(online.localFirst)
    }

    @Test
    fun invalidOrMissingPersistedModeDefaultsToHybrid() {
        assertEquals(AiPreparationMode.Hybrid, AiPreparationMode.parseOrDefault(null))
        assertEquals(AiPreparationMode.Hybrid, AiPreparationMode.parseOrDefault("unknown"))
        assertEquals(AiPreparationMode.Offline, AiPreparationMode.parseOrDefault("offline"))
        assertEquals(AiPreparationMode.Online, AiPreparationMode.parseOrDefault("ONLINE"))
    }
}
