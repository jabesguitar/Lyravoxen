"""PBM hard gate: presence and byte identity of recovered visual modules."""
import hashlib,json,pathlib,sys
src,worker,origin=map(pathlib.Path,sys.argv[1:])
old=origin/"tools/jabesengine/candidates"
def same(a,b):
    if not a.is_file() or not b.is_file() or a.read_bytes()!=b.read_bytes():raise SystemExit("missing or changed recovered module: "+str(a))
    return hashlib.sha256(a.read_bytes()).hexdigest()
result={}
for name in ("video_caption_evidence.py","v248_visual_supervisor.py","v249_fast_visual.py","v250_visual_worker.py"):
    result[name]=same(worker/name,old/name)
for name,path in (("VisualSupervisorProcess.cs",src/"Services/VisualSupervisorProcess.cs"),("MainWindow.VisualSupervisor.cs",src/"MainWindow.VisualSupervisor.cs")):
    result[name]=same(path,old/name)
for name in ("v264_cooperative_review.py","v279_dense_clock.py","v283_dense_worker.py"):
    assert (worker/name).is_file(),name
assert "VisualSupervisorReview" in (src/"MainWindow.xaml").read_text(encoding="utf-8-sig")
assert "PreparedAcousticReview" in (src/"MainWindow.xaml").read_text(encoding="utf-8-sig")
cs=(src/"Services/GospelDiscoveryProcess.cs").read_text(encoding="utf-8-sig")
for marker in ("CatalogueId","TargetDuration","agent_coordination","internal static async Task<string> Bounded"):
    assert marker in cs,marker
assert "agent_coordination" in (worker/"v247_unified_discovery.py").read_text(encoding="utf-8-sig")
print("PBM_INVENTORY "+json.dumps({"recovered":result,"previous_modules_present":True,"projection_authority":False}))
