"""V298: local CTC Viterbi forced alignment, independent negative witnesses.
No profile writes, no projection authority, no ASR rerun, no interpolation.
"""
import hashlib,json,time
from pathlib import Path
import numpy as np
from scipy.special import log_softmax
from scipy.signal import resample_poly
from v279_compare import read
from v280_gap import frozen_screen
from v278_ctc import posterior
from shared_backing_matcher import prepare
import v278

ROOT=Path(__file__).parent
SR=v278.SR

def tokens(text,vocab):
    out=[]
    for ch in text.strip():
        options=['|'] if ch.isspace() else [ch,ch.lower(),ch.upper(),v278.clean(ch),v278.clean(ch).upper()]
        key=next((x for x in options if x and x in vocab and vocab[x]>=4),None)
        if key is None:
            if ch.isalnum(): return []
            continue
        if key=='|' and (not out or out[-1]==vocab[key]):continue
        out.append(vocab[key])
    return out

def align(logits,ids,blank):
    """Free prefix/suffix; full sequence must be consumed via legal CTC path."""
    if not ids or len(logits)<len(ids):return None
    lp=log_softmax(np.asarray(logits,dtype=np.float64),axis=1)
    lp-=lp.max(axis=1,keepdims=True)
    labels=np.full(2*len(ids)+1,blank,dtype=int);labels[1::2]=ids
    n=len(labels);prev=np.full(n,-np.inf);prev[0]=0
    trace=np.full((len(lp),n),-1,dtype=np.int8)
    skip=np.zeros(n,dtype=bool);skip[3::2]=labels[3::2]!=labels[1:-2:2]
    best=(-np.inf,-1,-1)
    for t,row in enumerate(lp):
        opts=np.stack([prev,np.r_[-np.inf,prev[:-1]],np.r_[-np.inf,-np.inf,prev[:-2]]])
        opts[2,~skip]=-np.inf
        moves=opts.argmax(axis=0)
        curr=opts[moves,np.arange(n)]+row[labels]
        curr[0]=0.;trace[t]=moves
        for s in (n-2,n-1):
            if curr[s]>best[0]:best=(float(curr[s]),t,s)
        prev=curr
    score,t,s=best
    if not np.isfinite(score):return None
    hits={}
    while t>=0 and s>0:
        if s%2:hits.setdefault(s,[]).append(t)
        s-=int(trace[t,s]);t-=1
    if len(hits)!=len(ids):return None
    start=min(hits[1]);end=max(hits[n-2])+1
    peaks=[max(lp[t,labels[s]] for t in ts) for s,ts in hits.items()]
    return dict(start=start*.02,end=end*.02,score=score/len(ids),token_peak=float(np.mean(peaks)),tokens=len(ids))

def selftest():
    z=np.full((20,5),-12.);z[:,0]=6
    for i,k in [(3,1),(5,1),(8,2),(10,3)]:z[i,0]=-12;z[i,k]=9
    a=align(z,[1,1,2,3],0);b=align(z,[3,2,1,1],0)
    assert a and b and a['score']>b['score'] and abs(a['start']-.06)<1e-9
    assert align(z,[1]*21,0) is None
    print("V298_SYNTHETIC 3/3",flush=True)

def main():
    selftest();t=time.perf_counter()
    raw=Path("frozen/v282.json").read_bytes()
    assert hashlib.sha256(raw).hexdigest()=="b964adae8ceb2a4f8a4eed3e878dcf925ba0265e10e6a9bcf11e0db8c614b833"
    report=json.loads(raw);old=report["predictions"]
    assert len(old)==44 and report["missing"]==[11,19,24,35]
    cold=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    assert report["source_sha256"]==cold["source"]
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),cold["source"])]
    def decode(p):
        pcm=x if Path(p).stem=="choral" else y
        return prepare(pcm,22050),resample_poly(pcm,320,441).astype(np.float32)
    v278.decode=decode
    pair=v278.pair(Path("media"));residual,backing=pair[:2]
    vocal=resample_poly(x,320,441).astype(np.float32)
    assert v278.digest(Path("pt/model_q4.onnx"))=="deb83887f3ef7af9b9a103ae243fcca3cff6704f10738258128a4db62e780704"
    assert v278.digest(Path("pt/vocab.json"))=="c556e19617e216947d0a0a6f5b029ba4bf2cc54c005854e0960a1bf64bf0320b"
    vocab=json.loads(Path("pt/vocab.json").read_text());blank=vocab.get("<pad>",0)
    words=v278.inventory()
    donors={r["line"]:r for r in frozen_screen()}
    deep={r["line"]:r for r in cold["candidates"]};donors.update(deep)
    donors.update({r["line"]:dict(start=r["source_start"],end=r["source_end"]) for r in old if "source_start" in r})
    def probe(k,lo,hi):
        i=max(0,int(lo*SR));j=min(len(vocal),int(hi*SR))
        ids=tokens(words[k-1],vocab)
        if j-i<SR or not ids:return None,{"reason":"window_or_tokens"}
        # Compete with distinct corpus lines of comparable token count.
        rivals=[]
        for ix,w in enumerate(words,1):
            q=tokens(w,vocab)
            if q!=ids and .85*len(ids)<=len(q)<=1.15*len(ids) and q not in rivals:rivals.append(q)
        if not rivals:return None,{"reason":"no_rivals"}
        # Whole legal CTC paths on residual, unmodified choral, backing and reverse.
        p=posterior(residual[i:j],Path("pt"));q=posterior(vocal[i:j],Path("pt"))
        a=align(p,ids,blank);b=align(q,ids,blank)
        if not a or not b:return None,{"reason":"no_path"}
        negatives=[align(p,r,blank) for r in rivals]
        negatives.extend([align(p[::-1],ids,blank),align(posterior(backing[i:j],Path("pt")),ids,blank)])
        negatives=[n["score"] for n in negatives if n]
        spread=max(abs(a["start"]-b["start"]),abs(a["end"]-b["end"]))
        margin=min(a["score"],b["score"])-max(negatives) if negatives else -1e6
        s,e=i/SR+a["start"],i/SR+a["end"]
        d=dict(score=a["score"],choral_score=b["score"],margin=margin,spread=spread,source_start=s,source_end=e,negative_count=len(negatives))
        # Predeclared conservative gates: no post-hoc loosening.
        good=bool(negatives) and min(a["score"],b["score"])>=-2.0 and margin>=.5 and spread<=.35 and .45<=e-s<=10
        return ((s,e) if good else None),d
    controls={}
    for k in sorted(deep)[:4]:
        r=deep[k];p,d=probe(k,max(0,r["start"]-.5),r["end"]+.5)
        controls[k]={**d,"passed":bool(p and max(abs(p[0]-r["start"]),abs(p[1]-r["end"]))<=.5)}
    calibrated=len(controls)==4 and sum(d["passed"] for d in controls.values())>=3
    result=list(old);diagnostics={}
    for k in report["missing"]:
        lo,hi=donors[k-1]["end"],donors[k+1]["start"]
        hit,d=probe(k,max(0,lo-.15),hi+.15)
        reason="ctc_abstained"
        if hit and calibrated:
            s,e=hit;target=v278.acoustic_transfer(s,e,pair)
            if target:
                a,b=target
                if not any((r["line"]<k and r["target_end"]>a+.05) or (r["line"]>k and r["target_start"]<b-.05) for r in result):
                    result.append(dict(line=k,source_start=s,source_end=e,target_start=a,target_end=b,tier="ctc_forced_review",projection_authority=False));reason="review_only"
                else:reason="occurrence_conflict"
            else:reason="waveform_holdout_abstained"
        elif hit:reason="positive_control_gate"
        diagnostics[k]={**d,"reason":reason}
    assert all(r in result for r in old) and len({r["line"] for r in result})==len(result)
    assert all(not r.get("projection_authority",False) for r in result)
    out=dict(baseline=44,total=len(result),recovered=sorted({r["line"] for r in result}-{r["line"] for r in old}),missing=sorted(set(range(1,49))-{r["line"] for r in result}),controls=controls,calibrated=calibrated,diagnostics=diagnostics,seconds=time.perf_counter()-t,humanTruth=False,projectionAuthority=False,source_sha256=cold["source"])
    print("V298_CTC "+json.dumps(out,allow_nan=False),flush=True)

if __name__=="__main__":main()
