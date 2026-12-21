"""V332 independent diagnostic: bass motion + spectral-flux rhythm.
Controlled audio edits only; no new recognitions, no projection authority.
The truth sequence is used exclusively after ranking, for evaluation.
"""
import hashlib,json,time
from pathlib import Path
import numpy as np
import librosa
from scipy.signal import find_peaks
SR=22050; HOP=441; DT=HOP/SR; N=300; PAD=10; CORE=N-2*PAD
HASH={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(n):
    p=Path("media")/(n+".ogg")
    assert hashlib.sha256(p.read_bytes()).hexdigest()==HASH[n]
    return librosa.load(p,sr=SR,mono=True)[0].astype(np.float64)
def features(x):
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
def scores(q,t):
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
def rank(ref,t,starts):
    tables={}
    for k,start in starts.items():
        j=round(start/DT)+PAD
        z=np.concatenate([scores(a[j:j+CORE],b) for a,b in zip(ref,t)],axis=1)
        tables[k]=z
    return tables
def summary(tables,seq,negative):
    # Evaluation only. A high rank is not proof of section identity.
    peaks=[]
    for k,z in tables.items():
        s=z.min(axis=1)
        idx=set(find_peaks(s,distance=25)[0].tolist()+[0,len(s)-1,int(np.argmax(s))])
        for i in sorted(idx,key=lambda i:s[i],reverse=True)[:5]:
            peaks.append(dict(label=k,start=round((i-PAD)*DT,3),joint=float(s[i]),views=z[i].tolist()))
    peaks=sorted(peaks,key=lambda p:p["joint"],reverse=True)[:8]
    expected=[]
    if not negative:
        for n,k in enumerate(seq):
            center=n*N+PAD
            a=max(0,center-6);b=min(len(tables[k]),center+7)
            if b<=a:continue
            z=tables[k][a:b]; i=int(np.argmax(z.min(axis=1)))
            rivals=[float(v[a:b].min(axis=1).max()) for l,v in tables.items() if l!=k and b>a]
            expected.append(dict(label=k,start=n*6,joint=float(z[i].min()),views=z[i].tolist(),local_rival=max(rivals,default=None)))
    return dict(top=peaks,expected=expected)
x,y=load("choral"),load("instrumental")
ref=features(x);rows=[];t0=time.perf_counter()
for group,start in enumerate((58.,89.,112.,138.)):
    starts={k:start+6*i for i,k in enumerate("ABC")}
    clips={k:y[round((s-.1535625)*SR):round((s-.1535625)*SR)+6*SR] for k,s in {**starts,"U":12.}.items()}
    for case,seq,negative in [("plain","ABC",False),("repeated","ABACB",False),("reordered","CAB",False),("omitted","AC",False),("unknown","AUC",True),("reversed","ABC",True),("silence","ABC",True),("ambiguous","A",True)]:
        a=np.concatenate([clips[k] for k in seq])
        if case=="reversed":a=a[::-1].copy()
        if case=="silence":a=np.zeros_like(a)
        ss=starts if case!="ambiguous" else {"A":starts["A"],"B":starts["A"]}
        tables=rank(ref,features(a),ss)
        row=dict(group=group,case=case,negative=negative,**summary(tables,seq,negative))
        rows.append(row)
        print("V332_DIAGNOSTIC "+json.dumps(row,allow_nan=False),flush=True)
report=dict(diagnostic_only=True,projectionAuthority=False,independent_song_truth=False,source_sha256=HASH,seconds=time.perf_counter()-t0,rows=rows)
p=Path("evidence/v332");p.mkdir(parents=True,exist_ok=True)
(p/"report.json").write_text(json.dumps(report,indent=2,allow_nan=False))
assert len(rows)==32
print("V332_DIAGNOSTIC_COMPLETE 32 rows; NOT a qualification",flush=True)
