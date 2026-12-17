"""V74 four bounded lots; actual recording hashes, known V70 acoustic receipts.
No new human annotations, playback or projection."""
import json,pathlib,sys,time,subprocess,copy
import imageio_ffmpeg
from v74_fastsync_cache import sha,load_verified_receipt,events,Gate
root=pathlib.Path(sys.argv[1]);ev=pathlib.Path(sys.argv[2]);lane=sys.argv[3]
blob=(ev/"v70-harpa.json").read_bytes();digest=sha(blob)
v56=json.loads((ev/"v56-real-acceptance.json").read_text())
def get(k):
    inputs=[]
    for tag in ("v","b"):
        p=root/(k+"-"+tag+".mp3");data=p.read_bytes()
        assert sha(data)==v56["hashes"][k+"-"+tag]
        pcm=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar","22050","-t","300","-f","f32le","-"])
        inputs.extend([data,len(pcm)/4/22050])
    a,ad,b,bd=inputs
    return a,b,ad,bd
if lane!="guards":
    a,b,ad,bd=get(lane);t=time.perf_counter()
    rec=load_verified_receipt(blob,digest,a,b,ad,bd);receipt_seconds=time.perf_counter()-t
    gate=Gate("current",rec["targetSha256"],digest)
    first=None;out=[]
    for e in events(rec,"current"):
        assert gate.accept(e)
        if first is None and e.get("row",{}).get("start") is not None:first=time.perf_counter()-t
        out.append(e)
    assert not gate.accept(out[-1])
    final=out[-1];expected={"1":15,"3":21,"36":19}[lane]
    assert final["proposed"]==expected and first is not None and final["progress"]==1 and not final["automaticProjection"]
    report=dict(lane=lane,proposed=expected,total=final["total"],firstCandidateSeconds=first,totalSeconds=time.perf_counter()-t,receiptSeconds=receipt_seconds,reviewPrefix=final["contiguousReviewPrefix"],identityHashesVerified=True,automaticProjection=False)
else:
    a,b,ad,bd=get("3");rec=load_verified_receipt(blob,digest,a,b,ad,bd);checks=[]
    def reject(fn):
        try:fn()
        except (ValueError,KeyError,TypeError):return True
        return False
    checks.append(reject(lambda:load_verified_receipt(blob,"0"*64,a,b,ad,bd)))
    checks.append(reject(lambda:load_verified_receipt(blob,digest,a,b+b"x",ad,bd)))
    checks.append(reject(lambda:load_verified_receipt(blob,digest,a+b"x",b,ad,bd)))
    checks.append(reject(lambda:load_verified_receipt(blob,digest,a,b,ad,1)))
    old=list(events(rec,"previous"));current=list(events(rec,"current"))
    gate=Gate("current",rec["targetSha256"],digest)
    checks.append(not gate.accept(old[0]))
    checks.append(not gate.accept(current[1]))
    checks.append(gate.accept(current[0]))
    checks.append(not gate.accept(current[0]))
    bad=dict(current[1],automaticProjection=True);checks.append(not gate.accept(bad))
    checks.append(all(gate.accept(q) for q in current[1:]))
    checks.append(not gate.accept(current[-1]))
    checks.append(all(q["automaticProjection"] is False for q in current))
    assert all(checks)
    report=dict(lane=lane,passed=sum(checks),total=len(checks),automaticProjection=False)
pathlib.Path("v74-"+lane+".json").write_text(json.dumps(report,allow_nan=False))
print("V74_CACHE",json.dumps(report),flush=True)
