"""V336: boundary-aware target repetition; V329 and V317 remain first routes.
Six-second fixture sections, not general-purpose segmentation. No lyric authority.
"""
import hashlib,json,time,sys
from pathlib import Path
import numpy as np
from scipy.io import wavfile
import librosa,libsonare
sys.path.insert(0,str(Path("historical-input/tools/jabesengine/candidates").resolve()))
from shared_backing_matcher import prepare,SharedBackingMatcher
from scipy.signal import find_peaks
from v317_occurrence_review import occurrence_review
from v329_chord_adapter import dsp,validate,W,SR
ENG=("chordotomy_dsp","libsonare")
STEP=.05;SIZE=120;TOL=.12
def labels(seg,t):
    if not seg:return np.full(len(t),"N",dtype="U32")
    a=np.array([v[0] for v in seg]);b=np.array([v[1] for v in seg]);c=np.array([v[2] for v in seg]);i=np.searchsorted(a,t,side="right")-1;z=np.clip(i,0,len(c)-1)
    return np.where((i>=0)&(t<b[z]),c[z],"N")
def roots(a):return np.array([v.split(":")[0] for v in a])
def extract(y,name):
    path=W/(name+".wav");wavfile.write(path,SR,(np.clip(y,-1,1)*32767).astype(np.int16))
    _,pcm=wavfile.read(path);y=pcm.astype(np.float32)/32768
    a=dsp(y,path);validate(a["segments"],len(y)/SR)
    b=np.asarray(libsonare.detect_beats(y,SR),dtype=float)
    for v in (np.asarray(a["beats"],dtype=float),b):
        if v.ndim!=1 or not np.isfinite(v).all() or np.any(np.diff(v)<=0):raise ValueError("invalid beat sequence")
    return dict(segments=a["segments"],beats={ENG[0]:np.asarray(a["beats"]),ENG[1]:b})
def crop(m,s):
    return dict(chords=labels(m["segments"],s+(np.arange(SIZE)+.5)*STEP),beats={k:m["beats"][k][(m["beats"][k]>=s)&(m["beats"][k]<s+6)]-s for k in ENG})
def transitions(c):
    r=roots(c);return [(i*STEP,r[i-1],r[i]) for i in range(1,len(r)) if r[i]!=r[i-1] and "N" not in (r[i],r[i-1])]
def beat_check(a,b,offset):
    b=b[(b>=offset)&(b<offset+6)]-offset
    if len(a)<6 or len(b)<6:return None
    d=abs(a[:,None]-b[None,:]);j=d.argmin(axis=1);i=d.argmin(axis=0)
    pairs=[(x,b[y]) for ix,(x,y) in enumerate(zip(a,j)) if i[y]==ix and d[ix,y]<=TOL]
    if len(pairs)<.8*max(len(a),len(b)) or any(sum(lo<=x<hi for x,y in pairs)<3 for lo,hi in [(0,3),(3,6)]):return None
    return float(np.median([y-x for x,y in pairs]))
def candidate(q,t,start):
    a=q["chords"];b=t["chords"][start:start+SIZE]
    if len(b)!=SIZE:return None
    ar,br=roots(a),roots(b);known=(ar!="N")&(br!="N")
    rr=[float(np.mean((known&(ar==br))[i:i+60])) for i in (0,60)]
    ee=[float(np.mean((known&(a==b))[i:i+60])) for i in (0,60)]
    common=[(x,y) for x,p,r in transitions(a) for y,s,v in transitions(b) if p==s and r==v and abs(x-y)<=.2]
    if min(rr)<.65 or min(ee)<.5 or not common:return None
    phase=[beat_check(q["beats"][k],t["beats"][k],start*STEP) for k in ENG]
    if any(x is None for x in phase) or abs(phase[0]-phase[1])>.08:return None
    return dict(score=float(.65*np.mean(rr)+.35*np.mean(ee)),roots=rr,exact=ee,cadences=len(common),phase=phase)
def repeat_hits(hits,wave):
    # Interior acoustic windows avoid treating coarse harmonic boundaries
    # as sample-exact. No target layout or expected section labels supplied.
    rate=SharedBackingMatcher.rate
    n=3*rate; size=6*rate; pad=round(.15*rate); core=size-2*pad
    y=np.asarray(wave,dtype=float)
    if len(y)<size or not np.isfinite(y).all():return []
    matcher=SharedBackingMatcher(y)
    seeds=[];expanded=[];rejected={}
    def reject(k):rejected[k]=rejected.get(k,0)+1
    def sim(a,b):
        den=np.linalg.norm(a)*np.linalg.norm(b)
        return float(a@b/den) if den>1e-8 else 0.
    for h in hits:
        j=round(h["start"]*rate)+pad
        if j<0 or j+core>len(y):continue
        z=matcher.scores(y[j:j+n])
        if z is not None:seeds.append((h,j,z))
    if not seeds or len(seeds)>128:return []
    for h,j,z in seeds:
        peaks=find_peaks(z,height=.95,distance=rate//2)[0].tolist()
        for i in (0,len(y)-core):
            if 0<=i<len(z) and z[i]>=.95:peaks.append(i)
        if len(peaks)>80:reject("peak_budget");continue
        for i in set(peaks):
            start=(i-pad)/rate
            if i+core>len(y) or start<-.12 or start+6>len(y)/rate+.12:
                reject("edge");continue
            if abs(i-j)<size-round(.25*rate):continue
            held=sim(y[j+n:j+core],y[i+n:i+core])
            edges=np.linspace(0,core,7,dtype=int)
            seconds=[sim(y[j+a:j+b],y[i+a:i+b]) for a,b in zip(edges[:-1],edges[1:])]
            rival=max((float(np.max(v[max(0,i-rate//8):min(len(v),i+rate//8+1)],initial=-1.)) for l,_,v in seeds if l["section"]!=h["section"]),default=-1.)
            if held<.95:reject("heldout");continue
            if min(seconds)<.90:reject("local");continue
            if z[i]-rival<.08:reject("rival");continue
            if any(g["section"]!=h["section"] and min(g["start"]+6,start+6)-max(g["start"],start)>.25 for g in hits):
                reject("conflict");continue
            v=dict(section=h["section"],start=start,source="verified_target_interior_repetition",seed_start=h["start"],seed_source=h["source"],discovery=float(z[i]),heldout=held,min_second=min(seconds),margin=float(z[i]-rival),verified_interior_seconds=core/rate)
            if not any(g["section"]==v["section"] and abs(g["start"]-v["start"])<=.25 for g in hits+expanded):expanded.append(v)
    print("V337_INTERIOR "+json.dumps(dict(rejected=rejected,additions=expanded),allow_nan=False),flush=True)
    return expanded

# V332 diagnostic features reused; independent experimental gate, not calibrated.
HOP=441;DT=HOP/SR;N=300;PAD=10;CORE=N-2*PAD
def br_features(x):
    a=np.abs(librosa.stft(x,n_fft=4096,hop_length=HOP))
    f=librosa.fft_frequencies(sr=SR,n_fft=4096)
    # Absolute bass register rather than octave-folded chord labels.
    bins=55*2**(np.arange(37)/12)
    bass=np.array([np.sqrt(np.sum(a[(f>=l/2**(1/24))&(f<l*2**(1/24))]**2,axis=0)) for l in bins])
    bass=np.log1p(bass)
    bass/=np.maximum(np.linalg.norm(bass,axis=0,keepdims=True),1e-8)
    # Multiband transient envelope, insensitive to constant sustained energy.
    bands=[40,100,200,400,800,1600,3200,6400,10000]
    energy=np.array([np.log1p(np.sum(a[(f>=l)&(f<h)],axis=0)) for l,h in zip(bands[:-1],bands[1:])])
    flux=np.maximum(0,np.diff(energy,axis=1,prepend=energy[:,:1]))
    return [bass.T,flux.T]
def br_scores(q,t):
    # Discovery and held-out halves scored separately. No expected position.
    win=np.lib.stride_tricks.sliding_window_view(t,CORE,axis=0).transpose(0,2,1)
    out=[]
    for lo,hi in ((0,CORE//2),(CORE//2,CORE)):
        a=q[lo:hi]; b=win[:,lo:hi,:]
        a=a-a.mean(axis=0,keepdims=True)
        b=b-b.mean(axis=1,keepdims=True)
        den=np.linalg.norm(a)*np.sqrt(np.sum(b*b,axis=(1,2)))
        out.append(np.divide(np.einsum("ij,kij->k",a,b),den,out=np.zeros(len(b)),where=den>1e-8))
    return np.stack(out,axis=1)
def br_rank(ref,t,starts):
    tables={}
    for k,start in starts.items():
        j=round(start/DT)+PAD
        z=np.concatenate([br_scores(a[j:j+CORE],b) for a,b in zip(ref,t)],axis=1)
        tables[k]=z
    return tables

def br_hits(ref_audio,target_audio,starts):
    global br_reference_cache
    if br_reference_cache is None:br_reference_cache=br_features(ref_audio)
    tables=br_rank(br_reference_cache,br_features(target_audio),starts)
    out=[]
    for k,z in tables.items():
        # Discovery uses first half of each view, then checks the held-out half.
        discover=np.minimum(z[:,0],z[:,2]); joint=z.min(axis=1)
        idx=set(find_peaks(discover,distance=10)[0].tolist()+[0,len(z)-1,int(np.argmax(discover))])
        for i in sorted(idx,key=lambda i:discover[i],reverse=True):
            start=(i-PAD)*DT
            if start<-.12 or start+6>len(target_audio)/SR+.12:continue
            if discover[i]<.30 or min(z[i,1],z[i,3])<.30:continue
            rival=max((float(v[max(0,i-6):min(len(v),i+7)].min(axis=1).max()) for l,v in tables.items() if l!=k),default=-1)
            if joint[i]-rival<.15:continue
            if any(h["section"]==k and abs(h["start"]-start)<=.25 for h in out):continue
            out.append(dict(section=k,start=start,source="bass_rhythm_experimental",score=float(joint[i]),margin=float(joint[i]-rival),views=z[i].tolist()))
    return out
br_reference_cache=None

def fuse(ref,t,old,wave,ref_audio,target_audio,starts):
    # Only invoke for unresolved valid waveform inputs. No target truth supplied.
    if old["sections"]:return old
    if old["reason"] in ("ambiguous_cover","invalid_input","invalid_template","silent_template","search_budget_exceeded"):return old
    tables={k:{j:v for j in range(len(t["chords"])-SIZE+1) if (v:=candidate(q,t,j)) is not None} for k,q in ref.items()}
    hits=[]
    for k,table in tables.items():
        for j,v in sorted(table.items(),key=lambda x:x[1]["score"],reverse=True):
            rivals=[s["score"] for l,tab in tables.items() if l!=k for i,s in tab.items() if abs(i-j)<=5]
            if rivals and v["score"]-max(rivals)<.1:continue
            if not any(h["section"]==k and abs(h["start"]-j*STEP)<=.25 for h in hits):hits.append(dict(section=k,start=j*STEP,source="harmonic_metric",**v))
    prior=old.get("partial_sections",[])
    for p in prior:
        hits=[h for h in hits if not(h["section"]==p["section"] and abs(h["start"]-p["start"])<=.25)]
        hits.append(dict(section=p["section"],start=p["start"],source="V317"))
    hits=[h for h in hits if all(min(h["start"]+6,p["end"])-max(h["start"],p["start"])<=.25 or (h["section"]==p["section"] and abs(h["start"]-p["start"])<=.25) for p in prior)]
    paths=[];visits=0;budget=False
    def walk(end,seq):
        nonlocal visits,budget
        visits+=1
        if visits>20000:budget=True;return
        if budget or len(paths)>1:return
        if seq and abs(end-len(t["chords"])*STEP)<=.25:
            if all(any(h["section"]==p["section"] and abs(h["start"]-p["start"])<=.25 for h in seq) for p in prior):paths.append(seq)
            return
        for h in hits:
            if abs(h["start"]-end)<=.25 and h["start"]+6>end+1:walk(h["start"]+6,seq+[h])
    walk(0,[])
    if len(paths)==1 and not budget:
        return dict(reason="cooperative_review",sections=paths[0],projectionAuthority=False,requiresReview=True)
    if budget or len(paths)>1:return old
    additions=repeat_hits(hits,wave)
    print("V337_REPETITION "+json.dumps(dict(seeds=hits,additions=additions),allow_nan=False),flush=True)
    if additions:
        hits.extend(additions);paths.clear();visits=0;budget=False
        walk(0,[])
        if len(paths)==1 and not budget:
            return dict(reason="cooperative_interior_repetition_review",sections=paths[0],projectionAuthority=False,requiresReview=True)
        if budget or len(paths)>1:return old
    # Only unresolved non-ambiguous cases reach this additional specialist.
    bh=br_hits(ref_audio,target_audio,starts)
    print("V337_BASS_RHYTHM "+json.dumps(bh,allow_nan=False),flush=True)
    for h in bh:
        if any(g["section"]==h["section"] and abs(g["start"]-h["start"])<=.25 for g in hits):continue
        if any(g["section"]!=h["section"] and min(g["start"]+6,h["start"]+6)-max(g["start"],h["start"])>.25 for g in hits):continue
        hits.append(h)
    paths.clear();visits=0;budget=False
    walk(0,[])
    if len(paths)!=1 or budget:return old
    return dict(reason="cooperative_bass_rhythm_review",sections=paths[0],projectionAuthority=False,requiresReview=True)
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(n):
    p=Path("media")/(n+".ogg");assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes[n]
    x,sr=librosa.load(p,sr=SR,mono=True);assert sr==SR
    return x.astype(np.float64)
x,y=load("choral"),load("instrumental");ref=prepare(x,SR);t0=time.perf_counter();maps=None;rows=[]
for group,start in enumerate((20.,39.,160.,180.)):
    starts={k:start+6*i for i,k in enumerate("ABC")}
    clips={}
    for k,s in {**starts,"U":12.}.items():
        j=round((s-.1535625)*SR);clips[k]=y[j:j+6*SR]
    for case,seq,negative in [("plain","ABC",False),("repeated","ABACB",False),("reordered","CAB",False),("omitted","AC",False),("unknown","AUC",True),("reversed","ABC",True),("silence","ABC",True),("ambiguous","A",True)]:
        a=np.concatenate([clips[k] for k in seq])
        if case=="reversed":a=a[::-1].copy()
        if case=="silence":a=np.zeros_like(a)
        ss=starts if case!="ambiguous" else {"A":starts["A"],"B":starts["A"]}
        old=occurrence_review(ref,prepare(a,SR),ss);z=old;error=None;deep=False
        if not old["sections"] and np.sqrt(np.mean(a*a))>=1e-5 and old["reason"] not in ("ambiguous_cover","invalid_input","invalid_template","silent_template","search_budget_exceeded"):
            deep=True
            try:
                if maps is None:maps=extract(x,"reference")
                q={k:crop(maps,v) for k,v in ss.items()}
                m=extract(a,f"g{group}-{case}")
                t=dict(chords=labels(m["segments"],(np.arange(round(len(a)/SR/STEP))+.5)*STEP),beats=m["beats"])
                z=fuse(q,t,old,prepare(a,SR),x,a,ss)
            except Exception as e:error=type(e).__name__+": "+str(e)[:600]
        got=[r["section"] for r in z["sections"]];exact=not negative and got==list(seq)
        err=max((abs(r["start"]-6*i) for i,r in enumerate(z["sections"])),default=None) if exact else None
        assert not z["projectionAuthority"]
        rows.append(dict(group=group,case=case,negative=negative,actual=got,reason=z["reason"],boundary_ok=exact and err<=.25,error=err,wrong=bool(got) and not exact,old_full=bool(old["sections"]),old_actual=[r["section"] for r in old["sections"]],old_boundary_ok=(not negative and [r["section"] for r in old["sections"]]==list(seq) and max((abs(r["start"]-6*i) for i,r in enumerate(old["sections"])),default=999.)<=.25),deep_invoked=deep,engine_error=error))
        print("V337_CASE "+json.dumps(rows[-1],allow_nan=False),flush=True)
report=dict(real_audio=True,controlled_edits=True,independent_song_truth=False,projectionAuthority=False,source_sha256=hashes,complete=sum(r["boundary_ok"] for r in rows),new_complete=sum(r["boundary_ok"] and not r["old_full"] for r in rows),old_preserved=sum(r["boundary_ok"] and r["old_full"] for r in rows),negative_rejected=sum(r["negative"] and not r["actual"] for r in rows),wrong=sum(r["wrong"] for r in rows),deep_invocations=sum(r["deep_invoked"] for r in rows),errors=sum(r["engine_error"] is not None for r in rows),seconds=time.perf_counter()-t0,rows=rows)
Path("evidence/v337").mkdir(parents=True,exist_ok=True);Path("evidence/v337/report.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V337_GATE "+json.dumps({k:v for k,v in report.items() if k!="rows"},allow_nan=False),flush=True)
# Freeze thresholds from V336; test new non-overlapping excerpts of the same pair.
# This is a same-recording holdout, not a composition-independent validation.
baseline=sum(r["old_boundary_ok"] for r in rows)
preserved=sum(r["old_boundary_ok"] and r["boundary_ok"] for r in rows)
print("V337_HOLDOUT "+json.dumps(dict(baseline=baseline,preserved=preserved,complete=report["complete"],new_complete=sum(r["boundary_ok"] and not r["old_boundary_ok"] for r in rows),negative_rejected=report["negative_rejected"],wrong=report["wrong"],errors=report["errors"],same_recording_holdout=True,projectionAuthority=False)),flush=True)
assert len(rows)==32 and preserved==baseline and report["negative_rejected"]==16 and report["wrong"]==0 and report["errors"]==0 and report["complete"]>=12,report
