"""V323: functional harmonic evidence, following the operator's musical guidance.
Reuses the V243 chroma+bass concept and V317's verified occurrence route.
Chord roles are contextual hypotheses, not proof of words, key or phrase onset.
No projection authority. No target cut locations supplied to the decoder.
"""
import numpy as np
from scipy import signal

MAJOR={0:("I","T"),2:("ii","S"),4:("iii","T"),5:("IV","S"),7:("V","D"),9:("vi","T"),11:("vii°","D")}
MINOR={0:("i","T"),2:("ii°","S"),3:("III","T"),5:("iv","S"),7:("v","D"),8:("VI","T"),10:("VII","O"),11:("vii°","D")}
QUALITY={"maj":(0,4,7),"min":(0,3,7),"dim":(0,3,6),"7":(0,4,7,10),"m7":(0,3,7,10),"maj7":(0,4,7,11),"hdim7":(0,3,6,10)}
Q=list(QUALITY)
ROLE=["T","S","D","SD","SS","O"]
def functions(chords,tonic,mode):
    if mode not in ("major","minor") or type(tonic)!=int or not 0<=tonic<12:raise ValueError("key")
    if len(chords)>5000 or any(type(r)!=int or not 0<=r<12 or q not in QUALITY for r,q in chords):raise ValueError("chords")
    scale=MAJOR if mode=="major" else MINOR
    out=[]
    for i,(r,q) in enumerate(chords):
        d=(r-tonic)%12
        roman,role=scale.get(d,(f"chromatic_{d}","O"))
        if d==7 and q in ("maj","7"):roman="V7" if q=="7" else "V";role="D"
        elif d==7 and q in ("min","m7"):roman="v";role="D"
        elif d==0 and q in ("min","m7"):roman="i";role="T"
        if q=="7" and d!=7 and i+1<len(chords):
            nr,nq=chords[i+1];nd=(nr-tonic)%12
            if nd in scale and (r-nr)%12==7 and nd!=0:
                roman="V7/"+scale[nd][0];role="SD"
        # A secondary ii/IV is evidence from its next dominant and resolution,
        # not a fixed name assigned merely by the root. Diatonic readings may coexist.
        if i+2<len(chords):
            vr,vq=chords[i+1];tr,tq=chords[i+2];td=(tr-tonic)%12
            if td!=0 and td in scale and vq=="7" and (vr-tr)%12==7:
                suffix=scale[td][0]
                if (r-tr)%12==2 and q in ("min","m7","dim","hdim7"):
                    roman=("iiø" if q in ("dim","hdim7") else "ii")+"/"+suffix;role="SS"
                elif (r-tr)%12==5 and q in ("maj","min","m7","maj7"):
                    roman=("iv" if q in ("min","m7") else "IV")+"/"+suffix;role="SS"
        out.append(dict(degree=d,quality=q,roman=roman,role=role))
    return out

def signature(chords,tonic,mode):
    return [(x["degree"],x["quality"],x["role"]) for x in functions(chords,tonic,mode)]

def symbolic_choice(chords,tonic,mode,templates):
    sig=signature(chords,tonic,mode)
    if len(sig)<3 or len(set((a,b) for a,b,c in sig))<3:return None
    matches=[k for k,(c,t,m) in templates.items() if mode==m and sig==signature(c,t,m)]
    return matches[0] if len(matches)==1 else None

SR=22050;HOP=2756;FR=SR/HOP;NFFT=8192
# template score is not calibrated chord confidence.
TEMPLATES=np.asarray([[1. if (p-r)%12 in QUALITY[q] else 0. for p in range(12)] for r in range(12) for q in Q])
TEMPLATES/=np.linalg.norm(TEMPLATES,axis=1,keepdims=True)
PROFILES=np.asarray([[6.35,2.23,3.48,2.33,4.38,4.09,2.52,5.19,2.39,3.66,2.29,2.88],[6.33,2.68,3.52,5.38,2.60,3.53,2.54,4.75,3.98,2.69,3.34,3.17]])
def norm(x):
    n=np.linalg.norm(x,axis=-1,keepdims=True)
    return np.divide(x,n,out=np.zeros_like(x),where=n>1e-10)
def extract(x):
    import librosa
    x=np.asarray(x,dtype=float)
    if x.ndim!=1 or not np.isfinite(x).all() or not SR<=len(x)<=600*SR or np.sqrt(np.mean(x*x))<1e-5:return None
    n=round(len(x)/HOP)
    power=np.abs(librosa.stft(x,n_fft=NFFT,hop_length=HOP))**2
    chroma=norm(librosa.feature.chroma_stft(S=power,sr=SR,n_fft=NFFT,hop_length=HOP,tuning=0.,norm=None).T[:n])
    freq=np.fft.rfftfreq(NFFT,1/SR)
    low=power*((freq>=55)&(freq<=350))[:,None]
    bass=norm(librosa.feature.chroma_stft(S=low,sr=SR,n_fft=NFFT,hop_length=HOP,tuning=0.,norm=None).T[:n])
    fit=.85*(chroma@TEMPLATES.T)+.15*np.repeat(bass,len(Q),axis=1)
    fit=np.exp((fit-fit.max(axis=1,keepdims=True))/.055)
    post=norm(fit).reshape(n,12,len(Q))
    labels=fit.argmax(axis=1)
    labels=[(int(i//len(Q)),Q[int(i%len(Q))]) for i in labels]
    return dict(chroma=chroma,bass=bass,post=post,labels=labels)
def key_hypotheses(f):
    v=norm(f["chroma"].mean(axis=0,keepdims=True))[0]
    rows=[]
    for k in range(12):
        for m,mode in enumerate(("major","minor")):
            score=float(v@norm(np.roll(PROFILES[m],k)[None,:])[0])
            rows.append(dict(tonic=k,mode=mode,score=score))
    return sorted(rows,key=lambda r:r["score"],reverse=True)[:3]
def representation(f,key):
    k=key["tonic"]
    # Collapse runs to recover harmonic context at chord changes, then expand.
    labels=f["labels"];runs=[];indices=[]
    for chord in labels:
        if not runs or chord!=runs[-1]:runs.append(chord)
        indices.append(len(runs)-1)
    roles=functions(runs,k,key["mode"])
    one=np.eye(len(ROLE))[[ROLE.index(roles[i]["role"]) for i in indices]]
    return (norm(np.roll(f["post"],-k,axis=1).reshape(len(labels),-1)),
            np.roll(f["chroma"],-k,axis=1),np.roll(f["bass"],-k,axis=1),one)
def sliding(t,r):
    if len(t)<len(r):return np.empty(0)
    return sum(signal.fftconvolve(t[:,i],r[::-1,i],mode="valid") for i in range(t.shape[1]))/len(r)
def scores(ref,target):
    # Equal-length half-segment comparisons; each modality stays inspectable.
    return [sliding(t,r) for t,r in zip(target,ref)]
def review(reference_features,target_audio,starts,old):
    if old["sections"] or old["reason"] in ("invalid_input","invalid_template","ambiguous_cover","search_budget_exceeded","silent_template"):
        return old
    t=extract(target_audio)
    if t is None or reference_features is None:return old
    rk=key_hypotheses(reference_features);tk=key_hypotheses(t)
    nt=len(t["labels"]);size=round(6*FR);half=size//2
    candidates=[]
    for a in rk:
        for b in tk:
            if a["mode"]!=b["mode"]:continue
            r=representation(reference_features,a);u=representation(t,b)
            table={}
            for k,s in starts.items():
                j=round(s*FR)
                if j<0 or j+size>len(r[0]):continue
                chord_labels=reference_features["labels"][j:j+size]
                if len(set(chord_labels[:half]))<2 or len(set(chord_labels[half:]))<2:continue
                q1=tuple(v[j:j+half] for v in r);q2=tuple(v[j+half:j+size] for v in r)
                first=scores(q1,u);second=scores(q2,u)
                if nt<size:continue
                count=nt-size+1
                first=np.asarray([v[:count] for v in first]);second=np.asarray([v[half:half+count] for v in second])
                weight=np.asarray([.55,.20,.15,.10])[:,None]
                z=np.minimum((first*weight).sum(axis=0),(second*weight).sum(axis=0))
                table[k]=(z,first,second)
            if len(table)!=len(starts):continue
            for k,(z,f,g) in table.items():
                # Both 3-second halves, chroma, bass and chord-role support.
                # A functional resemblance alone never fills an unknown section.
                for j in np.flatnonzero((z>=.78)&(f[0]>=.78)&(g[0]>=.78)&(f[1]>=.78)&(g[1]>=.78)&(f[2]>=.55)&(g[2]>=.55)&(f[3]>=.55)&(g[3]>=.55)):
                    rival=max((float(np.max(v[0][max(0,j-1):min(len(z),j+2)])) for l,v in table.items() if l!=k),default=-1.)
                    margin=float(z[j])-rival
                    if margin>=.08:
                        candidates.append(dict(section=k,start=int(j),score=float(z[j]),margin=margin,keys=[a,b]))
    valid=[]
    for h in sorted(candidates,key=lambda x:x["score"],reverse=True):
        if not any(z[2]["section"]==h["section"] and abs(z[0]-h["start"])<=2 for z in valid):
            valid.append((h["start"],h["start"]+size,h))
    for v in old.get("partial_sections",[]):
        s=round(v["start"]*FR)
        if not any(h[2]["section"]==v["section"] and abs(h[0]-s)<=2 for h in valid):
            valid.append((s,s+size,dict(section=v["section"],start=s,score=None,margin=v["margin"],keys=None)))
    paths=[];visits=0;budget=False;tol=round(.25*FR)
    def walk(end,rows):
        nonlocal visits,budget
        visits+=1
        if visits>20000:budget=True;return
        if budget or len(paths)>1 or len(rows)>55:return
        if rows and abs(end-nt)<=tol:paths.append(tuple(rows));return
        for h in valid:
            if abs(h[0]-end)<=tol and h[1]>end+FR:walk(h[1],rows+[h])
    walk(0,[])
    if budget or len(paths)>1:return dict(reason="functional_ambiguous",sections=[],projectionAuthority=False,requiresReview=True)
    if len(paths)!=1:return old
    counts={};rows=[]
    for a,b,h in paths[0]:
        k=h["section"];counts[k]=counts.get(k,0)+1
        rows.append(dict(section=k,start=a/FR,end=b/FR,occurrence=counts[k],score=h["score"],margin=h["margin"],keys=h["keys"],status="functional_review"))
    return dict(reason="review_only",sections=rows,projectionAuthority=False,requiresReview=True)
