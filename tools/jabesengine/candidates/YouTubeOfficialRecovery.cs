using System;
namespace Lyravoxen;

/// <summary>Explicit operator recovery route, not an embedded playback bypass.
/// No autoplay, download, spoofing or automatic clock handoff.</summary>
internal static class YouTubeOfficialRecovery
{
    internal static Uri? WatchPage(int error, string? recordingId)
    {
        if(error is not (101 or 150) || recordingId is null ||
            !System.Text.RegularExpressions.Regex.IsMatch(recordingId,@"\A[A-Za-z0-9_-]{11}\z"))
            return null;
        return new Uri("https://www.youtube.com/watch?v="+recordingId);
    }
}
