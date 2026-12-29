using System.IO;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;

namespace Lyravoxen.Services;

/// <summary>
/// Request-level domain filtering for the embedded WebView2 browser.
/// This is a lightweight tracker/ad domain filter, not a cosmetic filter
/// and not a guarantee against first-party/in-stream YouTube advertising.
/// </summary>
internal static class BrowserAdBlocker
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private static readonly ConcurrentDictionary<string, byte> BlockedHosts = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, byte> AllowedHosts = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<CoreWebView2, byte> Attached = new();
    private static readonly string DataFolder = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen");
    private static readonly string SettingsPath = Path.Combine(DataFolder, "browser-protection.json");
    private static readonly string CachedHostsPath = Path.Combine(DataFolder, "browser-hosts.txt");
    private static readonly string NativeRulesPath = Path.Combine(DataFolder, "adblock-rules.txt");
    private static readonly string[] FilterListUrls =
    {
        "https://easylist.to/easylist/easylist.txt",
        "https://easylist.to/easylist/easyprivacy.txt"
    };
    private static readonly string HostsListUrl = "https://raw.githubusercontent.com/StevenBlack/hosts/master/hosts";
    private static readonly string[] ProtectedHosts =
    {
        "youtube.com", "youtube-nocookie.com", "googlevideo.com", "ytimg.com",
        "youtubei.googleapis.com", "googleapis.com", "gstatic.com"
    };
    private static readonly string[] BuiltInBlockedHosts =
    {
        "doubleclick.net", "googlesyndication.com", "googleadservices.com",
        "adservice.google.com", "adnxs.com", "adsrvr.org", "advertising.com",
        "adform.net", "taboola.com", "outbrain.com", "scorecardresearch.com",
        "quantserve.com", "criteo.com", "casalemedia.com", "popads.net",
        "popcash.net", "zedo.com", "trafficjunky.com"
    };
    private static int _enabled = 1;
    private static int _blockedCount;
    private static Task? _loadTask;

    public static bool Enabled
    {
        get => Volatile.Read(ref _enabled) == 1;
        set { Volatile.Write(ref _enabled, value ? 1 : 0); SaveSettings(); }
    }

    public static int BlockedCount => Volatile.Read(ref _blockedCount);
    public static int RuleCount => BlockedHosts.Count;
    public static event Action? BlockedCountChanged;

    private static readonly string[] YouTubeAdBlockedDomains =
    {
        "doubleclick.net", "googlesyndication.com", "googleadservices.com",
        "adservice.google.com", "pagead2.googlesyndication.com"
    };

    private static readonly string[] YouTubeAdPathMarkers =
    {
        "/api/stats/ads", "/pagead/", "/ptracking", "/get_midroll_info",
        "/youtubei/v1/player/ad_break"
    };

    private const string YouTubeAdBlockScript = @"(function(){
  if (window.__lyravoxenYtAdBlockInstalled) return;
  window.__lyravoxenYtAdBlockInstalled = true;
  if (!/(^|\.)(youtube\.com|youtube-nocookie\.com|youtu\.be)$/i.test(location.hostname)) return;

  function stripAds(obj) {
    if (!obj || typeof obj !== 'object') return obj;
    try {
      delete obj.adPlacements;
      delete obj.playerAds;
      delete obj.adSlots;
      delete obj.adBreakHeartbeatParams;
      if (obj.playerResponse && typeof obj.playerResponse === 'object') {
        delete obj.playerResponse.adPlacements;
        delete obj.playerResponse.playerAds;
        delete obj.playerResponse.adSlots;
        delete obj.playerResponse.adBreakHeartbeatParams;
      }
    } catch (_) {}
    return obj;
  }

  try {
    var _origJsonParse = JSON.parse;
    JSON.parse = function() {
      var res = _origJsonParse.apply(this, arguments);
      if (res && typeof res === 'object' && (res.adPlacements || res.playerAds || res.adSlots || res.adBreakHeartbeatParams || (res.playerResponse && (res.playerResponse.adPlacements || res.playerResponse.playerAds || res.playerResponse.adSlots)))) {
        stripAds(res);
      }
      return res;
    };
  } catch (_) {}

  try {
    var _ytInit = window.ytInitialPlayerResponse;
    Object.defineProperty(window, 'ytInitialPlayerResponse', {
      configurable: true,
      get: function() { return _ytInit; },
      set: function(v) { _ytInit = stripAds(v); }
    });
    if (_ytInit) _ytInit = stripAds(_ytInit);
  } catch (_) {}

  function isTargetApiUrl(url) {
    return typeof url === 'string' && (url.indexOf('/youtubei/v1/player') >= 0 || url.indexOf('/youtubei/v1/next') >= 0);
  }

  var origFetch = window.fetch;
  if (typeof origFetch === 'function') {
    window.fetch = function(input, init) {
      var url = typeof input === 'string' ? input : (input && input.url ? input.url : '');
      var isApi = isTargetApiUrl(url);
      var p = origFetch.apply(this, arguments);
      if (!isApi) return p;
      return p.then(function(resp) {
        try {
          return resp.clone().text().then(function(txt) {
            try {
              var data = JSON.parse(txt);
              stripAds(data);
              var headers = new Headers(resp.headers);
              headers.delete('content-length');
              return new Response(JSON.stringify(data), {
                status: resp.status,
                statusText: resp.statusText,
                headers: headers
              });
            } catch (_) { return resp; }
          }).catch(function() { return resp; });
        } catch (_) { return resp; }
      });
    };
  }

  if (typeof Response !== 'undefined' && Response.prototype) {
    var origRespJson = Response.prototype.json;
    if (typeof origRespJson === 'function') {
      Response.prototype.json = function() {
        var u = this && this.url ? this.url : '';
        var pr = origRespJson.apply(this, arguments);
        return isTargetApiUrl(u) ? pr.then(function(d) { return stripAds(d); }) : pr;
      };
    }
    var origRespText = Response.prototype.text;
    if (typeof origRespText === 'function') {
      Response.prototype.text = function() {
        var u = this && this.url ? this.url : '';
        var pr = origRespText.apply(this, arguments);
        if (!isTargetApiUrl(u)) return pr;
        return pr.then(function(t) {
          try { var d = JSON.parse(t); stripAds(d); return JSON.stringify(d); } catch (_) { return t; }
        });
      };
    }
  }

  var origOpen = XMLHttpRequest.prototype.open;
  var origSend = XMLHttpRequest.prototype.send;
  XMLHttpRequest.prototype.open = function(method, url) {
    this.__lyraIsPlayer = isTargetApiUrl(url);
    return origOpen.apply(this, arguments);
  };
  XMLHttpRequest.prototype.send = function() {
    if (this.__lyraIsPlayer) {
      this.addEventListener('readystatechange', function() {
        if (this.readyState === 4 && this.status === 200 && typeof this.responseText === 'string') {
          try {
            var data = JSON.parse(this.responseText);
            stripAds(data);
            var clean = JSON.stringify(data);
            Object.defineProperty(this, 'responseText', { configurable: true, value: clean });
            Object.defineProperty(this, 'response', { configurable: true, value: clean });
          } catch (_) {}
        }
      });
    }
    return origSend.apply(this, arguments);
  };

  function injectCss() {
    if (document.getElementById('lyravoxen-adblock-css')) return;
    var s = document.createElement('style');
    s.id = 'lyravoxen-adblock-css';
    s.textContent = 'ytd-ad-slot-renderer,ytd-promoted-sparkles-web-renderer,ytd-display-ad-renderer,.ytp-ad-overlay-container,.ytp-ad-player-overlay,.ytp-ad-player-overlay-layout,.ytp-ad-action-interstitial,.ytp-ad-action-interstitial-background-container,.ytp-ad-action-interstitial-slot,.ytp-ad-overlay-slot,.ytp-ad-image-overlay,.ytp-ad-text-overlay,#player-ads,ytd-in-feed-ad-layout-renderer,ytd-banner-promo-renderer,ytd-action-companion-ad-renderer,ytd-engagement-panel-section-list-renderer[target-id=""engagement-panel-ads""]{display:none!important;}';
    (document.head || document.documentElement).appendChild(s);
  }

  function isVisible(el) {
    if (!el || !el.getBoundingClientRect) return false;
    try {
      var st = window.getComputedStyle(el);
      if (st && (st.display === 'none' || st.visibility === 'hidden')) return false;
      var r = el.getBoundingClientRect();
      return r.width > 0 && r.height > 0;
    } catch (_) { return true; }
  }

  function fireClick(el) {
    if (!el) return;
    var target = el;
    try {
      var inner = el.matches && el.matches('button,[role=""button""]') ? null : (el.querySelector ? el.querySelector('button,[role=""button""]') : null);
      if (inner) target = inner;
    } catch (_) {}
    var types = ['pointerdown', 'mousedown', 'pointerup', 'mouseup', 'click'];
    for (var k = 0; k < types.length; k++) {
      try {
        var type = types[k];
        var ev = null;
        if (type.indexOf('pointer') === 0 && typeof PointerEvent === 'function') {
          ev = new PointerEvent(type, { bubbles: true, cancelable: true, view: window, pointerId: 1, isPrimary: true });
        } else {
          ev = new MouseEvent(type, { bubbles: true, cancelable: true, view: window });
        }
        target.dispatchEvent(ev);
      } catch (_) {}
    }
    try { if (typeof target.click === 'function') target.click(); } catch (_) {}
    if (target !== el) { try { if (typeof el.click === 'function') el.click(); } catch (_) {} }
  }

  function isForbiddenPlayerControl(el) {
    if (!el || !el.closest) return false;
    try {
      if (el.matches && el.matches('.ytp-next-button,.ytp-prev-button,.ytp-play-button')) return true;
      if (el.closest('.ytp-chrome-bottom,.ytp-chrome-controls,.ytp-left-controls,.ytp-right-controls,.ytp-next-button,.ytp-prev-button')) return true;
    } catch (_) {}
    return false;
  }

  function isExactAdSkipText(el) {
    var txt = ((el.innerText || el.textContent || '') + '').replace(/\s+/g, ' ').trim().toLowerCase();
    return txt === 'pular' || txt === 'pular anúncio' || txt === 'pular anuncio' ||
           txt === 'pular anúncios' || txt === 'pular anuncios' ||
           txt === 'skip' || txt === 'skip ad' || txt === 'skip ads';
  }

  function isInsideExplicitAdContainer(el) {
    if (!el || !el.closest) return false;
    try {
      if (el.closest('.ytp-ad-module,.ytp-ad-player-overlay,.ytp-ad-player-overlay-layout,.ytp-ad-action-interstitial,.ytp-ad-action-interstitial-slot,ytd-action-companion-ad-renderer')) return true;
      var p = el.parentElement;
      for (var d = 0; d < 5 && p; d++, p = p.parentElement) {
        if (p.id === 'movie_player' || (p.classList && p.classList.contains('html5-video-player'))) break;
        var pt = ((p.textContent || '') + '').toLowerCase();
        if (pt.length < 400 && (pt.indexOf('patrocinado') >= 0 || pt.indexOf('sponsored') >= 0)) return true;
      }
    } catch (_) {}
    return false;
  }

  function clickSkipButtons(root) {
    var scope = root || document;
    var clicked = 0;
    var selectors = '.ytp-ad-skip-button,.ytp-ad-skip-button-modern,.ytp-skip-ad-button,.ytp-ad-skip-button-slot button';
    var btns = scope.querySelectorAll(selectors);
    for (var i = 0; i < btns.length; i++) {
      if (btns[i] && isVisible(btns[i]) && !isForbiddenPlayerControl(btns[i])) { fireClick(btns[i]); clicked++; }
    }
    var adContainers = scope.querySelectorAll('.ytp-ad-module,.ytp-ad-player-overlay,.ytp-ad-player-overlay-layout,.ytp-ad-action-interstitial,.ytp-ad-action-interstitial-slot,ytd-action-companion-ad-renderer');
    for (var c = 0; c < adContainers.length; c++) {
      var cand = adContainers[c].querySelectorAll('button,[role=""button""]');
      for (var j = 0; j < cand.length; j++) {
        var b = cand[j];
        if (b && isVisible(b) && !isForbiddenPlayerControl(b) && isExactAdSkipText(b) && isInsideExplicitAdContainer(b)) {
          fireClick(b); clicked++;
        }
      }
    }
    return clicked;
  }

  function hideStaticInterstitials(player) {
    var nodes = player.querySelectorAll('.ytp-ad-action-interstitial,.ytp-ad-action-interstitial-background-container,.ytp-ad-action-interstitial-slot,.ytp-ad-overlay-slot,.ytp-ad-module,.ytp-ad-player-overlay,.ytp-ad-player-overlay-layout');
    for (var i = 0; i < nodes.length; i++) {
      var n = nodes[i];
      if (!isVisible(n)) continue;
      var txt = ((n.innerText || n.textContent || '') + '').toLowerCase();
      if (txt.indexOf('patrocinado') >= 0 || txt.indexOf('sponsored') >= 0 || n.classList.contains('ytp-ad-action-interstitial') || n.classList.contains('ytp-ad-action-interstitial-background-container')) {
        n.style.setProperty('display', 'none', 'important');
      }
    }
  }

  // Fallback for static sponsored cards whose markup does not use the known ytp-ad-* classes:
  // if a small element inside the player reads exactly Patrocinado/Sponsored and the player
  // also shows a Pular/Skip control, hide the card container that holds both.
  function hideSponsoredCardByText(player) {
    try {
      var nodes = player.querySelectorAll('span,div,a,button,p');
      var badge = null;
      var hasSkip = false;
      for (var i = 0; i < nodes.length; i++) {
        var n = nodes[i];
        var txt = ((n.textContent || '') + '').replace(/\s+/g, ' ').trim().toLowerCase();
        if (!badge && (txt === 'patrocinado' || txt === 'sponsored') && isVisible(n)) badge = n;
        if (!hasSkip && txt.length <= 20 && (txt.indexOf('pular') === 0 || txt.indexOf('skip') === 0) && isVisible(n)) hasSkip = true;
        if (badge && hasSkip) break;
      }
      if (!badge || !hasSkip) return;
      var pr = player.getBoundingClientRect();
      var card = badge;
      var parent = badge.parentElement;
      while (parent && parent !== player) {
        var r = parent.getBoundingClientRect();
        if (r.width >= pr.width * 0.9 && r.height >= pr.height * 0.9) break;
        card = parent;
        parent = parent.parentElement;
      }
      card.style.setProperty('display', 'none', 'important');
    } catch (_) {}
  }

  function skipAnySlipThroughAd() {
    try {
      var player = document.querySelector('#movie_player') || document.querySelector('.html5-video-player') || document.querySelector('ytd-player');
      if (!player) return;
      var adActive = player.classList.contains('ad-showing') || player.classList.contains('ad-interrupting');
      var v = player.querySelector('video');
      if (adActive) {
        if (v) {
          if (!v.__lyraMutedByAdBlock) { v.__lyraPrevMuted = v.muted; v.__lyraMutedByAdBlock = true; }
          v.muted = true;
          try { if (v.playbackRate < 16) v.playbackRate = 16; } catch (_) {}
          if (isFinite(v.duration) && v.duration > 0.15 && v.currentTime < v.duration - 0.05) {
            v.currentTime = v.duration - 0.02;
          }
        }
        setTimeout(skipAnySlipThroughAd, 90);
      } else if (v && v.__lyraMutedByAdBlock) {
        v.muted = !!v.__lyraPrevMuted;
        try { if (v.playbackRate !== 1) v.playbackRate = 1; } catch (_) {}
        v.__lyraMutedByAdBlock = false;
      }
      // Static action-interstitial cards (Patrocinado + Pular) can appear without .ad-showing
      // when the ad video itself was blocked, so always scan for a visible skip control.
      var clicked = clickSkipButtons(player);
      if (clicked > 0 || adActive) {
        hideStaticInterstitials(player);
        hideSponsoredCardByText(player);
      } else if (player.querySelector('.ytp-ad-module,.ytp-ad-player-overlay,.ytp-ad-action-interstitial')) {
        hideSponsoredCardByText(player);
      }
    } catch (_) {}
  }

  var __lyraAdTimer = null;
  function scheduleSkipCheck() {
    if (__lyraAdTimer) return;
    __lyraAdTimer = setTimeout(function() {
      __lyraAdTimer = null;
      skipAnySlipThroughAd();
    }, 150);
  }

  function installObserver() {
    injectCss();
    skipAnySlipThroughAd();
    try {
      var target = document.querySelector('#movie_player') || document.body || document.documentElement;
      var obs = new MutationObserver(function() { scheduleSkipCheck(); });
      obs.observe(target, { childList: true, subtree: true, attributes: true, attributeFilter: ['class'] });
    } catch (_) {}
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', installObserver, { once: true });
  } else {
    installObserver();
  }
  setInterval(skipAnySlipThroughAd, 400);
})();";

    internal static bool IsYouTubeAdNetworkRequest(Uri uri)
    {
        if (uri is null) return false;
        var host = uri.Host.TrimEnd('.').ToLowerInvariant();
        foreach (var dom in YouTubeAdBlockedDomains)
            if (IsHostOrChild(host, dom)) return true;

        var path = uri.AbsolutePath;
        var query = uri.Query ?? "";

        if (IsHostOrChild(host, "youtube.com") || IsHostOrChild(host, "youtube-nocookie.com"))
        {
            foreach (var marker in YouTubeAdPathMarkers)
                if (path.StartsWith(marker, StringComparison.OrdinalIgnoreCase)) return true;
            if (path.StartsWith("/api/stats/qoe", StringComparison.OrdinalIgnoreCase) &&
                query.Contains("adformat=", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        if (IsHostOrChild(host, "googlevideo.com") &&
            path.StartsWith("/videoplayback", StringComparison.OrdinalIgnoreCase))
        {
            if (query.Contains("ctier=L", StringComparison.OrdinalIgnoreCase) ||
                query.Contains("&oad=", StringComparison.OrdinalIgnoreCase) ||
                query.Contains("?oad=", StringComparison.OrdinalIgnoreCase) ||
                query.Contains("adformat=", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    public static Task InitializeAsync()
    {
        LoadSettings();
        foreach (var host in BuiltInBlockedHosts) BlockedHosts.TryAdd(host, 0);
        LoadCachedHosts();
        // Never delay browser startup for a network download; refresh rules in the background.
        _loadTask ??= LoadProtectionListsAsync();
        return _loadTask;
    }

    /// <summary>Re-executa o script anti-anúncio do YouTube após cada navegação (caso o documento já existisse antes do registro).</summary>
    public static async Task ReapplyYouTubeAdBlockAsync(CoreWebView2? core, string? uri)
    {
        if (core is null || string.IsNullOrWhiteSpace(uri)) return;
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var parsed)) return;
        var host = parsed.Host.TrimEnd('.').ToLowerInvariant();
        if (!(IsHostOrChild(host, "youtube.com") || IsHostOrChild(host, "youtube-nocookie.com") || IsHostOrChild(host, "youtu.be"))) return;
        try { await core.ExecuteScriptAsync(YouTubeAdBlockScript); } catch { }
    }

    public static void Attach(CoreWebView2 core)
    {
        if (!Attached.TryAdd(core, 0)) return;
        try { _ = core.AddScriptToExecuteOnDocumentCreatedAsync(YouTubeAdBlockScript); } catch { }
        core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All, CoreWebView2WebResourceRequestSourceKinds.All);
        core.WebResourceRequested += (_, args) =>
        {
            if (!Enabled || !Uri.TryCreate(args.Request.Uri, UriKind.Absolute, out var uri)) return;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return;
            var sourceUrl = core.Source?.ToString() ?? uri.GetLeftPart(UriPartial.Authority);
            var requestType = GetRequestType(args.ResourceContext, uri, sourceUrl);
            var host = uri.Host.TrimEnd('.').ToLowerInvariant();
            bool isProtected = ProtectedHosts.Any(domain => IsHostOrChild(host, domain));
            var ytAdBlocked = Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(uri);
            // Never let generic EasyList/EasyPrivacy rules stall YouTube core player/PoToken/googlevideo endpoints.
            var nativeBlocked = !ytAdBlocked && !isProtected && NativeAdblockEngine.ShouldBlock(args.Request.Uri, sourceUrl, requestType, args.Request.Method);
            if (!ytAdBlocked && !nativeBlocked && !Lyravoxen.Offline.BrowserRequestPolicy.ShouldBlockRequest(uri, ProtectedHosts, BlockedHosts.Keys, AllowedHosts.Keys)) return;

            if (ytAdBlocked && (uri.AbsolutePath.StartsWith("/youtubei/v1/player/ad_break", StringComparison.OrdinalIgnoreCase) ||
                                uri.AbsolutePath.StartsWith("/get_midroll_info", StringComparison.OrdinalIgnoreCase)))
            {
                var emptyJson = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}"));
                args.Response = core.Environment.CreateWebResourceResponse(
                    emptyJson, 200, "OK", "Content-Type: application/json; charset=utf-8");
            }
            else if (ytAdBlocked)
            {
                args.Response = core.Environment.CreateWebResourceResponse(
                    null, 204, "No Content", "Content-Type: text/plain; charset=utf-8");
            }
            else
            {
                args.Response = core.Environment.CreateWebResourceResponse(
                    null, 403, "Blocked by Lyravoxen", "Content-Type: text/plain; charset=utf-8");
            }
            Interlocked.Increment(ref _blockedCount);
            BlockedCountChanged?.Invoke();
        };
    }

    public static void AllowCurrentSite(string? address)
    {
        if (Uri.TryCreate(address, UriKind.Absolute, out var uri) && !string.IsNullOrWhiteSpace(uri.Host))
        {
            AllowedHosts.TryAdd(uri.Host.TrimEnd('.').ToLowerInvariant(), 0);
            SaveSettings();
        }
    }

    private static bool ShouldBlock(string host)
        => Lyravoxen.Offline.BrowserRequestPolicy.ShouldBlock(
            host, ProtectedHosts, BlockedHosts.Keys, AllowedHosts.Keys);

    private static bool IsHostOrChild(string host, string domain)
        => host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
           host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);

    private static string GetRequestType(CoreWebView2WebResourceContext context, Uri requestUri, string sourceUrl) => context switch
    {
        CoreWebView2WebResourceContext.Document => Uri.TryCreate(sourceUrl, UriKind.Absolute, out var pageUri) && requestUri == pageUri ? "document" : "sub_frame",
        CoreWebView2WebResourceContext.Stylesheet => "stylesheet",
        CoreWebView2WebResourceContext.Image => "image",
        CoreWebView2WebResourceContext.Media => "media",
        CoreWebView2WebResourceContext.Font => "font",
        CoreWebView2WebResourceContext.Script => "script",
        CoreWebView2WebResourceContext.XmlHttpRequest => "xmlhttprequest",
        CoreWebView2WebResourceContext.Fetch => "xmlhttprequest",
        _ => "other"
    };

    private static async Task LoadProtectionListsAsync()
    {
        try
        {
            Directory.CreateDirectory(DataFolder);
            if (File.Exists(NativeRulesPath))
                NativeAdblockEngine.Initialize(await File.ReadAllTextAsync(NativeRulesPath));

            var tasks = FilterListUrls.Select(async url =>
            {
                try
                {
                    using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
                catch { return string.Empty; }
            });
            var lists = await Task.WhenAll(tasks);
            var rules = string.Join(Environment.NewLine, lists.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (!string.IsNullOrWhiteSpace(rules))
            {
                await File.WriteAllTextAsync(NativeRulesPath, rules);
                NativeAdblockEngine.Initialize(rules);
            }
        }
        catch
        {
            // Existing domain protection remains active if lists or native engine are unavailable.
        }
        _ = LoadHostsListAsync();
    }

    private static async Task LoadHostsListAsync()
    {
        try
        {
            using var response = await Http.GetAsync(HostsListUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadAsStringAsync();
            try
            {
                Directory.CreateDirectory(DataFolder);
                File.WriteAllText(CachedHostsPath, body);
            }
            catch { }
            ParseHosts(body);
        }
        catch
        {
            // Built-in and cached rules remain active when the public list cannot be downloaded.
        }
    }

    private static void LoadCachedHosts()
    {
        try
        {
            if (File.Exists(CachedHostsPath)) ParseHosts(File.ReadAllText(CachedHostsPath));
        }
        catch { }
    }

    private static void ParseHosts(string body)
    {
        foreach (var raw in body.Split('\n'))
        {
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0) continue;
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || (parts[0] != "0.0.0.0" && parts[0] != "127.0.0.1" && parts[0] != "::")) continue;
            var host = parts[1].TrimEnd('.').ToLowerInvariant();
            if (host.Contains('.') && host.All(c => char.IsLetterOrDigit(c) || c is '.' or '-'))
                if (!ProtectedHosts.Any(domain => IsHostOrChild(host, domain))) BlockedHosts.TryAdd(host, 0);
        }
    }

    private sealed record Settings(bool Enabled, string[] AllowedHosts);

    private static void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return;
            var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(SettingsPath));
            if (settings is null) return;
            Volatile.Write(ref _enabled, settings.Enabled ? 1 : 0);
            foreach (var host in settings.AllowedHosts ?? Array.Empty<string>())
                if (!string.IsNullOrWhiteSpace(host)) AllowedHosts.TryAdd(host, 0);
        }
        catch { }
    }

    private static void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            var json = JsonSerializer.Serialize(new Settings(Enabled, AllowedHosts.Keys.ToArray()));
            File.WriteAllText(SettingsPath, json);
        }
        catch { }
    }
}
