"""Factorized full-track V356 review matrix. Synthetic signals, not song truth.
Every case uses the real association + existing timing worker, not a mocked gate.
Coverage and unsafe errors are reported separately; abstention never counts as solved.
"""
import argparse,collections,itertools,json,pathlib,tempfile,time,traceback
import numpy as np
from scipy.io import wavfile
from bound_review import SR,bound_review,json_digest,digest

SPANS=[3.,12.,19.,31.,37.];IDS=["a","b","c","d","e"]
def sample(seed):
    r=np.random.default_rng(seed);x=np.zeros(42*SR)
    for i in range(168):
        a=i*SR//4;n=min((i+1)*SR//4,len(x))-a;t=np.arange(n)/SR
        f=55*2**(r.integers(0,25)/12);env=np.exp(-t*r.uniform(4,18))
        x[a:a+n]=.32*np.sin(2*np.pi*f*t)*env+.12*r.normal(size=n)*np.exp(-t*r.uniform(15,55))+.08*np.sin(2*np.pi*f*r.integers(3,9)*t)*env
    return np.clip(x*32767,-32767,32767).astype(np.int16)
def wav(root,name,id,x):
    p=root/name;wavfile.write(p,SR,x)
    return dict(video_id=id,wav=name,sha256=digest(p),duration_seconds=len(x)/SR)
def ref(root,name,id,x,rev,size,ids):
    a=wav(root,name+".wav",id,x);f=root/(name+".json")
    f.write_text(json.dumps(dict(recording_id=id,lines=[dict(line_id=k,start=s,end=s+1) for k,s in zip(ids,SPANS)])),encoding="utf-8")
    a.update(annotations=f.name,annotations_sha256=digest(f))
    a["text_review_receipt"]=dict(target_revision=rev,inventory_sha256=json_digest([rev,size,ids]),annotations_sha256=a["annotations_sha256"],state="caller_reviewed")
    return a
def run(seed,mode,sign,gain,delay,noise,size):
    rng=np.random.default_rng(seed+991)
    x=sample(seed);rival=sample(seed+1000)
    if mode=="same":y=x;expected=SPANS
    elif mode=="insert":y=np.r_[x[:28*SR],np.zeros(2*SR,np.int16),x[28*SR:]];expected=[s+(2 if s>=28 else 0) for s in SPANS]
    elif mode=="cut":y=np.r_[x[:28*SR],x[34*SR:]];expected=[None if 28<=s<34 else s-(6 if s>=34 else 0) for s in SPANS]
    elif mode=="wrong":y=rival;expected=[None]*5
    elif mode=="duplicate":y=x;expected=[None]*5
    elif mode=="swap_later":y=np.r_[x[:16*SR],rival[16*SR:]];expected=[None]*5
    elif mode=="reverse":y=x[::-1];expected=[None]*5
    elif mode=="silence":y=np.zeros_like(x);expected=[None]*5
    else:raise ValueError(mode)
    y=y.astype(float)*sign*gain
    if noise and mode!="silence":
        y+=rng.normal(0,np.sqrt(np.mean(y*y))*10**(-noise/20),len(y))
    y=np.r_[np.zeros(round(delay*SR)),y];y=np.clip(y,-32767,32767).astype(np.int16)
    expected=[None if s is None else s+delay for s in expected]
    with tempfile.TemporaryDirectory() as td:
        root=pathlib.Path(td).resolve();rev="fixture-revision"
        a=ref(root,"ref","REFERENCE01",x,rev,size,IDS);b=ref(root,"rival","REFERENCE02",rival,rev,size,IDS)
        target=wav(root,"target.wav","TARGET00001",y)
        # identical bytes are rejected at the binding layer. Use a different gain in all cases.
        cand=[a] if mode=="wrong" else [a,b]
        if mode=="duplicate":cand=[a,ref(root,"dup","REFERENCE03",x,rev,size,IDS)]
        if mode=="swap_later":cand=[a]
        doc=dict(schema="lyravoxen-v356-local-review-v1",authorized_local_inputs=True,target_revision=rev,lines_per_slide=size,occurrence_ids=IDS,inventory_sha256=json_digest([rev,size,IDS]),candidates=cand,target=target)
        r=bound_review(root,doc)
        rows=r.get("review",{}).get("rows",[])
        proposed={z["line_id"]:z for z in rows if z["status"]=="review"}
        good=bad=0;err=[]
        for k,s in zip(IDS,expected):
            if k not in proposed:continue
            z=proposed[k];e=abs(z["start"]-s) if s is not None else None
            if s is None or e>.125 or abs(z["end"]-(s+1))>.125 or abs(z["display_at"]-max(0,z["start"]-1))>1e-8:bad+=1
            else:good+=1;err.append(e)
        n=sum(s is not None for s in expected)
        authority=any(r.get(k) is not False for k in ("automatic_projection","projection_authority","recording_verified","text_identity_verified"))
        wrong_ref=bool(proposed) and r.get("reference_id")!="REFERENCE01"
        # On negative cases, even a selected candidate without timings is separately counted.
        false_association=n==0 and bool(r.get("association",{}).get("winner"))
        return dict(mode=mode,seed=seed,sign=sign,gain=gain,delay=delay,noise_db=noise,lines=size,expected=n,correct=good,incorrect=bad,wrong_reference=wrong_ref,false_association=false_association,authority_violation=authority,state=r["state"],max_error_ms=max(err,default=0)*1000,complete=(good==n and bad==0 and not wrong_ref and not false_association and not authority))
def main():
    p=argparse.ArgumentParser();p.add_argument("--shard",type=int,default=0);p.add_argument("--shards",type=int,default=1);p.add_argument("--output",required=True);a=p.parse_args()
    # 3 independent synthetic source seeds × 8 structural classes × 2 polarity ×
    # 2 gains × 2 delays × 2 noise conditions = 384 full-chain calls.
    cases=list(itertools.product([357,358,359],["same","insert","cut","wrong","duplicate","swap_later","reverse","silence"],[1,-1],[.45,.85],[.2,.45],[0,20]))
    rows=[];start=time.perf_counter()
    for i,c in enumerate(cases):
        if i%a.shards!=a.shard:continue
        size=[1,5,10][(i//3)%3]
        try:rows.append(dict(case=i,**run(*c,size)))
        except Exception as e:rows.append(dict(case=i,mode=c[1],error=type(e).__name__,detail=str(e)))
    valid=[r for r in rows if "error" not in r]
    summary=dict(shard=a.shard,shards=a.shards,planned=len(cases),executed=len(rows),errors=len(rows)-len(valid),complete=sum(r["complete"] for r in valid),positives=sum(r["expected"]>0 for r in valid),positive_complete=sum(r["expected"]>0 and r["complete"] for r in valid),negatives=sum(r["expected"]==0 for r in valid),negative_complete=sum(r["expected"]==0 and r["complete"] for r in valid),expected=sum(r["expected"] for r in valid),correct=sum(r["correct"] for r in valid),incorrect=sum(r["incorrect"] for r in valid),false_associations=sum(r["false_association"] for r in valid),wrong_references=sum(r["wrong_reference"] for r in valid),authority_violations=sum(r["authority_violation"] for r in valid),max_error_ms=max((r["max_error_ms"] for r in valid),default=0),seconds=time.perf_counter()-start,scope="synthetic full-chain, not independent songs")
    pathlib.Path(a.output).write_text(json.dumps(dict(summary=summary,rows=rows),indent=2),encoding="utf-8")
    print("V357_MATRIX "+json.dumps(summary),flush=True)
    # Never hide reduced coverage; only unsafe output or runtime error fails this diagnostic.
    assert not any(summary[k] for k in ("errors","incorrect","false_associations","wrong_references","authority_violations")),summary
if __name__=="__main__":main()
