package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import java.util.Base64

class CloudRequestsTest {
    @Test
    fun parsesOriginalLyraFormPayloadAndMultipleSongs() {
        val json = """{"grupo":"Louvor Jovem","itens":[{"nome":"Graça","link":"https://youtu.be/abcdefghijk"},{"nome":"Esperança","link":"youtube.com/watch?v=abcdefghijk"}]}"""
        val token = Base64.getEncoder().encodeToString(json.toByteArray(Charsets.UTF_8))
        val requests = RequestMessageParser.parse("Pedido de músicas\n#LYRA:" + token, "cloud-1", 123L)
        assertEquals(2, requests.size)
        assertEquals("Louvor Jovem", requests[0].group)
        assertEquals("Graça", requests[0].name)
        assertEquals("https://youtu.be/abcdefghijk", requests[0].url)
    }

    @Test
    fun parsesPlainWhatsappTextAndGroup() {
        val text = "Pedido de músicas\nConjunto: Ministério Vida\n1. Canção Nova - https://youtu.be/abcdefghijk"
        val requests = RequestMessageParser.parse(text, "cloud-2", 456L)
        assertEquals(1, requests.size)
        assertEquals("Ministério Vida", requests[0].group)
        assertEquals("Canção Nova", requests[0].name)
    }

    @Test
    fun ignoresInvalidLinksAndRejectsNonHttpSchemes() {
        assertEquals("", RequestMessageParser.normalizeLink("javascript:alert(1)"))
        assertEquals("", RequestMessageParser.normalizeLink("https://"))
        assertTrue(RequestMessageParser.parse("Grupo: Teste\nhttps://", "cloud-3", 1L).isEmpty())
    }

    @Test
    fun preservesUnrecognizedMessageForManualReview() {
        val requests = RequestMessageParser.parse("Pedido sem link reconhecível", "cloud-4", 1L)
        assertEquals(1, requests.size)
        assertTrue(requests[0].url.isBlank())
        assertEquals("Pedido sem link reconhecível", requests[0].rawText)
    }

    @Test
    fun retriesWithExponentialBackoffAndCapsAtFiveMinutes() {
        assertEquals(20_000L, RequestSyncPolicy.retryDelayMillis(0))
        assertEquals(20_000L, RequestSyncPolicy.retryDelayMillis(1))
        assertEquals(40_000L, RequestSyncPolicy.retryDelayMillis(2))
        assertEquals(80_000L, RequestSyncPolicy.retryDelayMillis(3))
        assertEquals(160_000L, RequestSyncPolicy.retryDelayMillis(4))
        assertEquals(300_000L, RequestSyncPolicy.retryDelayMillis(5))
        assertEquals(300_000L, RequestSyncPolicy.retryDelayMillis(12))
    }

    @Test
    fun normalizesServiceUrlAndSanitizesToken() {
        assertEquals("https://example.workers.dev", CloudRequestsClient.normalizeBaseUrl("example.workers.dev/pedido"))
        assertEquals("", CloudRequestsClient.normalizeBaseUrl("http://example.workers.dev"))
        assertEquals("Abc_123", CloudRequestsClient.safeToken("Abc_123 !"))
    }
}
