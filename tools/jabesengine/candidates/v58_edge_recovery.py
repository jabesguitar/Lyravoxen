"""Reusable copy of V57 feature/recovery functions, pinned to e0d5ced. No CLI side effects."""
import json,pathlib,sys,subprocess,hashlib
import numpy as np
from scipy import signal
import imageio_ffmpeg
from shared_backing_matcher import prepare,SharedBackingMatcher
from long_card_match import match_card
rate=22050; hop=441; step=.1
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

def recover(ref,target):
    x=prepare(ref,rate); y=prepare(target,rate); m=SharedBackingMatcher(y)
    duration=len(x)/m.rate
    starts=list(np.arange(0,max(0,duration-8),8.))
    rows=[]
    for s in starts:
        e=min(s+8,duration);hit=match_card(m,x,float(s),float(e))
        rows.append(dict(s=float(s),e=float(e),status="exact" if hit else "unresolved",start=hit["start"] if hit else None,end=hit["end"] if hit else None))
    exact=[dict(z) for z in rows if z["status"]=="exact"]
    if len(exact)<2:return rows
    sc,so=features(ref);tc,to=features(target)
    for row in rows:
        if row["status"]!="unresolved":continue
        a,b=row["s"],row["e"]; i,j=round(a/step),round(b/step)
        # Two independent exact neighbors must bound the interval; no extrapolation.
        prev=next((z for z in reversed(exact) if z["e"]<=a),None)
        nxt=next((z for z in exact if z["s"]>=b),None)
        if not prev or not nxt or nxt["s"]-prev["e"]>40:continue
        scale=(nxt["start"]-prev["end"])/(nxt["s"]-prev["e"])
        if not .96<=scale<=1.04:continue
        pred=prev["end"]+(a-prev["e"])*scale
        ix=np.arange(i,j); train=np.r_[np.arange(max(0,i-65),max(0,i-3)),np.arange(min(len(sc),j+3),min(len(sc),j+65))]
        if len(ix)<20 or len(train)<40 or j>len(sc):continue
        # Discovery uses context outside the held-out interval. Bounds come from exact neighbors.
        delta=np.rint((train-i)*scale).astype(int)
        lo=max(round(pred/step)-5,int(np.ceil(prev["end"]/step-.01)),-int(delta.min()))
        hi=min(round(pred/step)+5,int(np.floor((nxt["start"]-(b-a)*scale)/step+.01)),len(tc)-1-int(delta.max()))
        if hi<lo:continue
        pos=np.arange(lo,hi+1)
        h,o=scores(sc,so,tc,to,train,pos[:,None]+delta); total=.65*h+.35*o
        k=int(np.argmax(total));p=int(pos[k])
        dest=p+np.rint((ix-i)*scale).astype(int)
        if min(dest)<0 or max(dest)>=len(tc):continue
        hh,oo=scores(sc,so,tc,to,ix,dest[None,:])
        # Require both distinct feature families in both discovery and held out region.
        if h[k]<.78 or o[k]<.25 or hh[0]<.78 or oo[0]<.25:continue
        u=p*step;v=u+(b-a)*scale
        if u<prev["end"]-.001 or v>nxt["start"]+.001:continue
        row.update(status="context_review",start=float(u),end=float(v),contextHarmony=float(h[k]),contextRhythm=float(o[k]),heldHarmony=float(hh[0]),heldRhythm=float(oo[0]))
    # Preserve exact matches; reject overlapping context proposals.
    for i,r in enumerate(rows):
        if r["status"]!="context_review":continue
        if any(z["start"] is not None and r["start"]<z["end"]-.001 and z["start"]<r["end"]-.001 for j,z in enumerate(rows) if j!=i):
            r.update(status="unresolved",start=None,end=None)
    return rows

def recover_edges(ref,target):
    rows=recover(ref,target)
    # Keep both V56 exact and V57 context proposals immutable.
    fixed=[dict(r) for r in rows if r["status"]!="unresolved"]
    exact=[r for r in fixed if r["status"]=="exact"]
    if len(exact)<2:return rows
    sc,so=features(ref);tc,to=features(target)
    for r in rows:
        if r["status"]!="unresolved":continue
        a,b=r["s"],r["e"];i,j=round(a/step),round(b/step)
        near=sorted(exact,key=lambda q:min(abs(q["e"]-a),abs(q["s"]-b)))[:3]
        offsets=[q["start"]-q["s"] for q in near]
        # Two nearby exact anchors with consistent clocks; edges are NOT accepted on extrapolation alone.
        if len(near)<2 or min(abs(q["e"]-a) for q in near)>48 or max(offsets)-min(offsets)>.15:continue
        if j>len(sc) or j-i<60:continue
        guess=round((a+float(np.median(offsets)))/step)
        train=np.r_[np.arange(i,i+int((j-i)*.23)),np.arange(i+int((j-i)*.52),i+int((j-i)*.75))]
        held=np.r_[np.arange(i+int((j-i)*.29),i+int((j-i)*.46)),np.arange(i+int((j-i)*.81),j)]
        if len(train)<20 or len(held)<20:continue
        # Global discovery, not just a narrow search around the expected offset.
        pos=np.arange(max(0,i-train.min()),len(tc)-(j-i)+1)
        if not len(pos):continue
        candidates=[]
        for chunk in np.array_split(pos,max(1,(len(pos)+127)//128)):
            h,o=scores(sc,so,tc,to,train,chunk[:,None]+(train-i))
            candidates.extend((float(.65*hh+.35*oo),int(p),float(hh),float(oo)) for p,hh,oo in zip(chunk,h,o))
        candidates.sort(reverse=True)
        best,p,h,o=candidates[0]
        rival=max((q[0] for q in candidates if abs(q[1]-p)>=10),default=-1.)
        if abs(p-guess)>5 or h<.78 or o<.25 or best-rival<.035:continue
        hh,oo=scores(sc,so,tc,to,held,(p+held-i)[None,:])
        if hh[0]<.78 or oo[0]<.25:continue
        u=p*step;v=u+b-a
        if not 0<=u<v<=len(target)/rate:continue
        if any(q["start"] is not None and u<q["end"]-.001 and q["start"]< v-.001 for q in rows if q is not r):continue
        if any((q["e"]<=a and q["end"]>u+.001) or (q["s"]>=b and q["start"]<v-.001) for q in fixed):continue
        r.update(status="edge_review",start=float(u),end=float(v),discoveryHarmony=h,discoveryRhythm=o,heldHarmony=float(hh[0]),heldRhythm=float(oo[0]),margin=best-rival)
    return rows

root=pathlib.Path(sys.argv[1])
def read(name):
    p=root/(name+".mp3")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(rate),"-t","300","-f","f32le","-"])
    return np.frombuffer(raw,dtype="<f4").copy()
reports=[]
for k in ("1","3","36"):
    x=read(k+"-v");y=read(k+"-b")
    orig=recover_edges(x,y);delay=recover_edges(x,np.r_[np.zeros(2*rate,np.float32),y])
    neg=recover_edges(x,y[::-1].copy())
    cross=recover_edges(x,read("unknown"))
    verified=0;wrong=0
    for a,b in zip(orig,delay):
        if a["status"]=="edge_review":
            if b["status"]=="edge_review":
                err=1000*max(abs(a["start"]+2-b["start"]),abs(a["end"]+2-b["end"]))
                a["delayErrorMs"]=float(err)
                if err<=250:verified+=1
                else:wrong+=1
    row=dict(title=k,windows=len(orig),exact=sum(z["status"]=="exact" for z in orig),priorProposals=sum(z["status"]=="context_review" for z in orig),newProposals=sum(z["status"]=="edge_review" for z in orig),delayVerified=verified,wrongRelative=wrong,negativeProposals=sum(z["status"]!="unresolved" for z in neg+cross),rows=orig)
    reports.append(row);print("V58_RECOVERY_PAIR",json.dumps({k:v for k,v in row.items() if k!="rows"}),flush=True)
summary={key:sum(x[key] for x in reports) for key in ("windows","exact","priorProposals","newProposals","delayVerified","wrongRelative","negativeProposals")}
summary.update(independentLyricTruth=False,automaticProjection=False)
pathlib.Path("v58-edge-recovery.json").write_text(json.dumps(dict(summary=summary,rows=reports),allow_nan=False))
print("V58_RECOVERY_SUMMARY",json.dumps(summary),flush=True)
assert summary["exact"]==35 and summary["windows"]==64 and summary["priorProposals"]==8 and summary["delayVerified"]>0 and summary["delayVerified"]==summary["newProposals"] and summary["wrongRelative"]==0 and summary["negativeProposals"]==0
