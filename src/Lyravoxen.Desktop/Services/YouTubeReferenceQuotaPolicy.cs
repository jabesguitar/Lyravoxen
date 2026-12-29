using System.IO;
using System.Net.Http;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Classifies recoverable failures of optional YouTube reference discovery.</summary>
internal static class YouTubeReferenceQuotaPolicy
{
    internal const string DailySearchLimitMessage =
        "Limite local de 20 buscas do YouTube atingido hoje (UTC)";

    internal static bool IsDailySearchLimit(Exception exception) =>
        exception is InvalidOperationException invalidOperation &&
        invalidOperation.Message.Contains(DailySearchLimitMessage, StringComparison.Ordinal);

    internal static bool ShouldFallbackToCatalog(Exception exception, bool cancellationRequested)
    {
        if (exception is OperationCanceledException)
            return exception is TaskCanceledException && !cancellationRequested;

        return exception is InvalidOperationException or HttpRequestException or IOException
            or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException or TimeoutException;
    }
}