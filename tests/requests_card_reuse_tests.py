#!/usr/bin/env python3
"""Source-contract tests for incremental WPF request-card reconciliation."""
from pathlib import Path
import re
root = Path(__file__).resolve().parents[1]
source = (root / "src/Lyravoxen.Desktop/MainWindow.Requests.cs").read_text(encoding="utf-8")
remote_queue = (root / "src/Lyravoxen.Desktop/MainWindow.RemoteQueue.cs").read_text(encoding="utf-8")
store = (root / "src/Lyravoxen.Desktop/Services/SongRequestStore.cs").read_text(encoding="utf-8")
main_window = (root / "src/Lyravoxen.Desktop/MainWindow.xaml.cs").read_text(encoding="utf-8")
help_source = (root / "src/Lyravoxen.Desktop/MainWindow.Help.cs").read_text(encoding="utf-8")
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
require(source.count("if (!RemoveRequest(request))") == 2,
        "online and offline preparation must retain the request when removal is not persisted")
require("TryRemoveAndSave(_requests, request.Id, SongRequestStore.Save)" in source,
        "discarding a request must persist before treating it as removed")
require("TryPersistOfflineAssociations" in source and
        "if (!SaveLibrary())" in source and
        "Save(_requests)" in source,
        "offline import must persist both library and request association with rollback")
require("if (!RemoveRequest(request))" in remote_queue and
        "_queue.RemoveAt(_queue.Count - 1);" in remote_queue,
        "remote request transfer must undo queue insertion if request removal is not persisted")
require("TryPersistOfflineAssociations" in store and
        "requests.AddRange(previousRequests);" in store and
        "ApplyOfflineAssociation(update.Request, update.Association);" in store,
        "store helpers must roll back request removals and offline associations on persistence failure")
cleanup = main_window[main_window.index("private void CleanupExpiredOfflineCopies()"):
                     main_window.index("private bool SaveLibrary()", main_window.index("private void CleanupExpiredOfflineCopies()"))]
require(cleanup.index("_offlineCleanupJournal.TryRemember(expiredPaths)") <
        cleanup.index("video.LocalPath = null;") <
        cleanup.index("!SaveLibrary()") <
        cleanup.index("TryPersistOfflineAssociations") <
        cleanup.index("_offlineCleanupJournal.ProcessPending"),
        "cleanup paths must be journaled before mutations and deletion must follow both durable snapshots")
request_save_failure = cleanup.index("!SongRequestStore.TryPersistOfflineAssociations")
require(cleanup.index("return;", request_save_failure) <
        cleanup.index("_offlineCleanupJournal.ProcessPending"),
        "request-save failure must leave journaled files untouched until a later retry")
require("!SongRequestStore.TryPersistOfflineAssociations" in cleanup and
        "_offlineCleanupJournal.TryRemember(expiredPaths)" in cleanup and
        "caminhos foram preservados para nova tentativa" in cleanup,
        "partial persistence or deletion failure must retain durable retry paths")
cleanup_journal = (root / "src/Lyravoxen.Desktop/Services/OfflineCleanupJournal.cs").read_text(encoding="utf-8")
require("class OfflineCleanupJournal" in cleanup_journal and
        "ProcessPending" in cleanup_journal and
        "TryRemember" in cleanup_journal,
        "offline cleanup journal implementation is missing")
require(cleanup.index("if (!_librarySnapshotAvailableForCleanup || !SongRequestStore.SnapshotAvailable)") <
        cleanup.index("_offlineCleanupJournal.TryRemember(expiredPaths)"),
        "cleanup must fail closed when either persisted reference snapshot could not be loaded")
require("TryLoadFromPath" in store and "SnapshotAvailable = loaded;" in store,
        "request load failures must be distinguishable from a valid empty queue")
require("_offlineCleanupTimer.Tick += (_, _) => CleanupExpiredOfflineCopies();" in main_window and
        "CleanupExpiredOfflineCopies();" in main_window,
        "persisted cleanup paths must be retried during normal/startup cleanup")
require("ela continuará na lista de Pedidos" in help_source and
        "o áudio é preservado e o pedido continua na fila" in help_source,
        "Help must explain queue retention and offline-import partial failure")
print("requests_card_reuse_tests: PASS — request persistence, retry, cleanup ordering, card reuse and CI wiring verified.")
