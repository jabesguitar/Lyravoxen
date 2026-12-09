using System.Text;
using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class VocalReferenceCandidatePipelineTests
{
    public static void Run()
    {
        RunVocalCandidateAndFactory();
        RunIndependentVocalPlaybackPair();
    }

    private static void RunVocalCandidateAndFactory()
    {
        var path = CreateWaveFile(1d);
        try
        {
            var candidate = VocalReferenceFileCandidateService.Create(path, true);
            Check(candidate.Success &&
                  candidate.Identity?.Role == VocalToInstrumentalRecordingRole.VocalReference &&
                  candidate.Source?.Kind == RecordingAudioSourceKind.VocalReferenceStemFile &&
                  candidate.Identity!.Provenance == candidate.Source!.SourceId,
                "14G.8 cria identidade vocal candidate-only com SourceId e SHA-256 ligados");
            Check(!VocalReferenceFileCandidateService.Create(path, false).Success,
                "14G.8 bloqueia referência vocal sem confirmação explícita vocal-only");

            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
            var sequence = VocalReferenceChromaFrameSequenceFactory.Create(
                path, candidate.Identity, candidate.Source, options);
            Check(sequence.Success &&
                  sequence.ReasonCode == "vocal_reference_chroma_frame_sequence_created" &&
                  sequence.Sequence?.RecordingId == candidate.Identity!.RecordingId &&
                  sequence.Sequence.AudioSha256 == candidate.Identity.AudioSha256 &&
                  sequence.FrameCount >= 8 &&
                  sequence.ExtractionProvenance is not null &&
                  ChromaExtractionProvenance.Validate(sequence.ExtractionProvenance).IsValid,
                "14G.8 extrai frames cromáticos com identidade, hash e proveniência da referência vocal");

            var wrongRole = VocalReferenceChromaFrameSequenceFactory.Create(
                path, candidate.Identity! with { Role = VocalToInstrumentalRecordingRole.InstrumentalPlayback },
                candidate.Source, options);
            Check(!wrongRole.Success && wrongRole.ReasonCode == "recording_role_not_vocal_reference",
                "14G.8 rejeita identidade instrumental apresentada à factory vocal");

            var wrongSource = VocalReferenceChromaFrameSequenceFactory.Create(
                path, candidate.Identity, candidate.Source! with { SourceId = "different-vocal-source" }, options);
            Check(!wrongSource.Success &&
                  wrongSource.ReasonCode == "vocal_reference_source_provenance_mismatch",
                "14G.8 rejeita SourceId vocal divergente da identidade");

            var wrongHash = VocalReferenceChromaFrameSequenceFactory.Create(
                path, candidate.Identity! with { AudioSha256 = new string('c', 64) },
                candidate.Source, options);
            Check(!wrongHash.Success && wrongHash.ReasonCode == "vocal_reference_audio_hash_mismatch",
                "14G.8 rejeita arquivo que não corresponde ao SHA-256 da referência vocal");

            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            var cancellationObserved = false;
            try
            {
                VocalReferenceChromaFrameSequenceFactory.Create(
                    path, candidate.Identity, candidate.Source, options, cancelled.Token);
            }
            catch (OperationCanceledException) { cancellationObserved = true; }
            Check(cancellationObserved,
                "14G.8 respeita cancelamento antes de extrair a referência vocal");

            var changed = File.ReadAllBytes(path);
            changed[^1] ^= 1;
            File.WriteAllBytes(path, changed);
            var stale = VocalReferenceChromaFrameSequenceFactory.Create(
                path, candidate.Identity, candidate.Source, options);
            Check(!stale.Success && stale.ReasonCode == "vocal_reference_audio_hash_mismatch",
                "14G.8 rejeita arquivo vocal alterado após a emissão da identidade");
        }
        finally
        {
            VocalReferenceFileCandidateService.DurationReaderOverrideForTests = null;
            VocalReferenceChromaFrameSequenceFactory.ExtractOverrideForTests = null;
            try { File.Delete(path); } catch { }
        }
    }

    private static void RunIndependentVocalPlaybackPair()
    {
        var vocalPath = CreateWaveFile(1d);
        var playbackPath = CreateWaveFile(0.93d);
        try
        {
            var vocalCandidate = VocalReferenceFileCandidateService.Create(vocalPath, true);
            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
            var playbackCandidate = InstrumentalPlaybackCandidatePipeline.Create(
                playbackPath, true, options);
            Check(vocalCandidate.Success && playbackCandidate.Success &&
                  vocalCandidate.Identity!.RecordingId != playbackCandidate.Identity!.RecordingId &&
                  !string.Equals(vocalCandidate.Identity.AudioSha256,
                      playbackCandidate.Identity!.AudioSha256, StringComparison.OrdinalIgnoreCase),
                "14G.9 cria duas gravações sintéticas independentes com IDs e hashes distintos");

            var vocalSequence = VocalReferenceChromaFrameSequenceFactory.Create(
                vocalPath, vocalCandidate.Identity, vocalCandidate.Source, options);
            Check(vocalSequence.Success && playbackCandidate.Sequence is not null,
                "14G.9 obtém as duas sequências candidatas sem alterar engines ou player");

            var match = ArrangementSubsequenceMatcher.Match(
                vocalSequence.Sequence!.Frames, playbackCandidate.Sequence!.Frames,
                new ArrangementSubsequenceMatcher.Options(
                    MinimumScore: 0.90, MinimumMargin: 0.05, MinimumPathFrames: 8));
            Check(match.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched,
                "14G.9 matcher encontra padrão cromático correspondente nas duas fixtures independentes");

            var vocal = vocalCandidate.Identity!;
            var playback = playbackCandidate.Identity!;
            var playbackSource = new RecordingAudioSourceDescriptor(
                RecordingAudioSourceKind.InstrumentalStemFile,
                playback.Provenance,
                "synthetic fixture only; independently selected instrumental stem",
                true);
            var map = new VocalToInstrumentalMapBundle(
                1, vocal, playback,
                new[]
                {
                    Anchor("vocal-a1", 0.2, "playback-a1", 0.2),
                    Anchor("vocal-a2", 1.0, "playback-a2", 1.0)
                },
                new[]
                {
                    new VocalToInstrumentalMapSegment(
                        0, vocal.DurationSeconds, 0, playback.DurationSeconds,
                        "verse", "verse-01", "lead", true, null)
                },
                "synthetic-independent-vocal-playback-evidence");
            var gate = VocalInstrumentalEvidenceGate.Evaluate(
                map, playbackSource, vocalSequence.Sequence,
                playbackCandidate.Sequence, match, vocalCandidate.Source);

            Check(VocalToInstrumentalMapValidator.Validate(map).IsValid &&
                  gate.IsCandidate && gate.Status == "NeedsReview" &&
                  gate.Association?.IsAssociated == true && !gate.CanProject,
                "14G.9 vincula ambas as proveniências ao mapa e permanece NeedsReview/sem projeção");
        }
        finally
        {
            try { File.Delete(vocalPath); } catch { }
            try { File.Delete(playbackPath); } catch { }
        }
    }

    private static AnchorCorrespondence Anchor(
        string vocalId, double vocalTime, string playbackId, double playbackTime) =>
        new(
            new MusicalAnchor(vocalId, vocalTime, "verse", "verse-01", "lead", "bar-downbeat"),
            new MusicalAnchor(playbackId, playbackTime, "verse", "verse-01", "lead", "bar-downbeat"),
            "manual-audited-anchor", "synthetic-independent-vocal-playback-evidence");

    private static string CreateWaveFile(double amplitudeScale)
    {
        const int sampleRate = 22050;
        const int seconds = 8;
        var frameCount = sampleRate * seconds;
        var dataLength = frameCount * sizeof(short);
        var path = Path.Combine(Path.GetTempPath(),
            "lyravoxen-vocal-reference-" + Guid.NewGuid().ToString("N") + ".wav");
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataLength);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * sizeof(short));
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataLength);
        for (var index = 0; index < frameCount; index++)
        {
            var time = index / (double)sampleRate;
            var sample = amplitudeScale *
                (0.3 * Math.Sin(2 * Math.PI * 220 * time) +
                 0.2 * Math.Sin(2 * Math.PI * 277.18 * time));
            writer.Write((short)Math.Clamp((int)(sample * short.MaxValue),
                short.MinValue, short.MaxValue));
        }
        return path;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}
