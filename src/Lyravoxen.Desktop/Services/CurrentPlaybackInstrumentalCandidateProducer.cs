using System.IO;

namespace Lyravoxen.Services;

/// <summary>
/// Identifies the transport currently exposed by the player. YouTube IFrame and WASAPI
/// loopback are intentionally not treated as independent instrumental PCM sources.
/// </summary>
public enum CurrentPlaybackAudioTransport
{
    Unknown,
    OfflineLocalFilePlayer,
    YouTubeIframe,
    SystemLoopbackMix
}

/// <summary>
/// Snapshot of the source actually loaded by the player at the time of the observation.
/// The caller must take this snapshot from the active player, not from a stale library row.
/// </summary>
public sealed record CurrentPlaybackAudioObservation(
    CurrentPlaybackAudioTransport Transport,
    bool IsPlaybackActive,
    bool IsOfflineLibraryItem,
    string? CurrentItemPath,
    Uri? PlayerSourceUri,
    string? TrackIdentity,
    string? LyricsRevisionId,
    bool UserConfirmedInstrumentalOnly);

/// <summary>
/// Creates a candidate only when the active offline player is using the exact same local file
/// that was explicitly confirmed as instrumental-only. It never captures or reclassifies
/// YouTube/system loopback audio and never authorizes projection.
/// </summary>
public static class CurrentPlaybackInstrumentalCandidateProducer
{
    public sealed record Result(
        bool Success,
        string ReasonCode,
        string TrackIdentity,
        string LyricsRevisionId,
        InstrumentalPlaybackCandidatePipeline.Result? Candidate)
    {
        public bool CanProject => false;
    }

    public static Result Create(
        CurrentPlaybackAudioObservation? observation,
        TemporalChromaFeatureExtractor.Options? options = null,
        CancellationToken cancellationToken = default)
    {
        if (observation is null)
            return Failure("playback_observation_missing");

        switch (observation.Transport)
        {
            case CurrentPlaybackAudioTransport.YouTubeIframe:
                return Failure("youtube_iframe_pcm_unavailable");
            case CurrentPlaybackAudioTransport.SystemLoopbackMix:
                return Failure("system_loopback_mix_not_independent_instrumental");
            case CurrentPlaybackAudioTransport.Unknown:
                return Failure("playback_transport_unsupported");
            case CurrentPlaybackAudioTransport.OfflineLocalFilePlayer:
                break;
            default:
                return Failure("playback_transport_unsupported");
        }

        if (!observation.IsPlaybackActive)
            return Failure("playback_not_active");
        if (!observation.IsOfflineLibraryItem)
            return Failure("offline_library_item_required");
        if (!observation.UserConfirmedInstrumentalOnly)
            return Failure("instrumental_content_confirmation_required");
        if (string.IsNullOrWhiteSpace(observation.TrackIdentity) ||
            string.IsNullOrWhiteSpace(observation.LyricsRevisionId))
            return Failure("playback_track_or_lyrics_revision_missing");
        if (string.IsNullOrWhiteSpace(observation.CurrentItemPath) ||
            !File.Exists(observation.CurrentItemPath))
            return Failure("playback_local_file_missing");
        if (observation.PlayerSourceUri is null || !observation.PlayerSourceUri.IsAbsoluteUri ||
            !observation.PlayerSourceUri.IsFile)
            return Failure("player_source_uri_not_local_file");

        string currentPath;
        string playerPath;
        try
        {
            currentPath = Path.GetFullPath(observation.CurrentItemPath);
            playerPath = Path.GetFullPath(observation.PlayerSourceUri.LocalPath);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return Failure("player_source_path_invalid");
        }

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (!string.Equals(currentPath, playerPath, comparison))
            return Failure("player_source_path_mismatch");

        cancellationToken.ThrowIfCancellationRequested();
        var candidate = InstrumentalPlaybackCandidatePipeline.Create(
            currentPath, userConfirmedInstrumentalOnly: true, options, cancellationToken);
        if (!candidate.Success || candidate.Identity is null || candidate.Source is null ||
            candidate.Source.Kind != Lyravoxen.Models.RecordingAudioSourceKind.InstrumentalStemFile)
            return Failure(candidate.ReasonCode);

        if (!string.Equals(candidate.Source.SourceId, candidate.Identity.Provenance, StringComparison.Ordinal))
            return Failure("playback_candidate_provenance_mismatch");

        return new Result(true, "current_playback_instrumental_candidate_needs_review",
            observation.TrackIdentity, observation.LyricsRevisionId, candidate);
    }

    private static Result Failure(string reasonCode) =>
        new(false, reasonCode, "", "", null);
}
