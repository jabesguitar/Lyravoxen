package com.lyravoxen.android.data

import org.json.JSONObject
import java.io.BufferedReader
import java.io.IOException
import java.io.InputStreamReader
import java.net.Inet4Address
import java.net.NetworkInterface
import java.net.ServerSocket
import java.net.Socket
import java.nio.charset.StandardCharsets
import java.security.SecureRandom
import android.util.Base64
import java.util.concurrent.ArrayBlockingQueue
import java.util.concurrent.RejectedExecutionException
import java.util.concurrent.ThreadPoolExecutor
import java.util.concurrent.TimeUnit
import java.util.concurrent.ThreadFactory
import java.util.concurrent.atomic.AtomicBoolean

/**
 * Optional LAN mirror. It binds only to a private IPv4 interface, uses a fragment-carried
 * bearer token for state fetches, and bounds client concurrency and HTTP header parsing.
 * This is still plaintext HTTP and is not the PhoneBox mTLS transport.
 */
class WebDesktopReceiver(private val port: Int = 8765) {
    private val running = AtomicBoolean(false)
    private val executor = ThreadPoolExecutor(
        2,
        WebDesktopReceiverPolicy.MAX_CLIENT_THREADS,
        30L,
        TimeUnit.SECONDS,
        ArrayBlockingQueue(WebDesktopReceiverPolicy.MAX_QUEUED_CLIENTS),
        ThreadFactory { task -> Thread(task, "Lyravoxen-WebDesktopReceiver").apply { isDaemon = true } },
        ThreadPoolExecutor.AbortPolicy()
    ).apply { allowCoreThreadTimeOut(true) }

    @Volatile private var server: ServerSocket? = null
    @Volatile private var acceptThread: Thread? = null
    @Volatile private var snapshot = DesktopSnapshot()
    @Volatile private var token = ""

    @Synchronized
    fun start(): Result<String> = runCatching {
        if (!running.get()) {
            val address = privateAddress()
                ?: error("Conecte o celular a uma rede privada Wi-Fi ou Ethernet antes de ativar o receptor.")
            val bytes = ByteArray(24).also { SecureRandom().nextBytes(it) }
            token = Base64.encodeToString(bytes, Base64.URL_SAFE or Base64.NO_PADDING or Base64.NO_WRAP)
            val socket = ServerSocket(port, 8, address)
            server = socket
            running.set(true)
            acceptThread = Thread({
                while (running.get()) {
                    val client = try {
                        socket.accept()
                    } catch (_: Exception) {
                        break
                    }
                    try {
                        executor.execute { handleClient(client) }
                    } catch (_: RejectedExecutionException) {
                        runCatching { client.close() }
                    }
                }
            }, "Lyravoxen-WebDesktopAccept").apply {
                isDaemon = true
                start()
            }
        }
        val activeServer = server ?: error("Receptor indisponível")
        val boundAddress = activeServer.inetAddress.hostAddress
            ?: error("Interface privada indisponível")
        "http://$boundAddress:${activeServer.localPort}/#k=$token"
    }

    fun update(value: DesktopSnapshot) { snapshot = value }
    fun isRunning() = running.get()

    @Synchronized
    fun stop() {
        running.set(false)
        runCatching { server?.close() }
        server = null
        acceptThread = null
        token = ""
    }

    private fun handleClient(client: Socket) {
        try {
            client.use { socket ->
                socket.soTimeout = 4000
                val reader = BufferedReader(InputStreamReader(socket.getInputStream(), StandardCharsets.UTF_8))
                val requestLine = readBoundedLine(reader, WebDesktopReceiverPolicy.MAX_REQUEST_LINE_CHARS)
                val request = WebDesktopReceiverPolicy.parseRequestLine(requestLine)
                if (request == null) {
                    writeResponse(socket, "400 Bad Request", "text/plain; charset=utf-8", "Requisição inválida")
                    return
                }

                val headers = LinkedHashMap<String, String>()
                var headerCount = 0
                var headerChars = 0
                var complete = false
                while (headerCount < WebDesktopReceiverPolicy.MAX_HEADER_COUNT) {
                    val line = readBoundedLine(reader, WebDesktopReceiverPolicy.MAX_HEADER_LINE_CHARS)
                        ?: throw IOException("Cabeçalho incompleto")
                    if (line.isEmpty()) {
                        complete = true
                        break
                    }
                    headerCount++
                    headerChars += line.length
                    if (headerChars > WebDesktopReceiverPolicy.MAX_TOTAL_HEADER_CHARS) {
                        writeResponse(socket, "431 Request Header Fields Too Large", "text/plain; charset=utf-8", "Cabeçalhos excedem o limite")
                        return
                    }
                    val header = WebDesktopReceiverPolicy.parseHeader(line)
                    if (header == null) {
                        writeResponse(socket, "400 Bad Request", "text/plain; charset=utf-8", "Cabeçalho inválido")
                        return
                    }
                    headers[header.first] = header.second
                }
                if (!complete) {
                    writeResponse(socket, "431 Request Header Fields Too Large", "text/plain; charset=utf-8", "Cabeçalhos excedem o limite")
                    return
                }

                val path = request.target.substringBefore("?")
                val authorized = WebDesktopReceiverPolicy.isAuthorized(headers["authorization"], token)
                when {
                    path == "/" -> writeResponse(socket, "200 OK", "text/html; charset=utf-8", page())
                    path == "/state" && !authorized ->
                        writeResponse(socket, "401 Unauthorized", "text/plain; charset=utf-8", "Acesso nao autorizado")
                    path == "/state" -> writeResponse(
                        socket,
                        "200 OK",
                        "application/json; charset=utf-8",
                        JSONObject().put("section", snapshot.section).put("title", snapshot.title)
                            .put("artist", snapshot.artist).put("author", snapshot.author)
                            .put("lyrics", snapshot.lyrics).put("status", snapshot.status).toString()
                    )
                    else -> writeResponse(socket, "404 Not Found", "text/plain; charset=utf-8", "Nao encontrado")
                }
            }
        } catch (_: Exception) {
            runCatching { client.close() }
        }
    }

    private fun readBoundedLine(reader: BufferedReader, maxChars: Int): String? {
        val value = StringBuilder()
        while (true) {
            val next = reader.read()
            if (next == -1) return if (value.isEmpty()) null else value.toString()
            if (next == '\n'.code) return value.toString().removeSuffix("\r")
            if (value.length >= maxChars) throw IOException("Linha HTTP excede o limite")
            value.append(next.toChar())
        }
    }

    private fun writeResponse(socket: Socket, status: String, mime: String, body: String) {
        val data = body.toByteArray(StandardCharsets.UTF_8)
        val head = "HTTP/1.1 $status\r\nContent-Type: $mime\r\nContent-Length: ${data.size}\r\nCache-Control: no-store\r\nConnection: close\r\nX-Content-Type-Options: nosniff\r\n\r\n"
        socket.getOutputStream().apply {
            write(head.toByteArray(StandardCharsets.UTF_8))
            write(data)
            flush()
        }
    }

    private fun privateAddress(): Inet4Address? = runCatching {
        java.util.Collections.list(NetworkInterface.getNetworkInterfaces())
            .asSequence()
            .filter { it.isUp && !it.isLoopback }
            .flatMap { java.util.Collections.list(it.inetAddresses).asSequence() }
            .filterIsInstance<Inet4Address>()
            .firstOrNull(WebDesktopReceiverPolicy::isPrivateLanAddress)
    }.getOrNull()

    private fun page(): String = """<!doctype html><html lang="pt-br"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Lyravoxen</title>
<style>body{margin:0;background:#07172e;color:#eaf4ff;font:18px system-ui}.app{display:grid;grid-template-columns:220px 1fr;gap:18px;padding:18px;min-height:95vh}nav,section,.tile{background:#102744;border-radius:18px;padding:22px}nav{display:flex;flex-direction:column;gap:12px}b{color:#20d5e8}main{display:flex;flex-direction:column;gap:18px}.tiles{display:flex;gap:12px}.tile{flex:1}.lyrics{flex:1;white-space:pre-wrap;text-align:center;display:grid;place-items:center;font-size:clamp(24px,3vw,40px)}small{color:#9cb2c9}@media(max-width:650px){.app{grid-template-columns:1fr}.tiles{flex-direction:column}}</style>
<div class="app"><nav><h2><b>LYRAVOXEN</b></h2><b>Ao vivo</b><b>Letras</b><b>Proxima</b><b>Biblia</b><b>Biblioteca</b><small>Desktop independente</small></nav><main><header><small id="section">MODO DESKTOP</small><h1>Area de trabalho</h1></header><div class="tiles"><div class="tile">MUSICA<h3 id="title">Lyravoxen</h3></div><div class="tile">INTERPRETE<h3 id="artist">—</h3></div><div class="tile">AUTOR<h3 id="author">—</h3></div><div class="tile">ESTADO<h3 id="status">Android</h3></div></div><section class="lyrics" id="lyrics">Aguardando conteudo...</section></main></div>
<script>const k=new URLSearchParams(location.hash.slice(1)).get("k")||"";async function tick(){try{let r=await fetch("/state",{headers:{Authorization:"Bearer "+k},cache:"no-store"});if(!r.ok)throw Error("HTTP "+r.status);let d=await r.json();for(let x of ["section","title","artist","author","lyrics","status"])document.getElementById(x).textContent=d[x]||""}catch(e){document.getElementById("status").textContent="Reconectando..."}}setInterval(tick,1000);tick()</script></html>"""

}

/** Process-scoped holder; the Help screen still controls explicit start/stop. */
object WebDesktopReceiverHolder { val instance: WebDesktopReceiver by lazy { WebDesktopReceiver() } }
