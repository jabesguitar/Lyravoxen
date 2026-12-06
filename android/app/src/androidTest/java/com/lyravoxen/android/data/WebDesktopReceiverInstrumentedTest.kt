package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import java.net.Socket
import java.net.URI
import java.nio.charset.StandardCharsets

@RunWith(AndroidJUnit4::class)
class WebDesktopReceiverInstrumentedTest {
    @Test
    fun stateEndpointRequiresBearerTokenAndServesAuthorizedSnapshot() {
        val receiver = WebDesktopReceiver(0)
        try {
            receiver.update(
                DesktopSnapshot(
                    section = "Letras",
                    title = "Receiver integration",
                    artist = "Test artist",
                    status = "Ready"
                )
            )
            val uri = URI(receiver.start().getOrThrow())
            val token = uri.rawFragment.substringAfter("k=")
            assertTrue(uri.port > 0)

            val denied = request(uri.host, uri.port, null)
            assertTrue(denied.startsWith("HTTP/1.1 401"))

            val allowed = request(uri.host, uri.port, token)
            assertTrue(allowed.startsWith("HTTP/1.1 200"))
            assertTrue(allowed.contains("Receiver integration"))
        } finally {
            receiver.stop()
        }
    }

    private fun request(host: String, port: Int, token: String?): String {
        Socket(host, port).use { socket ->
            socket.soTimeout = 4000
            val authorization = token?.let { "Authorization: Bearer $it\r\n" }.orEmpty()
            val request = "GET /state HTTP/1.1\r\nHost: $host\r\n$authorizationConnection: close\r\n\r\n"
                .replace("$authorizationConnection", "Connection")
            socket.getOutputStream().apply {
                write(request.toByteArray(StandardCharsets.UTF_8))
                flush()
            }
            return socket.getInputStream().bufferedReader(StandardCharsets.UTF_8).readText()
        }
    }

    private val authorizationConnection = "Connection"
}
