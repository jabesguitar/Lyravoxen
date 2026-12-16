"""Experimental rhythm + harmony alignment of unresolved published phrases.
Training uses context outside each phrase; the phrase is held out. No lyrics,
no playback access, no automatic projection, no independent truth claim."""
import json,pathlib,sys,wave
import numpy as np
from scipy import signal

folder=pathlib.Path(sys.argv[1]); prior=json.loads(pathlib.Path(sys.argv[2]).read_text()); lane=sys.argv[3]
assert prior["variant"]=="published-pair" and prior["mapped"]==20 and prior["lines"]==39
rate=22050; hop=441; step=.1
def read(role):
    with wave.open(str(folder/(role+".wav")),"rb") as f:
        assert f.getframerate()==rate and f.getnchannels()==1 and f.getsampwidth()==2
        assert 0<f.getnframes()<=rate*600
        return np.frombuffer(f.readframes(f.getnframes()),dtype="<i2").astype(np.float32)/32768.
def features(x):
    freq,_,z=signal.stft(x,fs=rate,nperseg=4096,noverlap=4096-hop,boundary="zeros",padded=True)
    mag=np.abs(z).astype(np.float32)
    active=(freq>=65)&(freq<=2200)
    midi=np.rint(69+12*np.log2(freq[active]/440)).astype(int)%12
    chroma=np.zeros((12,mag.shape[1]),np.float32)
    # Compressed harmonic amplitudes, avoiding domination by a single loud bin.
    for k in range(12):chroma[k]=np.sqrt(mag[active][midi==k]).sum(axis=0)
    bands=[40,160,400,1000,2500,6000,11000]
    energy=np.stack([np.log1p(1000*np.sqrt(np.mean(mag[(freq>=a)&(freq<b)]**2,axis=0))) for a,b in zip(bands,bands[1:])])
    onset=np.maximum(0,np.diff(energy,axis=1,prepend=energy[:,:1]))
    del mag,z
    n=chroma.shape[1]//5
    c=chroma[:,:n*5].reshape(12,n,5).mean(axis=2).T
    o=onset[:,:n*5].reshape(6,n,5).max(axis=2).T
    norm=np.linalg.norm(c,axis=1,keepdims=True)
    c=np.divide(c,norm,out=np.zeros_like(c),where=norm>1e-6)
    scale=np.maximum(np.percentile(o,90,axis=0),1e-4)
    o=np.minimum(o/scale,4).astype(np.float32)
    return c,o
def scores(sc,so,tc,to,ix,target_ix):
    c=tc[target_ix]
    harmonic=np.einsum("ij,kij->ki",sc[ix],c).mean(axis=1)
    a=so[ix].reshape(-1);a=a-a.mean()
    b=to[target_ix].reshape(len(target_ix),-1);b=b-b.mean(axis=1,keepdims=True)
    den=np.linalg.norm(b,axis=1)*np.linalg.norm(a)
    rhythm=np.divide(b@a,den,out=np.zeros(len(b),np.float32),where=den>1e-8)
    return harmonic,rhythm
vocal=read("vocal");backing=read("instrumental")
if lane=="original":src=vocal;dst=backing
elif lane=="delay-control":src=backing;dst=np.r_[np.zeros(2*rate,np.float32),backing]
elif lane=="reverse-control":src=backing;dst=backing[::-1].copy()
elif lane=="reverse-vocal":src=vocal;dst=backing[::-1].copy()
else:raise ValueError("lane")
sc,so=features(src);tc,to=features(dst)
rows=[]
for i,r in enumerate(prior["rows"]):
    control=lane in ("delay-control","reverse-control")
    if control and r["targetStart"] is None:continue
    if not control and r["targetStart"] is not None:continue
    a,b=(r["targetStart"],r["targetEnd"]) if control else (r["sourceStart"],r["sourceEnd"])
    row=dict(id=r["line"],sourceStart=a,sourceEnd=b)
    start=int(np.ceil(a/step));end=int(np.floor(b/step))
    held=np.arange(start,end)
    # Both surrounding contexts where available, exclude the held phrase and a
    # 0.3s guard band to avoid STFT overlap with discovery.
    train=np.r_[np.arange(max(0,start-83),max(0,start-3)),
                np.arange(min(len(sc),end+3),min(len(sc),end+83))]
    if len(held)<8 or len(train)<60 or end>=len(sc):
        rows.append(dict(row,status="insufficient_context"));continue
    lo=0;hi=len(tc)-1
    if lane=="original":
        prev=next((x for x in reversed(prior["rows"][:i]) if x["targetEnd"] is not None),None)
        nxt=next((x for x in prior["rows"][i+1:] if x["targetStart"] is not None),None)
        if prev:lo=max(lo,int(np.ceil(prev["targetEnd"]/step)))
        if nxt:hi=min(hi,int(np.floor(nxt["targetStart"]/step)))
    candidates=[]
    for scale in (.96,.98,1.,1.02,1.04):
        delta=np.rint((train-start)*scale).astype(int)
        minp=max(lo,-int(delta.min()))
        maxp=min(hi-int(np.ceil((end-start)*scale)),len(tc)-1-int(delta.max()))
        if maxp<minp:continue
        for begin in range(minp,maxp+1,128):
            pos=np.arange(begin,min(maxp+1,begin+128))
            h,o=scores(sc,so,tc,to,train,pos[:,None]+delta)
            total=.65*h+.35*o
            candidates.extend((float(t),int(p),scale,float(hh),float(oo)) for t,p,hh,oo in zip(total,pos,h,o))
    if not candidates:rows.append(dict(row,status="no_search_space"));continue
    candidates.sort(reverse=True)
    best=candidates[0];score,p,scale,h,o=best
    rival=next((c for c in candidates[1:] if abs(c[1]-p)>=10 or abs(c[1]+(end-start)*c[2]-(p+(end-start)*scale))>=10),None)
    margin=score-(rival[0] if rival else -1.)
    mapped=p+np.rint((held-start)*scale).astype(int)
    if mapped.min()<0 or mapped.max()>=len(tc):rows.append(dict(row,status="out_of_range"));continue
    hh,oo=scores(sc,so,tc,to,held,mapped[None,:])
    hh=float(hh[0]);oo=float(oo[0])
    # Frozen thresholds; both feature families must support the selected
    # context and independent held phrase. Do not tune using expected offsets.
    accept=h>=.78 and o>=.25 and margin>=.035 and hh>=.78 and oo>=.25
    ta=p*step+(a-start*step)*scale;tb=p*step+(b-start*step)*scale
    if ta<0 or tb>len(dst)/rate or tb<=ta:accept=False
    if lane=="original" and ((prev and ta<prev["targetEnd"]-1e-7) or (nxt and tb>nxt["targetStart"]+1e-7)):accept=False
    row.update(status="proposed" if accept else "rejected",targetStart=ta if accept else None,targetEnd=tb if accept else None,
        trainHarmony=h,trainRhythm=o,heldHarmony=hh,heldRhythm=oo,margin=margin,scale=scale)
    rows.append(row)
# Preserve all previously proposed intervals; reject new collisions instead of
# letting a local score override an existing candidate or its neighbor.
if lane=="original":
    proposed=[r for r in rows if r["status"]=="proposed"]
    bad=set()
    for i,x in enumerate(proposed):
        for y in proposed[i+1:]:
            if y["targetStart"]<x["targetEnd"]-1e-7:bad.update((x["id"],y["id"]))
    for r in proposed:
        if r["id"] in bad:r.update(status="sequence_conflict",targetStart=None,targetEnd=None)
accepted=[r for r in rows if r["status"]=="proposed"]
wrong=0;errors=[]
if lane=="delay-control":
    errors=[1000*max(abs(r["targetStart"]-r["sourceStart"]-2),abs(r["targetEnd"]-r["sourceEnd"]-2)) for r in accepted]
    wrong=sum(e>250 for e in errors)
elif lane.startswith("reverse"):wrong=len(accepted)
verified=(wrong==0 and (len(accepted)>=15 if lane=="delay-control" else len(accepted)>0 if lane=="original" else True))
report=dict(lane=lane,verified=verified,attempted=len(rows),proposed=len(accepted),wrong=wrong,
    priorPreserved=20 if lane=="original" else None,combinedProposals=20+len(accepted) if lane=="original" else None,
    maxKnownErrorMs=max(errors) if errors else None,independentLyricGroundTruth=False,automaticProjection=False,rows=rows)
pathlib.Path("rhythm-harmony-report.json").write_text(json.dumps(report,allow_nan=False))
print("JABESENGINE_RHYTHM_HARMONY "+json.dumps({k:v for k,v in report.items() if k!="rows"}))
raise SystemExit(0 if verified else 1)
