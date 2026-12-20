"""Transfer an existing real-audio ASR candidate (V104) by two acoustic methods.
The reference onset 42.46 s is NOT independently annotated; never promote a cue.
Same-recording shifted control has known shift; actual pair has no target truth.
No YouTube extraction; no changes to application/player."""
import hashlib,json,sys,subprocess,time
from pathlib import Path
import numpy as np
import imageio_ffmpeg
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher
from v203_tonal_clock_alignment import compare
SR=22050;ANCHORS=[42.46,46.02];root=Path(sys.argv[1])
def read(name,sha):
    p=root/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=sha:raise ValueError("source integrity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-t","65","-ac","1","-ar",str(SR),"-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if not 60*SR<=len(x)<=65*SR or not np.isfinite(x).all():raise ValueError("PCM bounds")
    return x
ref=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7")
target=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a")
p=prepare(ref,SR)
def waveform(y):
    m=VerifiedBackingMatcher(prepare(y,SR))
    # Fixed one-second grid, not tuned to target predictions. Every match
    # still requires the original disjoint discovery/verification gates.
    hits=[h for sec in range(34,51) if (h:=m.match(p,float(sec))) is not None]
    out=[];support=[]
    for t in ANCHORS:
        direct=[h for h in hits if h["referenceStart"]<=t<=h["referenceEnd"]]
        # A nearby disjoint block must independently support the same local
        # offset; overlapping windows do not supply the second verification.
        valid=[]
        for a in direct:
            da=a["playbackStart"]-a["referenceStart"]
            for b in hits:
                if b is a or not (a["referenceEnd"]<=b["referenceStart"] or b["referenceEnd"]<=a["referenceStart"]):continue
                if min(abs(t-b["referenceStart"]),abs(t-b["referenceEnd"]))>8:continue
                db=b["playbackStart"]-b["referenceStart"]
                if abs(da-db)<=.10:valid.append((da,a,b))
        if not valid:out.append(None);support.append(None);continue
        offsets=[v[0] for v in valid]
        if max(offsets)-min(offsets)>.10:out.append(None);support.append(None);continue
        best=max(valid,key=lambda z:min(z[1]["heldout"],z[2]["heldout"]))
        out.append(t+float(np.median(offsets)))
        support.append(dict(direct=best[1],disjoint=best[2]))
    return dict(accepted=all(x is not None for x in out),hits=hits,proposals=out,support=support)
rows=[]
def evaluate(label,y,truth=None):
    t=time.perf_counter()
    w=waveform(y);c=compare(ref,y,ANCHORS)
    agree=w["accepted"] and c["status"]=="candidate" and max(abs(a-b) for a,b in zip(w["proposals"],c["proposals"]))<=.25
    proposed=w["proposals"] if agree else []
    row=dict(case=label,waveform=w,tonal=c,agreement=bool(agree),proposal=proposed,seconds=time.perf_counter()-t,independent_target_truth=False,projection_authority=False)
    if truth is not None:row["known_shift_error_ms"]=[abs(a-b)*1000 for a,b in zip(proposed,truth)] if proposed else None
    rows.append(row)
    Path("evidence/v263-transfer.json").write_text(json.dumps(dict(reference_receipt="V104 run 50195727651 residual exact ASR consensus line 4",reference_times=ANCHORS,reference_independent=False,rows=rows),indent=2,allow_nan=False))
    print("V263_CASE "+json.dumps(row,allow_nan=False),flush=True)
evaluate("same_recording_known_shift",np.r_[np.zeros(SR,dtype=np.float32),ref], [v+1 for v in ANCHORS])
evaluate("actual_mec_instrumental",target)
evaluate("reversed_instrumental_negative",target[::-1].copy())
if rows[-1]["proposal"]:raise SystemExit("negative proposed")
print("V263_COMPLETE",flush=True)
