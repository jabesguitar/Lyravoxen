using Lyravoxen.Models;

internal static class RecordingSourceProvenanceTests
{
    public static void Run()
    {
        var loopbackMix = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.SystemPlaybackMix,
            "wasapi-loopback-default",
            "Windows system output loopback; potentially vocal + instrumental mix",
            true);
        var loopbackValidation = RecordingSourceProvenance.Validate(
            loopbackMix, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(!loopbackValidation.IsValid &&
              !loopbackValidation.CanBeInstrumentalPlayback &&
              loopbackValidation.ReasonCode == "system_playback_mix_not_independent_instrumental",
            "14G.3C rejeita loopback do sistema como playback instrumental independente");

        var unknown = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.Unknown, "unknown-device", "synthetic test descriptor", false);
        var unknownValidation = RecordingSourceProvenance.Validate(
            unknown, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(!unknownValidation.IsValid &&
              !unknownValidation.CanBeInstrumentalPlayback &&
              unknownValidation.ReasonCode == "recording_source_unknown",
            "14G.3C abstém para origem de áudio desconhecida");

        var syntheticStem = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.InstrumentalStemFile,
            "synthetic-stem-fixture-only",
            "synthetic fixture; explicitly not captured playback",
            true);
        var stemValidation = RecordingSourceProvenance.Validate(
            syntheticStem, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(stemValidation.IsValid &&
              stemValidation.CanBeInstrumentalPlayback &&
              stemValidation.ReasonCode == "instrumental_stem_source_valid",
            "14G.3C aceita classificação de stem independente somente com provenance explícita");

        var nonIndependentStem = syntheticStem with { IsIndependentFromVocalReference = false };
        var nonIndependentValidation = RecordingSourceProvenance.Validate(
            nonIndependentStem, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(!nonIndependentValidation.IsValid &&
              nonIndependentValidation.ReasonCode == "recording_source_not_independent",
            "14G.3C rejeita stem sem declaração de independência");

        var dedicatedCapture = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.DedicatedInstrumentalCapture,
            "synthetic-dedicated-capture-fixture",
            "synthetic fixture only; no device capture performed",
            true);
        var dedicatedValidation = RecordingSourceProvenance.Validate(
            dedicatedCapture, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(dedicatedValidation.IsValid &&
              dedicatedValidation.CanBeInstrumentalPlayback &&
              dedicatedValidation.ReasonCode == "dedicated_instrumental_source_valid",
            "14G.3C valida categoria de captura dedicada sem afirmar captura real");

        var missingProvenance = syntheticStem with { Provenance = " " };
        var missingProvenanceValidation = RecordingSourceProvenance.Validate(
            missingProvenance, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(!missingProvenanceValidation.IsValid &&
              missingProvenanceValidation.ReasonCode == "recording_source_provenance_missing",
            "14G.3C rejeita origem sem proveniência");

        var missingId = syntheticStem with { SourceId = "" };
        var missingIdValidation = RecordingSourceProvenance.Validate(
            missingId, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        Check(!missingIdValidation.IsValid &&
              missingIdValidation.ReasonCode == "recording_source_id_missing",
            "14G.3C rejeita origem sem identificador");

        var invalidTarget = RecordingSourceProvenance.Validate(
            syntheticStem, (VocalToInstrumentalRecordingRole)999);
        Check(!invalidTarget.IsValid &&
              invalidTarget.ReasonCode == "recording_target_role_invalid",
            "14G.3C rejeita role de destino inválida");

        var vocalStem = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.VocalReferenceStemFile,
            "synthetic-vocal-reference",
            "synthetic fixture only; explicit vocal-only confirmation",
            false);
        var vocalValidation = RecordingSourceProvenance.Validate(
            vocalStem, VocalToInstrumentalRecordingRole.VocalReference);
        Check(vocalValidation.IsValid && !vocalValidation.CanBeInstrumentalPlayback &&
              vocalValidation.ReasonCode == "vocal_reference_stem_source_valid",
            "14G.8 aceita vocal stem explicitamente identificado como referência vocal");
        Check(!RecordingSourceProvenance.Validate(
                unknown, VocalToInstrumentalRecordingRole.VocalReference).IsValid,
            "14G.8 rejeita origem desconhecida como referência vocal");
        Check(!RecordingSourceProvenance.Validate(
                syntheticStem, VocalToInstrumentalRecordingRole.VocalReference).IsValid,
            "14G.8 rejeita stem instrumental apresentado como referência vocal");

        Check(!RecordingSourceProvenance.Validate(
                null, VocalToInstrumentalRecordingRole.InstrumentalPlayback).IsValid,
            "14G.3C rejeita descriptor ausente");

        static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
            Console.WriteLine("PASS: " + message);
        }
    }
}
