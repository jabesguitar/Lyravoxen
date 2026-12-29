namespace Lyravoxen.Offline;

public static class BrowserRequestPolicy
{
    public static bool ShouldBlock(string host, IEnumerable<string> protectedHosts, IEnumerable<string> blockedHosts, IEnumerable<string> allowedHosts)
    {
        if (string.IsNullOrWhiteSpace(host)) return false;
        host = host.TrimEnd('.').ToLowerInvariant();
        if (Matches(host, protectedHosts)) return false;
        if (Matches(host, allowedHosts)) return false;
        return Matches(host, blockedHosts);
    }


    /// <summary>
    /// Blocks a small, conservative set of known YouTube ad endpoints while preserving
    /// the main YouTube, iframe API, googlevideo media, thumbnail and playback services.
    /// These path rules are based on public filter implementations; they are not a
    /// guarantee against server-side or in-stream ads.
    /// </summary>
    public static bool ShouldBlockRequest(Uri uri, IEnumerable<string> protectedHosts, IEnumerable<string> blockedHosts, IEnumerable<string> allowedHosts)
    {
        if (uri is null || string.IsNullOrWhiteSpace(uri.Host)) return false;
        var host = uri.Host.TrimEnd('.').ToLowerInvariant();
        var path = uri.AbsolutePath;

        if (IsYouTubeHost(host))
        {
            if (MatchesAllowed(host, allowedHosts)) return false;
            if (path.StartsWith("/pagead/", StringComparison.OrdinalIgnoreCase) ||
                path.Equals("/api/stats/ads", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/stats/ads/", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return ShouldBlock(host, protectedHosts, blockedHosts, allowedHosts);
    }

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

    public static bool IsYouTubeAdNetworkRequest(Uri uri)
    {
        if (uri is null || string.IsNullOrWhiteSpace(uri.Host)) return false;
        var host = uri.Host.TrimEnd('.').ToLowerInvariant();
        if (Matches(host, YouTubeAdBlockedDomains)) return true;

        var path = uri.AbsolutePath;
        var query = uri.Query ?? "";

        if (IsYouTubeHost(host) || host.Equals("youtube-nocookie.com", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".youtube-nocookie.com", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var marker in YouTubeAdPathMarkers)
                if (path.StartsWith(marker, StringComparison.OrdinalIgnoreCase)) return true;
            if (path.StartsWith("/api/stats/qoe", StringComparison.OrdinalIgnoreCase) &&
                query.Contains("adformat=", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        if ((host.Equals("googlevideo.com", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".googlevideo.com", StringComparison.OrdinalIgnoreCase)) &&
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

    private static bool IsYouTubeHost(string host)
        => host.Equals("youtube.com", StringComparison.OrdinalIgnoreCase) ||
           host.EndsWith(".youtube.com", StringComparison.OrdinalIgnoreCase);

    private static bool MatchesAllowed(string host, IEnumerable<string> allowedHosts)
        => Matches(host, allowedHosts);

    private static bool Matches(string host, IEnumerable<string> domains)
    {
        foreach (var raw in domains)
        {
            var domain = raw.Trim().TrimEnd('.').ToLowerInvariant();
            if (domain.Length > 0 && (host == domain || host.EndsWith("." + domain, StringComparison.Ordinal)))
                return true;
        }
        return false;
    }
}
