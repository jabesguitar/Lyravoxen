#!/usr/bin/env python3
"""Source-contract tests for incremental WPF request-card reconciliation."""
from pathlib import Path
import re
root = Path(__file__).resolve().parents[1]
source = (root / "src/Lyravoxen.Desktop/MainWindow.Requests.cs").read_text(encoding="utf-8")
workflow_path = root / ".github/workflows/windows-build.yml"
workflow = workflow_path.read_text(encoding="utf-8")

def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)

require("Dictionary<string, System.Windows.Controls.Border> _requestCardCache" in source,
        "request cards must be cached by stable request ID")
require("Dictionary<string, string> _requestCardFingerprints" in source,
        "each cached card must have a content fingerprint")
require("private string ComputeRequestCardFingerprint(SongRequest request)" in source,
        "per-request fingerprint function is missing")
require("WorkspaceTrack = workspace.Track" in source and
        "WorkspaceArtist = workspace.Artist" in source,
        "workspace fields must use unique names in the serialized card fingerprint")
require("private System.Windows.Controls.Border BuildRequestCard(SongRequest request)" in source,
        "card construction must be isolated from reconciliation")
require("_requestCardCache.TryGetValue(request.Id, out var card)" in source,
        "refresh must reuse the existing card when its ID is already cached")
require("string.Equals(previousFingerprint, cardFingerprint, StringComparison.Ordinal)" in source,
        "unchanged cards must not be rebuilt")
require("_requestCardCache[request.Id] = card;" in source and
        "_requestCardFingerprints[request.Id] = cardFingerprint;" in source,
        "new or changed cards must refresh both cache entries")
require("_requestLyricsWorkspaces.Remove(staleId);" in source,
        "removed requests must release their workspace state")
require("_requestCardCache.Clear();" in source and
        "_requestCardFingerprints.Clear();" in source,
        "closing the requests window must release cached WPF controls")
require("if (_requests.Count == 0)" in source and
        "_requestLyricsWorkspaces.Clear();" in source,
        "empty state must release every stale card and workspace")
require("if (string.Equals(renderFingerprint, _requestsLastRenderFingerprint, StringComparison.Ordinal))" in source,
        "identical global refresh must remain a no-op")
for member in ("workspace.Track", "workspace.Artist", "workspace.ManualText",
               "workspace.IsExpanded", "workspace.IsSearching", "workspace.Stanzas",
               "workspace.StanzaStarts", "workspace.Candidates"):
    require(member in source, f"per-card fingerprint omits visible workspace state: {member}")
require("python tests/requests_card_reuse_tests.py" in workflow,
        "the source-contract test must run in CI")
require("PreparationState = RequestPreparationStateLabel(request)" in source and
        "PreparationState = RequestPreparationStateLabel(r)" in source,
        "preparation status must invalidate both per-card and global render caches")
require("LyricsState = RequestLyricsLine(request, queueIfMissing: false)" in source and
        "LyricsState = RequestLyricsLine(r, queueIfMissing: false)" in source,
        "lyric status must invalidate both render caches")
require("RequestText(RequestPreparationStateLabel(request)" in source,
        "each request card must display its own preparation state")
print("requests_card_reuse_tests: PASS — per-ID cache, content fingerprints, stale cleanup and CI wiring verified.")
