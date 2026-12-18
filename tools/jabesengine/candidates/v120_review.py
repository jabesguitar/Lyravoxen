"""Blind candidate generation for a first stanza. Never approves a live cue."""
import hashlib, json, time
from pathlib import Path
import numpy as np
from scipy.signal import resample_poly
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher
from v105_follow import decode, tokens
from v102_vozguia import align, mask

def digest(b):
    return hashlib.sha256(b).hexdigest()

def identify(target, refs):
    matcher=VerifiedBackingMatcher(prepare(target,22050))
    hits={}
    for key,pcm in refs.items():
        ref=prepare(pcm,22050)
        hits[key]=[h for sec in range(0,int(len(pcm)/22050)-5,6)
                   if (h:=matcher.match(ref,sec)) is not None]
    strong=[k for k,v in hits.items() if len(v)>=6]
    if len(strong)!=1 or any(len(v)>=2 for k,v in hits.items() if k not in strong):
        raise ValueError("missing or ambiguous recording")
    key=strong[0]
    anchors=hits[key]
    starts=[h["referenceStart"] for h in anchors]
    if (starts[-1]-starts[0])*22050<len(refs[key])*.5:
        raise ValueError("insufficient clock span")
    return key, anchors, {k:len(v) for k,v in hits.items()}

def first_stanza(html):
    from bs4 import BeautifulSoup
    page=BeautifulSoup(html,"html.parser")
    for br in page.find_all("br"):
        br.replace_with("\n")
    blocks=set()
    for p in page.find_all("p"):
        rows=p.get_text("").strip().splitlines()
        if rows and rows[0].strip()=="1":
            stanza=[]
            for s in rows[1:]:
                if not tokens(s) or s.strip().isdigit():break
                stanza.append(s.strip())
            if stanza:blocks.add(tuple(stanza))
    if len(blocks)!=1:raise ValueError("ambiguous first stanza")
    return list(blocks.pop())

def attention(model,pcm,lines,offset):
    from faster_whisper.tokenizer import Tokenizer
    from faster_whisper.audio import pad_or_trim
    tok=Tokenizer(model.hf_tokenizer,True,task="transcribe",language="pt")
    clip=pcm[16000*offset:16000*(offset+30)]
    if len(clip)!=480000:raise ValueError("incomplete window")
    enc=model.encode(pad_or_trim(model.feature_extractor(clip)))
    chunks=[tok.encode(" ...")]+[tok.encode(" "+s) for s in lines]
    reversed_lines=chunks[:1]+chunks[:0:-1]
    def view(seq):
        aligned=model.find_alignment(tok,[sum(seq,[])],enc,3000)[0]
        result=[]
        ix=0
        for chunk in seq:
            piece=[]
            while len(piece)<len(chunk) and ix<len(aligned):
                row=aligned[ix]
                piece+=row["tokens"]
                if len(piece)==len(row["tokens"]): start=row["start"]; probs=[]
                probs.extend([float(row["probability"])]*len(row["tokens"]))
                ix+=1
            if piece!=chunk:raise ValueError("unexpected token boundary")
            result.append([round(float(offset+start),3),round(float(offset+row["end"]),3),
                           round(float(np.mean(probs)),4)])
        return result[1:]
    return view(chunks),view(reversed_lines)[::-1]


def fit_clock(anchors):
    # Exclude isolated timing outliers only with broad, redundant support.
    from scipy.stats import theilslopes
    x=np.array([a["referenceStart"]+3 for a in anchors])
    y=np.array([a["playbackStart"]-a["referenceStart"] for a in anchors])
    if len(x)<6 or not np.isfinite(x+y).all() or np.min(np.diff(x))<6:
        raise ValueError("insufficient distinct support")
    slope=theilslopes(y,x).slope
    ok=np.abs(y-slope*x-np.median(y-slope*x))<=.002
    kept=[h for h,k in zip(anchors,ok) if k]
    if len(kept)<max(6,.9*len(x)) or np.sum(x[ok]<=36)<3:
        raise ValueError("weak timing support")
    return kept

def onset(a,b):
    from scipy.signal import stft
    X,Y=[np.abs(stft(z[:960000],nperseg=1600,noverlap=1440)[2][12:350]) for z in (a,b)]
    gain=np.median(np.linalg.norm(X[:,100:400],axis=0)/np.maximum(1e-6,np.linalg.norm(Y[:,100:400],axis=0)))
    if not .1<gain<4:raise ValueError("unreliable gain")
    level=np.linalg.norm(np.maximum(0,X-1.5*gain*Y),axis=0)
    z=20*np.log10(level[:6000].reshape(-1,10).mean(axis=1)+1e-9)
    threshold=max(np.median(z[10:40])+6,np.percentile(z,80)-12,-50)
    for i in range(40,300):
        if z[i]>threshold and np.count_nonzero(z[i:i+7]>threshold)>=5:
            return i/10
    raise ValueError("no distinct vocal entrance")

def candidates(model,voice,music,lines):
    entrance=onset(voice,music)
    offset=int(entrance)-2
    residual=mask(voice,music)
    found={}
    def window(start,base):
        group=lines[base:]
        if len(group)<2:return
        views=[attention(model,clip,group,start-j) for j,clip in enumerate((voice,voice,residual))]
        negative=attention(model,music,group,start)[0]
        raw=np.array([pair[0] for pair in views])
        rev=np.array([pair[1] for pair in views])
        if not np.isfinite(raw).all() or not np.isfinite(rev).all():return
        if np.mean(raw[:,:,2]-rev[:,:,2])<.04:return
        for idx,control in enumerate(negative):
            k=idx+base
            starts,ends,prob=raw[:,idx,:].T
            a,b=float(np.median(starts)),float(np.median(ends))
            if k==0:
                if not np.any(abs(starts-entrance)<=.35):continue
                a=entrance
            elif np.ptp(starts)>.35 or a<=start+.15:continue
            if b>=start+27.9 or np.ptp(ends)>.35 or not .45<=b-a<=12:continue
            if np.median(prob)<.15 or np.median(prob)-control[2]<.08:continue
            if np.median(prob-rev[:,idx,2])<-.05:continue
            found.setdefault(k,(a,b))
    window(offset,0)
    # If the stanza overflows 30 s, re-anchor on the last accepted line.
    if found and max(found)<len(lines)-1:
        k=max(found)
        start=int(found[k][0])-2
        if start>=offset+8 and start+30<=len(voice)/16000:window(start,k)
    return reconcile(found)

def reconcile(found):
    result={}
    for k,(start,end) in sorted(found.items()):
        if result:
            last=max(result)
            a,b=result[last]
            if b>start:
                if b-start>.25 or k!=last+1 or start-a<.45:
                    # No unverified stitch across a large overlap.
                    continue
                result[last]=(a,start)
        result[k]=(start,end)
    return result

def run(target,refs,model,dest):
    if dest.exists():
        raise FileExistsError("review folder exists")
    started=time.monotonic()
    raw=decode(target,"ffmpeg")[0]
    samples={name:decode(path/"vocal.mp3","ffmpeg")[0] for name,path in refs.items()}
    winner,anchors,counts=identify(raw,samples)
    source=refs[winner]
    anchors=fit_clock(anchors)
    voice,back=[resample_poly(z[:22050*80],320,441).astype("f") for z in (samples[winner],raw)]
    if min(len(voice),len(back))<960000:raise ValueError("short audio")
    music,clock=align(voice,back,anchors,16000)
    lyricfile=source/"lyrics.html"
    lines=first_stanza(lyricfile.read_bytes())
    if not 2<=len(lines)<=16:raise ValueError("unverified stanza structure")
    found=candidates(model,voice,music,lines)
    sha=digest(target.read_bytes())
    blind=dict(recording_id=sha[:20],audio_sha256=sha,rows=[])
    pred=dict(recording_id=sha[:20],audio_sha256=sha,target_truth_used=False,
              reference_annotation_sha256=digest(lyricfile.read_bytes()),rows=[],
              duration_seconds=len(raw)/22050,automaticProjection=False)
    last=-1
    for k,line in enumerate(lines):
        item=dict(line_id=f"1.{k+1}",text_sha256=digest(line.encode()))
        blind["rows"].append(dict(**item,text=line))
        row=dict(**item,start=None,end=None)
        if k in found:
            a,b=found[k]
            if min(abs(h["referenceStart"]+3-a) for h in anchors)<=6:
                u,v=[round(x*(1+clock["driftPPM"]/1e6)+clock["offset"],3) for x in (a,b)]
                if last<u<v<=pred["duration_seconds"] and u>=1:
                    row.update(start=u,end=v,preview=round(u-1,3))
                    last=u
        pred["rows"].append(row)
    receipt=dict(reference=digest((source/"vocal.mp3").read_bytes()),method="V120",
                 anchors=anchors,clock=clock,prediction=pred.copy())
    payload=json.dumps(receipt,allow_nan=False,sort_keys=True).encode()
    pred["inference_receipt_sha256"]=digest(payload)
    dest.mkdir(mode=0o700,parents=True,exist_ok=False)
    (dest/"receipt.json").write_bytes(payload)
    for name,data in [("blind",blind),("prediction",pred)]:
        (dest/(name+".json")).write_text(json.dumps(data,allow_nan=False,ensure_ascii=False),encoding="utf8")
    return dict(winner=winner,hits=counts,clockAnchors=len(anchors),total=len(lines),
                review=sum(r["start"] is not None for r in pred["rows"]),seconds=round(time.monotonic()-started,2),
                projection=False)

if __name__=="__main__":
    import argparse
    from faster_whisper import WhisperModel
    cli=argparse.ArgumentParser()
    cli.add_argument("model",type=Path)
    cli.add_argument("output",type=Path)
    cli.add_argument("pairs",type=Path,nargs="+")
    args=cli.parse_args()
    refs={str(i):p.resolve(strict=True) for i,p in enumerate(args.pairs)}
    if not 2<=len(refs)<=12:cli.error("provide 2 to 12 pairs")
    model=WhisperModel(str(args.model.resolve(strict=True)),device="cpu",compute_type="int8",cpu_threads=4,local_files_only=True)
    failures=[]
    for i,p in refs.items():
        try:
            result=run(p/"playback.mp3",refs,model,args.output/i)
            print("V120",i,json.dumps(result),flush=True)
            if result["winner"]!=i:failures.append(i)
        except Exception as error:
            failures.append(i)
            print("V120_REJECT",i,type(error).__name__,str(error),flush=True)
    if failures:raise SystemExit(1)
