using Lyravoxen.Services;

internal static class WhisperXRuntimeIdentityCandidateValidatorTests
{
    private static string Hash(char value) => new(value, 64);

    private static WhisperXRuntimeIdentityInput Input() => new(
        "3.11.9", "x64", "cpu", "3.8.6", "2.8.0+cpu", "2.8.0+cpu", "0.23.0+cpu",
        Hash('a'), Hash('b'), Hash('c'),
        "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        new string('d', 40), Hash('e'), Hash('f'));

    private static WhisperXRuntimeAttestation Attestation(WhisperXRuntimeIdentityInput input) => new(
        input.ModelId, input.ModelSha256, 12, 123456, input.WorkerScriptSha256);

    public static void Run()
    {
        var input = Input();
        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(input, out var candidate, out _),
            "14K.3A-3o.4d creates fixture identity candidate");
        var attestation = Attestation(input);
        var valid = WhisperXRuntimeIdentityCandidateValidator.Validate(input, candidate, attestation);
        Check(valid.IsValid &&
              valid.ReasonCode == "runtime_identity_candidate_attestation_consistent_not_promoted",
            "14K.3A-3o.4d accepts matching model and worker attestation");

        Check(WhisperXRuntimeIdentityCandidateValidator.Validate(
                input, candidate, attestation with { ModelDirectorySha256 = Hash('9') }).ReasonCode
              == "runtime_attested_model_hash_mismatch",
            "14K.3A-3o.4d rejects model directory hash mismatch");

        Check(WhisperXRuntimeIdentityCandidateValidator.Validate(
                input, candidate, attestation with { WorkerScriptSha256 = Hash('8') }).ReasonCode
              == "runtime_attested_worker_hash_mismatch",
            "14K.3A-3o.4d rejects worker script hash mismatch");

        Check(WhisperXRuntimeIdentityCandidateValidator.Validate(
                input, candidate with { FingerprintSha256 = Hash('7') }, attestation).ReasonCode
              == "runtime_identity_candidate_fingerprint_mismatch",
            "14K.3A-3o.4d rejects stale runtime identity fingerprint");

        Check(WhisperXRuntimeIdentityCandidateValidator.Validate(
                input, candidate with { EligibleForRunner = true }, attestation).ReasonCode
              == "runtime_identity_candidate_must_remain_unpromoted",
            "14K.3A-3o.4d rejects premature runner promotion");

        Check(WhisperXRuntimeIdentityCandidateValidator.Validate(input, candidate, null).ReasonCode
              == "runtime_attestation_missing",
            "14K.3A-3o.4d fails closed without model/worker attestation");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
