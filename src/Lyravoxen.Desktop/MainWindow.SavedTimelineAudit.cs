using System.IO;
using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    // Called only after the existing exact profile identity/duration/revision gate.
    // Local diagnostic candidate, never a replacement of the library or playback.
    private bool AuditSavedTimelineAgainstValidatedProfile(LibraryVideo video, SyncProfile profile,
        double durationSeconds)
    {
        if (!ReferenceEquals(_currentVideo, video) || CurrentRecordingLyricsHeld ||
            _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive || _manualProjectionMode ||
            _cues.Count == 0 || video.Cues.Count != _cues.Count)
            return false;
        var snapshot = RecordingLyricsHoldStore.Fingerprint(video);
        // Ensure the live cues still represent the saved record, not a temporary draft.
        for (var i = 0; i < _cues.Count; i++)
            if (_cues[i].Seconds != video.Cues[i].Seconds ||
                !string.Equals(_cues[i].Text, video.Cues[i].Text, StringComparison.Ordinal))
                return false;
        var plan = SavedTimelineSelectiveRepair.Plan(video.Cues,
            profile.Words.OrderBy(word => word.StartSeconds).ToArray(), durationSeconds);
        var message = !plan.IsComparable
            ? "IA: não foi possível comparar integralmente a letra salva com a referência exata; cadastro preservado."
            : plan.Changes.Count > 0
                ? $"IA: {plan.PreservedCount} frases preservadas; {plan.Changes.Count} propostas de correção; {plan.UncertainCount} incertas. Cadastro original preservado."
                : plan.UncertainCount > 0
                    ? "IA: alguns tempos salvos exigem conferência; nenhum tempo foi alterado."
                    : "IA: tempos salvos conferem com o perfil exato; nenhuma alteração.";
        if (plan.IsComparable && plan.Changes.Count > 0)
        {
            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "SyncRepairCandidates");
            var path = Path.Combine(directory, snapshot + "-" + Guid.NewGuid().ToString("N") + ".json");
            var temporary = path + ".tmp";
            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(temporary, JsonSerializer.Serialize(new
                {
                    SchemaVersion = 1, video.VideoId, profile.ProfileId, profile.LyricsRevision,
                    OriginalFingerprint = snapshot, CreatedUtc = DateTimeOffset.UtcNow,
                    CanApplyAutomatically = false, plan.ReasonCode, plan.PreservedCount,
                    plan.UncertainCount, plan.Changes, plan.Candidate
                }));
                File.Move(temporary, path);
            }
            catch (Exception ex)
            {
                AppLog.Error("Não foi possível preservar proposta seletiva de sincronização.", ex);
                message = "IA: divergências detectadas, mas a proposta não pôde ser gravada. Cadastro preservado.";
            }
            finally { try { if (File.Exists(temporary)) File.Delete(temporary); } catch { } }
        }
        AppLog.Info("[IA auditoria de tempos] " + plan.ReasonCode + "; preservadas=" +
            plan.PreservedCount + "; correções candidatas=" + plan.Changes.Count + "; incertas=" + plan.UncertainCount);
        PublishAiPreparationMessage(message);
        LinkLyricsStatusText.Text = UrlLyricsHintText.Text = message;
        // Only matching, non-provisional saved cues may enrich word projection.
        return plan.IsComparable && !plan.RequiresReview;
    }
}
