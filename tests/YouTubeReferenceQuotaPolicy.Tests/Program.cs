using System.Text.Json;
using Lyravoxen.Services;

static void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + label);
    Console.WriteLine("PASS: " + label);
}

Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new InvalidOperationException("Limite local de 20 buscas do YouTube atingido hoje (UTC)."), false), "daily quota falls back");
Check(YouTubeReferenceQuotaPolicy.IsDailySearchLimit(new InvalidOperationException("API: Limite local de 20 buscas do YouTube atingido hoje (UTC).")), "quota diagnostic is recognized with prefix");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new InvalidOperationException("API HTTP 403"), false), "API response failure falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new HttpRequestException("Network failure"), false), "network failure falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new JsonException("Invalid JSON"), false), "malformed API response falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new InvalidDataException("Quota file corrupted"), false), "corrupt quota file falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new UnauthorizedAccessException("Quota file inaccessible"), false), "quota file access failure falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new ArgumentException("Invalid API key"), false), "invalid search configuration falls back");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new TaskCanceledException("HTTP timeout"), false), "HTTP timeout falls back when user did not cancel");
Check(!YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new OperationCanceledException("User cancel"), true), "user cancellation propagates");
Check(!YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new NullReferenceException("Programming defect"), false), "programming defects are not swallowed");
Check(YouTubeReferenceQuotaPolicy.ShouldFallbackToCatalog(new TimeoutException("Service timeout"), false), "service timeout falls back");
Check(!LibraryPersistenceSafetyPolicy.ShouldAllowSave(true), "failed library load blocks save");
Check(LibraryPersistenceSafetyPolicy.ShouldAllowSave(false), "valid library load permits save");
Check(!LibraryPersistenceSafetyPolicy.ShouldRotateBackup(true, false), "invalid primary does not replace backup");
Check(LibraryPersistenceSafetyPolicy.ShouldRotateBackup(true, true), "valid primary rotates backup");
Check(!LibraryPersistenceSafetyPolicy.ShouldRotateBackup(false, false), "missing primary does not rotate backup");
Console.WriteLine("17/17 focused safety checks passed");
