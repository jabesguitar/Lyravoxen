#!/usr/bin/env python3
"""Fail-closed contract for the AI sync UI until production trust is provisioned.

This is a source-boundary guard, not proof of acoustic synchronization. When a legitimate
host trust-provisioning flow is implemented, replace this guard with explicit integration
tests for the trusted composition and mapper path.
"""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
WORKSPACE = ROOT / "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs"
PREPARATION = ROOT / "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs"

def require(condition: bool, message: str) -> None:
    if not condition:
        raise SystemExit("FAIL: " + message)
    print("PASS: " + message)

workspace = WORKSPACE.read_text(encoding="utf-8")
preparation = PREPARATION.read_text(encoding="utf-8")
ui_sources = workspace + "\n" + preparation

# The current UI may emit unsigned diagnostic candidates, but must not invoke the
# trusted mapper or construct/provision production trust as a side effect.
require(
    re.search(r"VocalToInstrumentalAnchorMapper\s*\.\s*Map(?:WithArtifact)?\s*\(", ui_sources) is None,
    "14C.4.5 UI does not invoke the vocal-to-instrumental mapper directly",
)
require(
    "MVocalToolkitTrustedHostComposition.TryCreate" not in ui_sources,
    "14C.4.5 UI does not silently create a trusted host composition",
)
require(
    "new SignedAcousticAnchorPairEvidenceTrustProvider" not in ui_sources,
    "14C.4.5 UI does not construct an acoustic trust provider without host provisioning",
)

# The user-visible diagnostic must explicitly identify the artifact as unsigned and
# state that the live timeline/cues/projection remain untouched.
require(
    "UNSIGNED; sem assinatura independente" in workspace
    and "não elegível para VocalToInstrumentalAnchorMapper" in workspace,
    "14C.4.5 unsigned candidates remain ineligible for automatic mapping",
)
require(
    "A timeline, as cues ativas e a projeção permaneceram intactas." in workspace,
    "14C.4.5 UI explicitly preserves live timeline, cues and projection",
)

# Preparation copies must not turn provisional cues into implicitly approved cues.
coordinator = (ROOT / "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs").read_text(encoding="utf-8")
cache = (ROOT / "src/Lyravoxen.Desktop/Services/PreparationResultCache.cs").read_text(encoding="utf-8")
draft = (ROOT / "src/Lyravoxen.Desktop/Models/LyricsEditorDraft.cs").read_text(encoding="utf-8")
require("LyricsPreviewService.FromSavedVideo(video) with" in coordinator and
        ".Select(LyricsEditorDraft.CreatePreparationSnapshot)" in coordinator and
        "Cues = (source.Cues ?? new List<LyricCue>()).Select(CloneCue).ToList()" in draft and
        "CloneCue(LyricCue cue) => Lyravoxen.Services.LyricsPreviewService.CopyCue(cue)" in draft and
        "Sections = (source.Sections ?? new List<LyricsSectionBlock>()).Select(CloneSection).ToList()" in draft and
        "ExecutionOrder = (source.ExecutionOrder ?? new List<LyricsExecutionOccurrence>()).Select(CloneOccurrence).ToList()" in draft and
        "TimelineAdjustments = (source.TimelineAdjustments ?? new List<LyricsTimelineAdjustment>()).Select(CloneAdjustment).ToList()" in draft,
        "R5 preparation reuses canonical metadata-preserving copies through the full isolated snapshot")
require("SourceVideoId = result.SourceVideoId" in cache and
        "SourceVideoId = entry.SourceVideoId" in cache and
        "Select(LyricsPreviewService.CopyCue)" in cache,
        "R5 cache never substitutes the target identity or drops cue review metadata")
# The UI must supply the physical file identities required by ValidateBoundSession;
# provenance hashes of derived feature sequences are not interchangeable with file hashes.
require(
    re.search(r"new AiSyncIncrementalSessionContract\.SourceBinding\([\s\S]*?"
              r"vocalProvenance, playbackProvenance\)\s*\{\s*"
              r"VocalAudioSha256\s*=\s*vocalHashBefore,\s*"
              r"PlaybackAudioSha256\s*=\s*playbackHashBefore\s*\}", workspace) is not None,
    "UI binds both independently measured physical SHA-256 identities to the diagnostic session",
)
require("vocalHashBefore, vocalHashAfter" in workspace and
        "playbackHashBefore, playbackHashAfter" in workspace,
        "UI rejects files changed during feature extraction before creating the session")
require("string.Equals(vocalHashBefore, playbackHashBefore, StringComparison.OrdinalIgnoreCase)" in workspace and
        workspace.index("string.Equals(vocalHashBefore, playbackHashBefore, StringComparison.OrdinalIgnoreCase)") <
        workspace.index("LocalAudioFingerprintService.ExtractTemporalChromaFrames(vocalPath"),
        "UI rejects identical physical audio before extraction")
require("AcousticAnchorCandidateProducer.ValidateWavPcm(vocalPath, token)" in workspace and
        "AcousticAnchorCandidateProducer.ValidateWavPcm(playbackPath, token)" in workspace,
        "UI reuses structural PCM validation for both independent inputs")
comparison = workspace.split("turboAlignPlayback.Click += async", 1)[1].split("\n            };", 1)[0]
revision_check = "string.Equals(ComputeLyricsSha256(mvtLyrics.Text.Trim()), lyricRevisionId, StringComparison.OrdinalIgnoreCase)"
before_alignment = comparison.split("var result = await orchestrator.AlignAsync(", 1)[0]
after_alignment = comparison.split("var result = await orchestrator.AlignAsync(", 1)[1]
before_rehearsal = after_alignment.split("// Local rehearsal only:", 1)[0]
require("var lyricRevisionId = currentLyricsHash;" in before_alignment and
        revision_check in before_alignment.split("var lyricRevisionId = currentLyricsHash;", 1)[1] and
        revision_check in before_rehearsal,
        "UI checks the captured lyric revision after extraction and before presenting diagnostic")
rehearsal = comparison.split("rehearseAction = async () =>", 1)[1]
require(revision_check in rehearsal.split("var hash = await ComputeAudioSha256Async", 1)[0] and
        revision_check in rehearsal.split("var hash = await ComputeAudioSha256Async", 1)[1].split("ShowLocalPlaybackRehearsal(", 1)[0],
        "local rehearsal checks lyric revision before and after async file verification")
# Shared CTC operation ownership: no handler can replace an active cancellation source.
for control in ("turboChooseStem", "turboPrepare", "turboAlign", "turboChoosePlayback", "turboAlignPlayback"):
    handler = workspace.split(control + ".Click += async", 1)[1].split("\n            };", 1)[0]
    require("if (turboOperationBusy) return;" in handler and "TryBeginTurboOperation(" in handler
            and "finally { EndTurboOperation(); }" in handler,
            control + " participates in the exclusive CTC operation guard")
require("AlignReferenceAsync(turboJobAudioPath, capturedLyrics," in workspace and
        "A letra mudou durante o CTC; a prévia obsoleta não será exibida." in workspace,
        "CTC uses a captured lyric revision and rejects stale preview")
require("mvtLyrics.TextChanged +=" in workspace and "Prévia anterior obsoleta" in workspace,
        "editing the lyrics invalidates the CTC preview")
require("turboPreview.Text = string.Join(Environment.NewLine, lines);\n                    RenderPairedShadowComparison();" in workspace,
        "paired CTC diagnostic is rendered after the main preview, not overwritten")
require('turboPreview.Text = "Prévia anterior obsoleta;' in workspace,
        "obsolete CTC text is removed visibly")
require("ShowLocalPlaybackRehearsal(playbackPath, capturedLines, expectedLines)" in workspace and
        "var displayTime = seconds + 1.0;" in workspace and
        "PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(candidateMap, out var transfer, token)" in workspace and
        "transfer!(sectionId, occurrenceId," in workspace,
        "local rehearsal uses actual media clock, one-second lead and occurrence-bounded diagnostic mapping")
require("ClearRehearsal();" in workspace and "var hash = await ComputeAudioSha256Async(playbackPath, reviewToken);" in workspace,
        "local rehearsal invalidates stale inputs and rechecks playback identity")
print("OK: AI sync UI trust boundary remains fail-closed pending external host trust.")
