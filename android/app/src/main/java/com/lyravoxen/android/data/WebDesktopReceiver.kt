package com.lyravoxen.android.data

import org.json.JSONObject
import java.net.Inet4Address
import java.net.NetworkInterface
import java.net.ServerSocket
import java.net.URLDecoder
import java.nio.charset.StandardCharsets
import java.security.SecureRandom
import java.util.Base64
import java.util.concurrent.Executors
import java.util.concurrent.atomic.AtomicBoolean

/** Receptor LAN opcional: publica somente o estado visual, protegido por token aleatorio. */
class WebDesktopReceiver(private val port: Int = 8765) {
    private val running = AtomicBoolean(false)
    private val executor = Executors.newCachedThreadPool()
    @Volatile private var server: ServerSocket? = null
    @Volatile private var snapshot = DesktopSnapshot()
    @Volatile private var token = ""

    @Synchronized fun start(): Result<String> = runCatching {
        if (!running.get()) {
            val bytes = ByteArray(24).also { SecureRandom().nextBytes(it) }
            token = Base64.getUrlEncoder().withoutPadding().encodeToString(bytes)
            val socket = ServerSocket(port)
            server = socket
            running.set(true)
            executor.execute {
                while (running.get()) {
                    val client = try { socket.accept() } catch (_: Exception) { break }
                    executor.execute {
                        client.use { c ->
                            c.soTimeout = 4000
                            val reader = c.getInputStream().bufferedReader()
                            val target = reader.readLine().orEmpty().split(" ").getOrNull(1).orEmpty()
                            while (reader.readLine()?.isNotEmpty() == true) { }
                            val path = target.substringBefore("?")
                            val params = target.substringAfter("?", "").split("&").mapNotNull { p ->
                                val a = p.split("=", limit = 2); if (a.size == 2) URLDecoder.decode(a[0], "UTF-8") to URLDecoder.decode(a[1], "UTF-8") else null
                            }.toMap()
                            val authorized = token.isNotBlank() && params["k"] == token
                            val (mime, body, status) = when {
                                !authorized -> Triple("text/plain; charset=utf-8", "Acesso nao autorizado", "401 Unauthorized")
                                path == "/state" -> Triple("application/json; charset=utf-8", JSONObject().put("section", snapshot.section).put("title", snapshot.title).put("artist", snapshot.artist).put("author", snapshot.author).put("lyrics", snapshot.lyrics).put("status", snapshot.status).toString(), "200 OK")
                                path == "/" -> Triple("text/html; charset=utf-8", page(), "200 OK")
                                else -> Triple("text/plain; charset=utf-8", "Nao encontrado", "404 Not Found")
                            }
                            val data = body.toByteArray(StandardCharsets.UTF_8)
                            val head = "HTTP/1.1 $status\r\nContent-Type: $mime\r\nContent-Length: ${data.size}\r\nCache-Control: no-store\r\nConnection: close\r\nX-Content-Type-Options: nosniff\r\n\r\n"
                            c.getOutputStream().apply { write(head.toByteArray()); write(data); flush() }
                        }
                    }
                }
            }
        }
        "http://${ip() ?: "IP-DO-CELULAR"}:$port/?k=$token"
    }

    fun update(value: DesktopSnapshot) { snapshot = value }
    fun isRunning() = running.get()
    @Synchronized fun stop() { running.set(false); runCatching { server?.close() }; server = null; token = "" }
    private fun ip(): String? = runCatching {
        NetworkInterface.getNetworkInterfaces().toList().asSequence().filter { it.isUp && !it.isLoopback }
            .flatMap { it.inetAddresses.toList().asSequence() }.filterIsInstance<Inet4Address>()
            .firstOrNull { !it.isLoopbackAddress && !it.isLinkLocalAddress }?.hostAddress
    }.getOrNull()
    private fun page(): String = """<!doctype html><html lang="pt-br"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Lyravoxen</title>
<style>body{margin:0;background:#07172e;color:#eaf4ff;font:18px system-ui}.app{display:grid;grid-template-columns:220px 1fr;gap:18px;padding:18px;min-height:95vh}nav,section,.tile{background:#102744;border-radius:18px;padding:22px}nav{display:flex;flex-direction:column;gap:12px}b{color:#20d5e8}main{display:flex;flex-direction:column;gap:18px}.tiles{display:flex;gap:12px}.tile{flex:1}.lyrics{flex:1;white-space:pre-wrap;text-align:center;display:grid;place-items:center;font-size:clamp(24px,3vw,40px)}small{color:#9cb2c9}@media(max-width:650px){.app{grid-template-columns:1fr}.tiles{flex-direction:column}}</style>
<div class="app"><nav><h2><b>LYRAVOXEN</b></h2><b>Ao vivo</b><b>Letras</b><b>Proxima</b><b>Biblia</b><b>Biblioteca</b><small>Desktop independente</small></nav><main><header><small id="section">MODO DESKTOP</small><h1>Area de trabalho</h1></header><div class="tiles"><div class="tile">MUSICA<h3 id="title">Lyravoxen</h3></div><div class="tile">INTERPRETE<h3 id="artist">—</h3></div><div class="tile">AUTOR<h3 id="author">—</h3></div><div class="tile">ESTADO<h3 id="status">Android</h3></div></div><section class="lyrics" id="lyrics">Aguardando conteudo...</section></main></div>
<script>const k="TOKEN_PLACEHOLDER";async function tick(){try{let d=await(await fetch("/state?k="+encodeURIComponent(k),{cache:"no-store"})).json();for(let x of ["section","title","artist","author","lyrics","status"])document.getElementById(x).textContent=d[x]||""}catch(e){document.getElementById("status").textContent="Reconectando..."}}setInterval(tick,1000);tick()</script></html>""".replace("TOKEN_PLACEHOLDER", token)
}
/** Activity-scoped shared instance so the TV receiver survives tab navigation. */
object WebDesktopReceiverHolder { val instance: WebDesktopReceiver by lazy { WebDesktopReceiver() } }
