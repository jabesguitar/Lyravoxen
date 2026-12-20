"""CPU experimental. Only authorized, same backing pairs. Never writes a profile."""
import os
for k in ('OPENBLAS_NUM_THREADS','OMP_NUM_THREADS','MKL_NUM_THREADS'):os.environ[k]='1'
import json,time,hashlib,subprocess,ast,re,unicodedata,sys
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
from functools import lru_cache
import numpy as np
from scipy import signal
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher
SR=16000
def digest(p,alg='sha256'):
    with Path(p).open('rb') as f:return hashlib.file_digest(f,alg).hexdigest()
def inventory():
    tree=ast.parse(Path(__file__).with_name('v275_full_clock.py').read_text(encoding='utf8'))
    return next(n.value.func.value.value.splitlines() for n in tree.body if isinstance(n,ast.Assign) and getattr(n.targets[0],'id','')=='full')
def decode(p):
    raw=subprocess.check_output(['ffmpeg','-nostdin','-v','error','-protocol_whitelist','file','-i',str(p),'-t','331','-ac','1','-ar','22050','-f','f32le','-'],timeout=45)
    x=np.frombuffer(raw,dtype='<f4')
    if not 10*22050<=len(x)<=330*22050 or not np.all(np.isfinite(x)):raise ValueError('duration or PCM')
    return prepare(x,22050),signal.resample_poly(x,320,441)
def pair(root):
    with ThreadPoolExecutor(2) as pool:
        (q,a),(t,b)=pool.map(decode,[root/'choral.ogg',root/'instrumental.ogg'])
    m=VerifiedBackingMatcher(t)
    @lru_cache(256)
    def anchor(sec):return m.match(q,float(sec))
    offsets=[h['playbackStart']-h['referenceStart'] for s in (2,7,12,17) if (h:=anchor(s))]
    if len(offsets)<2 or np.ptp(offsets)>.10:raise ValueError('global backing')
    guess=round(np.median(offsets)*SR); lo=guess-1600
    start=max(3*SR,-lo); end=start+8*SR
    x=a[start:end].astype(float);y=b[start+lo:end+guess+1600].astype(float)
    if len(y)<len(x):raise ValueError('no overlap')
    lag=lo+int(signal.correlate(y,x,'valid',method='fft').argmax())
    backing=np.zeros_like(a);i=max(0,-lag);j=min(len(a),len(b)-lag)
    backing[i:j]=b[i+lag:j+lag]
    p=backing[start:end].astype(float)
    gain=float(x@p/max(p@p,1e-9))
    def corr(l,r):
        v,w=a[l:r],backing[l:r]
        return float(v@w/max(1e-8,np.linalg.norm(v)*np.linalg.norm(w)))
    if not .2<=gain<=3 or corr(start,end)<.35 or corr(end,end+6*SR)<.25:raise ValueError('held out')
    # Short correlation around global lag. Use a separate verification interval
    # and re-estimate the lag instead of subtracting misregistered backing.
    residual=a.copy()
    support={}
    for n in range(0,len(a),2*SR):
        l=max(n,SR);r=min(n+2*SR,len(b)-lag-SR,len(a))
        if r-l<SR:continue
        mid=(l+r)//2
        lo=lag-1440
        z=b[l+lo:mid+lag+1440]
        if len(z)!=mid-l+2880:continue
        local=int(signal.correlate(z,a[l:mid],'valid',method='fft').argmax())+lo
        def sim(u,v):
            X,Y=a[u:v],b[u+local:v+local]
            return float(X@Y/max(1e-8,np.linalg.norm(X)*np.linalg.norm(Y)))
        train,held=sim(l,mid),sim(mid,r)
        if train<.24 or held<.20:continue
        support[n//(2*SR)]=(local/SR,train,held)
        u=max(n,-local);v=min(n+2*SR,len(a),len(b)-local)
        backing[u:v]=b[u+local:v+local]
        residual[u:v]-=gain*backing[u:v]
    return residual,backing,lag/SR,len(b)/SR,support

def acoustic_transfer(start,end,pair):
    _,_,global_lag,dur,anchors=pair
    if not 0<=start<end:return None
    result=[]
    for t in (start,end):
        k=int(t//2)
        local=[v[0] for j,v in anchors.items() if abs(j-k)<=2]
        if len(local)<2 or not any(abs(j-k)<=1 for j in anchors) or max(local)-min(local)>.035:return None
        lag=float(np.median(local))
        if abs(lag-global_lag)>.08:return None
        result.append(t+lag)
    return result if 0<=result[0]<result[1]<=dur else None

def clean(s):
    return re.sub('[^a-z0-9]','',unicodedata.normalize('NFKD',s.lower()).encode('ascii','ignore').decode())
def sound(s):
    for old,new in [('lh','li'),('nh','ni'),('qu','c'),('ch','x'),('ss','s'),('rr','r'),('h',''),('z','s'),('y','i')]:s=s.replace(old,new)
    return s
def lattice(lines,words):
    """Joint semi-global decoding: one arc per span, silence and missing lines free."""
    from rapidfuzz.fuzz import ratio
    words=[(clean(w),float(s),float(e)) for w,s,e,*_ in words if clean(w) and 0<=s<=e]
    n=len(words); prev=np.zeros(n+1)
    path=[()]*(n+1)
    for i,line in enumerate(lines,1):
        target=clean(line);ph=sound(target)
        cur=prev.copy();cp=path.copy()
        if not target:continue
        for j in range(n):
            if cur[j]>cur[j+1]:cur[j+1],cp[j+1]=cur[j],cp[j]
            start=words[j][1];v=''
            for k in range(j,min(j+16,n)):
                v+=words[k][0];end=words[k][2]
                if len(v)>1.55*len(target) or end-start>10:break
                if len(v)<.55*len(target) or end-start<.45:continue
                raw=ratio(v,target)/100
                if raw<.55:continue
                score=.75*raw+.25*ratio(sound(v),ph)/100
                cost=prev[j]+(score-.60)*min(30,len(target))
                if score>=.65 and cost>cur[k+1]:
                    cur[k+1]=cost;cp[k+1]=path[j]+((i,start,end,round(score,4)),)
        prev,path=cur,cp
    return {r[0]:r[1:] for r in path[-1]}
def ctc_witness(chars,start,end,line):
    from rapidfuzz.fuzz import partial_ratio
    t=clean(line)
    if not chars or len(t)<10:return 0.
    v=clean(''.join(k for k,p in chars if start-.24<=p<=end+.24))
    if not .6*len(t)<=len(v)<=1.95*len(t):return 0.
    return round(partial_ratio(t,v)/100,4)

def fuse(lines,primary,p,secondary=None,chars=None,sections=None,locked=()):
    """Never fill by interpolation. Bind repeated occurrences with unique neighbors."""
    from collections import Counter
    a=lattice(lines,primary);b=lattice(lines,secondary) if secondary is not None else {}
    keys=[clean(l) for l in lines]
    counts=Counter(keys)
    sections=sections or [0]*len(lines)
    if len(sections)!=len(lines) or not 1<=len(lines)<=300:raise ValueError('section mapping')
    if len(a)<min(len(lines),max(3,int(.45*len(lines)))):return []
    strong={i for i,(_,_,v) in a.items() if v>=.83 and counts[keys[i-1]]==1 and len(keys[i-1])>=12}
    if len(strong)<min(3,len(lines)):return []
    out=[]
    for i,(s,e,v) in a.items():
        if i in locked:continue
        key=keys[i-1];repeat=counts[key]>1
        near=[j for j in strong if abs(j-i)<=6 and sections[j-1]==sections[i-1] and abs(a[j][0]-s)<30]
        if not near or v<.76 or (len(key)<10 and len(near)<2):continue
        if repeat and not (any(j<i for j in near) and (i>=len(lines)-5 or any(j>i for j in near))):continue
        pair_out=acoustic_transfer(s,e,p)
        if not pair_out:continue
        evidence='screen_only';ctc=None;spread=None
        if secondary is not None:
            if i not in b:continue
            l,r,w=b[i]
            spread=max(abs(s-l),abs(e-r))
            if spread>.35 or min(v,w)<.78:continue
            ctc=ctc_witness(chars,s,e,lines[i-1])
            if ctc<.52 or (len(key)<12 and min(v,w)<.85):continue
            evidence='dual_decode_ctc_review'
        if out and out[-1]['target_end']>pair_out[0]+.05:continue
        out.append(dict(line=i,section=sections[i-1],repeated=repeat,start=s,end=e,target_start=pair_out[0],
                    target_end=pair_out[1],score=v,ctc=ctc,spread=spread,tier=evidence,projection_authority=False))
    return out

def selective(previous,candidates,binding,required):
    # Locks stay immutable. Never attach a draft to a different edition or revision.
    if not binding or binding!=required:raise ValueError('binding mismatch')
    def valid(c):
        return type(c['line'])==int and c['line']>0 and 0<=c['target_start']<c['target_end']<float('inf')
    if not all(map(valid,previous)) or len({c['line'] for c in previous})!=len(previous):raise ValueError('invalid locks')
    ordered=sorted(previous,key=lambda r:r['line'])
    if any(x['target_end']>y['target_start']+.05 for x,y in zip(ordered,ordered[1:])):raise ValueError('crossed locks')
    merged={c['line']:c for c in previous}
    for row in candidates:
        i=row['line']
        if i in merged or row.get('tier')!='dual_decode_ctc_review' or not valid(row):continue
        if any((j<i and c['target_end']>row['target_start']+.05) or (j>i and c['target_start']<row['target_end']-.05) for j,c in merged.items()):continue
        merged[i]=row
    return [merged[i] for i in sorted(merged)]
