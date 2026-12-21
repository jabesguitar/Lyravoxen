"""V385 selective CTC witnesses. Review proposals only; no calibrated probability.
Original implementation of a CTC subsequence Viterbi search, not ASR decoding.
"""
import hashlib,json,math,time,unicodedata
from pathlib import Path
from collections import Counter
import numpy as np
from scipy.signal import find_peaks
from numba import njit
MODEL="jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
REV="c01a4786e7a9d5436f1a8505e0fb8fad89571b06"
WEIGHT_SHA="c8b135f54fc90d03a93c3cee21c655b9652acb2d54619af1520b0cb0d2f6a437"
# Thresholds are predeclared screening heuristics, not independent error calibration.
MAX_COST_PER_TOKEN=2.5
MIN_PEAK_PROB=.10
MIN_MEAN_PROB=.23
CONTROL_MARGIN=.35
AGREEMENT=.35

@njit(cache=True)
def trellis(lp,ids,blank):
    # Local start at each frame. Standard CTC blank / repeated-label semantics.
    T=lp.shape[0]; K=len(ids); S=2*K+1
    lab=np.full(S,blank,np.int32)
    for j in range(K):lab[2*j+1]=ids[j]
    trace=np.full((T,S),-2,np.int16)
    prev=np.full(S,-1e20,np.float64); st=np.full(S,-1,np.int32)
    ends=np.full(T,-1e20,np.float64); starts=np.full(T,-1,np.int32)
    for t in range(T):
        cur=np.full(S,-1e20,np.float64); ss=np.full(S,-1,np.int32)
        for j in range(1,S-1):
            best=prev[j]; step=0; begin=st[j]
            if j>1 and prev[j-1]>best:
                best=prev[j-1];step=1;begin=st[j-1]
            if j>2 and lab[j]!=blank and lab[j]!=lab[j-2] and prev[j-2]>best:
                best=prev[j-2];step=2;begin=st[j-2]
            if j==1 and best<0:
                best=0.;step=-1;begin=t
            if begin<0 or t-begin>600:continue
            cur[j]=best+lp[t,lab[j]]-.002;ss[j]=begin;trace[t,j]=step
        ends[t]=cur[S-2];starts[t]=ss[S-2]
        prev=cur;st=ss
    return ends,starts,trace

def search(logp,times,ids,blank,lo,hi,limit=12):
    ix=np.flatnonzero((times>=lo)&(times<=hi))
    if len(ix)<len(ids) or len(ids)<3:return []
    a,b=int(ix[0]),int(ix[-1])+1
    p=np.ascontiguousarray(logp[a:b],dtype=np.float32)
    rel=p-p.max(1,keepdims=True)
    ends,starts,trace=trellis(rel,np.asarray(ids,np.int32),blank)
    normalized=ends/len(ids)
    peaks=list(find_peaks(normalized,distance=12)[0])+[len(ends)-1]
    out=[]
    for k in sorted(set(peaks),key=lambda k:normalized[k],reverse=True):
        if starts[k]<0 or normalized[k]<-MAX_COST_PER_TOKEN:continue
        t=int(k);j=2*len(ids)-1; high=np.zeros(len(ids))
        while t>=0 and j>0:
            if j%2:high[j//2]=max(high[j//2],float(np.exp(p[t,ids[j//2]])))
            step=int(trace[t,j])
            if step==-1:break
            if step<0:break
            j-=step;t-=1
        if j!=1 or t!=starts[k] or np.min(high)<MIN_PEAK_PROB or np.mean(high)<MIN_MEAN_PROB:continue
        u=float(times[a+t]-.01);v=float(times[a+k]+.01)
        if not .35<=v-u<=12 or u<lo-.02 or v>hi+.02:continue
        if any(max(abs(u-x[0]),abs(v-x[1]))<=.35 for x in out):continue
        out.append((u,v,float(normalized[k])))
        if len(out)>=limit:break
    return out

def tests():
    # repeated characters need an actual intervening blank; silent input abstains.
    ids=[1,1,2];blank=0
    p=np.full((100,4),.001,np.float32);p[:,0]=.997
    for t,c in [(20,1),(21,1),(30,1),(31,1),(42,2),(43,2)]:
        p[t]=.001;p[t,c]=.997
    times=(np.arange(100)+.5)*.02
    assert search(np.log(p),times,ids,blank,0,2)
    s=np.full((100,4),.001,np.float32);s[:,0]=.997
    assert not search(np.log(s),times,ids,blank,0,2)
    assert not search(np.log(p),times,ids,blank,0,.3)
    # A path using one 'a' event cannot reproduce two separated a labels.
    q=s.copy();q[20]=.001;q[20,1]=.997;q[42]=.001;q[42,2]=.997
    assert not search(np.log(q),times,ids,blank,0,2)
    print("V385_CTC_UNIT 4/4",flush=True)

def load_model():
    import torch
    from transformers import Wav2Vec2Processor,Wav2Vec2ForCTC
    from huggingface_hub import snapshot_download
    torch.set_num_threads(4);torch.set_num_interop_threads(1)
    root=Path(snapshot_download(repo_id=MODEL,revision=REV,allow_patterns=["config.json","preprocessor_config.json","vocab.json","special_tokens_map.json","tokenizer_config.json","pytorch_model.bin","README.md"]))
    with (root/"pytorch_model.bin").open("rb") as f:
        if hashlib.file_digest(f,"sha256").hexdigest()!=WEIGHT_SHA:raise ValueError("CTC weight hash mismatch")
    # Fixed official source, no custom remote code; torch>=2.6 weights-only loader.
    processor=Wav2Vec2Processor.from_pretrained(str(root),local_files_only=True)
    model=Wav2Vec2ForCTC.from_pretrained(str(root),local_files_only=True,trust_remote_code=False,weights_only=True).eval()
    if model.config.inputs_to_logits_ratio!=320 or processor.feature_extractor.sampling_rate!=16000:raise ValueError("unexpected CTC clock")
    if model.config.pad_token_id!=processor.tokenizer.pad_token_id:raise ValueError("CTC blank mismatch")
    return torch,processor,model

def emissions(torch,proc,model,pcm):
    # Reuse emissions for every lyric; 16s chunks, 2s overlap/context, exact frame clock.
    stride=320;hop=12*16000;edge=2*16000
    out=[];times=[]
    for core in range(0,len(pcm),hop):
        lo=max(0,core-edge);hi=min(len(pcm),core+hop+edge)
        clip=pcm[lo:hi]
        if len(clip)<400:continue
        x=proc(clip,sampling_rate=16000,return_tensors="pt")
        with torch.inference_mode():
            z=model(**x).logits[0].log_softmax(-1).cpu().numpy()
        center=(lo+199.5+np.arange(len(z))*stride)/16000
        keep=(center>=core/16000)&(center<min(core+hop,len(pcm))/16000)
        out.append(z[keep]);times.append(center[keep])
    p=np.concatenate(out);t=np.concatenate(times)
    if len(t)<2 or not np.isfinite(p).all() or np.max(np.abs(np.diff(t)-.02))>1e-5:raise ValueError("CTC frame clock discontinuity")
    return p,t

def token_ids(text,tokenizer):
    vocab=tokenizer.get_vocab()
    s=unicodedata.normalize("NFC",text).strip()
    s=" ".join("".join(c if c.isalpha() or c.isspace() else " " for c in s).split())
    for x in (s.lower(),s.upper()):
        chars=x.replace(" ",tokenizer.word_delimiter_token)
        if all(c in vocab and vocab[c]!=tokenizer.unk_token_id for c in chars):
            ids=[vocab[c] for c in chars]
            if len(ids)>=3 and len(set(ids))>=3:return ids
    return None

def compatible(x,y,tol=AGREEMENT):
    return max(abs(x[0]-y[0]),abs(x[1]-y[1]))<=tol

def recover(lines,base,attention_votes,pcm,solve_nodes,tokens):
    tests();tick=time.monotonic()
    torch,proc,model=load_model();blank=proc.tokenizer.pad_token_id
    # Each acoustic view computed once; no false independence from window count.
    streams={k:emissions(torch,proc,model,pcm[k]) for k in ("voice","residual","backing")}
    del model
    counters=Counter();nodes=[];details={};d=len(pcm["voice"])/16000
    base=dict(base)
    for i,line in enumerate(lines):
        if i in base:continue
        lo=max((b for j,(a,b) in base.items() if j<i),default=0.)
        hi=min((a for j,(a,b) in base.items() if j>i),default=d)
        ids=token_ids(line,proc.tokenizer)
        if not ids or hi-lo<.35:
            counters["text_or_bounds"]+=1;continue
        a=search(*streams["voice"],ids,blank,lo,hi)
        b=search(*streams["residual"],ids,blank,lo,hi)
        counters["ctc_voice_nodes"]+=len(a);counters["ctc_residual_nodes"]+=len(b)
        if not a or not b:counters["no_ctc_candidate"]+=1;continue
        passed=[]
        for h in a:
            matches=[x for x in b if compatible(h,x)]
            if len(matches)!=1 or sum(compatible(matches[0],x) for x in a)!=1:
                counters["ctc_disagreement"]+=1;continue
            counters["ctc_two_views"]+=1
            # Same audio region, matched-text vs reversed and instrumental negative.
            u,v=h[:2];l=max(lo,u-.4);r=min(hi,v+.4)
            rev=search(*streams["voice"],ids[::-1],blank,l,r)
            neg=search(*streams["backing"],ids,blank,l,r)
            if any(x[2]>=h[2]-CONTROL_MARGIN for x in rev+neg):
                counters["negative_veto"]+=1;continue
            # Cross-family witness: existing V384 attention test already passed
            # all its within-window forward/reverse/backing checks.
            votes=[p for p in attention_votes.get(tuple(tokens(line)),[]) if compatible(h,p)]
            if not votes:counters["no_attention_witness"]+=1;continue
            # Preserve an actual attention proposal, not the mean of two clocks.
            p=min(votes,key=lambda z:abs(z[0]-u)+abs(z[1]-v))
            if not lo<=p[0]<p[1]<=hi:counters["locked_bounds"]+=1;continue
            tup=(i,float(p[0]),float(p[1]))
            if tup not in nodes:nodes.append(tup);passed.append(tup[1:])
        if passed:details[str(i)]=len(passed)
    # Locked V384 anchors constrain all new intervals. Same graph logic, no
    # scoring shortcut; add only nodes common to every maximum path.
    additions,graph=solve_nodes(nodes)
    out=dict(base)
    for i,(a,b) in additions.items():
        if i not in out and all((j<i and e<=a) or (j>i and s>=b) for j,(s,e) in out.items()):out[i]=(a,b)
    assert all(out[k]==v for k,v in base.items())
    report=dict(model=MODEL,revision=REV,weight_sha256=WEIGHT_SHA,base=len(base),new=len(out)-len(base),
                combined=len(out),total=len(lines),counters=dict(counters),candidate_occurrences=details,
                graph=graph,elapsed_seconds=round(time.monotonic()-tick,3),
                review_only=True,calibrated=False,baseline_preserved=True)
    print("V385_CTC_ABLATION",json.dumps(report,sort_keys=True),flush=True)
    Path("ctc-report.json").write_text(json.dumps(report),encoding="utf8")
    return out,report

if __name__=="__main__":tests()
