package com.lyravoxen.android.data

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL
import java.net.URLEncoder

/** Cliente para comandos que o servidor remoto Windows já publica em /api, sempre protegido por PIN. */
class RemoteControlClient {
    suspend fun command(baseAddress: String, pin: String, command: String, argument: String = ""): Result<String> =
        withContext(Dispatchers.IO) {
            runCatching {
                val base = baseAddress.trim().removeSuffix("/")
                require(base.startsWith("http://") || base.startsWith("https://")) {
                    "Informe o endereço completo do computador, por exemplo http://192.168.0.5:5280"
                }
                require(pin.trim().length >= 4) { "Informe o PIN de 4 dígitos mostrado pelo Lyravoxen Windows." }
                val query = listOf("pin" to pin.trim(), "c" to command, "a" to argument).joinToString("&") {
                    (key, value) -> "$key=${URLEncoder.encode(value, "UTF-8")}"
                }
                val connection = (URL("$base/api?$query").openConnection() as HttpURLConnection).apply {
                    requestMethod = "GET"
                    connectTimeout = 5000
                    readTimeout = 15000
                    setRequestProperty("Accept", "application/json")
                }
                try {
                    val code = connection.responseCode
                    val stream = if (code in 200..299) connection.inputStream else connection.errorStream
                    val body = stream.bufferedReader().use { it.readText() }
                    if (code !in 200..299) {
                        val error = runCatching { JSONObject(body).optString("error") }.getOrDefault(body)
                        error(if (code == 401) "PIN incorreto. Confira o PIN no computador." else "Servidor HTTP $code: $error")
                    }
                    val json = JSONObject(body)
                    json.optString("status").ifBlank { body }
                } finally { connection.disconnect() }
            }
        }
}
