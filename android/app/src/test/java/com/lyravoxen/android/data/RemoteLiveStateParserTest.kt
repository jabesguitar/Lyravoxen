package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class RemoteLiveStateParserTest {
    @Test
    fun parsesCurrentProjectionAndPreparedNextFromWindowsLiveJson() {
        val payload = """{
            "now":{"title":"Louvor","state":"tocando","line":"Linha atual","next":"Próxima frase","manual":true},
            "next":{"title":"Próxima música","videoId":"abc123def45","preview":["Verso 1","Refrão"]},
            "autoAdvance":true,
            "requestCount":3
        }"""
        val state = RemoteLiveStateParser.parse(payload).getOrThrow()
        assertEquals("Louvor", state.title)
        assertEquals("tocando", state.playbackState)
        assertEquals("Linha atual", state.line)
        assertEquals("Próxima frase", state.nextLine)
        assertTrue(state.manual)
        assertEquals("Próxima música", state.nextTitle)
        assertEquals("abc123def45", state.nextVideoId)
        assertEquals(listOf("Verso 1", "Refrão"), state.nextPreview)
        assertTrue(state.autoAdvance)
        assertEquals(3, state.requestCount)
    }

    @Test
    fun acceptsStoppedStateWithoutPreparedNext() {
        val state = RemoteLiveStateParser.parse("""{"now":{"state":"parada"}}""").getOrThrow()
        assertEquals("parada", state.playbackState)
        assertEquals("", state.line)
        assertTrue(state.nextPreview.isEmpty())
        assertFalse(state.autoAdvance)
        assertEquals(0, state.requestCount)
    }

    @Test
    fun ignoresMalformedRemoteVideoIdsBeforeBuildingActionLinks() {
        val state = RemoteLiveStateParser.parse(
            """{"now":{"state":"tocando"},"next":{"videoId":"https://evil.example"}}"""
        ).getOrThrow()
        assertEquals("", state.nextVideoId)
    }

    @Test
    fun rejectsResponsesWithoutCurrentTrackState() {
        assertFalse(RemoteLiveStateParser.parse("""{"status":"ok"}""").isSuccess)
        assertFalse(RemoteLiveStateParser.parse("not-json").isSuccess)
    }
}
