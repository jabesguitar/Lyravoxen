"""V325 CPU comparison: native libsonare, Chordotomy DSP, existing V323.
Generated original fixtures with known chords and beat grid; MEC audio pair
is separate inter-recording diagnostic, not a human chord/lyric ground truth.
No cloud calls, no model weights, no production or projection authority.
"""
import os
for k in ("OPENBLAS_NUM_THREADS","OMP_NUM_THREADS","MKL_NUM_THREADS","NUMBA_NUM_THREADS"):os.environ[k]="1"
from pathlib import Path
import hashlib,json,time,subprocess,sys,traceback
import numpy as np
from scipy.io import wavfile
import librosa,libsonare,mir_eval
from v323_functional_harmony import extract,key_hypotheses,FR
SR=22050
P=Path("evidence/v325");P.mkdir(parents=True,exist_ok=True)
W=Path("v325-fixtures");W.mkdir(exist_ok=True)
NOTES="C C# D D# E F F# G G# A A# B".split()
QUALITY={"maj":(0,4,7),"min":(0,3,7),"7":(0,4,7,10),"maj7":(0,4,7,11),"min7":(0,3,7,10),"hdim7":(0,3,6,10)}
SEQ={"major":[(0,"maj"),(5,"maj"),(2,"min7"),(7,"7"),(0,"maj"),(4,"7"),(9,"min"),(5,"maj"),(7,"7"),(0,"maj")],
     "minor":[(0,"min"),(5,"min"),(2,"hdim7"),(7,"7"),(0,"min"),(8,"maj"),(3,"maj"),(5,"min"),(7,"7"),(0,"min")]}
def make(key,mode,variant):
    rng=np.random.default_rng(325+key+12*(mode=="minor")+24*variant)
    beat=.5 if variant==0 else .6
    dur=4*beat
    n=round(dur*SR);tt=np.arange(n)/SR
    chords=[];x=[]
    for i,(d,q) in enumerate(SEQ[mode]):
        root=(key+d)%12;chords.append((i*dur,(i+1)*dur,NOTES[root]+":"+q))
        notes=[48+root+k for k in QUALITY[q]]
        # Variant changes timbre/voicing, tempo, adds an independent guide note,
        # never provides chord labels to analyzers.
        if variant:notes=notes[1:]+[notes[0]+12]
        y=np.zeros(n)
        for j,m in enumerate(notes):
            f=440*2**((m-69)/12);phase=rng.uniform(0,2*np.pi)
            a=np.sin(2*np.pi*f*tt+phase)
            if variant:a+=.22*np.sin(4*np.pi*f*tt+phase)
            y+=.08*a
        f=440*2**((36+root-69)/12)
        y+=.14*np.sin(2*np.pi*f*tt)
        if variant:
            f=440*2**((72+root+QUALITY[q][1]-69)/12)
            y+=.045*np.sin(2*np.pi*f*tt)*(np.sin(np.pi*tt/dur)**2)
        env=np.minimum(1,tt/.025)*np.minimum(1,(dur-tt)/.035).clip(0,1)
        y*=env
        for b in range(4):
            j=round(b*beat*SR);nn=round(.035*SR)
            y[j:j+nn]+=(.045 if b else .09)*rng.normal(size=nn)*np.exp(-np.arange(nn)/180)
        x.append(y)
    return np.concatenate(x).astype(np.float32),chords,beat
def validate(seg,duration):
    if not seg:raise ValueError("empty timeline")
    last=0.
    for a,b,c in seg:
        if not np.isfinite([a,b]).all() or a<-.001 or b<=a or a<last-.01 or b>duration+.15:
            raise ValueError("invalid timeline")
        mir_eval.chord.encode(c);last=b
    return seg
def native(y,path):
    t=time.perf_counter()
    k=libsonare.detect_key(y,SR)
    ch=libsonare.detect_chords(y,SR,use_triads_only=False,detect_inversions=True)
    beats=libsonare.detect_beats(y,SR)
    down=libsonare.detect_downbeats(y,SR)
    aliases={"major":"maj","minor":"min","dominant7":"7","major7":"maj7","minor7":"min7","diminished":"dim","half_diminished7":"hdim7","augmented":"aug","diminished7":"dim7","maj":"maj","min":"min","7":"7","maj7":"maj7","min7":"min7","hdim7":"hdim7","dim7":"dim7","sus4":"sus4","sus2":"sus2","dim":"dim","aug":"aug"}
    out=[];unknown=set()
    for c in ch.chords:
        if c.name in ("N.C.","N",""):label="N"
        elif c.quality in aliases:label=c.root_name+":"+aliases[c.quality]
        else:
            unknown.add(c.quality);label="N"
        out.append((float(c.start_sec),float(c.end_sec),label))
    return dict(segments=out,key=k.name,beats=np.asarray(beats).tolist(),downbeats=np.asarray(down).tolist(),unknown_qualities=sorted(unknown),seconds=time.perf_counter()-t)
def dsp(y,path):
    t=time.perf_counter();out=W/(path.stem+".chords.json")
    p=subprocess.run([str(Path(".chordotomy-venv/bin/chordotomy").resolve()),"analyze",str(path),"-o",str(out),"--engine","dsp"],capture_output=True,text=True,timeout=90)
    if p.returncode!=0:raise RuntimeError(p.stderr[-1200:])
    d=json.loads(out.read_text())
    seg=[(float(c["start_time"]),float(c["end_time"]),c["chord"]) for c in d["segments"]]
    # mir_eval does not accept every extended label; report unscorable labels separately.
    unknown=set()
    for i,(a,b,c) in enumerate(seg):
        try:mir_eval.chord.encode(c)
        except Exception:unknown.add(c);seg[i]=(a,b,"N")
    return dict(segments=seg,key=d["global_key"]["label"],beats=d["beats"],downbeats=[],unknown_qualities=sorted(unknown),seconds=time.perf_counter()-t)
def baseline(y,path):
    t=time.perf_counter();f=extract(y)
    if f is None:return dict(segments=[(0.,len(y)/SR,"N")],key=None,beats=[],downbeats=[],seconds=time.perf_counter()-t)
    k=key_hypotheses(f)[0];s=[];labels=f["labels"]
    aliases={"m7":"min7"}
    for i,(r,q) in enumerate(labels):
        a=i/FR;b=min((i+1)/FR,len(y)/SR);c=NOTES[r]+":"+aliases.get(q,q)
        if b<=a:continue
        if s and s[-1][2]==c:s[-1]=(s[-1][0],b,c)
        else:s.append((a,b,c))
    return dict(segments=s,key=NOTES[k["tonic"]]+" "+k["mode"],beats=[],downbeats=[],seconds=time.perf_counter()-t)
engines={"v323":baseline,"libsonare":native,"chordotomy_dsp":dsp}
def label_at(seg,t):
    return next((c for a,b,c in seg if a<=t<b),"N")
def score(seg,truth):
    # Uniform 20ms samples over all annotated duration, including errors at transitions.
    ts=np.arange(.01,truth[-1][1],.02)
    a=[label_at(truth,t) for t in ts];b=[label_at(seg,t) for t in ts]
    return {k:float(np.mean(getattr(mir_eval.chord,k)(a,b)==1)) for k in ("root","majmin","sevenths")}
def run(name,y,truth=None,key=None,beat=None):
    path=W/(name+".wav");wavfile.write(path,SR,(np.clip(y,-1,1)*32767).astype(np.int16))
    # All engines receive the exact decoded PCM that the file-based engine receives.
    _,pcm=wavfile.read(path);y=pcm.astype(np.float32)/32768
    out={}
    for k,fn in engines.items():
        try:
            z=fn(y,path);validate(z["segments"],len(y)/SR)
            if truth is not None:
                z["metrics"]=score(z["segments"],truth)
                r=key[0];m=key[1]
                z["key_exact"]=z["key"] in (NOTES[r]+" "+m,NOTES[r]+":"+("maj" if m=="major" else "min"))
                z["speed_x"]=(len(y)/SR)/max(z["seconds"],1e-9)
            out[k]=z
        except Exception as e:out[k]={"error":type(e).__name__+": "+str(e)[:800]}
        print("V325_CASE "+json.dumps(dict(name=name,engine=k,**{a:b for a,b in out[k].items() if a not in ("segments","beats","downbeats")}),allow_nan=False),flush=True)
    return out
rows={}
# 24 known keys × two arrangements = 48 original generated audio fixtures.
for mode in SEQ:
    for k in range(12):
        for v in (0,1):
            y,t,b=make(k,mode,v)
            name=f"{mode}-{k}-{v}";rows[name]=run(name,y,t,(k,mode),b)
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
real={}
for name,sha in hashes.items():
    p=Path("media")/(name+".ogg");assert hashlib.sha256(p.read_bytes()).hexdigest()==sha
    y,sr=librosa.load(p,sr=SR,mono=True);assert sr==SR
    real[name]=run("mec-"+name,y)
# Prior offset only used AFTER inference to diagnose agreement. Not chord correctness.
agreement={}
for k in engines:
    a=real["choral"][k];b=real["instrumental"][k]
    if "segments" in a and "segments" in b:
        ts=np.arange(1, min(a["segments"][-1][1],b["segments"][-1][1])-1,.02)
        r=[label_at(a["segments"],t) for t in ts]
        q=[label_at(b["segments"],t-.1535625) for t in ts]
        agreement[k]={m:float(np.mean(getattr(mir_eval.chord,m)(r,q)==1)) for m in ("root","majmin","sevenths")}
summary={}
for k in engines:
    ok=[r[k] for r in rows.values() if "metrics" in r[k]]
    summary[k]=dict(completed=len(ok),total=len(rows),key_exact=sum(r["key_exact"] for r in ok),
        average={m:float(np.mean([r["metrics"][m] for r in ok])) for m in ("root","majmin","sevenths")} if ok else {},
        median_speed_x=float(np.median([r["speed_x"] for r in ok])) if ok else None,
        real_pair_agreement=agreement.get(k),real_pair_completed=all("segments" in r[k] for r in real.values()))
report=dict(engines=summary,synthetic_cases=len(rows),source_hashes=hashes,real_pair_ground_truth=False,projectionAuthority=False,rows=rows,real=real)
(P/"report.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V325_SUMMARY "+json.dumps(summary,allow_nan=False),flush=True)
# Completion only. Performance/accuracy must be compared; no automatic promotion.
assert all(s["completed"]==len(rows) and s["real_pair_completed"] for s in summary.values()),"incomplete benchmark"
