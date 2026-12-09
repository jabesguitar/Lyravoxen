using Lyravoxen.Services;

public static class MusicReferenceProvenanceTests
{
    public static void Run()
    {
        var now = DateTimeOffset.Parse("2026-12-09T12:00:00Z");
        var valid = new MusicReferenceProvenance("work-1", "edition-2", "Canção", "Artista",
            "pt-BR", "https://example.org/lyrics", ReferenceSourceKind.Publisher,
            "CC-BY-4.0", RightsStatus.VerifiedOpenLicense, "license-page#terms", "Publisher",
            now.AddMinutes(-5), null, new string('a', 64), "arrangement-v2", "https://example.org/vocal");
        var accepted = MusicReferenceProvenanceValidator.Validate(valid, now);
        if (!accepted.IsUsableForAutomaticAlignment) throw new Exception("Proveniência licenciada deveria ser aceita: " + string.Join(",", accepted.Errors));
        if (MusicReferenceProvenanceValidator.Validate(null, now).IsUsableForAutomaticAlignment)
            throw new Exception("Referência ausente não pode ser aceita.");
        var unknown = valid with { RightsStatus = RightsStatus.Unknown };
        if (MusicReferenceProvenanceValidator.Validate(unknown, now).IsUsableForAutomaticAlignment)
            throw new Exception("Direitos desconhecidos devem bloquear alinhamento automático.");
        var expired = valid with { RightsStatus = RightsStatus.ExplicitPermission, PermissionExpiresAtUtc = now.AddSeconds(-1) };
        if (MusicReferenceProvenanceValidator.Validate(expired, now).IsUsableForAutomaticAlignment)
            throw new Exception("Permissão expirada deve ser rejeitada.");
        var unsafeSource = valid with { SourceUri = "http://example.org/lyrics" };
        if (MusicReferenceProvenanceValidator.Validate(unsafeSource, now).IsUsableForAutomaticAlignment)
            throw new Exception("Origem sem HTTPS deve ser rejeitada.");
        var missingHash = valid with { ContentSha256 = "" };
        if (MusicReferenceProvenanceValidator.Validate(missingHash, now).IsUsableForAutomaticAlignment)
            throw new Exception("Hash ausente deve ser rejeitado.");
        Console.WriteLine("OK: proveniência, direitos, expiração, origem segura e integridade da referência");
    }
}
