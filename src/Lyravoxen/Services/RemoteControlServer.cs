using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Servidor HTTP mínimo na rede local: o celular abre uma página e controla a aba Bíblia (protegido por PIN).</summary>
internal sealed class RemoteControlServer : IDisposable
{
    private readonly CancellationTokenSource _cts = new();
    private TcpListener? _listener;

    public RemoteControlServer(string pin) => Pin = pin;

    public string Pin { get; set; }
    public int Port { get; private set; }
    public Func<string, string, Task<string>>? Handler { get; set; }
    public Func<string, string, Task<(bool Ok, string Message)>>? RequestHandler { get; set; }
    public Func<string, bool>? IsRequestBlocked { get; set; }
    /// <summary>Transmite o som do PC ao celular (PCM 16 bits, mono, 24 kHz) até a conexão fechar.</summary>
    public Func<Stream, CancellationToken, Task>? AudioStreamer { get; set; }
    /// <summary>Gera o QR code (PNG) de um texto/endereço; usado pela página do celular.</summary>
    public Func<string, byte[]?>? QrPng { get; set; }
    /// <summary>Link da página de pedidos pela internet, mostrado no celular junto do QR code.</summary>
    public Func<string>? OnlineLink { get; set; }

    private readonly Dictionary<string, Queue<DateTime>> _submissions = new();

    /// <summary>No máximo 6 envios por minuto por aparelho.</summary>
    private bool AllowSubmission(string ip)
    {
        lock (_submissions)
        {
            if (!_submissions.TryGetValue(ip, out var times)) _submissions[ip] = times = new Queue<DateTime>();
            var now = DateTime.UtcNow;
            while (times.Count > 0 && now - times.Peek() > TimeSpan.FromMinutes(1)) times.Dequeue();
            if (times.Count >= 6) return false;
            times.Enqueue(now);
            return true;
        }
    }

    public void Start(int firstPort = 5280)
    {
        for (var port = firstPort; port < firstPort + 10; port++)
        {
            try
            {
                var listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                _listener = listener;
                Port = port;
                break;
            }
            catch (SocketException) { }
        }
        if (_listener is null) throw new InvalidOperationException("Nenhuma porta livre para o controle remoto.");
        _ = Task.Run(AcceptLoopAsync);
    }

    public IEnumerable<string> LocalUrls() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
            .Select(a => "http://" + a.Address + ":" + Port + "/")
            .Distinct();

    private async Task AcceptLoopAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var client = await _listener!.AcceptTcpClientAsync(_cts.Token);
                _ = Task.Run(() => HandleAsync(client));
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex)
            {
                AppLog.Error("Controle remoto: falha ao aceitar conexão", ex);
                await Task.Delay(500);
            }
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
                timeout.CancelAfter(TimeSpan.FromSeconds(45)); // a verificação de letra pode levar alguns segundos
                var stream = client.GetStream();
                var ip = (client.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? "?";

                var buffer = new byte[65536]; // letras coladas no celular vão na URL
                var length = 0;
                while (length < buffer.Length)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(length), timeout.Token);
                    if (read == 0) break;
                    length += read;
                    if (Encoding.ASCII.GetString(buffer, 0, length).Contains("\r\n\r\n", StringComparison.Ordinal)) break;
                }

                var request = Encoding.ASCII.GetString(buffer, 0, length);
                var firstLine = request.Split("\r\n")[0].Split(' ');
                if (firstLine.Length < 2 || firstLine[0] != "GET")
                {
                    await WriteAsync(stream, 405, "text/plain; charset=utf-8", "Método não permitido", timeout.Token);
                    return;
                }

                var target = firstLine[1];
                var queryIndex = target.IndexOf('?');
                var path = queryIndex < 0 ? target : target[..queryIndex];
                var query = ParseQuery(queryIndex < 0 ? "" : target[(queryIndex + 1)..]);

                if (path == "/")
                {
                    await WriteAsync(stream, 200, "text/html; charset=utf-8", PageHtml, timeout.Token);
                    return;
                }

                if (path == "/brand.png")
                {
                    var brandPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Lyravoxen_Icone_App_1024.png");
                    if (!File.Exists(brandPath))
                    {
                        await WriteAsync(stream, 404, "text/plain; charset=utf-8", "Logomarca indisponível", timeout.Token);
                        return;
                    }
                    var brandBytes = await File.ReadAllBytesAsync(brandPath, timeout.Token);
                    var brandHead = "HTTP/1.1 200 OK\r\nContent-Type: image/png\r\nCache-Control: no-store\r\nContent-Length: " + brandBytes.Length + "\r\nConnection: close\r\n\r\n";
                    await stream.WriteAsync(Encoding.ASCII.GetBytes(brandHead), timeout.Token);
                    await stream.WriteAsync(brandBytes, timeout.Token);
                    return;
                }

                if (path == "/pedido")
                {
                    await WriteAsync(stream, 200, "text/html; charset=utf-8", RequestPageHtml, timeout.Token);
                    return;
                }

                if (path == "/pedido/enviar")
                {
                    if (IsRequestBlocked?.Invoke(ip) == true)
                    {
                        await WriteAsync(stream, 403, "application/json; charset=utf-8", JsonSerializer.Serialize(new { ok = false, status = "Este remetente está bloqueado para enviar pedidos." }), timeout.Token);
                        return;
                    }
                    if (!AllowSubmission(ip))
                    {
                        await WriteAsync(stream, 429, "application/json; charset=utf-8",
                            JsonSerializer.Serialize(new { ok = false, status = "Muitos envios seguidos. Aguarde um minuto." }), timeout.Token);
                        return;
                    }
                    query.TryGetValue("d", out var payload);
                    var outcome = RequestHandler is null
                        ? (Ok: false, Message: "Pedidos indisponíveis no momento.")
                        : await RequestHandler(payload ?? "", ip);
                    await WriteAsync(stream, 200, "application/json; charset=utf-8",
                        JsonSerializer.Serialize(new { ok = outcome.Ok, status = outcome.Message }), timeout.Token);
                    return;
                }

                if (path == "/qr.png")
                {
                    if (!query.TryGetValue("pin", out var qrPin) || qrPin != Pin || QrPng is null)
                    {
                        await WriteAsync(stream, 401, "text/plain; charset=utf-8", "PIN incorreto", timeout.Token);
                        return;
                    }
                    var png = QrPng(OnlineLink?.Invoke() ?? "");
                    if (png is null)
                    {
                        await WriteAsync(stream, 500, "text/plain; charset=utf-8", "Sem QR", timeout.Token);
                        return;
                    }
                    var qrHead = "HTTP/1.1 200 OK\r\nContent-Type: image/png\r\nCache-Control: no-store\r\nContent-Length: " + png.Length + "\r\nConnection: close\r\n\r\n";
                    await stream.WriteAsync(Encoding.ASCII.GetBytes(qrHead), timeout.Token);
                    await stream.WriteAsync(png, timeout.Token);
                    return;
                }
                if (path == "/audio")
                {
                    if (!query.TryGetValue("pin", out var audioPin) || audioPin != Pin)
                    {
                        await WriteAsync(stream, 401, "application/json; charset=utf-8",
                            JsonSerializer.Serialize(new { ok = false, error = "PIN incorreto." }), timeout.Token);
                        return;
                    }
                    if (AudioStreamer is null)
                    {
                        await WriteAsync(stream, 404, "text/plain; charset=utf-8", "Áudio indisponível", timeout.Token);
                        return;
                    }
                    var head = "HTTP/1.1 200 OK\r\nContent-Type: application/octet-stream\r\nCache-Control: no-store\r\nX-Audio-Format: s16le;rate=24000;channels=1\r\nConnection: close\r\n\r\n";
                    await stream.WriteAsync(Encoding.ASCII.GetBytes(head), _cts.Token);
                    await AudioStreamer(stream, _cts.Token); // fluxo longo: não usa o limite de 45 s das outras rotas
                    return;
                }
                if (path == "/api")
                {
                    if (!query.TryGetValue("pin", out var pin) || pin != Pin)
                    {
                        await WriteAsync(stream, 401, "application/json; charset=utf-8",
                            JsonSerializer.Serialize(new { ok = false, error = "PIN incorreto." }), timeout.Token);
                        return;
                    }

                    query.TryGetValue("c", out var command);
                    query.TryGetValue("a", out var argument);
                    var status = Handler is null ? "Controle indisponível." : await Handler(command ?? "state", argument ?? "");
                    await WriteAsync(stream, 200, "application/json; charset=utf-8",
                        JsonSerializer.Serialize(new { ok = true, status }), timeout.Token);
                    return;
                }

                await WriteAsync(stream, 404, "text/plain; charset=utf-8", "Não encontrado", timeout.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                AppLog.Error("Controle remoto: erro numa requisição", ex);
            }
        }
    }

    private static Dictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = part.IndexOf('=');
            var key = separator < 0 ? part : part[..separator];
            var value = separator < 0 ? "" : part[(separator + 1)..];
            result[Uri.UnescapeDataString(key.Replace('+', ' '))] = Uri.UnescapeDataString(value.Replace('+', ' '));
        }
        return result;
    }

    private static async Task WriteAsync(NetworkStream stream, int code, string contentType, string body, CancellationToken token)
    {
        var bytes = Encoding.UTF8.GetBytes(body);
        var reason = code switch { 200 => "OK", 401 => "Unauthorized", 404 => "Not Found", 405 => "Method Not Allowed", 429 => "Too Many Requests", _ => "Error" };
        var head = "HTTP/1.1 " + code + " " + reason + "\r\nContent-Type: " + contentType +
                   "\r\nContent-Length: " + bytes.Length + "\r\nCache-Control: no-store\r\nConnection: close\r\n\r\n";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(head), token);
        await stream.WriteAsync(bytes, token);
    }

    public void Dispose()
    {
        _cts.Cancel();
        try { _listener?.Stop(); } catch { }
        _cts.Dispose();
    }

    private const string PageHtml = """
<!doctype html><html lang="pt-BR"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1,maximum-scale=1">
<title>Lyravoxen</title>
<style> 
:root{color-scheme:dark;--navy:#06152f;--panel:#0b2450;--panel2:#0a1d3d;--cyan:#00d9f5;--cyan2:#24bfe5;--violet:#873cff;--gold:#f3c928;--text:#f2f6fb;--muted:#a9bfdc;--line:#214c79;--danger:#a83d58}
*{box-sizing:border-box}
body{margin:0;min-height:100vh;font-family:system-ui,-apple-system,"Segoe UI",sans-serif;background:radial-gradient(ellipse at 50% -15%,#123c72 0%,#081d40 38%,var(--navy) 78%);color:var(--text);padding:16px 14px 130px}
.brandbar{position:relative;overflow:hidden;max-width:760px;margin:0 auto 10px;display:flex;align-items:center;gap:10px;padding:10px 14px;min-height:58px;border:1px solid rgba(0,217,245,.28);border-radius:16px;background:linear-gradient(135deg,rgba(10,39,81,.96),rgba(6,21,47,.94));box-shadow:0 8px 22px rgba(0,0,0,.2)}
.brandbar:before{content:"";position:absolute;right:4px;top:50%;transform:translateY(-50%);width:230px;height:230px;background:url('/brand.png') center/contain no-repeat;opacity:.17;mix-blend-mode:screen;pointer-events:none}
.brandbar>*{position:relative;z-index:1}
body:before{content:"";position:fixed;right:-90px;bottom:-110px;width:min(72vw,560px);height:min(72vw,560px);background:url('/brand.png') center/contain no-repeat;opacity:.055;mix-blend-mode:screen;pointer-events:none;z-index:0}
body>*{position:relative;z-index:1}
.brandname{font-size:19px;font-weight:850;letter-spacing:.025em;line-height:1.1;color:#fff}
.brandname span{color:var(--cyan)}
.brandtag{display:block;margin-top:5px;font-size:10px;letter-spacing:.18em;font-weight:700;color:var(--muted)}
.networktag{margin-left:auto;align-self:center;padding:6px 9px;border:1px solid rgba(0,217,245,.3);border-radius:999px;color:var(--cyan);font-size:9px;font-weight:800;letter-spacing:.12em;white-space:nowrap}
input{width:100%;font-size:17px;padding:13px 14px;border-radius:12px;border:1px solid #28517d;background:#071a38;color:var(--text);margin:6px 0;outline:none}
input:focus,textarea:focus{border-color:var(--cyan);box-shadow:0 0 0 3px rgba(0,217,245,.12)}
input::placeholder,textarea::placeholder{color:#829bbd}
button{font:600 15px system-ui,sans-serif;padding:13px 14px;border:1px solid #28517d;border-radius:12px;background:linear-gradient(180deg,#153b69,#102d55);color:var(--text);width:100%;min-height:46px;box-shadow:0 4px 12px rgba(0,0,0,.16);transition:filter .15s,border-color .15s,transform .15s}
button:active{transform:translateY(1px);filter:brightness(1.12)}
button.main{background:linear-gradient(135deg,#00bcd9,#0879bd);border-color:#31dff5;color:#04172d;font-weight:800}
button.warn{background:linear-gradient(135deg,#8f3150,#61243f);border-color:#b44b68;color:#fff}
button.small{font-size:13px;padding:9px 10px;width:auto;min-height:36px}
.row{display:grid;grid-template-columns:1fr 1fr;gap:10px;margin:10px 0}
.row3{display:grid;grid-template-columns:1fr 1fr 1fr;gap:10px;margin:10px 0}
body{padding-bottom:120px}
#st{position:fixed;left:10px;right:10px;bottom:10px;z-index:5;font-size:14px;color:var(--text);background:rgba(7,26,56,.97);border:1px solid rgba(0,217,245,.35);border-radius:14px;padding:12px 14px;max-height:38vh;overflow:auto;white-space:pre-wrap;box-shadow:0 8px 28px rgba(0,0,0,.45)}
#st:empty{display:none}
.card{background:linear-gradient(145deg,rgba(12,39,79,.96),rgba(7,26,56,.97));border:1px solid rgba(49,113,164,.55);border-radius:17px;padding:13px;margin:12px 0;box-shadow:0 8px 24px rgba(0,0,0,.17)}
.collapsible{padding:0;overflow:hidden}.collapsible>summary{list-style:none;cursor:pointer;padding:14px;color:#8feaff;font-size:14px;font-weight:800}.collapsible>summary::-webkit-details-marker{display:none}.collapsible>summary span{display:block;color:var(--muted);font-size:11px;font-weight:500;margin-top:3px}.collapsible[open]>summary{border-bottom:1px solid rgba(49,113,164,.35)}.collapsible>.card{margin:0;border:0;box-shadow:none;background:transparent}.card h2{font-size:13px;margin:0 0 10px;color:#8feaff;font-weight:750;letter-spacing:.035em}
.slide{background:#020a18;border:1px solid #28517d;border-radius:12px;display:flex;align-items:center;justify-content:center;text-align:center;padding:12px;color:#fff;line-height:1.25;white-space:pre-wrap;overflow:hidden}
.slide.big{aspect-ratio:16/9;font-size:22px;font-weight:700}
.slide.mini{min-height:96px;max-height:150px;font-size:15px;color:#dfeeff}
.dim{font-size:13px;color:var(--muted);margin:6px 0}
textarea{width:100%;font-size:16px;padding:12px;border-radius:12px;border:1px solid #28517d;background:#071a38;color:var(--text);margin:5px 0}
.tapbig{font-size:30px;padding:38px 0;background:linear-gradient(135deg,#00cfe9,#0879bd);border-color:#46e9f7;color:#04172d;margin:8px 0;font-weight:850}
.gap{margin-top:10px}
.vubox{height:14px;background:#06152f;border:1px solid #28517d;border-radius:8px;overflow:hidden;margin:8px 0}
#vu{height:100%;width:0;background:linear-gradient(90deg,#00d9f5,#287cff,#873cff);transition:width .25s}
.mini-head{display:flex;gap:10px;align-items:center;margin-bottom:8px}
.mini-head img{width:96px;height:54px;object-fit:cover;border-radius:8px;background:#020a18}
.mini-head b{font-size:16px}
.suggest{background:rgba(0,174,210,.09);border:1px solid rgba(0,217,245,.32);border-radius:13px;padding:10px;margin:8px 0}
.item{display:flex;gap:8px;align-items:center;justify-content:space-between;border-top:1px solid rgba(49,113,164,.35);padding:9px 0}
.item:first-child{border-top:0}
.item .t{flex:1;font-size:15px}
.item .t small{display:block;color:var(--muted);font-size:12px}
.request-item-head{display:flex;gap:8px;align-items:center;justify-content:space-between;flex-wrap:wrap}
.request-item-head .t{flex:1;min-width:150px}
.request-item-actions{display:flex;gap:5px;flex-wrap:wrap}
.request-item-actions button{width:auto;min-width:0;flex:0 1 auto;padding:7px 9px;font-size:11px}
.request-lyrics-panel{margin-top:9px;padding:10px;border:1px solid rgba(0,217,245,.22);border-radius:12px;background:rgba(4,18,39,.72)}
.request-lyrics-panel input,.request-lyrics-panel textarea{width:100%;box-sizing:border-box;margin:5px 0;padding:9px 10px;font-size:14px}
.request-lyrics-panel textarea{min-height:110px;resize:vertical;white-space:pre-wrap}
.request-lyrics-panel .request-lyrics-actions{display:flex;gap:6px;flex-wrap:wrap;margin:5px 0}
.request-lyrics-panel .request-lyrics-actions button{width:auto;flex:1;min-width:125px}
.request-lyrics-panel .request-candidate{border:1px solid rgba(49,113,164,.45);border-radius:10px;padding:9px;margin:7px 0;background:rgba(9,30,62,.75)}
.request-lyrics-panel .request-candidate-title{font-weight:750;margin-bottom:4px}
.request-lyrics-panel .request-candidate-preview{font-size:12px;color:var(--muted);white-space:pre-wrap;max-height:100px;overflow:auto;margin:6px 0}
.tabs{display:flex!important;flex-flow:row nowrap!important;width:100%;min-width:0;box-sizing:border-box;gap:6px;margin:0 0 10px}
.tabs button{display:block;flex:1 1 0;width:0;min-width:0;max-width:100%;box-sizing:border-box;margin:0;font-size:13px;padding:10px 4px;min-height:42px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.subtabs{display:grid;gap:5px;margin:8px 0}
.live-subtabs{grid-template-columns:repeat(5,minmax(0,1fr))}
.lyrics-subtabs{grid-template-columns:repeat(3,minmax(0,1fr))}
.subtabs button{font-size:12px;padding:9px 4px;min-height:38px;white-space:nowrap}
.subtabs button.active{background:linear-gradient(135deg,#00bcd9,#0879bd);border-color:#31dff5;color:#04172d}
.live-subpage,.lyrics-subpage{display:none}
.live-stage .slide.big{min-height:220px;aspect-ratio:16/9;font-size:24px}
.live-stage button{min-height:38px;padding:9px 8px;font-size:13px}
.live-stage .row,.live-stage .row3{gap:6px;margin:7px 0}
.live-stage .row button,.live-stage .row3 button{padding:9px 5px}
.live-stage .live-end-row{display:grid;grid-template-columns:1.2fr .8fr 1fr;gap:6px;margin:7px 0}
.live-stage .live-end-row button{min-height:34px;padding:6px 3px;font-size:11px;line-height:1.15;white-space:normal}
.live-stage #autobtn{margin-top:7px}
.bible-nav-row{gap:6px;margin:5px 0}
.bible-nav-row button{min-height:36px;padding:7px 6px;font-size:13px}
.bible-controls{margin-top:8px}
.bible-controls button{min-height:36px;padding:7px 6px;font-size:13px}
.bible-preview-text{min-height:230px;max-height:250px;font-size:19px;line-height:1.35;white-space:pre-wrap;overflow:auto;padding:12px;display:flex;align-items:center;justify-content:center}
#biblePreviewText{min-height:230px;max-height:250px}

#biblePreviewReference{font-size:18px;font-weight:850;color:#8feaff;margin:3px 0 9px}
.bible-selectors{display:grid;grid-template-columns:1.25fr .85fr .85fr;gap:6px;margin:7px 0 9px}
.bible-selectors select{width:100%;min-width:0;min-height:38px;padding:7px 6px;border:1px solid #28517d;border-radius:10px;background:#071a38;color:var(--text);font-size:14px}
.bible-selectors select:disabled{opacity:.55}
#p-bible .dim{margin:3px 0}
#p-bible .card{margin:6px 0;padding:9px}

#lyrics-page-info{align-self:center;text-align:center;color:var(--muted);font-size:12px}
#lyrics-page-prev,#lyrics-page-next{width:auto;min-width:48px}
#lyricslist{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:8px;align-items:stretch;width:100%}
#lyricslist .lyric-block{min-height:108px;font-size:14px;white-space:pre-wrap;padding:10px 8px}
.lyric-block{display:flex;flex-direction:column;justify-content:center;align-items:center;text-align:center;min-height:108px;width:100%;margin:0;padding:10px 8px;border:1px solid rgba(49,113,164,.55);border-radius:13px;background:#091e3e;color:var(--text);font-size:14px;line-height:1.28;white-space:pre-wrap;overflow-wrap:anywhere}
.lyric-block.active{border:2px solid var(--cyan);background:rgba(0,217,245,.11)}
#lyricslist .lyric-meta{text-align:center}
.lyric-meta{display:block;color:var(--muted);font-size:11px;margin-top:5px}
.lyric-result{border:1px solid var(--line);border-radius:12px;padding:10px;margin:8px 0;background:var(--panel)}
.lyric-result-title{font-weight:700;color:var(--text);font-size:14px}
.lyric-result-preview{font-size:12px;color:var(--muted);white-space:pre-wrap;margin:7px 0;max-height:112px;overflow:auto}
.lyric-result-actions{display:flex;gap:7px;flex-wrap:wrap}
.lyric-result-actions button{flex:1;min-width:115px}
.tabs button{font-weight:750}
#pinbox{max-width:760px;margin:0 auto 14px;padding:16px;border:1px solid rgba(0,217,245,.28);border-radius:17px;background:rgba(8,29,62,.9)}
#pinbox:before{content:"ACESSO PROTEGIDO";display:block;color:var(--cyan);font-size:10px;letter-spacing:.18em;font-weight:800;margin-bottom:7px}
#app{max-width:760px;margin:0 auto}
@media(min-width:760px){body{padding-top:24px}.card{padding:16px}.brandbar{margin-bottom:22px}}
@media(max-width:390px){.brandbar{gap:8px;padding:9px 11px;min-height:52px;margin-bottom:8px}.brandbar:before{width:130px;height:130px;right:2px}.brandname{font-size:17px}.networktag{font-size:8px;padding:5px 7px}.tabs{gap:4px}.tabs button{font-size:11px;padding:9px 2px;min-height:40px}.live-subtabs{gap:4px}.live-subtabs button{font-size:10px;padding:8px 2px;min-height:36px}.lyrics-subtabs button{font-size:11px;padding:8px 3px}.live-stage .slide.big{min-height:190px;font-size:21px}.live-stage button{font-size:12px}.bible-nav-row button{font-size:11px;padding:7px 3px;min-height:34px}
 .bible-controls button{font-size:11px;min-height:34px;padding:7px 3px}
 .bible-preview-text{min-height:230px;max-height:250px;font-size:18px;padding:10px}
 #biblePreviewText{min-height:230px;max-height:250px}

 .live-stage .live-end-row{grid-template-columns:1.2fr .8fr 1fr;gap:4px}
 .live-stage .live-end-row button{font-size:10px;min-height:32px;padding:6px 2px}
 #lyricslist{grid-template-columns:repeat(3,minmax(0,1fr));gap:6px}
 #lyricslist .lyric-block{min-height:100px;padding:8px 5px;font-size:12px;line-height:1.22}}

/* Tema claro: preserva hierarquia, contraste e identidade do controle. */
body.theme-light{color-scheme:light;background:radial-gradient(ellipse at 50% -15%,#e5f2fa 0%,#f4f8fc 65%,#eaf2f8 100%);color:#17324d}
body.theme-light .brandbar{background:linear-gradient(135deg,#ffffff,#e4f1f8);border-color:#9bc9dc;box-shadow:0 10px 28px rgba(35,80,110,.12)}
body.theme-light .brandname{color:#17324d}
body.theme-light .brandtag,body.theme-light .dim{color:#536d83}
body.theme-light .networktag{color:#007f9b;border-color:#91c6d8}
body.theme-light input,body.theme-light textarea{background:#fff;color:#17324d;border-color:#9bb8ca}
body.theme-light input::placeholder,body.theme-light textarea::placeholder{color:#70899c}
body.theme-light button{background:linear-gradient(180deg,#fff,#dceaf5);border-color:#91b5cb;color:#17324d;box-shadow:0 3px 10px rgba(35,80,110,.09)}
body.theme-light button.main{background:linear-gradient(135deg,#21c5dc,#1685bc);border-color:#0b9bb8;color:#06243b}
body.theme-light button.warn{background:linear-gradient(135deg,#bd5a73,#98405e);color:#fff}
body.theme-light .card,body.theme-light #pinbox{background:linear-gradient(145deg,#fff,#e6f1f8);border-color:#b1cad9;box-shadow:0 7px 20px rgba(35,80,110,.08)}
body.theme-light .card h2{color:#087f9e}body.theme-light .collapsible>summary{color:#087f9e}body.theme-light .collapsible[open]>summary{border-color:#c5d7e3}
body.theme-light .slide{background:#fff;border-color:#a9c4d5;color:#17324d}
body.theme-light .slide.big{background:#fff;color:#17324d}
body.theme-light #st{background:rgba(255,255,255,.97);color:#17324d;border-color:#9bc9dc;box-shadow:0 8px 24px rgba(35,80,110,.15)}
body.theme-light .vubox{background:#e1edf5;border-color:#a9c4d5}
body.theme-light .item{border-color:#c5d7e3}
body.theme-light .item .t small{color:#647f93}
body.theme-light .suggest{background:rgba(0,150,180,.07);border-color:rgba(0,127,155,.25)}
body.theme-light .tabs button:not(.main){background:linear-gradient(180deg,#fff,#dceaf5);color:#17324d}
.theme-toggle{width:auto;min-width:42px;min-height:36px;padding:7px 10px;border-radius:999px;font-size:14px;margin-left:auto;background:rgba(0,217,245,.08);border-color:rgba(0,217,245,.32);color:var(--cyan)}
body.theme-light .theme-toggle{background:#fff;border-color:#9bc9dc;color:#087f9e}
</style></head><body>
<header class="brandbar">
 <div><div class="brandname">Lyra<span>voxen</span></div></div>
 <button id="themeToggle" class="theme-toggle small" type="button" onclick="toggleTheme()" aria-label="Alternar tema">☀</button>
 <span class="networktag">REDE LOCAL</span>
</header>
<div id="pinbox"><input id="pin" inputmode="numeric" placeholder="PIN mostrado no computador" autocomplete="off">
<div class="row"><button class="main" onclick="savePin()">Entrar</button></div></div>
<div id="app" style="display:none">
<div class="tabs"><button id="t-bible" class="main" onclick="tab('bible')">📖 Bíblia</button><button id="t-live" onclick="tab('live')">▶ Ao vivo</button><button id="t-lyrics" onclick="tab('lyrics')">♫ Letras</button><button id="t-ai" onclick="tab('ai')">✨ IA</button><button id="t-help" onclick="tab('help')">❔ Ajuda</button></div>

<div id="p-ai" style="display:none"><div class="card"><h2>✨ Sincronização musical</h2><p class="dim">O celular acompanha o mesmo estado do motor de sincronização no computador. Não inicia uma IA independente nem altera a sincronização.</p><div class="slide" id="remoteSyncState">Aguardando integração do motor de sincronização desktop.</div><button class="main gap" onclick="act('syncstatus')">↻ Atualizar estado da sincronização</button><p class="dim">Somente Ready validado pode liberar projeção. Candidatos exigem revisão humana; falha, cancelamento e estados incompletos não projetam automaticamente.</p></div></div><div id="p-live" style="display:none">
 <div class="card live-stage"><h2>🎬 No telão agora</h2>
  <div class="slide big" id="nowline">Nenhuma música tocando</div><div class="dim" id="nowinfo"></div><div class="dim" id="nownext"></div>
  <div class="row"><button onclick="act('cueprev')">◀ Frase</button><button onclick="act('cuenext')">Frase ▶</button></div>
  <button id="autobtn" class="main gap" style="display:none" onclick="act('auto')">🔄 Voltar ao automático</button>
  <div class="row"><button onclick="act('seek','-10')">⏪ −10 s</button><button onclick="act('seek','10')">+10 s ⏩</button></div>
  <div class="row3"><button onclick="act('vol','-10')">🔉 −</button><button onclick="act('vol','mute')">🔇 Mudo</button><button onclick="act('vol','10')">🔊 +</button></div>
  <div id="live-end-row" class="live-end-row"><button id="live-pause" onclick="act('toggle')">⏯ Pausar / continuar</button><button id="live-end" class="warn" onclick="ask('endlive','Encerrar a música e limpar a projeção?')">⏹ Encerrar</button><button id="live-clear" class="warn" onclick="ask('clearlive','Limpar o telão? A letra só volta quando você tocar em Voltar ao automático.')">🧹 Limpar telão</button></div>
 </div>
 <div class="subtabs live-subtabs" id="live-subtabs">
  <button id="live-tab-next" class="active" onclick="liveSubtab('next')">⏭ Próxima</button><button id="live-tab-requests" onclick="liveSubtab('requests')">📥 Pedidos</button><button id="live-tab-queue" onclick="liveSubtab('queue')">📋 Fila</button><button id="live-tab-library" onclick="liveSubtab('library')">📚 Biblioteca</button><button id="live-tab-more" onclick="liveSubtab('more')">⚙ Mais</button>
 </div>
 <div id="live-next" class="live-subpage" style="display:block">
  <div class="card"><h2>🔗 Colar link do YouTube</h2><input id="nl" placeholder="Cole o link do vídeo" inputmode="url" autocapitalize="none" autocomplete="off"><div class="row"><button class="main" onclick="useLink(false)">▶ Como próxima</button><button onclick="useLink(true)">➕ Na fila</button></div></div>
  <div class="card"><h2>⏭ Próxima música</h2><div id="nextempty" class="dim">Nenhuma preparada. Escolha um pedido ou busque na biblioteca abaixo.</div>
   <div id="nextbody" style="display:none"><div class="mini-head"><img id="thumb" alt=""><div><b id="ntitle"></b><div class="dim" id="nstatus"></div></div></div><div class="slide mini" id="nextslide"></div>
    <div class="suggest" id="confirmbox" style="display:none"><div id="conftxt" class="dim"></div><div class="row"><button class="main" onclick="act('nextconfirm',undefined,true)">✅ Confirmar letra</button><button class="warn" onclick="act('nextreject',undefined,true)">✖ Não usar</button></div></div>
    <div class="dim" id="rejectedtxt" style="display:none">Sugestão descartada. Corrija os nomes abaixo e verifique de novo, ou crie a letra.</div>
    <button id="createbtn" class="gap" onclick="openPaste('next')">✎ Criar letra (colar o texto)</button><button id="fetchbtn" class="gap" style="display:none" onclick="fetchText('next')">📝 Buscar o texto automaticamente</button>
    <input id="nt" placeholder="Música (use o microfone do teclado)" autocomplete="off"><input id="na" placeholder="Autor / intérprete" autocomplete="off">
    <div class="row"><button onclick="swapNames()">⇄ Trocar campos</button><button onclick="fixNames()">✨ Corrigir nomes</button></div><button onclick="nextCheck()">🔎 Verificar com estes nomes</button>
    <div class="row"><button class="main" id="playbtn" onclick="playNext()">⏭ Tocar próxima</button><button onclick="act('reqnext')">📥 Pedido → próxima</button></div><button id="advbtn" class="gap" onclick="act('autoadvance')">⏩ Tocar a próxima sozinha ao terminar: DESLIGADO</button>
   </div>
  </div>
 </div>
 <div id="live-requests" class="live-subpage"><details class="card collapsible" id="requestsPanel"><summary>📥 Pedidos em espera <span>Toque para expandir ou recolher</span></summary><div class="card"><h2 id="reqhead">📥 Pedidos</h2><div id="reqlist" class="dim">Nenhum pedido na lista.</div></div></details></div>
 <div id="live-queue" class="live-subpage"><div class="card"><h2>📋 Fila</h2><div id="queueEmpty" class="dim">Nenhuma música na fila.</div><div id="queuecard" style="display:none"><h2 id="queuehead">📋 Fila</h2><div id="queuelist"></div><button class="gap" onclick="ask('qclear','Limpar a fila inteira?')">🗑 Limpar fila</button></div></div></div>
 <div id="live-library" class="live-subpage"><details class="card collapsible" id="libraryPanel"><summary>📚 Biblioteca e últimas músicas <span>Toque para expandir ou recolher</span></summary><div class="card"><h2>📚 Buscar na biblioteca</h2><input id="lq" placeholder="Nome da música ou autor" autocomplete="off" onkeydown="if(event.key==='Enter')libSearch()"><button onclick="libSearch()">🔍 Buscar</button><div id="liblist" class="dim"></div></div><div class="card"><h2>🕘 Últimas músicas salvas</h2><div id="recentlist" class="dim">Nenhuma música salva ainda.</div></div></details></div>
 <div id="live-more" class="live-subpage">
  <div class="card"><h2>🎧 Som do computador</h2><div class="vubox"><div id="vu"></div></div><div class="dim" id="vutxt">Medindo o som do PC…</div><button id="audiobtn" onclick="toggleAudio()">🔈 Ouvir a música do PC: DESLIGADO</button></div>
  <div class="card suggest" id="nolyrics" style="display:none"><h2>⚠ Letra da música atual</h2><div class="dim" id="nolyricstxt"></div><button class="main" id="b-paste-now" onclick="openPaste('now')">✎ Colar a letra desta música</button><button id="b-fetch-now" class="gap" style="display:none" onclick="fetchText('now')">📝 Buscar o texto automaticamente</button><div class="row"><button id="b-estimate" onclick="act('estimate')">⏱ Estimar tempos</button><button class="main" id="b-tapstart" onclick="act('tapstart')">👆 Marcar por toque</button></div></div>
  <div class="card suggest" id="tappanel" style="display:none"><div class="dim" id="taptxt"></div><button class="tapbig" id="tapbig" onclick="act('tapmark')">TOQUE</button><div class="row3"><button onclick="act('tapundo')">↩ Desfazer</button><button onclick="act('tapfinish')">✔ Concluir</button><button class="warn" onclick="act('tapcancel')">✖ Cancelar</button></div></div>
  <div class="card" id="pastepanel" style="display:none"><h2>✎ Colar a letra</h2><div class="dim" id="pastehint"></div><textarea id="pastebox" rows="7" placeholder="Cole aqui a letra completa (copie no Letras.mus.br, Cifra Club...). Uma linha em branco entre as estrofes."></textarea><div class="row"><button class="main" onclick="sendPaste()">💾 Salvar letra</button><button onclick="closePaste()">✖ Cancelar</button></div></div>
 </div>
</div>

<div id="p-lyrics" style="display:none">
 <div class="subtabs lyrics-subtabs" id="lyrics-subtabs"><button id="lyrics-tab-prepare" class="active" onclick="lyricsSubtab('prepare')">🔎 Preparar</button><button id="lyrics-tab-blocks" onclick="lyricsSubtab('blocks')">▤ Blocos</button><button id="lyrics-tab-sync" onclick="lyricsSubtab('sync')">⏱ Sincronizar</button></div>
 <div id="lyrics-prepare" class="lyrics-subpage" style="display:block">
  <div class="card"><h2>🔎 Pesquisar letra online</h2><div class="dim">Busca gratuita no LRCLIB. Informe o título e, se souber, o intérprete. Escolha a versão e importe para o rascunho do computador.</div><input id="lyrics-search-title" placeholder="Título da música" autocomplete="off" onkeydown="if(event.key == &quot;Enter&quot;)searchRemoteLyrics()"><input id="lyrics-search-artist" placeholder="Intérprete (opcional)" autocomplete="off" onkeydown="if(event.key == &quot;Enter&quot;)searchRemoteLyrics()"><button class="main" id="b-lyrics-search" onclick="searchRemoteLyrics()">🔍 Pesquisar letras</button><div class="dim" id="lyrics-search-status" aria-live="polite">A pesquisa não pausa nem reposiciona a música.</div><div id="lyrics-search-results"></div></div>
  <div class="card"><h2>🌐 Pesquisar em sites externos</h2><div class="dim">Abre uma pesquisa no navegador do celular. Copie a letra de uma fonte à qual você tenha acesso e volte para colar abaixo. O Lyravoxen não faz extração automática desses sites.</div><button id="b-lyrics-web-search" onclick="searchExternalLyrics()">🌐 Pesquisar em sites externos</button><div class="dim" id="lyrics-web-search-status" aria-live="polite"></div></div>
  <div class="card"><h2>📋 Colar letra e gerar blocos</h2><div class="dim">Cole a letra completa. Separe estrofes com uma linha em branco. O computador monta os cartões automaticamente para você conferir; nada é salvo na biblioteca até tocar em Salvar cadastro.</div><textarea id="lyrics-external-paste" rows="8" maxlength="20000" placeholder="Cole aqui a letra completa. Uma linha em branco entre estrofes e partes da música."></textarea><div class="row"><button class="main" id="b-lyrics-paste" onclick="pasteExternalLyrics()">⚙ Gerar blocos no editor</button><button id="b-lyrics-paste-clear" onclick="$('lyrics-external-paste').value='';$('lyrics-paste-status').textContent='Texto apagado.'">Limpar</button></div><div class="dim" id="lyrics-paste-status" aria-live="polite"></div></div>
 </div>
 <div id="lyrics-blocks" class="lyrics-subpage"><div class="card"><h2>♫ Blocos da música atual</h2><div id="lyricsmeta" class="dim">A letra acompanha a música que está tocando no computador.</div><div id="lyricsdetails" class="dim"></div><div class="slide mini" id="lyricscurrent">Nenhuma letra selecionada</div><div id="lyricsposition" class="dim" aria-live="polite">Nenhum bloco selecionado</div><div class="row"><button class="main" id="b-lyrics-build" onclick="act('lyricsbuild')">↻ Gerar/atualizar cartões</button><button class="warn" id="b-lyrics-clear" onclick="ask('lyricsclear','Sair da projeção e limpar o telão? A música continuará tocando.')">⏹ Sair da projeção</button></div><div class="row"><button onclick="act('lyricsstep','-1')">◀ Anterior</button><button onclick="act('lyricsstep','1')">Próximo ▶</button></div><div id="lyricslist" class="dim">Carregando letras…</div><div class="row"><button id="lyrics-page-prev" onclick="changeLyricsPage(-1)">◀</button><div id="lyrics-page-info">Página 1 de 1</div><button id="lyrics-page-next" onclick="changeLyricsPage(1)">▶</button></div><div class="dim">Toque em um cartão para projetar somente a letra. A paginação mantém a ordem original dos blocos.</div></div></div>
 <div id="lyrics-sync" class="lyrics-subpage"><div class="card"><h2>⏱ Sincronização e cadastro</h2><div class="dim" id="lyricsstatus">Não há alterações pendentes.</div><div class="row"><button class="main" onclick="act('lyricsmode','auto')">⚡ Voltar ao automático</button><button onclick="act('lyricsmode','manual')">✋ Manual</button></div><div class="row"><button id="b-lyrics-mark" class="main" onclick="act('lyricsmark')">⏱ Marcar início do bloco</button><button id="b-lyrics-save" class="main" onclick="act('lyricssave')">💾 Salvar cadastro</button></div><button id="b-lyrics-discard" class="warn gap" onclick="ask('lyricsdiscard','Descartar todas as alterações não salvas da letra?')">✖ Descartar rascunho</button></div><div class="card"><h2>Organizar a sequência</h2><div class="dim">Repetir e mover atuam na ocorrência inteira, mantendo todos os cartões do bloco juntos.</div><div class="row"><button id="b-lyrics-repeat" onclick="act('lyricsrepeat')">＋ Repetir bloco</button><button id="b-lyrics-up" onclick="act('lyricsmove','-1')">↑ Mover bloco</button><button id="b-lyrics-down" onclick="act('lyricsmove','1')">↓ Mover bloco</button></div><button class="gap" onclick="lyricsSubtab('prepare');focusExternalLyricsPaste()">📋 Voltar para preparar letra</button></div></div>
</div>

<div id="p-help" style="display:none">
 <div class="card">
  <h2>❔ Ajuda do controle</h2>
  <div class="dim">Orientações rápidas para usar o celular sem interromper a música nem substituir sincronizações salvas.</div>
 </div>
 <details class="card collapsible" open><summary>🧭 Onde encontrar cada função</summary><div class="dim"><p><b>Ao Vivo:</b> a área principal mantém o telão e os controles essenciais. Pausar / continuar, Encerrar e Limpar telão ficam juntos na mesma linha; Limpar apaga a projeção sem encerrar a música. Use Próxima para preparar link/música, Pedidos para atender solicitações, Fila para organizar a sequência, Biblioteca para localizar músicas e Mais para áudio do PC e ferramentas auxiliares.</p><p><b>Letras:</b> Preparar reúne pesquisa e colagem; Blocos mostra uma grade de três colunas, com até seis cartões por página, para projetar somente número e letra; Sincronizar reúne modo automático/manual, marcação e salvamento.</p><p><b>Bíblia:</b> pesquise uma referência ou escolha Livro, Capítulo e Versículo nos três seletores. A seleção atualiza a prévia sem projetar automaticamente; toque em <b>Projetar</b> para enviar ao telão. Use os botões de navegação para avançar ou voltar versículos e capítulos. O QR dos pedidos fica logo abaixo dos controles e a prévia ampliada aparece em seguida. A prévia local pode ser diferente da versão enviada ao Holyrics.</p></div></details>
 <details class="card collapsible" open>
  <summary>▶ Ao vivo e projeção</summary>
  <div class="dim">
   <p><b>No telão agora:</b> mostra a frase que está sendo projetada. Use ◀ Frase / Frase ▶ quando quiser navegar manualmente. “Voltar ao automático” retoma os tempos salvos da música atual.</p>
   <p><b>Limpar telão:</b> apaga a projeção, mas não para a música. Os comandos de letra/projeção não reiniciam nem reposicionam o player.</p>
   <p><b>Sincronização salva:</b> se a faixa já possui tempos gravados, o Ao Vivo os utiliza automaticamente. Não precisa iniciar reconhecimento ou cadastrar a mesma letra novamente.</p>
  </div>
 </details>
 <details class="card collapsible">
  <summary>♫ Cadastro de Letras e rascunhos</summary>
  <div class="dim">
   <p>O controle pode pesquisar letras no catálogo gratuito, mostrar versões e importar texto ou letra com tempos para o computador. O conteúdo importado fica como <b>rascunho</b> até ser salvo no Cadastro de Letras.</p>
   <p>O rascunho é isolado pelo vídeo. Ao preparar/tocar outra música, a edição pendente fica suspensa e não interfere no Ao Vivo, não é salva nem descartada automaticamente e não abre confirmação para substituir. Ao voltar ao mesmo vídeo, a edição pode ser retomada.</p>
   <p>Quando a gravação já tem sincronização salva, o controle permite projetar os blocos existentes, mas não substitui os tempos salvos por uma pesquisa ou edição pendente.</p>
  </div>
 </details>
 <details class="card collapsible">
  <summary>📥 Pedidos e próxima música</summary>
  <div class="dim">
   <p>Em cada pedido, use <b>Buscar letra</b> para pesquisar versões no catálogo gratuito ou cole uma letra autorizada no campo do próprio pedido. Confira título, intérprete e prévia antes de usar. Ao salvar o texto, o controle prepara essa música na área <b>Próxima</b> quando a posição estiver livre; se outra música já estiver preparada, ela é preservada. A música atual não é interrompida. A letra sem tempos fica disponível para conferência e projeção manual; não será tratada como sincronização automática.</p>
   <p>Preparar um pedido coloca o vídeo na próxima posição sem interromper a música atual. Se o cartão mostrar <b>Sincronização salva pronta</b>, não é necessário tocar em Verificar nem Confirmar: ao tocar a próxima, a letra acompanha a música automaticamente.</p>
   <p>O Lyravoxen recupera tempos salvos automaticamente somente quando o VideoId de origem coincide exatamente com o vídeo preparado. Resultados de outra gravação ou sem VideoId de origem exato ficam em <b>NeedsReview</b>: a prévia é mantida, mas nenhum cue é aplicado automaticamente. O operador pode revisar e salvar uma ficha independente para o vídeo do pedido; a ficha original e os perfis Validated permanecem intactos. Correspondência ambígua nunca é aplicada automaticamente.</p>
   <p>Se houver mais de uma música possível, apenas texto sem tempos ou uma sugestão externa ainda não salva, não será associada automaticamente. Nesses casos a música toca sem uma letra incerta, e você poderá conferir os nomes/versão antes de usar.</p>
  </div>
 </details>
 <details class="card collapsible">
  <summary>✨ Assistente IA e navegação geral</summary>
  <div class="dim">
   <p>Toque em <b>Assistente IA</b> para abrir a área do assistente no computador. No Windows, escolha <b>Música e letras</b> para pesquisar repertório ou <b>Pesquisa geral</b> para assuntos diversos. O navegador integrado aceita endereços HTTP/HTTPS e oferece Voltar, Avançar e Atualizar.</p>
   <p>O celular abre o assistente no PC, mas não controla a barra de endereço nem o navegador. A navegação e a pesquisa geral são feitas na tela do Windows.</p>
   <p>O modo Offline/Híbrido/Online controla a preparação de letras e é independente do escopo da pesquisa web. Whisper é o modelo de transcrição local; WhisperX pt-BR é o alinhador musical preparado separadamente. A primeira preparação exige internet.</p>
  </div>
 </details>
 <details class="card collapsible">
  <summary>⚠ Erro inesperado ou letra fora de sincronia</summary>
  <div class="dim">
   <p>Se aparecer um erro inesperado, no computador clique em <b>Relatório</b> e envie o texto completo. A captura da janela, sem o relatório/stack trace, nem sempre identifica a linha responsável.</p>
   <p>Se a música tocar sem letra, confira se há tempos salvos na ficha original e se o título/intérprete do vídeo preparado correspondem à mesma música. Uma correspondência ambígua nunca deve ser forçada.</p>
  </div>
 </details>
</div>

<div id="p-bible">
<input id="ref" list="bible-books" placeholder="Digite OS (Oseias), Ob (Obadias), Sl 23 ou Jo 3:16" autocomplete="off" autocapitalize="none" onkeydown="if(event.key==='Enter')go()">
<datalist id="bible-books">
 <option value="Gênesis"></option>
 <option value="Êxodo"></option>
 <option value="Levítico"></option>
 <option value="Números"></option>
 <option value="Deuteronômio"></option>
 <option value="Josué"></option>
 <option value="Juízes"></option>
 <option value="Rute"></option>
 <option value="1 Samuel"></option>
 <option value="2 Samuel"></option>
 <option value="1 Reis"></option>
 <option value="2 Reis"></option>
 <option value="1 Crônicas"></option>
 <option value="2 Crônicas"></option>
 <option value="Esdras"></option>
 <option value="Neemias"></option>
 <option value="Ester"></option>
 <option value="Jó"></option>
 <option value="Salmos"></option>
 <option value="Provérbios"></option>
 <option value="Eclesiastes"></option>
 <option value="Cantares"></option>
 <option value="Isaías"></option>
 <option value="Jeremias"></option>
 <option value="Lamentações"></option>
 <option value="Ezequiel"></option>
 <option value="Daniel"></option>
 <option value="Oseias"></option>
 <option value="Joel"></option>
 <option value="Amós"></option>
 <option value="Obadias"></option>
 <option value="Jonas"></option>
 <option value="Miqueias"></option>
 <option value="Naum"></option>
 <option value="Habacuque"></option>
 <option value="Sofonias"></option>
 <option value="Ageu"></option>
 <option value="Zacarias"></option>
 <option value="Malaquias"></option>
 <option value="Mateus"></option>
 <option value="Marcos"></option>
 <option value="Lucas"></option>
 <option value="João"></option>
 <option value="Atos"></option>
 <option value="Romanos"></option>
 <option value="1 Coríntios"></option>
 <option value="2 Coríntios"></option>
 <option value="Gálatas"></option>
 <option value="Efésios"></option>
 <option value="Filipenses"></option>
 <option value="Colossenses"></option>
 <option value="1 Tessalonicenses"></option>
 <option value="2 Tessalonicenses"></option>
 <option value="1 Timóteo"></option>
 <option value="2 Timóteo"></option>
 <option value="Tito"></option>
 <option value="Filemom"></option>
 <option value="Hebreus"></option>
 <option value="Tiago"></option>
 <option value="1 Pedro"></option>
 <option value="2 Pedro"></option>
 <option value="1 João"></option>
 <option value="2 João"></option>
 <option value="3 João"></option>
 <option value="Judas"></option>
 <option value="Apocalipse"></option>
</datalist>
<div class="dim">Sugestões dos 66 livros. Digite mais letras para restringir a lista.</div>
<div class="bible-selectors" aria-label="Seleção bíblica">
<select id="bibleBookSelect" aria-label="Livro da Bíblia" onchange="selectBibleBook()"><option value="">Livro</option></select>
<select id="bibleChapterSelect" aria-label="Capítulo" onchange="selectBibleChapter()" disabled><option value="">Capítulo</option></select>
<select id="bibleVerseSelect" aria-label="Versículo" onchange="selectBibleVerse()" disabled><option value="">Versículo</option></select>
</div>
<div class="bible-controls">
 <div class="row bible-nav-row"><button class="main" onclick="go()">Projetar</button><button class="warn" onclick="bibleCommand('clear')">Limpar telão</button></div>
 <div class="row bible-nav-row"><button onclick="bibleCommand('prev')">◀ Versículo</button><button onclick="bibleCommand('next')">Versículo ▶</button></div>
 <div class="row bible-nav-row"><button onclick="bibleCommand('chprev')">◀ Capítulo</button><button onclick="bibleCommand('chnext')">Capítulo ▶</button></div>
</div>
<button id="qrbutton" class="gap" onclick="showQr()">📲 QR code dos pedidos online</button>
<div class="card" id="bible-preview-card"><h2>👁 Prévia do telão</h2><div id="biblePreviewReference">Nenhum versículo selecionado</div><div class="slide mini bible-preview-text" id="biblePreviewText">Digite uma referência ou escolha livro, capítulo e versículo.</div><div class="dim" id="biblePreviewSource">A prévia usa a edição local disponível no computador.</div><div class="dim" id="biblePreviewState">PRONTO PARA PROJETAR</div></div>
</div>
<div id="st"></div></div>
<div id="qrover" style="display:none;position:fixed;left:0;top:0;right:0;bottom:0;background:rgba(0,0,0,.88);z-index:20;text-align:center;padding:6vh 14px 0" onclick="this.style.display='none'">
 <div style="color:#fff;font-size:18px;margin-bottom:12px">Aponte a câmera de outro celular para este QR code</div>
 <img id="qrimg" alt="QR code" style="width:78vw;max-width:420px;background:#fff;padding:12px;border-radius:12px">
 <div id="qrlink" style="color:#9fd9d1;font-size:14px;margin-top:14px;word-break:break-all"></div>
 <div style="color:#8fa1b3;font-size:13px;margin-top:10px">Toque em qualquer lugar para fechar</div>
</div>
<script>
var pin='';try{pin=localStorage.getItem('lyra-pin')||'';}catch(e){}
var themeMode='dark';
function applyTheme(mode){themeMode=mode==='light'?'light':'dark';document.body.classList.toggle('theme-light',themeMode==='light');var b=$('themeToggle');if(b){b.textContent=themeMode==='light'?'☾':'☀';b.title=themeMode==='light'?'Mudar para modo escuro':'Mudar para modo claro';}try{localStorage.setItem('lyra-theme',themeMode);}catch(e){}}
function toggleTheme(){applyTheme(themeMode==='dark'?'light':'dark');}
try{themeMode=localStorage.getItem('lyra-theme')||'dark';}catch(e){}

var curTab='bible',holdUntil=0,lastNextId='',lastNamesRev=-1,live=null,bibleNavigation=null,bibleCatalog=[],pasteTarget='next',sigs={},liveSubtabKey='next',lyricsSubtabKey='prepare',lyricsPage=0,lastLyricsItems=[],lastLyricsSelected=-1,aud={on:false,ctx:null,ctl:null,next:0,rate:24000,chunks:0,dropped:0};
function $(id){return document.getElementById(id);}
function el(tag,cls,text){var e=document.createElement(tag);if(cls){e.className=cls;}if(text!==undefined){e.textContent=text;}return e;}
function show(){$('pinbox').style.display=pin?'none':'block';$('app').style.display=pin?'block':'none';}
function savePin(){pin=$('pin').value.trim();if(pin){try{localStorage.setItem('lyra-pin',pin);}catch(e){}show();cmd('state');}}
async function api(c,a){
 var r=await fetch('/api?pin='+encodeURIComponent(pin)+'&c='+c+'&a='+encodeURIComponent(a||''));
 var j=await r.json();
 if(r.status===401){try{localStorage.removeItem('lyra-pin');}catch(e){}pin='';show();}
 return j;
}
async function cmd(c,a,poll){
 try{var j=await api(c,a);if(poll&&Date.now()<holdUntil){return;}$('st').textContent=j.status||j.error||'';}
 catch(e){$('st').textContent='Sem conexão com o computador.';}
}
async function refreshRemoteSyncStatus(){
 try{const response=await cmd('syncstatus');const snapshot=JSON.parse(response||'{}');renderRemoteSyncStatus(snapshot);}
 catch(e){const target=$('remoteSyncState');if(target)target.textContent='Não foi possível consultar a sincronização no computador.';}
}
function renderRemoteSyncStatus(s){
 const stage=s.stage??s.Stage??'unknown';
 const progress=Number(s.overallProgress??s.OverallProgress??0);
 const statusCode=s.statusCode??s.StatusCode??'unknown';
 const canProject=Boolean(s.canProject??s.CanProject);
 const isCandidate=Boolean(s.isCandidateForReview??s.IsCandidateForReview);
 const playbackId=s.playbackId??s.PlaybackId??'';
 const target=$('remoteSyncState');if(!target)return;
 if(isCandidate&&stage==='candidate_review'&&!canProject){target.textContent='Candidato pronto para revisão humana · Progresso: '+progress.toFixed(1)+'% · Estado: '+statusCode+' · Playback: '+(playbackId||'identidade ausente')+' · projeção bloqueada.';return;}
 target.textContent=stage==='ready'&&canProject?'Sincronização pronta para projeção validada.':'Etapa: '+stage+' · Progresso: '+progress.toFixed(1)+'% · Estado: '+statusCode+' · projeção bloqueada.';
}
async function act(c,a,hold){
 if(hold){holdUntil=Date.now()+60000;}
 const response=await cmd(c,a);
 if(c==='syncstatus'){
  try{renderRemoteSyncStatus(JSON.parse(response||'{}'));}
  catch(e){const target=$('remoteSyncState');if(target)target.textContent='Não foi possível interpretar o estado da sincronização.';}
 }
 pollLive();
}
function ask(c,q,a){if(confirm(q)){act(c,a);}}
function setSubtab(prefix,names,key){names.forEach(function(name){var panel=$(prefix+'-'+name),button=$(prefix+'-tab-'+name);if(panel){panel.style.display=name===key?'block':'none';}if(button){button.className=name===key?'active':'';}});}
function liveSubtab(key){liveSubtabKey=key;setSubtab('live',['next','requests','queue','library','more'],key);}
function lyricsSubtab(key){lyricsSubtabKey=key;setSubtab('lyrics',['prepare','blocks','sync'],key);if(key==='blocks'){renderRemoteLyricsBlocks(lastLyricsItems,lastLyricsSelected);}}
function tab(t){curTab=t;$('p-bible').style.display=t==='bible'?'block':'none';$('p-live').style.display=t==='live'?'block':'none';$('p-lyrics').style.display=t==='lyrics'?'block':'none';$('p-help').style.display=t==='help'?'block':'none';$('p-ai').style.display=t==='ai'?'block':'none';$('t-ai').className=t==='ai'?'main':'';$('t-bible').className=t==='bible'?'main':'';$('t-live').className=t==='live'?'main':'';$('t-lyrics').className=t==='lyrics'?'main':'';$('t-help').className=t==='help'?'main':'';if(t==='ai'){refreshRemoteSyncStatus();}else if(t==='live'){liveSubtab(liveSubtabKey);pollLive();}else if(t==='lyrics'){lyricsSubtab(lyricsSubtabKey);pollLive();}else if(t==='bible'){pollLive();}}
function go(){var v=$('ref').value.trim();if(v){cmd('ref',v).then(pollLive);$('ref').select();}else{cmd('project').then(pollLive);}}
function bibleCommand(c){cmd(c).then(pollLive);}
function setSelectOptions(select,items,placeholder,selected){
 if(!select)return;
 var signature=JSON.stringify(items||[]);
 if(select.dataset.signature!==signature){
  select.textContent='';
  var first=document.createElement('option');first.value='';first.textContent=placeholder;select.appendChild(first);
  (items||[]).forEach(function(item){var option=document.createElement('option');option.value=String(item.value);option.textContent=item.label;select.appendChild(option);});
  select.dataset.signature=signature;
 }
 select.value=selected==null?'':String(selected);
}
function renderBibleNavigation(nav,books){
 bibleNavigation=nav||null;if(Array.isArray(books)&&books.length)bibleCatalog=books;
 var bs=$('bibleBookSelect'),cs=$('bibleChapterSelect'),vs=$('bibleVerseSelect');
 if(bs&&bibleCatalog.length)setSelectOptions(bs,bibleCatalog.map(function(b){return {value:b.number,label:b.name};}),'Livro',nav&&nav.bookNumber);
 if(!nav||!nav.book||!nav.chapter){
  setSelectOptions(cs,[],'Capítulo','');setSelectOptions(vs,[],'Versículo','');
  if(cs)cs.disabled=true;if(vs)vs.disabled=true;return;
 }
 setSelectOptions(cs,Array.from({length:Number(nav.chapterCount)||0},(_,i)=>({value:i+1,label:String(i+1)})),'Capítulo',nav.chapter);
 setSelectOptions(vs,Array.from({length:Number(nav.verseCount)||0},(_,i)=>({value:i+1,label:String(i+1)})),'Versículo',nav.verse);
 if(cs)cs.disabled=false;if(vs)vs.disabled=!(Number(nav.verseCount)>0);
}
function selectBibleBook(){var v=$('bibleBookSelect').value;if(v){$('ref').value='';cmd('biblebook',v).then(pollLive);}}
function selectBibleChapter(){var v=$('bibleChapterSelect').value;if(v){$('ref').value='';cmd('biblechapterselect',v).then(pollLive);}}
function selectBibleVerse(){var v=$('bibleVerseSelect').value;if(v){$('ref').value='';cmd('bibleverse',v).then(pollLive);}}
function nextCheck(){holdUntil=Date.now()+90000;$('st').textContent='Verificando a letra…';cmd('nextcheck',$('nt').value.trim()+'\n'+$('na').value.trim()).then(pollLive);}
function playNext(){
 var q='Tocar a próxima música agora?';
 if(live&&live.next&&live.next.warning){q+='\n\nAtenção: '+live.next.warning+'.';}
 if(live&&live.now&&live.now.state!=='parada'){q+='\n\nA música atual será trocada.';}
 if(confirm(q)){act('playnext');}
}
function updAudioBtn(){var b=$('audiobtn');b.textContent=aud.on?'🔊 Ouvindo o PC: LIGADO (toque para desligar)':'🔈 Ouvir a música do PC: DESLIGADO';b.className=aud.on?'main':'';}
function toggleAudio(){if(aud.on){audioOff();}else{audioOn();}}
function audioOff(){
 aud.on=false;
 try{if(aud.ctl){aud.ctl.abort();}}catch(e){}
 try{if(aud.ctx){aud.ctx.close();}}catch(e){}
 aud.ctx=null;aud.ctl=null;updAudioBtn();
}
async function audioOn(){
 if(aud.on){return;}
 var Ctx=window.AudioContext||window.webkitAudioContext;
 if(!Ctx||!window.fetch){$('st').textContent='Este navegador não toca o áudio ao vivo. Tente o Chrome.';return;}
 aud.ctx=new Ctx();try{await aud.ctx.resume();}catch(e){}
 aud.ctl=new AbortController();aud.on=true;aud.next=0;aud.chunks=0;aud.dropped=0;updAudioBtn();
 var left=new Uint8Array(0),problem='';
 try{
  var r=await fetch('/audio?pin='+encodeURIComponent(pin),{signal:aud.ctl.signal});
  if(!r.ok||!r.body){throw new Error(r.status===401?'PIN incorreto.':'o computador não conseguiu capturar o som.');}
  var reader=r.body.getReader();
  while(aud.on){
   var part=await reader.read();
   if(part.done){break;}
   var data=new Uint8Array(left.length+part.value.length);data.set(left,0);data.set(part.value,left.length);
   var usable=data.length-(data.length%2);left=data.slice(usable);
   if(usable===0){continue;}
   var now=aud.ctx.currentTime;
   if(aud.next>now+1.5){aud.dropped++;continue;} // atraso demais: descarta para voltar ao vivo
   var n=usable/2,buf=aud.ctx.createBuffer(1,n,aud.rate),ch=buf.getChannelData(0),dv=new DataView(data.buffer,data.byteOffset,usable);
   for(var i=0;i<n;i++){ch[i]=dv.getInt16(i*2,true)/32768;}
   var src=aud.ctx.createBufferSource();src.buffer=buf;src.connect(aud.ctx.destination);
   if(aud.next<now+0.05){aud.next=now+0.3;} // folga de 0,3 s para não picotar
   src.start(aud.next);aud.next+=buf.duration;aud.chunks++;
  }
 }catch(e){if(aud.on){problem=(e&&e.message)?e.message:'sem conexão';}}
 var wasOn=aud.on;
 audioOff();
 if(problem){$('st').textContent='O áudio parou: '+problem;}
 else if(wasOn){$('st').textContent='O áudio do PC parou (o computador fechou a conexão).';}
}
async function pollLevel(){
 if(!pin||curTab!=='live'){return;}
 try{
  var j=await api('audiolevel'),t=String(j.status||'');
  if(t.indexOf('ERR:')===0){$('vu').style.width='0%';$('vutxt').textContent='Não consegui medir o som do PC: '+t.slice(4);return;}
  var v=parseInt(t,10)||0;
  $('vu').style.width=v+'%';
  $('vutxt').textContent=v>3?'🔊 Está saindo som no PC.':'🔇 Silêncio no PC (nada tocando ou volume zerado).';
 }catch(e){}
}
setInterval(pollLevel,1000);
function fetchText(t){act('lyricsfetch',t+'|'+(t==='next'?($('nt').value.trim()+'\n'+$('na').value.trim()):''),true);}
async function useLink(queue){
 var url=$('nl').value.trim();
 if(!url){$('st').textContent='Cole o link do vídeo primeiro.';return;}
 if(queue){await act('qadd','url|'+url);}
 else{
  var has=live&&live.next;
  if(has&&!confirm('Trocar a próxima música preparada por este vídeo?')){return;}
  await act('setnext',(has?'1':'0')+'|'+url);
 }
 if(($('st').textContent||'').indexOf('Esse link')!==0){$('nl').value='';}
}
async function showQr(){
 try{
  var j=await api('onlinelink');
  if(!j.ok||!j.status){$('st').textContent=j.error||'Não foi possível abrir o QR code.';return;}
  $('qrlink').textContent=j.status;
  $('qrimg').src='/qr.png?pin='+encodeURIComponent(pin)+'&t='+Date.now();
  $('qrover').style.display='block';
 }catch(e){$('st').textContent='Não foi possível abrir o QR code.';}
}
function swapNames(){var a=$('nt').value;$('nt').value=$('na').value;$('na').value=a;$('st').textContent='Campos trocados. Toque em Verificar para procurar a letra.';}
function fixNames(){act('fixnames',undefined,true);}
function openPaste(t){if(curTab==='live'){liveSubtab('more');}pasteTarget=t;$('pastehint').textContent=t==='now'?'Cole a letra da música que está tocando agora.':'Cole a letra da próxima música.';$('pastepanel').style.display='block';$('pastebox').focus();}
function closePaste(){$('pastepanel').style.display='none';}
async function sendPaste(){
 var t=$('pastebox').value;
 if(t.trim().length<20){$('st').textContent='Cole a letra completa primeiro.';return;}
 await act(pasteTarget==='now'?'lyricsnow':'lyricsnext',t,true);
 if(($('st').textContent||'').indexOf('✅')===0){closePaste();$('pastebox').value='';}
}
function fillRows(box,key,list,emptyText,build){
 var sig=JSON.stringify(list||[]);
 if(sigs[key]===sig){return;}
 sigs[key]=sig;box.textContent='';
 if(!list||!list.length){box.textContent=emptyText;return;}
 list.forEach(function(m){box.appendChild(build(m));});
}
function libRow(m){
 var row=el('div','item'),t=el('div','t',m.title);
 t.appendChild(el('small','',m.lyrics==='sync'?'✅ letra sincronizada':m.lyrics==='text'?'🟡 letra só em texto':'❌ sem letra'));
 var b1=el('button','small','Próxima'),bq=el('button','small','➕ Fila'),b2=el('button','small main','▶ Tocar já');
 b1.onclick=function(){pickLib(m.id,false);};bq.onclick=function(){act('qadd','lib|'+m.id);};b2.onclick=function(){pickLib(m.id,true);};
 row.appendChild(t);row.appendChild(b1);row.appendChild(bq);row.appendChild(b2);return row;
}
function pickReq(id){
 var has=live&&live.next;
 if(has&&!confirm('Trocar a próxima música preparada por este pedido?')){return;}
 liveSubtab('next');
 act('reqpick',id+'|'+(has?'1':'0'));
}
function pickLib(id,play){
 var has=live&&live.next,playing=live&&live.now&&live.now.state!=='parada';
 if(play){if(!confirm('Tocar esta música agora?'+(playing?'\n\nA música atual será trocada.':''))){return;}}
 else if(has&&!confirm('Trocar a próxima música preparada por esta?')){return;}
 if(!play){liveSubtab('next');}
 act('libpick',id+'|'+(play?'play':'next'));
}
async function libSearch(){
 try{
  var j=await api('libsearch',$('lq').value.trim()),list=JSON.parse(j.status||'[]'),box=$('liblist');
  box.textContent='';
  if(!list.length){box.textContent='Nada encontrado na biblioteca.';return;}
  list.forEach(function(m){box.appendChild(libRow(m));});
 }catch(e){$('liblist').textContent='Não foi possível buscar agora.';}
}
function renderRemoteLyricsSearch(result){
 var box=$('lyrics-search-results');
 box.textContent='';
 var list=result&&result.results||[];
 $('lyrics-search-status').textContent=result&&result.message||'Pesquisa concluída.';
 if(!list.length){return;}
 list.forEach(function(item){
  var card=el('div','lyric-result');
  var title=el('div','lyric-result-title',item.title||'Música sem título');
  var meta=el('div','lyric-meta',(item.artist||'Intérprete não informado')+(item.album?' · '+item.album:'')+(item.duration?' · '+item.duration:'')+' · '+(item.hasTimed?(item.timedCount+' tempos disponíveis'):'somente texto'));
  var preview=el('div','lyric-result-preview',item.preview||'Prévia não disponível.');
  var actions=el('div','lyric-result-actions');
  var useText=el('button','small main','Importar texto');
  useText.onclick=function(){useRemoteLyricsResult(item.index,'text');};
  actions.appendChild(useText);
  if(item.hasTimed){
   var useTimed=el('button','small','Importar letra + tempos');
   useTimed.onclick=function(){useRemoteLyricsResult(item.index,'timed');};
   actions.appendChild(useTimed);
  }
  card.appendChild(title);card.appendChild(meta);card.appendChild(preview);card.appendChild(actions);
  box.appendChild(card);
 });
}
async function searchRemoteLyrics(){
 var title=$('lyrics-search-title').value.trim();
 var artist=$('lyrics-search-artist').value.trim();
 if(!title){$('lyrics-search-status').textContent='Informe o título da música.';return;}
 $('lyrics-search-status').textContent='Pesquisando no catálogo online…';
 $('lyrics-search-results').textContent='';
 $('b-lyrics-search').disabled=true;
 try{
  var j=await api('lyricssearch',JSON.stringify({title:title,artist:artist}));
  if(!j.ok){$('lyrics-search-status').textContent=j.error||'Não foi possível pesquisar.';return;}
  var result=JSON.parse(j.status||'{}');
  renderRemoteLyricsSearch(result);
 }catch(e){$('lyrics-search-status').textContent='Falha na pesquisa online. Confira a conexão e tente novamente.';}
 finally{$('b-lyrics-search').disabled=false;}
}
function searchExternalLyrics(){
 var title=$('lyrics-search-title').value.trim();
 var artist=$('lyrics-search-artist').value.trim();
 if(!title&&!artist){$('lyrics-web-search-status').textContent='Informe o título e/ou intérprete para pesquisar.';return;}
 var query=[title,artist,'letra'].filter(Boolean).join(' ');
 var url='https://www.google.com/search?q='+encodeURIComponent(query);
 try{
  var opened=window.open(url,'_blank','noopener,noreferrer');
  if(opened){opened.opener=null;}
  $('lyrics-web-search-status').textContent='Pesquisa aberta em outra aba. Copie a letra na fonte escolhida e volte para colar no campo abaixo.';
 }catch(e){
  $('lyrics-web-search-status').textContent='Não foi possível abrir outra aba. Pesquise pelo navegador e volte para colar a letra aqui.';
 }
}
function focusExternalLyricsPaste(){
 var field=$('lyrics-external-paste');
 if(!field){return;}
 field.scrollIntoView({behavior:'smooth',block:'center'});
 field.focus();
}
async function pasteExternalLyrics(){
 var field=$('lyrics-external-paste');
 var text=field.value;
 if(text.trim().length<20){$('lyrics-paste-status').textContent='Cole a letra completa antes de gerar os blocos.';field.focus();return;}
 if(text.length>20000){$('lyrics-paste-status').textContent='O texto excede o limite de 20.000 caracteres. Divida ou reduza a letra antes de enviar.';return;}
 var button=$('b-lyrics-paste');
 button.disabled=true;
 $('lyrics-paste-status').textContent='Enviando a letra ao computador e montando os cartões…';
 try{
  var response=await api('lyricspaste',text);
  var message=response.status||response.error||'Não foi possível importar a letra.';
  $('lyrics-paste-status').textContent=message;
  $('st').textContent=message;
  if(message.indexOf('✅')===0){
   field.value='';
   await pollLive();
  }
 }catch(e){
  $('lyrics-paste-status').textContent='Falha ao enviar a letra. Confira a conexão com o computador e tente novamente.';
 }finally{
  button.disabled=false;
 }
}
async function useRemoteLyricsResult(index,mode){
 $('lyrics-search-status').textContent='Importando a versão escolhida para o rascunho…';
 try{
  var j=await api('lyricsuse',String(index)+'|'+mode);
  var message=j.status||j.error||'Importação concluída.';
  $('lyrics-search-status').textContent=message;
  $('st').textContent=message;
  if(message.indexOf('✅')===0){$('lyrics-search-results').textContent='';await pollLive();}
 }catch(e){$('lyrics-search-status').textContent='Não foi possível importar esta versão.';}
}
function renderRemoteLyricsBlocks(items,selected){
 var pageSize=6;
 var selectionChanged=Number.isInteger(selected)&&selected!==lastLyricsSelected;
 if(selectionChanged&&selected>=0){lyricsPage=Math.floor(selected/pageSize);}
 lastLyricsItems=items||[];lastLyricsSelected=Number.isInteger(selected)?selected:-1;
 var total=lastLyricsItems.length,pages=Math.max(1,Math.ceil(total/pageSize));
 lyricsPage=Math.max(0,Math.min(lyricsPage,pages-1));
 var box=$('lyricslist');box.textContent='';
 if(!total){box.textContent='Nenhum bloco de letra disponível para esta música.';}
 else{lastLyricsItems.slice(lyricsPage*pageSize,lyricsPage*pageSize+pageSize).forEach(function(item,offset){
  var globalIndex=Number.isInteger(item.index)?item.index:lyricsPage*pageSize+offset;
  var b=el('button','lyric-block'+(item.selected?' active':''),String(globalIndex+1)+'\n'+(item.text||''));
  b.onclick=function(){lyricsPage=Math.floor(globalIndex/pageSize);act('lyricsproject',String(globalIndex));};box.appendChild(b);
 });}
 $('lyrics-page-info').textContent='Página '+(lyricsPage+1)+' de '+pages+' · '+total+' bloco(s)';
 $('lyrics-page-prev').disabled=lyricsPage<=0;$('lyrics-page-next').disabled=lyricsPage>=pages-1;
}
function changeLyricsPage(delta){var pages=Math.max(1,Math.ceil(lastLyricsItems.length/6));lyricsPage=Math.max(0,Math.min(pages-1,lyricsPage+delta));renderRemoteLyricsBlocks(lastLyricsItems,lastLyricsSelected);}
function renderBiblePreview(p){p=p||{};$('biblePreviewReference').textContent=p.reference||'Nenhum versículo selecionado';$('biblePreviewText').textContent=p.text||'A prévia local ainda não está disponível.';$('biblePreviewSource').textContent=p.source||'Selecione uma versão da Bíblia no computador.';$('biblePreviewState').textContent=p.state||'PRONTO PARA PROJETAR';}
function renderLyricsState(s){
 var locked=!!s.synchronized;
 if(!$('lyrics-search-title').value&&s.title){$('lyrics-search-title').value=s.title;}
 if(!$('lyrics-search-artist').value&&s.artist){$('lyrics-search-artist').value=s.artist;}
 $('lyrics-search-title').disabled=locked;
 $('lyrics-search-artist').disabled=locked;
 $('lyrics-external-paste').disabled=locked;
 $('b-lyrics-search').disabled=locked;
 $('b-lyrics-web-search').disabled=locked;
 $('b-lyrics-paste').disabled=locked;
 $('b-lyrics-paste-clear').disabled=locked;
 if(locked){$('lyrics-search-results').textContent='';}
 $('lyricsmeta').textContent=(s.title||s.track||'Música atual')+(s.playing?' · tocando':' · pausada')+' · '+(s.mode==='manual'?'modo manual':'modo automático')+(locked?' · SINCRONIZADA · SOMENTE PROJEÇÃO':s.unsaved?' · rascunho pendente':' · salvo');
 $('lyricsdetails').textContent=s.artist||'';
 $('lyricscurrent').textContent=s.preview||'Selecione um bloco para visualizar.';
 var totalBlocks=(s.items||[]).length;
 $('lyricsposition').textContent=totalBlocks?(('Bloco '+(s.selected>=0?s.selected+1:0)+' de '+totalBlocks+' · toque em qualquer cartão para projetar.')):'Nenhum bloco disponível para esta música.';
 renderRemoteLyricsBlocks(s.items||[],s.selected);
 $('lyricsstatus').textContent=locked?'Esta faixa já possui letra sincronizada salva. No celular, os blocos continuam disponíveis para projetar e limpar o telão; pesquisa, colagem, edição, marcação de tempos e salvamento estão bloqueados.':s.unsaved?'Edite aqui e salve neste celular ou no PC. Descartar restaura o último cadastro salvo.':'Não há alterações pendentes.';
 $('b-lyrics-save').disabled=locked||!s.unsaved;
 $('b-lyrics-discard').disabled=locked||!s.unsaved;
 var hasItems=!!(s.items&&s.items.length);
 $('b-lyrics-repeat').disabled=locked||!hasItems;
 $('b-lyrics-build').disabled=locked||!s.hasSourceText;
 $('b-lyrics-mark').disabled=locked||!s.canMark;
 $('b-lyrics-up').disabled=locked||!hasItems||s.selected<=0;
 $('b-lyrics-down').disabled=locked||!hasItems||s.selected>=s.items.length-1;
 // Section, timing and confidence remain in the received data and are not shown on the projection cards.
}
function requestLyricsPanel(r){
 var panel=el('div','request-lyrics-panel');panel.style.display='none';
 panel.appendChild(el('div','dim','Pesquise uma versão ou cole uma letra autorizada. O texto será vinculado a este pedido e, se a próxima estiver livre, preparado para conferência manual sem interromper a música atual.'));
 var track=el('input');track.placeholder='Título da música';track.setAttribute('data-role','track');track.value=r.name||'';track.disabled=true;
 var artist=el('input');artist.placeholder='Autor / intérprete';artist.setAttribute('data-role','artist');artist.disabled=true;
 var searchActions=el('div','request-lyrics-actions');
 var search=el('button','small main','🔍 Buscar versões');search.disabled=true;
 var status=el('div','dim','Carregando título e intérprete do pedido…');status.setAttribute('data-role','status');
 var results=el('div','');results.setAttribute('data-role','results');
 var lyrics=el('textarea');lyrics.placeholder='Ou cole aqui a letra completa. Separe as estrofes com uma linha em branco.';lyrics.setAttribute('data-role','lyrics');lyrics.disabled=true;
 var saveActions=el('div','request-lyrics-actions');
 var save=el('button','small main','💾 Salvar e enviar para Próxima');save.disabled=true;panel.dataset.stateLoaded='0';
 search.onclick=async function(){
  if(!track.value.trim()){status.textContent='Informe o título da música para pesquisar.';track.focus();return;}
  search.disabled=true;status.textContent='Consultando o catálogo gratuito de letras…';results.textContent='';
  try{
   var response=await api('reqlyricssearch',JSON.stringify({requestId:r.id,track:track.value.trim(),artist:artist.value.trim()}));
   var state=JSON.parse(response.status||'{}');
   if(!state.ok){status.textContent=state.message||'Não foi possível pesquisar.';return;}
   applyRequestLyricsState(panel,state);
  }catch(e){status.textContent='Não foi possível concluir a busca. Confira a conexão e tente novamente.';}
  finally{search.disabled=false;}
 };
 save.onclick=async function(){
  if(lyrics.value.trim().length<20){status.textContent='Cole a letra completa antes de salvar.';lyrics.focus();return;}
  save.disabled=true;status.textContent='Salvando a letra do pedido…';
  try{
   var response=await api('reqlyricspaste',JSON.stringify({requestId:r.id,track:track.value.trim(),artist:artist.value.trim(),text:lyrics.value}));
   status.textContent=response.status||response.error||'Resposta recebida.';
   if((response.status||'').includes('Próxima música preparada')){liveSubtab('next');}
   pollLive();
  }catch(e){status.textContent='Não foi possível salvar a letra agora.';}
  finally{save.disabled=false;}
 };
 searchActions.appendChild(search);saveActions.appendChild(save);
 panel.appendChild(track);panel.appendChild(artist);panel.appendChild(searchActions);panel.appendChild(status);panel.appendChild(results);panel.appendChild(el('div','dim','OU COLE UMA LETRA AUTORIZADA'));panel.appendChild(lyrics);panel.appendChild(saveActions);
 return panel;
}
function applyRequestLyricsState(panel,state){
 var track=panel.querySelector('[data-role="track"]'),artist=panel.querySelector('[data-role="artist"]'),lyrics=panel.querySelector('[data-role="lyrics"]'),status=panel.querySelector('[data-role="status"]'),results=panel.querySelector('[data-role="results"]');
 if(state.track)track.value=state.track;if(state.artist)artist.value=state.artist;if(state.manualText)lyrics.value=state.manualText;
 panel.dataset.stateLoaded='1';panel.querySelectorAll('input,textarea,button').forEach(function(control){control.disabled=false;});
 status.textContent=state.status||'Pesquisa concluída.';
 results.textContent='';
 (state.candidates||[]).forEach(function(candidate){
  var card=el('div','request-candidate');
  var title=el('div','request-candidate-title',(candidate.track||'Música sem título')+(candidate.artist?' — '+candidate.artist:''));
  var meta=el('div','dim',(candidate.availability==='Synced'?'✅ SINCRONIZADA · '+candidate.cueCount+' tempos':'🟡 SOMENTE TEXTO · sem tempos')+(!candidate.artistMatches?' · confira o intérprete':''));
  var preview=el('div','request-candidate-preview',candidate.preview||'Prévia não disponível.');
  var use=el('button','small main','Usar esta versão');
  use.onclick=async function(){
   use.disabled=true;status.textContent='Preparando a versão escolhida…';
   try{
    var response=await api('reqlyricsuse',JSON.stringify({requestId:state.requestId,candidateIndex:candidate.index}));
    status.textContent=response.status||response.error||'Resposta recebida.';
    if((response.status||'').includes('Próxima música preparada')){liveSubtab('next');}
    pollLive();
   }catch(e){status.textContent='Não foi possível usar esta versão agora.';}
   finally{use.disabled=false;}
  };
  card.appendChild(title);card.appendChild(meta);card.appendChild(preview);card.appendChild(use);results.appendChild(card);
 });
}
async function loadRequestLyricsState(requestId,panel){
 try{
  var response=await api('reqlyricsstate',requestId),state=JSON.parse(response.status||'{}');
  if(!state.ok){panel.dataset.stateLoaded='1';panel.querySelector('[data-role="status"]').textContent=state.message||'Pedido indisponível.';return;}
  applyRequestLyricsState(panel,state);
 }catch(e){panel.dataset.stateLoaded='1';panel.querySelector('[data-role="status"]').textContent='Não foi possível carregar os dados deste pedido.';}
 finally{['track','artist','lyrics'].forEach(function(role){var control=panel.querySelector('[data-role="'+role+'"]');if(control)control.disabled=false;});panel.querySelectorAll('button').forEach(function(control){control.disabled=false;});}
}
function render(s){
 live=s;
 renderBiblePreview(s.biblePreview);
 renderBibleNavigation(s.bibleNavigation);
 var now=s.now||{};
 $('nowline').textContent=now.line||(now.state==='parada'?'Nenhuma música tocando':'…');
 $('nowinfo').textContent=now.title?(now.title+' · '+now.state+(now.manual?' · modo manual':'')):'';
 $('autobtn').style.display=now.manual?'block':'none';
 $('nownext').textContent=now.next?('Próxima frase: '+now.next):'';
 var nx=s.next;
 if(!nx){$('nextempty').style.display='block';$('nextbody').style.display='none';lastNextId='';}
 else{
  $('nextempty').style.display='none';$('nextbody').style.display='block';
  $('ntitle').textContent=nx.title||'Próxima música';
  var th=$('thumb');
  if(th.getAttribute('data-id')!==nx.videoId){th.setAttribute('data-id',nx.videoId);th.style.display='block';th.onerror=function(){th.style.display='none';};th.src='https://i.ytimg.com/vi/'+nx.videoId+'/mqdefault.jpg';}
  $('nstatus').textContent=(nx.autoSync?'✅ Sincronização salva pronta. A letra será projetada automaticamente.\n':'')+(nx.headline||'');
  $('nextslide').textContent=(nx.preview&&nx.preview.length)?nx.preview.join('\n'):'(sem prévia da letra)';
  $('confirmbox').style.display=nx.canConfirm?'block':'none';
  if(nx.canConfirm){$('conftxt').textContent='Encontrei esta letra: '+(nx.track||'')+(nx.artist?' — '+nx.artist:'')+'. Se for a música certa, confirme: ela é salva e roda sozinha no telão quando você tocar.';}
  if(lastNextId!==nx.videoId||lastNamesRev!==nx.namesRev){lastNextId=nx.videoId;lastNamesRev=nx.namesRev;$('nt').value=nx.track||'';$('na').value=nx.artist||'';}
  $('rejectedtxt').style.display=nx.rejected?'block':'none';
  $('createbtn').style.display=nx.status==='library'?'none':'block';
  $('playbtn').textContent=nx.warning?'⏭ Tocar (sem letra automática)':'⏭ Tocar próxima';
 }
 $('reqhead').textContent='📥 Pedidos ('+(s.requestCount||0)+')';
 fillRows($('reqlist'),'req',s.requests,'Nenhum pedido na lista.',function(r){
  var row=el('div','item');row.style.display='block';
  var head=el('div','request-item-head'),t=el('div','t',r.name+(r.group?' — '+r.group:''));
  t.appendChild(el('small','',r.synchronized?'✅ Sincronização salva pronta; será projetada automaticamente ao tocar.':(r.lyrics||'')));
  if(r.offlineStatus){t.appendChild(el('small','',r.offlineStatus));}
  var actions=el('div','request-item-actions');
  var b=el('button','small main','Preparar'),bq=el('button','small','➕ Fila');
  var bo=el('button','small',r.offline?'✓ Offline':'⬇ Offline');
  var bs=el('button','small','🔎 Buscar letra');
  b.onclick=function(){pickReq(r.id);};bq.onclick=function(){act('qadd','req|'+r.id);};
  bo.disabled=!!r.offline||!!r.offlinePending;
  bo.textContent=r.offline?'✓ Offline':(r.offlinePending?'⏳ Baixando':'⬇ Offline');
  if(!r.offline&&!r.offlinePending)bo.onclick=async function(){
   var retention=window.prompt('Por quantos dias manter esta cópia offline?\n\nDigite 5, 7, 14 ou 30 dias.','30');
   if(retention===null)return;
   var days=Number(String(retention).trim());
   if([5,7,14,30].indexOf(days)<0){$('st').textContent='Escolha 5, 7, 14 ou 30 dias.';return;}
   bo.disabled=true;$('st').textContent='Enviando pedido para salvar offline por '+days+' dias…';
   try{
    var response=await api('reqdownload',JSON.stringify({requestId:r.id,days:days}));
    $('st').textContent=response.status||response.error||'Resposta recebida.';
    pollLive();
   }catch(e){$('st').textContent='Não foi possível iniciar o salvamento offline.';}
   finally{bo.disabled=false;}
  };
  var panel=requestLyricsPanel(r);
  bs.onclick=function(){var opening=panel.style.display==='none';panel.style.display=opening?'block':'none';if(opening&&!panel.dataset.loaded){panel.dataset.loaded='1';loadRequestLyricsState(r.id,panel);}};
  actions.appendChild(b);actions.appendChild(bq);actions.appendChild(bo);actions.appendChild(bs);
  head.appendChild(t);head.appendChild(actions);
  row.appendChild(head);row.appendChild(panel);return row;
 });
 fillRows($('recentlist'),'recent',s.recent,'Nenhuma música salva ainda.',libRow);
 var q=s.queue||[];
 $('queuecard').style.display=q.length?'block':'none';
 $('queuehead').textContent='📋 Fila ('+q.length+')';
 if($('queueEmpty'))$('queueEmpty').style.display=q.length?'none':'block';
 fillRows($('queuelist'),'queue',q,'',function(m){
  var row=el('div','item'),t=el('div','t',(m.i+1)+'. '+m.title);
  t.appendChild(el('small','',m.lyrics||''));
  var b=el('button','small warn','✖');b.onclick=function(){act('qremove',String(m.i));};
  row.appendChild(t);row.appendChild(b);return row;
 });
 $('advbtn').textContent='⏩ Tocar a próxima sozinha ao terminar: '+(s.autoAdvance?'LIGADO':'DESLIGADO');
 $('advbtn').className=s.autoAdvance?'main gap':'gap';
 $('b-fetch-now').style.display=(s.canFetchText&&!now.hasText&&now.state!=='parada')?'block':'none';
 $('fetchbtn').style.display=(s.canFetchText&&nx&&nx.status!=='library')?'block':'none';
 // música tocando sem letra com tempos: colar / estimar / marcar por toque
 var tap=s.tap||{},playing=now.state!=='parada';
 $('nolyrics').style.display=(playing&&!now.hasCues&&!tap.active)?'block':'none';
 if(playing&&!now.hasCues){
  $('nolyricstxt').textContent=now.hasText?'Esta música tem a letra em texto, sem tempos. Estime os tempos (rascunho em segundos) ou marque por toque.':'Esta música ainda não tem letra. Cole a letra para cadastrar.';
  $('b-paste-now').style.display=now.hasText?'none':'block';
  $('b-estimate').style.display=now.hasText?'block':'none';
  $('b-tapstart').style.display=now.hasText?'block':'none';
 }
 $('tappanel').style.display=tap.active?'block':'none';
 if(tap.active){
  var done=tap.marked>=tap.total;
  $('taptxt').textContent=done?'Todas as estrofes marcadas. Toque para concluir e salvar.':'Estrofe '+(tap.marked+1)+' de '+tap.total+(tap.nextLine?' — “'+tap.nextLine+'”':'');
  $('tapbig').textContent=done?'✔ CONCLUIR':'TOQUE';
 }
}
var polling=false;
async function pollLive(){
 if(!pin||polling){return;}
 polling=true;
 try{
  if(curTab==='live'){var j=await api('livejson');if(j.status){render(JSON.parse(j.status));}}
  else if(curTab==='lyrics'){var j=await api('lyricsstate');if(j.status){renderLyricsState(JSON.parse(j.status));}}
  else if(curTab==='bible'){var j=await api('livejson');if(j.status){var bibleState=JSON.parse(j.status);renderBiblePreview(bibleState.biblePreview);renderBibleNavigation(bibleState.bibleNavigation,bibleState.bibleBooks);}}
  else{await cmd('state','',true);}
 }catch(e){}
 polling=false;
}
show();if(pin){cmd('state');}
setInterval(pollLive,3000);
</script></body></html>
""";

    private const string RequestPageHtml = """
<!doctype html><html lang="pt-BR"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1,maximum-scale=1">
<title>Pedido de músicas</title>
<style>
:root{color-scheme:dark}
body{margin:0;font-family:system-ui,sans-serif;background:#0b1117;color:#e8eef4;padding:14px}
h1{font-size:18px;margin:0 0 6px;color:#6fd6c8}
p{font-size:14px;color:#8fa1b3;margin:0 0 12px}
label{font-size:13px;color:#8fa1b3}
input{width:100%;box-sizing:border-box;font-size:17px;padding:12px;border-radius:12px;border:1px solid #2b3a4a;background:#131b24;color:#e8eef4;margin:4px 0 8px}
button{font-size:17px;padding:14px;border:0;border-radius:12px;background:#1d2a38;color:#e8eef4;width:100%;margin:6px 0}
button.main{background:#176e68}
.card{background:#0f171f;border:1px solid #1f2d3b;border-radius:14px;padding:10px;margin:10px 0}
#st{margin-top:12px;font-size:15px;color:#6fd6c8;white-space:pre-wrap}
</style></head><body>
<h1>Pedido de músicas</h1>
<p>Informe o nome do conjunto e cole o link de cada música. Os pedidos chegam ao operador do som.</p>
<label>Nome do conjunto / grupo (opcional)</label>
<input id="g" maxlength="60" autocomplete="off" placeholder="Ex.: Grupo de Louvor Jovem">
<div id="list"></div>
<button onclick="add()">+ Adicionar outra música</button>
<button class="main" onclick="send()">Enviar</button>
<div id="st"></div>
<script>
var n=0;
function $(id){return document.getElementById(id);}
function add(){
 if(n>=10){return;}
 n++;
 var d=document.createElement('div');d.className='card';
 d.innerHTML='<b>Música '+n+'</b><input class="nm" maxlength="80" placeholder="Nome da música (opcional)" autocomplete="off"><input class="lk" placeholder="Cole o link aqui" inputmode="url" autocapitalize="none" autocomplete="off">';
 $('list').appendChild(d);
}
async function send(){
 var cards=document.querySelectorAll('.card'),items=[];
 for(var i=0;i<cards.length;i++){
  var link=cards[i].querySelector('.lk').value.trim();
  if(link){items.push({nome:cards[i].querySelector('.nm').value.trim(),link:link});}
 }
 if(!items.length){$('st').textContent='Cole pelo menos um link.';return;}
 var d=JSON.stringify({grupo:$('g').value.trim(),itens:items});
 try{
  var r=await fetch('/pedido/enviar?d='+encodeURIComponent(d));
  var j=await r.json();
  $('st').textContent=j.status||'';
  if(j.ok){$('list').innerHTML='';n=0;add();}
 }catch(e){$('st').textContent='Não foi possível enviar. Confira se está na mesma rede (Wi-Fi) do computador.';}
}
add();
applyTheme(themeMode);
</script></body></html>
""";
}
