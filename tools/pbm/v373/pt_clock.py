"""Acoustic clock audit for public development pairs. No lyric timing labels."""
import hashlib, html, json, re, subprocess, sys, time
from pathlib import Path
from urllib.parse import urljoin, urlsplit
import numpy as np
from scipy.stats import theilslopes
from scipy.signal import resample_poly
from fractions import Fraction
from scipy.io import wavfile
from pt_original_matcher import prepare
from pt_verified import VerifiedBackingMatcher

PAIRS = [
  [
    "https://hinos-times.com.br/harpa/3-plena-paz/",
    "https://hinos-times.com.br/harpa/wp-content/uploads/2022/11/3.Plena-Paz-playback.mp3",
    "5406df5b809dfae09075b5b7c8763d340bb3ab86421c36b13efcd168df06f26c",
    "0797e48d40374ef91e62b2508d2ac585f355a2c98b287cb181986e18e7c59160"
  ],
  [
    "https://hinos-times.com.br/harpa/1-chuvas-de-graca/",
    "https://hinos-times.com.br/harpa/wp-content/uploads/2022/11/1.Chuva-De-Graca-playback.mp3",
    "c9c37cd74179e463e7c996c607b9eae985a4ec7f0d0145264f309dbb1054f7f7",
    "de9678076668e4d4b03b810c0cbb95573054403af7a28392a9942e1585f9c63e"
  ],
  [
    "https://hinos-times.com.br/harpa/36-o-exilado/",
    "https://hinos-times.com.br/harpa/wp-content/uploads/2022/11/36.O-Exilado-playback.mp3",
    "4d92f8bb408cb97ac043d70581bbbd6e5187d3842da60380967414ce3312bf98",
    "9bddf852f2800ea698ed3e806cfc52e87210dd755200961187f199adf8de7040"
  ]
]
def fetch(url,dest):
    u=urlsplit(url)
    if u.scheme!="https" or u.netloc not in ("hinos-times.com.br","www.hinos-times.com.br"):
        raise ValueError("unexpected source")
    subprocess.run(["curl","--fail","--silent","--show-error","--proto","=https","--proto-redir","=https",
        "--location","--max-redirs","3","--max-time","60","--max-filesize","24000000","-o",str(dest),url],check=True)

def read(path,expected):
    if hashlib.sha256(path.read_bytes()).hexdigest()!=expected:
        raise ValueError("public recording differs from development input")
    wav=path.with_suffix(".wav")
    subprocess.run(["ffmpeg","-nostdin","-loglevel","error","-protocol_whitelist","file","-i",str(path),
        "-ac","1","-ar","22050","-t","330","-y",str(wav)],check=True)
    sr,x=wavfile.read(wav)
    assert sr==22050 and x.dtype==np.int16
    return prepare(x.astype(float)/32768,sr)

def load(i):
    url,music,rh,th=PAIRS[i]
    page=Path(f"source{i}.html")
    fetch(url,page)
    raw=html.unescape(page.read_text(errors="ignore").replace("\\/","/"))
    sources=set(re.findall(r'https://(?:www\.)?hinos-times\.com\.br/[^"\'<>\s]+?\.mp3',raw,re.I))
    voice=Path(f"voice{i}.mp3")
    for link in sorted(sources)[:12]:
        if 'playback' in link.lower():continue
        fetch(link,voice)
        if hashlib.sha256(voice.read_bytes()).hexdigest()==rh:break
    else:
        raise ValueError(f"pinned vocal not found among {len(sources)} public links")
    backing=Path(f"music{i}.mp3")
    fetch(music,backing)
    return read(voice,rh),read(backing,th)

def fit(hits):
    x=np.array([h["referenceStart"]+3 for h in hits])
    y=np.array([h["playbackStart"]-h["referenceStart"] for h in hits])
    slope=theilslopes(y,x).slope
    return float(slope),float(np.median(y-slope*x))

def residual(h,model):
    return abs(h["playbackStart"]-h["referenceStart"]-model[1]-(h["referenceStart"]+3)*model[0])

def evaluate(matcher,x,witnesses=None):
    dur=len(x)/4410
    starts=list(range(0,int(dur)-5,6))
    raw=[h for s in starts if (h:=matcher.match(x,s)) is not None]
    d=dict(raw=len(raw),seconds=dur,identified=False)
    if len(raw)<6:return d
    slope,offset=fit(raw)
    good=[h for h in raw if residual(h,(slope,offset))<=.002]
    d["base"]=len(good)
    if len(good)<max(6,.9*len(raw)) or sum(h["referenceStart"]+3<=36 for h in good)<3:return d
    d["raw_points"]=[[round(h["referenceStart"],4),round(h["playbackStart"]-h["referenceStart"],5)] for h in raw]
    d["target_dur"]=len(matcher.target)/4410
    # Predict disjoint held-out windows from the other anchors. Neither
    # discovery nor verification samples of the held-out hit enter the fit.
    errors=[]
    for fold in range(3):
        train=[h for h in raw if int(h["referenceStart"]/6)%3!=fold]
        test=[h for h in raw if int(h["referenceStart"]/6)%3==fold]
        if len(train)<4:continue
        model=fit(train)
        errors.extend(residual(h,model) for h in test)
    d.update(identified=False,drift_ppm=slope*1e6,held_out=len(errors),
        held_within_2ms=sum(e<=.002 for e in errors),
        p95_ms=float(np.percentile(errors,95)*1000) if errors else None)
    # Measure union of verified time, never count overlapping windows twice.
    def coverage(hits):
        covered=np.zeros(int(dur),dtype=bool)
        for h in hits:
            s=round(h["referenceStart"])
            covered[s:s+6]=True
        return int(covered.sum())
    extra=[]
    for s in range(3,int(dur)-5,6):
        if not good[0]["referenceStart"]<s<good[-1]["referenceStart"]:continue
        if not any(not any(h["referenceStart"]<=t<h["referenceEnd"] for h in good) for t in (s,s+5)):continue
        h=matcher.match(x,s)
        if h and residual(h,(slope,offset))<=.002:extra.append(h)
    d.update(base_covered=coverage(good),augmented_covered=coverage(good+extra),extra=len(extra))
    # Correct measured clock skew, then re-run the same global verifier on
    # non-overlapping six-second windows. Do not extrapolate any cue.
    if abs(slope)>.0005:return d
    q=Fraction(1+slope).limit_denominator(20000)
    z=resample_poly(x,q.numerator,q.denominator)
    evidence={}
    recovered=[]
    for s in range(0,int(len(z)/4410)-5,6):
        h=matcher.match(z,s)
        if h is None:continue
        recovered.append([s,round(h["playbackStart"]-s,5)])
        evidence[s]=h
    d["adjusted"]=recovered
    indices=[s for s,delta in recovered if abs(delta-offset)<=.002]
    d["stable"]=len(indices)
    d["identified"]=bool(len(indices)>=6 and indices[-1]-indices[0]>=dur*.5 and len(indices)>=.9*len(recovered))
    d["adjusted_covered"]=6*len(indices)
    if d["identified"]:
        if witnesses is not None:
            for s,delta in recovered:
                if s in indices:witnesses.append((s/float(q),(s+6)/float(q),float(q),delta,evidence[s]))
        return d
    # A changing clock must be supported by separate alignments on both
    # sides of a continuous intersection. Never bridge cuts with a slope.
    tail=[(s/float(q),s+delta-s/float(q)) for s,delta in recovered
          if s>=dur*.5 and abs(delta-offset)>.002]
    if len(tail)<4 or len(indices)<6:return d
    tx,ty=np.array(tail).T
    slope2=float(theilslopes(ty,tx).slope)
    offset2=float(np.median(ty-slope2*tx))
    if abs(slope2)>.0005 or abs(slope2-slope)<.00002:return d
    knot=(offset-offset2)/(slope2-slope)
    if not .2*dur<knot<.8*dur:return d
    q2=Fraction(1+slope2).limit_denominator(24000)
    late=resample_poly(x,q2.numerator,q2.denominator)
    # Re-align blocks on the original reference clock for diagnostics.
    # A separate second pass measures fit using leave-one-block-out.
    evidence={}
    pieces=[[],[]]
    conflicts=0
    for t in range(0,int(dur)-6,6):
        if t<knot<t+6:continue
        side=int(t>=knot)
        sig,rate,intercept=(late,q2,offset2) if side else (z,q,offset)
        a=round(t*float(rate)*4410)/4410
        h=matcher.match(sig,a)
        if h is None:continue
        shift=h["playbackStart"]-a
        if abs(shift-intercept)>.002:
            conflicts+=1
            continue
        evidence[t]=h
        pieces[side].append((t,h["playbackStart"]-t))
    d["piecewise"]=dict(knot=knot,tail_ppm=slope2*1e6,support=[len(p) for p in pieces],conflicts=conflicts)
    if min(map(len,pieces))<6 or conflicts:return d
    held=[]
    for segment in pieces:
        if segment[-1][0]-segment[0][0]<30:return d
        for i,(t,delta) in enumerate(segment):
            xx,yy=np.array(segment[:i]+segment[i+1:]).T
            drift=float(theilslopes(yy,xx).slope)
            held.append(abs(delta-(drift*t+np.median(yy-xx*drift))))
    d["piecewise"].update(loo_max_ms=max(held)*1000,covered=6*len(held))
    d["identified"]=bool(max(held)<=.002 and pieces[1][-1][0]-pieces[0][0][0]>=dur*.5)
    if d["identified"] and witnesses is not None:
        for rate,segment in zip((float(q),float(q2)),pieces):
            for t,delta in segment:
                witnesses.append((t,t+6/rate,rate,t+delta-t*rate,evidence[t]))
    return d

if __name__=="__main__":
    pairs=[load(i) for i in range(3)]
    rows=[]
    for i,(_,target) in enumerate(pairs):
        matcher=VerifiedBackingMatcher(target)
        for j,(x,_) in enumerate(pairs):
            start=time.monotonic()
            row=evaluate(matcher,x)
            row.update(target=i,reference=j,elapsed=time.monotonic()-start)
            rows.append(row)
            print("CLOCK_RESULT "+json.dumps(row,allow_nan=False),flush=True)
    Path("report.json").write_text(json.dumps(dict(rows=rows,projection=False,human_truth=False),allow_nan=False))
    assert all(r["identified"]==(r["target"]==r["reference"]) for r in rows)
