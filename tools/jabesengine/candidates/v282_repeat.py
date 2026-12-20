"""V282: selective repeated-block transfer, numeric research receipts only."""
import hashlib,json,time
from pathlib import Path
import numpy as np
from scipy.signal import resample_poly
from v279_compare import read
from v279_dense_clock import path_map,proposals,FR
from v203_tonal_clock_alignment import extract
from v280_gap import frozen_screen
import v278
from shared_backing_matcher import prepare

FROZEN_SHA="aed03067e67b5c0ce3f1df19ce5a8993156ce05f422dd6bb62f2ba35b11102fc"
ELIGIBLE={1,2,3,4,5,6,7,8,12,13,14,15,16,17,18,25,26,27,28,29,30,31,32,36,37,38,39,40,41,42}
ROOT=Path(__file__).parent
def flux(z):return np.maximum(0,np.diff(z,axis=1,prepend=z[:,:1]))
def align(a,b):
    return [path_map(a,b),path_map(a,b,onsets=(flux(a),flux(b)))]
def cut(c,s,e):
    a=int(round(s*FR));b=int(round(e*FR))
    if b-a<100 or a<0 or b>=c.shape[1]:raise ValueError("block bounds")
    return c[:,a:b+1],a/FR
def block(c,source_range,target_range,template,words):
    a,off=cut(c,*source_range);b,toff=cut(c,*target_range)
    maps=align(a,b)
    out={};detail={}
    for src,dst in template:
        if v278.clean(words[src-1])!=v278.clean(words[dst-1]):raise ValueError("not same lyric")
        x=donors[src];row=dict(line=dst,start=x["start"]-off,end=x["end"]-off)
        hits=[proposals(m,[row]) for m in maps]
        if not all(hits):detail[dst]="repeat_block_abstained";continue
        u,v=[h[0] for h in hits]
        delta=max(abs(u[k]-v[k]) for k in ("target_start","target_end"))
        if delta>.10:detail[dst]="repeat_path_disagreement";continue
        out[dst]=dict(line=dst,start=v["target_start"]+toff,end=v["target_end"]+toff,repeat_source=src,repeat_agreement=delta)
    return out,detail
def verify(row,maps,pair,locked):
    s,e=row["start"],row["end"]
    # Preserve existing V279 thresholds for a new dense candidate.
    hits=[proposals(m,[row],locked) for m in maps]
    chosen=[next((v for v in h if v["line"]==row["line"]),None) for h in hits]
    wave=v278.acoustic_transfer(s,e,pair)
    if not wave:return None,"waveform_holdout_abstained"
    if any(x is None for x in chosen):return None,"dense_support_abstained"
    a,b=chosen
    disagreement=max(abs(a[k]-b[k]) for k in ("target_start","target_end"))
    cross=max(abs(wave[0]-b["target_start"]),abs(wave[1]-b["target_end"]))
    if disagreement>.10 or cross>.25:return None,"cross_evidence_disagreement"
    return dict(b,tier="repeated_block_waveform_review",repeat_source=row.get("repeat_source"),source_start=s,source_end=e,agreement_seconds=cross), "review_only"
def main():
    global donors
    t=time.perf_counter()
    data=Path("frozen/v280.json").read_bytes()
    if hashlib.sha256(data).hexdigest()!=FROZEN_SHA:raise ValueError("frozen receipt hash")
    frozen=json.loads(data)
    cold=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    assert frozen["source_sha256"]==cold["source"] and frozen["total"]==39
    locked=[dict(line=r["line"],target_start=r["start"],target_end=r["end"],projection_authority=False) for r in frozen["occurrence_predictions"] if r["start"] is not None]
    assert len(locked)==39
    old={r["line"]:dict(r) for r in locked}
    donors={x["line"]:x for x in frozen_screen()}
    donors.update({x["line"]:x for x in cold["candidates"]})
    words=v278.inventory()
    assert len(words)==48
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),cold["source"])]
    c,d=extract(x)[0],extract(y)[0]
    # Reuse V278 waveform verification with the V279 qualified SoundFile decoder.
    def decode(p):
        key="choral" if Path(p).stem=="choral" else "instrumental"
        pcm=x if key=="choral" else y
        return prepare(pcm,22050),resample_poly(pcm,320,441).astype(np.float32)
    v278.decode=decode
    pair=v278.pair(Path("media"))
    anchor=donors[4]
    a=[(anchor["start"],anchor["target_start"])]
    maps=[path_map(c,d,a),path_map(c,d,a,(flux(c),flux(d)))]
    # Blocks delimited by observed corresponding occurrences, not inferred line durations.
    first=(donors[9]["start"],donors[12]["start"])
    second=(donors[33]["start"],donors[36]["start"])
    tail_a=(donors[18]["end"],donors[25]["start"])
    tail_b=(donors[43]["start"],donors[48]["end"])
    hypotheses={};diag={}
    for sr,tr,template in [(second,first,[(34,10)]),(first,second,[(11,35)]),(tail_b,tail_a,[(i+24,i) for i in range(19,25)])]:
        try:
            h,dg=block(c,sr,tr,template,words);hypotheses.update(h);diag.update(dg)
        except ValueError as e:
            for _,i in template:diag[i]="block_rejected:"+str(e)
    hypotheses[11]=dict(donors[11])
    for i,row in sorted(hypotheses.items()):
        if i in old:raise ValueError("locked occurrence")
        p,reason=verify(row,maps,pair,locked);diag[i]=reason
        if p is not None:locked.append(p)
    assert all(r in locked for r in old.values())
    assert all(not r.get("projection_authority",False) for r in locked)
    assert len({r["line"] for r in locked})==len(locked)
    # Wrong association: reverse and silence must never produce a dense review candidate.
    for name,bad in [("reverse",d[:,::-1]),("silence",np.zeros_like(d))]:
        m=path_map(c,bad)
        assert not proposals(m,list(hypotheses.values())),name
    out=dict(baseline=39,total=len(locked),eligible=len({r["line"] for r in locked}&ELIGIBLE),recovered=sorted({r["line"] for r in locked}-set(old)),missing=sorted(set(range(1,49))-{r["line"] for r in locked}),diagnostics=diag,repeat_hypotheses=sorted(hypotheses),negative_controls=2,seconds=time.perf_counter()-t,humanTruth=False,projectionAuthority=False,source_sha256=cold["source"],predictions=sorted(locked,key=lambda r:r["line"]))
    print("V282_REPEAT "+json.dumps(out,allow_nan=False),flush=True)
    Path("evidence").mkdir(exist_ok=True)
    Path("evidence/v282.json").write_text(json.dumps(out,indent=2,allow_nan=False))
if __name__=="__main__":main()
