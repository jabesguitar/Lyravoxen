using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Gera o código do serviço gratuito (Cloudflare Worker + KV) que recebe os pedidos de qualquer rede.</summary>
internal static class CloudWorker
{
    /// <summary>O código inclui a página de pedidos (a mesma do formulário), servida em /pedido. A senha NÃO vai no código.</summary>
    public static string Build(WhatsAppSettings settings)
    {
        var page = OfflineRequestForm.Build(settings, "/enviar");
        return Template.Replace("__PAGE__", JsonSerializer.Serialize(page));
    }

    public static string Readme(string workerFileName) =>
$"""
COMO COLOCAR OS PEDIDOS NA INTERNET (grátis) — Lyravoxen + Cloudflare
=====================================================================
O que é: um pequeno serviço que guarda os pedidos enviados de QUALQUER rede (4G, outro Wi-Fi) até o Lyravoxen buscá-los.
Custa nada no plano gratuito do Cloudflare. Você faz isto UMA vez.

Os nomes dos menus do Cloudflare mudam de vez em quando. Se algo estiver diferente, procure o item de nome parecido
ou me mande o texto/foto da tela.

1) Crie a conta gratuita em https://dash.cloudflare.com/sign-up (só e-mail e senha).

2) Crie o armazenamento:
   Menu da esquerda → "Storage & Databases" (ou "Armazenamento") → "Workers KV" → "Create instance"/"Create namespace".
   Nome: pedidos   (pode ser outro).

3) Crie o serviço:
   Menu da esquerda → "Workers & Pages" → "Create application" → "Start with Hello World!" → "Get started".
   Nome: por exemplo lyravoxen-pedidos → "Deploy".
   Depois clique em "Edit code". Apague TODO o código que aparece e cole TODO o conteúdo do arquivo {workerFileName}. Clique em "Deploy".

4) Ligue o armazenamento ao serviço:
   Abra o serviço → aba "Bindings" (ou "Settings" → "Bindings") → "Add binding" → "KV namespace".
   Variable name: PEDIDOS   (exatamente assim, maiúsculas)
   KV namespace: o que você criou no passo 2. Salve/Deploy.

5) Coloque a senha:
   No serviço → "Settings" → "Variables and Secrets" → "Add".
   Type: Secret.  Name: ADMIN_TOKEN   (exatamente assim)
   Value: a senha que o Lyravoxen mostra na janela "Pedidos pela internet" (botão "Copiar senha"). Deploy.

6) Pegue o endereço do serviço (algo como https://lyravoxen-pedidos.SEUNOME.workers.dev), cole no Lyravoxen, clique em
   "Testar conexão". Se aparecer "Conectado", pronto.

ATUALIZAÇÃO PARA QUEM JÁ TEM O WORKER CRIADO
- No Lyravoxen, abra Pedidos → Pedidos pela internet → "Gerar código do serviço (worker.js)".
- No painel do Cloudflare, abra o Worker existente → "Edit code". Substitua o código antigo pelo novo worker.js e clique em "Deploy".
- NÃO apague nem recrie o namespace KV PEDIDOS e NÃO troque o ADMIN_TOKEN. Assim os pedidos existentes permanecem salvos.
- Esta atualização é necessária para registrar o IP público, mostrar o IP na lista e bloquear/desbloquear pela internet; sem ela, o bloqueio continuará funcionando apenas para pedidos recebidos diretamente na rede local.
- O Worker atualizado limita cada IP a 5 envios por janela de 10 minutos e mantém o limite global de 150 pedidos pendentes.
- O mesmo Worker também atende a sincronização privada de letras. Em cada computador Lyravoxen, informe o mesmo endereço HTTPS e a mesma senha ADMIN_TOKEN em Pedidos pela internet e marque "Sincronizar esta biblioteca entre aparelhos" no Cadastro de letras.
- O Lyravoxen envia somente letras salvas, metadados musicais, estrutura dos blocos e tempos. Áudio, arquivos offline e rascunhos não são enviados. Desmarcar a opção interrompe a sincronização.
- Revisões são gravadas como eventos independentes no prefixo lyrics:event:, sem reutilizar nem apagar chaves dos pedidos. Reenvios são idempotentes. Se dois computadores editarem a mesma música, todos escolhem a mesma revisão pela data UTC e desempate estável pelo identificador do aparelho.
- Workers KV é eventualmente consistente: atualizações podem demorar cerca de 60 segundos ou mais para aparecer em outras regiões. A sincronização é automática e repetida; não prometa atualização instantânea.
- O formulário informa às pessoas que o IP público e o horário são registrados para prevenção de abuso. Endereço MAC não é coletado nem pode ser identificado pelo site.

COMO USAR
- Divulgue o link  ENDEREÇO/pedido  (o Lyravoxen copia para você) ou mande o formulário .html gerado depois de salvar o endereço:
  a pessoa preenche e toca em "Enviar pedido ao operador"; o pedido entra na lista 📥 Pedidos em até ~1 minuto, de qualquer rede.
- O Lyravoxen precisa estar aberto e com internet para buscar. Pedidos ficam no serviço por 12 horas; todos os computadores com o mesmo endereço e senha recebem os mesmos pedidos.
- Segurança: quem tem o link pode enviar pedidos (só texto com link de música). Quem não tem a senha não consegue LER os pedidos.
  Não mande a senha para ninguém e não coloque o arquivo da senha em grupos. IPs bloqueados ficam na lista até desbloqueio manual.
- O limite por IP usa KV e é uma proteção básica contra spam; para ataques coordenados ou muitas conexões simultâneas, complemente com uma regra Rate Limiting no painel Cloudflare.
- Limites do plano gratuito (por dia): cerca de 1.000 gravações no armazenamento — dá para algumas centenas de pedidos por dia.
""";

    private const string Template = """"
// Lyravoxen — serviço de pedidos de músicas (Cloudflare Worker + KV).
// Variáveis: PEDIDOS (KV namespace) e ADMIN_TOKEN (secret).
const PAGE = __PAGE__;
const MAX = 4000;
const CORS = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Methods": "GET, POST, OPTIONS",
  "Access-Control-Allow-Headers": "content-type, authorization"
};

function json(obj, status) {
  return new Response(JSON.stringify(obj), {
    status: status || 200,
    headers: Object.assign({ "content-type": "application/json; charset=utf-8", "cache-control": "no-store" }, CORS)
  });
}

function html(body, status) {
  return new Response(body, {
    status: status || 200,
    headers: { "content-type": "text/html; charset=utf-8", "cache-control": "no-store" }
  });
}

function sameText(a, b) {
  if (a.length !== b.length) return false;
  var diff = 0;
  for (var i = 0; i < a.length; i++) diff |= a.charCodeAt(i) ^ b.charCodeAt(i);
  return diff === 0;
}

function authorized(request, env) {
  var header = request.headers.get("authorization") || "";
  var token = header.replace(/^Bearer\s+/i, "");
  return !!env.ADMIN_TOKEN && token.length > 0 && sameText(token, String(env.ADMIN_TOKEN));
}

function esc(text) {
  return String(text).replace(/[&<>]/g, function (c) { return c === "&" ? "&amp;" : c === "<" ? "&lt;" : "&gt;"; });
}

function resultPage(ok, message) {
  return html("<!doctype html><html lang=\"pt-BR\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">" +
    "<title>Pedido de músicas</title></head><body style=\"margin:0;padding:20px;font-family:system-ui,sans-serif;background:#0b1117;color:#e8eef4\">" +
    "<h2 style=\"color:" + (ok ? "#6fd6c8" : "#e08a8a") + "\">" + (ok ? "🎶 " : "") + esc(message) + "</h2>" +
    "<p><a style=\"color:#6fd6c8\" href=\"/pedido\">" + (ok ? "Enviar outro pedido" : "Voltar") + "</a></p></body></html>", ok ? 200 : 400);
}

async function readText(request) {
  var type = request.headers.get("content-type") || "";
  if (type.indexOf("application/json") >= 0) {
    var data = await request.json();
    return String((data && data.text) || "");
  }
  var form = await request.formData();
  return String(form.get("text") || "");
}

async function enviar(request, env) {
  var wantsJson = (request.headers.get("content-type") || "").indexOf("application/json") >= 0;
  function reply(ok, message, status) {
    return wantsJson ? json({ ok: ok, status: message }, status) : resultPage(ok, message);
  }
  var senderIp = request.headers.get("CF-Connecting-IP") || "";
  if (senderIp && await env.PEDIDOS.get("b:" + senderIp)) return reply(false, "Este remetente está bloqueado para enviar pedidos.", 403);
  // Limite básico por IP: até 5 envios a cada 10 minutos. A regra é complementar
  // ao limite de fila e às regras Rate Limiting/WAF do Cloudflare.
  if (senderIp) {
    var rateKey = "r:" + senderIp;
    var nowMs = Date.now();
    var rate = null;
    try { rate = JSON.parse((await env.PEDIDOS.get(rateKey)) || "null"); } catch (e) { rate = null; }
    if (!rate || !Number.isFinite(rate.started) || nowMs - rate.started >= 600000) rate = { started: nowMs, count: 0 };
    if (rate.count >= 5) return reply(false, "Limite de 5 pedidos por IP a cada 10 minutos. Tente novamente mais tarde.", 429);
    rate.count++;
    await env.PEDIDOS.put(rateKey, JSON.stringify(rate), { expirationTtl: 600 });
  }
  var text = (await readText(request)).replace(/\u0000/g, "").trim();
  if (!text) return reply(false, "Escreva ou cole pelo menos um link de música.", 400);
  if (text.length > MAX) return reply(false, "Mensagem grande demais.", 413);
  if (!/https?:\/\/|youtu\.be\/|youtube\.com\/|www\./i.test(text)) return reply(false, "Não encontrei nenhum link de música na mensagem.", 400);

  var pending = await env.PEDIDOS.list({ prefix: "p:", limit: 150 });
  if (pending.keys.length >= 150) return reply(false, "A fila do operador está cheia. Tente mais tarde.", 429);

  var id = String(Date.now()).padStart(13, "0") + "-" + Math.random().toString(36).slice(2, 8);
  await env.PEDIDOS.put("p:" + id, JSON.stringify({ text: text, at: new Date().toISOString(), ip: senderIp }), { expirationTtl: 43200 });
  await env.PEDIDOS.put("ultimo", id);
  return reply(true, "Pedido enviado! O operador do som já pode ver.", 200);
}

async function listar(request, env, url) {
  var seen = url.searchParams.get("v") || "";
  var last = (await env.PEDIDOS.get("ultimo")) || "";
  if (seen && seen === last) return json({ ok: true, v: last, pedidos: [] });
  var listed = await env.PEDIDOS.list({ prefix: "p:", limit: 100 });
  var pedidos = [];
  for (var i = 0; i < listed.keys.length; i++) {
    var raw = await env.PEDIDOS.get(listed.keys[i].name);
    if (!raw) continue;
    try {
      var item = JSON.parse(raw);
      pedidos.push({ id: listed.keys[i].name, text: item.text, at: item.at, ip: item.ip || "" });
    } catch (e) { }
  }
  return json({ ok: true, v: last, pedidos: pedidos });
}

async function bloqueios(request, env) {
  if (request.method === "GET") {
    var listed = await env.PEDIDOS.list({ prefix: "b:", limit: 200 });
    var blocked = [];
    for (var i = 0; i < listed.keys.length; i++) {
      var raw = await env.PEDIDOS.get(listed.keys[i].name);
      if (!raw) continue;
      try { var item = JSON.parse(raw); blocked.push({ ip: listed.keys[i].name.slice(2), name: item.name || "" }); } catch (e) { }
    }
    return json({ ok: true, blocked: blocked });
  }
  if (request.method === "POST") {
    var data = await request.json();
    var ip = String(data.ip || "").trim();
    var name = String(data.name || "").trim().slice(0, 60);
    var blocked = data.blocked !== false;
    if (!/^[0-9a-fA-F:.]{3,45}$/.test(ip)) return json({ ok: false, status: "IP inválido." }, 400);
    if (blocked) await env.PEDIDOS.put("b:" + ip, JSON.stringify({ name: name, at: new Date().toISOString() }));
    else await env.PEDIDOS.delete("b:" + ip);
    return json({ ok: true, status: blocked ? "Remetente bloqueado." : "Bloqueio removido." });
  }
  return json({ ok: false, status: "Método não permitido." }, 405);
}

async function confirmar(request, env) {
  var data = await request.json();
  var ids = (data && data.ids ? data.ids : []).filter(function (id) { return typeof id === "string" && id.indexOf("p:") === 0; }).slice(0, 100);
  await Promise.all(ids.map(function (id) { return env.PEDIDOS.delete(id); }));
  return json({ ok: true, n: ids.length });
}


// Sincronização privada de letras entre instalações do Lyravoxen.
// Cada revisão ocupa uma chave imutável: gravações simultâneas não substituem o evento uma da outra.
async function lyricsSync(request, env, url) {
  if (request.method === "POST") {
    var data = await request.json();
    var deviceId = String(data && data.deviceId || "");
    var batch = data && Array.isArray(data.items) ? data.items : [];
    if (!/^[a-f0-9]{32}$/i.test(deviceId)) return json({ ok: false, status: "Identificador do aparelho inválido." }, 400);
    if (batch.length < 1 || batch.length > 15) return json({ ok: false, status: "Envie entre 1 e 15 músicas por lote." }, 400);

    var accepted = 0, skipped = 0;
    for (var i = 0; i < batch.length; i++) {
      var item = batch[i] || {};
      var videoId = String(item.videoId || "");
      var revision = String(item.revision || "");
      var changedAt = String(item.modifiedAtUtc || "");
      var fullLyrics = String(item.fullLyrics || "");
      if (!/^[A-Za-z0-9_-]{6,64}$/.test(videoId) ||
          !/^[a-f0-9]{16,64}$/i.test(revision) ||
          !Number.isFinite(Date.parse(changedAt)) ||
          fullLyrics.length > 50000) {
        return json({ ok: false, status: "Uma música contém metadados inválidos ou letra grande demais." }, 400);
      }
      var serialized = JSON.stringify(item);
      if (serialized.length > 180000) return json({ ok: false, status: "O cadastro de uma música ultrapassa o limite permitido." }, 413);
      var device = String(item.deviceId || deviceId);
      if (!/^[a-f0-9]{32}$/i.test(device)) device = deviceId;
      var stamp = String(Date.parse(changedAt)).padStart(13, "0");
      var key = "lyrics:event:" + stamp + ":" + device + ":" + revision;
      if (await env.PEDIDOS.get(key)) {
        skipped++;
        continue;
      }
      var stored = Object.assign({}, item, { deviceId: device, eventKey: key });
      await env.PEDIDOS.put(key, JSON.stringify(stored));
      accepted++;
    }
    return json({ ok: true, accepted: accepted, skipped: skipped });
  }

  if (request.method === "GET") {
    var after = url.searchParams.get("after") || "";
    var requested = parseInt(url.searchParams.get("limit") || "100", 10);
    var limit = Math.max(1, Math.min(Number.isFinite(requested) ? requested : 100, 100));
    var foundAfter = after.length === 0;
    var output = [];
    var nextAfter = after;
    var listCursor = "";
    var pages = 0;

    // Recomeça a listagem ordenada e avança até o cursor do cliente.
    // Isso permite mais de 1.000 revisões sem guardar offsets frágeis entre chamadas.
    while (pages < 100) {
      var options = { prefix: "lyrics:event:", limit: 1000 };
      if (listCursor) options.cursor = listCursor;
      var listed = await env.PEDIDOS.list(options);
      for (var j = 0; j < listed.keys.length; j++) {
        var name = listed.keys[j].name;
        if (!foundAfter) {
          if (name === after) foundAfter = true;
          continue;
        }
        if (output.length >= limit) break;
        var raw = await env.PEDIDOS.get(name);
        if (!raw) return json({ ok: false, status: "Uma revisão ainda está se propagando. Tente sincronizar novamente." }, 503);
        try {
          var event = JSON.parse(raw);
          event.eventKey = name;
          output.push(event);
          nextAfter = name;
        } catch (e) {
          return json({ ok: false, status: "Uma revisão armazenada está inválida; nenhum cursor foi avançado." }, 503);
        }
      }
      if (output.length >= limit || listed.list_complete) break;
      if (!listed.cursor) break;
      listCursor = listed.cursor;
      pages++;
    }
    if (!foundAfter && after.length > 0) {
      // Cursor antigo/inexistente: reinicia do início, e o cliente descarta revisões antigas por versão.
      return json({ ok: true, items: [], after: after, reset: true });
    }
    return json({ ok: true, items: output, after: nextAfter, more: output.length >= limit });
  }
  return json({ ok: false, status: "Método não permitido." }, 405);
}

export default {
  async fetch(request, env) {
    try {
      var url = new URL(request.url);
      var path = url.pathname;
      if (request.method === "OPTIONS") return new Response(null, { headers: CORS });
      if (request.method === "GET" && (path === "/" || path === "/pedido")) return html(PAGE);
      if (request.method === "POST" && path === "/enviar") return await enviar(request, env);
      if (path === "/ping" && request.method === "GET") {
        return authorized(request, env) ? json({ ok: true, status: "Conectado." }) : json({ ok: false, status: "Senha incorreta." }, 401);
      }
      if (path === "/pedidos" && request.method === "GET") {
        return authorized(request, env) ? await listar(request, env, url) : json({ ok: false, status: "Senha incorreta." }, 401);
      }
      if (path === "/bloqueios" && (request.method === "GET" || request.method === "POST")) {
        return authorized(request, env) ? await bloqueios(request, env) : json({ ok: false, status: "Senha incorreta." }, 401);
      }
      if ((path === "/lyrics/sync/push" && request.method === "POST") || (path === "/lyrics/sync/pull" && request.method === "GET")) {
        return authorized(request, env) ? await lyricsSync(request, env, url) : json({ ok: false, status: "Senha incorreta." }, 401);
      }
      if (path === "/confirmar" && request.method === "POST") {
        return authorized(request, env) ? await confirmar(request, env) : json({ ok: false, status: "Senha incorreta." }, 401);
      }
      return json({ ok: false, status: "Não encontrado." }, 404);
    } catch (e) {
      return json({ ok: false, status: "Serviço sem armazenamento configurado (confira o passo 4 do LEIA-ME) ou erro interno." }, 500);
    }
  }
};
"""";
}
