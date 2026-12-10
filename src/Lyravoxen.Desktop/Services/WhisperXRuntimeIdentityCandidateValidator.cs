namespace Lyravoxen.Services;

/// <summary>
/// Cross-checks a deterministic runtime identity candidate against the already verified
/// local model/worker attestation. This remains a candidate gate, never runner authorization.
/// </summary>
public static class WhisperXRuntimeIdentityCandidateValidator
{
    public sealed record Validation(bool IsValid, string ReasonCode);

    public static Validation Validate(
        WhisperXRuntimeIdentityInput? input,
        WhisperXRuntimeIdentityCandidate? candidate,
        WhisperXRuntimeAttestation? attestation)
    {
        if (input is null) return Invalid("runtime_identity_input_missing");
        if (candidate is null) return Invalid("runtime_identity_candidate_missing");
        if (attestation is null) return Invalid("runtime_attestation_missing");
        if (!candidate.CandidateOnly || candidate.EligibleForRunner)
            return Invalid("runtime_identity_candidate_must_remain_unpromoted");

        if (!WhisperXRuntimeIdentityCandidateFactory.TryCreate(input, out var expected, out var reason))
            return Invalid(reason);
        if (!string.Equals(expected.RuntimeId, candidate.RuntimeId, StringComparison.Ordinal) ||
            !string.Equals(expected.FingerprintSha256, candidate.FingerprintSha256, StringComparison.OrdinalIgnoreCase))
            return Invalid("runtime_identity_candidate_fingerprint_mismatch");

        if (!string.Equals(input.ModelId, attestation.AlignmentModel, StringComparison.Ordinal))
            return Invalid("runtime_attested_model_identity_mismatch");
        if (!string.Equals(input.ModelSha256, attestation.ModelDirectorySha256, StringComparison.OrdinalIgnoreCase))
            return Invalid("runtime_attested_model_hash_mismatch");
        if (!string.Equals(input.WorkerScriptSha256, attestation.WorkerScriptSha256, StringComparison.OrdinalIgnoreCase))
            return Invalid("runtime_attested_worker_hash_mismatch");

        return new Validation(true, "runtime_identity_candidate_attestation_consistent_not_promoted");
    }

    private static Validation Invalid(string reason) => new(false, reason);
}
