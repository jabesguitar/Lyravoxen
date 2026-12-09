using Lyravoxen.Models;
using Lyravoxen.Services;

public static class CurrentPlaybackInstrumentalCandidateProducerTests
{
    public static void Run()
    {
        var path = Path.Combine(Path.GetTempPath(),
            "lyravoxen-14h2-" + Guid.NewGuid().ToString("N") + ".wav");
        WriteWav(path);
        try
        {
            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
            var valid = new CurrentPlaybackAudioObservation(
                CurrentPlaybackAudioTransport.OfflineLocalFilePlayer,
                IsPlaybackActive: true,
                IsOfflineLibraryItem: true,
                CurrentItemPath: path,
                PlayerSourceUri: new Uri(path),
                TrackIdentity: "local-track:fixture-01",
                LyricsRevisionId: "lyrics-revision-01",
                UserConfirmedInstrumentalOnly: true);

            var result = CurrentPlaybackInstrumentalCandidateProducer.Create(valid, options);
            Check(result.Success &&
                  result.ReasonCode == "current_playback_instrumental_candidate_needs_review" &&
                  result.TrackIdentity == valid.TrackIdentity &&
                  result.LyricsRevisionId == valid.LyricsRevisionId &&
                  result.Candidate is { Success: true, Status: "candidate_needs_review", Source: not null } &&
                  result.Candidate.Source.Kind == RecordingAudioSourceKind.InstrumentalStemFile &&
                  result.Candidate.Source.SourceId == result.Candidate.Identity!.Provenance &&
                  !result.CanProject,
                "14H.2 cria somente candidate NeedsReview para o arquivo local realmente carregado no player");

            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { IsPlaybackActive = false }, options).ReasonCode == "playback_not_active",
                "14H.2 rejeita player local inativo");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { IsOfflineLibraryItem = false }, options).ReasonCode == "offline_library_item_required",
                "14H.2 rejeita item que não é cópia offline");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { UserConfirmedInstrumentalOnly = false }, options).ReasonCode ==
                  "instrumental_content_confirmation_required",
                "14H.2 exige confirmação explícita de conteúdo instrumental-only");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { PlayerSourceUri = new Uri(Path.Combine(Path.GetTempPath(), "different.wav")) },
                    options).ReasonCode == "player_source_path_mismatch",
                "14H.2 rejeita URI do player divergente do arquivo atual da biblioteca");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { CurrentItemPath = path + ".missing" }, options).ReasonCode ==
                  "playback_local_file_missing",
                "14H.2 rejeita arquivo local ausente");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { PlayerSourceUri = null }, options).ReasonCode ==
                  "player_source_uri_not_local_file",
                "14H.2 rejeita fonte do player sem URI local verificável");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { TrackIdentity = "" }, options).ReasonCode ==
                  "playback_track_or_lyrics_revision_missing",
                "14H.2 exige identidade da faixa e revisão da letra para vincular sessão");

            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { Transport = CurrentPlaybackAudioTransport.YouTubeIframe }, options).ReasonCode ==
                  "youtube_iframe_pcm_unavailable",
                "14H.2 não inventa acesso PCM a partir do YouTube IFrame");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { Transport = CurrentPlaybackAudioTransport.SystemLoopbackMix }, options).ReasonCode ==
                  "system_loopback_mix_not_independent_instrumental",
                "14H.2 rejeita mix WASAPI como stem instrumental independente");
            Check(CurrentPlaybackInstrumentalCandidateProducer.Create(
                    valid with { Transport = CurrentPlaybackAudioTransport.Unknown }, options).ReasonCode ==
                  "playback_transport_unsupported",
                "14H.2 rejeita transporte de playback desconhecido");

            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            var cancellationObserved = false;
            try
            {
                CurrentPlaybackInstrumentalCandidateProducer.Create(valid, options, cancelled.Token);
            }
            catch (OperationCanceledException)
            {
                cancellationObserved = true;
            }
            Check(cancellationObserved,
                "14H.2 respeita cancelamento antes de iniciar extração cromática");
        }
        finally
        {
            try { File.Delete(path); } catch { }
        }
    }

    private static void WriteWav(string path)
    {
        const int rate = 22050;
        const int seconds = 8;
        var frames = rate * seconds;
        var bytes = frames * sizeof(short);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + bytes);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(rate);
        writer.Write(rate * sizeof(short));
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(bytes);
        for (var index = 0; index < frames; index++)
        {
            var time = index / (double)rate;
            var sample = 0.3 * Math.Sin(2 * Math.PI * 220 * time) +
                         0.2 * Math.Sin(2 * Math.PI * 277.18 * time);
            writer.Write((short)Math.Clamp((int)(sample * short.MaxValue),
                short.MinValue, short.MaxValue));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
