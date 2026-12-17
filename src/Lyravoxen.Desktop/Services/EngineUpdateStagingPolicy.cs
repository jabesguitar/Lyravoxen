namespace Lyravoxen.Services;

// Explicit acceptance is tied to the exact observed release and its digest.
// Preparation is not installation. Never stage commit snapshots or model trees.
public static class EngineUpdateStagingPolicy
{
    public static bool Eligible(AiEngineUpdate item, string? decision, bool observed)
    {
        if (!observed || decision != "accepted" || !item.IsRelease ||
            AiEngineUpdateReviewState.IsAtLeastCurrent(item.InstalledVersion, item.Version) ||
            !AiEngineUpdateCatalogService.IsValidSha256(item.Sha256) ||
            string.IsNullOrWhiteSpace(item.AssetName) ||
            !Uri.TryCreate(item.AssetUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || uri.Port != 443 ||
            uri.UserInfo.Length != 0 || uri.Fragment.Length != 0 ||
            !uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) ||
            !uri.AbsolutePath.StartsWith("/" + item.Repository + "/releases/download/", StringComparison.OrdinalIgnoreCase))
            return false;
        try { return AiEngineUpdateCatalogService.GetSafeAssetFileName(item.AssetName) == item.AssetName; }
        catch (System.IO.InvalidDataException) { return false; }
    }
}
