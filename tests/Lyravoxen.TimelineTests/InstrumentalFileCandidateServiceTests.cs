using System.Security.Cryptography;
using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class InstrumentalFileCandidateServiceTests
{
    public static void Run()
    {
        var originalDurationReader = InstrumentalFileCandidateService.DurationReaderOverrideForTests;
        var originalExtractor = PlaybackChromaFrameSequenceFactory.ExtractOverrideForTests;
        var path = CreateWaveFile(22050, 4d);
        try
        {
            InstrumentalFileCandidateService.DurationReaderOverrideForTests = null;
            var candidate = InstrumentalFileCandidateService.Create(path, true);
            Check(candidate.Success && candidate.Status == "candidate" &&
                  candidate.ReasonCode == "instrumental_file_candidate_created",
                "14G.3D cria candidate apenas para arquivo local com confirmação explícita (fixture sintética)");
            Check(candidate.Identity is { Role: VocalToInstrumentalRecordingRole.InstrumentalPlayback } identity &&
                  identity.AudioSha256.Length == 64 && identity.DurationSeconds > 0.5 &&
                  identity.Source.Contains("explicitly selected", StringComparison.Ordinal),
                "14G.3D identidade candidata contém role, SHA-256 e duração positiva do arquivo");
            Check(candidate.Identity is not null && candidate.Source is not null &&
                  RecordingSourceProvenance.Validate(candidate.Source,
                      VocalToInstrumentalRecordingRole.InstrumentalPlayback).CanBeInstrumentalPlayback,
                "14G.3D candidate passa pelo contrato fail-closed de proveniência independente");
            Check(candidate.Identity is not null &&
                  Guid.TryParseExact(candidate.Identity.RecordingId, "N", out _),
                "14G.3D RecordingId é novo e não deriva de videoId/player session");

            var noConfirmation = InstrumentalFileCandidateService.Create(path, false);
            Check(!noConfirmation.Success && noConfirmation.Identity is null &&
                  noConfirmation.ReasonCode == "instrumental_content_confirmation_required",
                "14G.3D bloqueia sem confirmação explícita do conteúdo instrumental");
            var missingFile = InstrumentalFileCandidateService.Create(path + ".missing", true);
            Check(!missingFile.Success && missingFile.Identity is null &&
                  missingFile.ReasonCode == "instrumental_audio_file_missing",
                "14G.3D bloqueia arquivo indisponível sem emitir identidade");

            InstrumentalFileCandidateService.DurationReaderOverrideForTests = _ => TimeSpan.FromMilliseconds(100);
            var invalidDuration = InstrumentalFileCandidateService.Create(path, true);
            Check(!invalidDuration.Success && invalidDuration.Identity is null &&
                  invalidDuration.ReasonCode == "instrumental_audio_duration_invalid",
                "14G.3D bloqueia duração inválida/curta");

            InstrumentalFileCandidateService.DurationReaderOverrideForTests = _ =>
            {
                File.AppendAllText(path, "changed-after-initial-hash");
                return TimeSpan.FromSeconds(4);
            };
            var changedFile = InstrumentalFileCandidateService.Create(path, true);
            Check(!changedFile.Success && changedFile.Identity is null &&
                  changedFile.ReasonCode == "instrumental_audio_changed_during_validation",
                "14G.3D bloqueia arquivo alterado durante a validação");

            InstrumentalFileCandidateService.DurationReaderOverrideForTests = null;
            var identityForExtraction = candidate.Identity!;
            var expectedHash = identityForExtraction.AudioSha256;
            PlaybackChromaFrameSequenceFactory.ExtractOverrideForTests = (_, _, _) =>
            {
                File.AppendAllText(path, "changed-during-extraction");
                return new TemporalChromaFeatureExtractor.ExtractionResult(
                    true, "test_fixture_only",
                    Enumerable.Range(0, 8).Select(i =>
                        new ArrangementSubsequenceMatcher.ChromaFrame(i * 0.2d,
                            Enumerable.Range(0, 12).Select(p => p == 0 ? 1d : 0d).ToArray())).ToArray(),
                    4d, 11025, 2048, 512);
            };
            var postExtraction = PlaybackChromaFrameSequenceFactory.Create(
                path, identityForExtraction with { AudioSha256 = expectedHash }, null);
            Check(!postExtraction.Success &&
                  postExtraction.ReasonCode == "playback_audio_hash_mismatch",
                "14G.3D factory rejeita arquivo cuja identidade/hash antecede alteração local");
        }
        finally
        {
            InstrumentalFileCandidateService.DurationReaderOverrideForTests = originalDurationReader;
            PlaybackChromaFrameSequenceFactory.ExtractOverrideForTests = originalExtractor;
            try { File.Delete(path); } catch { }
        }
    }

    private static string CreateWaveFile(int sampleRate, double durationSeconds)
    {
        var path = Path.Combine(Path.GetTempPath(),
            "lyravoxen-instrumental-candidate-" + Guid.NewGuid().ToString("N") + ".wav");
        var frames = (int)(sampleRate * durationSeconds);
        var dataLength = frames * sizeof(short);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataLength);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * sizeof(short));
        writer.Write((short)sizeof(short));
        writer.Write((short)16);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(dataLength);
        for (var i = 0; i < frames; i++)
        {
            var sample = 0.35d * Math.Sin(2d * Math.PI * 220d * i / sampleRate);
            writer.Write((short)Math.Round(sample * short.MaxValue));
        }
        return path;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}
