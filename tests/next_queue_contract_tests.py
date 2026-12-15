#!/usr/bin/env python3
"""Source contract only: runtime UI and disk failure still require Windows smoke."""
from pathlib import Path
root = Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop"
def read(p): return (root / p).read_text(encoding="utf-8")
q=read("MainWindow.RemoteQueue.cs")
n=read("MainWindow.NextLyrics.cs")
m=read("MainWindow.xaml.cs")
p=read("MainWindow.Requests.cs")
f=read("MainWindow.MediaFailover.cs")
x=read("MainWindow.xaml")
r=read("MainWindow.Remote.cs")
web=read("Services/RemoteControlServer.cs")
def require(cond, reason):
    if not cond: raise AssertionError(reason)
require("EnqueueNextOnline(videoId" in m and "EnqueueNextOnline(videoId, request.Name)" in p, "desktop entries must share the queue")
require("if (!HasPreparedNext && _queue.Count == 0)" in q, "offline head cannot be overwritten")
require("if (HasPreparedNext && (NextSelectionBusy || _nextOfflineVideo is not null))" in n, "active or offline head cannot be replaced")
require("_queue.Insert(0, (previousId, previousLabel))" in n, "explicit replacement must retain prior head")
require("current.NextQueue =" in m and "current.NextRecovery =" in m and "current.NextOfflinePath =" in m, "queue state must persist")
require("RestoreEntries(preferences.NextQueue" in m and "RestoreEntries(preferences.NextRecovery" in m, "restore both lists")
require("RememberQueueItem" in f and "PromoteQueue();" in f, "confirmed play must be recoverable")
require("if (savedOfflineNext) RemoveRequest(request);" in p, "offline request retained on save failure")
require("if (queued.Ok) RemoveRequest(request);" in p, "queued request retained on save failure")
require("NextQueueButton" in x and "OpenNextQueue_Click" in q, "desktop split control")
for command in ("qrecover","qmove","qfirst"):
    require('case "'+command+'"' in r and "'"+command+"'" in web, "remote parity "+command)
require("act('qremove',m.id)" in web, "remote removal uses identity instead of stale index")
require("if (_queue.Count == 0 || HasPreparedNext) return;" in q, "promotion protects prepared head")
print("next_queue_contract_tests: PASS (source contracts; not a runtime acceptance test)")
