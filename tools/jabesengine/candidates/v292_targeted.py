"""Target only the four V282 gaps, without modifying frozen predictions."""
import hashlib,json,time
from pathlib import Path
import numpy as np
from scipy.signal import resample_poly
from faster_whisper import WhisperModel
from v279_compare import read
from v280_gap import frozen_screen
from v278_ctc import posterior,greedy
import v278
from shared_backing_matcher import prepare
from v292_bounded_lexical import select

ROOT=Path(__file__).parent
SR=v278.SR
def main():
    t=time.perf_counter()
    raw=Path("frozen/v282.json").read_bytes()
    assert hashlib.sha256(raw).hexdigest()=="b964adae8ceb2a4f8a4eed3e878dcf925ba0265e10e6a9bcf11e0db8c614b833"
    report=json.loads(raw);old=report["predictions"]
    assert report["missing"]==[11,19,24,35] and len(old)==44
    cold=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    assert report["source_sha256"]==cold["source"]
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),cold["source"])]
    def decode(p):
        pcm=x if Path(p).stem=="choral" else y
        return prepare(pcm,22050),resample_poly(pcm,320,441).astype(np.float32)
    v278.decode=decode
    pair=v278.pair(Path("media"))
    residual=pair[0]
    vocal=resample_poly(x,320,441).astype(np.float32)
    instrumental=resample_poly(y,320,441).astype(np.float32)
    assert v278.digest(Path("model/model.bin"))=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
    assert v278.digest(Path("pt/model_q4.onnx"))=="deb83887f3ef7af9b9a103ae243fcca3cff6704f10738258128a4db62e780704"
    model=WhisperModel("model",device="cpu",compute_type="int8",cpu_threads=4,local_files_only=True)
    words=v278.inventory()
    donors={r["line"]:r for r in frozen_screen()}
    donors.update({r["line"]:r for r in cold["candidates"]})
    donors.update({r["line"]:dict(start=r["source_start"],end=r["source_end"]) for r in old if "source_start" in r})
    witness_counts={"old":0,"bounded":0,"changed":0}
    def witness(audio,lo,hi,line,beam,bounded=True):
        i=max(0,int((lo-1.2)*SR));j=min(len(audio),int((hi+1.2)*SR))
        clip=audio[i:j]
        segments,_=model.transcribe(clip,language="pt",word_timestamps=True,beam_size=beam,condition_on_previous_text=False,vad_filter=False,temperature=0)
        obs=[[w.word,w.start+i/SR,w.end+i/SR,w.probability] for seg in segments for w in seg.words or []]
        old_hit=v278.lattice([line],obs).get(1)
        new_hit=select(obs,line,lo,hi)
        witness_counts["old"]+=int(old_hit is not None)
        witness_counts["bounded"]+=int(new_hit is not None)
        witness_counts["changed"]+=int(old_hit!=new_hit)
        return new_hit if bounded else old_hit
    def phonetic(a,b,lo,hi,line,bounded=True):
        p=witness(a,lo,hi,line,1,bounded);q=witness(b,lo,hi,line,2,bounded)
        if p is None or q is None:return None,"asr_abstained"
        s,e,score=p;u,v,score2=q
        if min(score,score2)<.85:return None,"lexical_gate"
        if max(abs(s-u),abs(e-v))>.35:return None,"boundary_disagreement"
        if not lo-.15<=min(s,u)<max(e,v)<=hi+.15:return None,"occurrence_bounds"
        i=max(0,int((lo-1.2)*SR));j=min(len(a),int((hi+1.2)*SR))
        chars=[(k,p+i/SR) for k,p in greedy(posterior(a[i:j],Path("pt")),Path("pt"))]
        ctc=v278.ctc_witness(chars,s,e,line)
        if ctc<.52:return None,"ctc_abstained"
        return (s,e,score,score2,ctc),"lexical_review"
    result=list(old);diag={};new=[]
    for k in report["missing"]:
        lo=donors[k-1]["end"];hi=donors[k+1]["start"]
        line=words[k-1]
        p,reason=phonetic(residual,vocal,lo,hi,line)
        if not p:diag[k]=reason;continue
        s,e,score,score2,ctc=p
        target=v278.acoustic_transfer(s,e,pair)
        if not target:diag[k]="waveform_holdout_abstained";continue
        a,b=target
        neg,_=phonetic(instrumental,instrumental,max(0,lo+pair[2]),hi+pair[2],line)
        # Preserve the old negative control as well as the bounded one.
        if not neg:
            neg,_=phonetic(instrumental,instrumental,max(0,lo+pair[2]),hi+pair[2],line,bounded=False)
        if neg:diag[k]="instrumental_negative_witness";continue
        if any((r["line"]<k and r["target_end"]>a+.05) or (r["line"]>k and r["target_start"]<b-.05) for r in result):
            diag[k]="occurrence_conflict";continue
        result.append(dict(line=k,target_start=a,target_end=b,source_start=s,source_end=e,lexical_scores=[score,score2],ctc=ctc,tier="targeted_phonetic_waveform_review",projection_authority=False))
        new.append(k);diag[k]="review_only"
    assert all(r in result for r in old)
    assert len({r["line"] for r in result})==len(result)
    assert all(not r.get("projection_authority",False) for r in result)
    out=dict(baseline=44,total=len(result),recovered=new,missing=sorted(set(range(1,49))-{r["line"] for r in result}),diagnostics=diag,seconds=time.perf_counter()-t,projectionAuthority=False,humanTruth=False,source_sha256=cold["source"],predictions=sorted(result,key=lambda r:r["line"]))
    Path("evidence").mkdir(exist_ok=True)
    out["witness_counts"]=witness_counts
    Path("evidence/v292.json").write_text(json.dumps(out,indent=2,allow_nan=False))
    print("V292_TARGETED "+json.dumps(out,allow_nan=False),flush=True)
if __name__=="__main__":main()
