"""V331: boundary-aware target repetition; V329 and V317 remain first routes.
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
    print("V331_INTERIOR "+json.dumps(dict(rejected=rejected,additions=expanded),allow_nan=False),flush=True)
    return expanded

def fuse(ref,t,old,wave):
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
    print("V331_REPETITION "+json.dumps(dict(seeds=hits,additions=additions),allow_nan=False),flush=True)
    if not additions:return old
    hits.extend(additions);paths.clear();visits=0;budget=False
    walk(0,[])
    if len(paths)!=1 or budget:return old
    return dict(reason="cooperative_interior_repetition_review",sections=paths[0],projectionAuthority=False,requiresReview=True)
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(n):
    p=Path("media")/(n+".ogg");assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes[n]
    x,sr=librosa.load(p,sr=SR,mono=True);assert sr==SR
    return x.astype(np.float64)
x,y=load("choral"),load("instrumental");ref=prepare(x,SR);t0=time.perf_counter();maps=None;rows=[]
for group,start in enumerate((58.,89.,112.,138.)):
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
                z=fuse(q,t,old,prepare(a,SR))
            except Exception as e:error=type(e).__name__+": "+str(e)[:600]
        got=[r["section"] for r in z["sections"]];exact=not negative and got==list(seq)
        err=max((abs(r["start"]-6*i) for i,r in enumerate(z["sections"])),default=None) if exact else None
        assert not z["projectionAuthority"]
        rows.append(dict(group=group,case=case,negative=negative,actual=got,reason=z["reason"],boundary_ok=exact and err<=.25,error=err,wrong=bool(got) and not exact,old_full=bool(old["sections"]),deep_invoked=deep,engine_error=error))
        print("V331_CASE "+json.dumps(rows[-1],allow_nan=False),flush=True)
report=dict(real_audio=True,controlled_edits=True,independent_song_truth=False,projectionAuthority=False,source_sha256=hashes,complete=sum(r["boundary_ok"] for r in rows),new_complete=sum(r["boundary_ok"] and not r["old_full"] for r in rows),old_preserved=sum(r["boundary_ok"] and r["old_full"] for r in rows),negative_rejected=sum(r["negative"] and not r["actual"] for r in rows),wrong=sum(r["wrong"] for r in rows),deep_invocations=sum(r["deep_invoked"] for r in rows),errors=sum(r["engine_error"] is not None for r in rows),seconds=time.perf_counter()-t0,rows=rows)
Path("evidence/v331").mkdir(parents=True,exist_ok=True);Path("evidence/v331/report.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V331_GATE "+json.dumps({k:v for k,v in report.items() if k!="rows"},allow_nan=False),flush=True)
prior={(3,"plain"),(3,"reordered")}
assert all(r["boundary_ok"] for r in rows if (r["group"],r["case"]) in prior), "V329 gains regressed"
assert report["old_preserved"]==10 and report["negative_rejected"]==16 and report["wrong"]==0 and report["errors"]==0 and report["complete"]>=13,report
