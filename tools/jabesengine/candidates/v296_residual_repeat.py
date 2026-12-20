"""Real MEC diagnostic: reuse only deep donor occurrences, not invented timings.
Two feature channels from residual vocal; same-recording recurrence then
held-out backing transfer. No human truth or projection authority.
"""
import hashlib,json,time
from pathlib import Path
import numpy as np
import librosa
from scipy.signal import resample_poly
from v279_compare import read
from v280_gap import frozen_screen
from shared_backing_matcher import prepare
from v293_recurrence import recurrence
import v278

ROOT=Path(__file__).parent
SR=v278.SR
FR=50
HOP=SR//FR

def features(x):
    # Power spectra and positive spectral flux, distinct correlated views,
    # not independent human evidence. Use the same exact clock.
    m=librosa.feature.melspectrogram(y=np.asarray(x,dtype=np.float32),sr=SR,n_fft=1024,hop_length=HOP,n_mels=40,fmin=120,fmax=6000,power=2)
    m=np.log1p(100*m)
    flux=np.maximum(0,np.diff(m,axis=1,prepend=m[:,:1]))
    return (m,flux)

def main():
    t=time.perf_counter()
    raw=Path("frozen/v282.json").read_bytes()
    assert hashlib.sha256(raw).hexdigest()=="b964adae8ceb2a4f8a4eed3e878dcf925ba0265e10e6a9bcf11e0db8c614b833"
    report=json.loads(raw); old=report["predictions"]
    assert len(old)==44 and report["missing"]==[11,19,24,35]
    cold=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    assert report["source_sha256"]==cold["source"]
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),cold["source"])]
    def decode(p):
        pcm=x if Path(p).stem=="choral" else y
        return prepare(pcm,22050),resample_poly(pcm,320,441).astype(np.float32)
    v278.decode=decode
    pair=v278.pair(Path("media"))
    residual,backing=pair[:2]
    f=features(residual)
    # Backing alone and reversed residual are negative witnesses; no search of lyrics.
    negatives=(features(backing),tuple(z[:,::-1] for z in f))
    deep={r["line"]:r for r in cold["candidates"]}
    donors={r["line"]:r for r in frozen_screen()}
    donors.update(deep)
    donors.update({r["line"]:dict(start=r["source_start"],end=r["source_end"]) for r in old if "source_start" in r})
    words=v278.inventory()
    result=list(old); diag={}
    for k in report["missing"]:
        donor=k+24 if k<25 else k-24
        # Both 11 and 35 lack deep donor intervals; abstain, not circular proof.
        if donor not in deep:
            diag[k]={"reason":"no_deep_repeat_donor","donor":donor}
            continue
        if v278.clean(words[donor-1])!=v278.clean(words[k-1]):
            diag[k]={"reason":"different_repeat_text","donor":donor}
            continue
        lo,hi=donors[k-1]["end"],donors[k+1]["start"]
        src=deep[donor]
        start=int(round(src["start"]*FR))
        length=int(round(src["end"]*FR))-start
        # No dilation or interpolated line duration. Search all admissible frame starts.
        choices=list(range(max(0,int(np.ceil((lo-.15)*FR))),int(np.floor((hi+.15)*FR))-length+1))
        d={"donor":donor,"window":[lo,hi],"candidate_starts":len(choices)}
        hit=recurrence(f,start,length,choices)
        if hit is None:
            diag[k]={**d,"reason":"residual_recurrence_abstained"}
            continue
        if any(recurrence(n,start,length,choices) is not None for n in negatives):
            diag[k]={**d,"reason":"negative_witness"}
            continue
        s=hit["target_start"]/FR;e=(hit["target_start"]+length)/FR
        transfer=v278.acoustic_transfer(s,e,pair)
        if transfer is None:
            diag[k]={**d,"reason":"waveform_holdout_abstained"}
            continue
        a,b=transfer
        if any((r["line"]<k and r["target_end"]>a+.05) or (r["line"]>k and r["target_start"]<b-.05) for r in result):
            diag[k]={**d,"reason":"occurrence_conflict"}
            continue
        result.append(dict(line=k,target_start=a,target_end=b,source_start=s,source_end=e,repeat_source=donor,score=hit["score"],tier="residual_repeat_review",projection_authority=False))
        diag[k]={**d,"reason":"review_only","score":hit["score"]}
    assert all(r in result for r in old)
    assert len({r["line"] for r in result})==len(result)
    assert all(not r.get("projection_authority",False) for r in result)
    out=dict(baseline=44,total=len(result),recovered=sorted({r["line"] for r in result}-{r["line"] for r in old}),missing=sorted(set(range(1,49))-{r["line"] for r in result}),diagnostics=diag,seconds=time.perf_counter()-t,humanTruth=False,projectionAuthority=False,source_sha256=cold["source"],predictions=sorted(result,key=lambda r:r["line"]))
    print("V296_REPEAT "+json.dumps(out,allow_nan=False),flush=True)

if __name__=="__main__":main()
