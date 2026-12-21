"""Full recording pilot: occurrence-aware exact lexical witnesses, review only."""
import hashlib,json,math,re,sys,time,subprocess
from pathlib import Path
from unittest.mock import patch
from collections import defaultdict
import numpy as np
from scipy.io import wavfile
from scipy.signal import resample_poly,butter,sosfiltfilt
from bs4 import BeautifulSoup
from faster_whisper import WhisperModel
from huggingface_hub import snapshot_download
import pt_clock
from v105_follow import tokens
from v120_review import identify
from v102_vozguia import mask,align
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,separators=(",",":")).encode()).hexdigest()

def arrangements(raw,song):
    soup=BeautifulSoup(raw,"html.parser")
    for b in soup.find_all("br"):b.replace_with("\n")
    variants=set()
    # Scope to article body where available, exclude comments and chord widgets.
    scopes=soup.select(".entry-content") or [soup]
    sizes=(6,4,8); chorus=(7,4,0)
    for scope in scopes:
        rows=[]
        for p in scope.find_all("p"):
            rows.extend(x.strip() for x in p.get_text("").splitlines() if x.strip())
        for ix,row in enumerate(rows):
            if row!="1":continue
            sections=[];cur=[];n=1
            for x in rows[ix+1:]:
                if x.lower().startswith("autor"):break
                if x.isdigit():
                    if int(x)!=n+1:break
                    sections.append(cur);cur=[];n+=1
                elif tokens(x):cur.append(x)
                if n>4:break
            if n==4:sections.append(cur)
            expected=[sizes[song]+chorus[song]]+[sizes[song]]*3
            if [len(x) for x in sections]==expected:
                variants.add(tuple(tuple(x) for x in sections))
    if len(variants)!=1:raise ValueError("full lyric inventory absent or ambiguous")
    sections=list(map(list,variants.pop()))
    literal=sum(sections,[])
    if not chorus[song]:return {"source_order":literal}
    refrain=sections[0][sizes[song]:]
    expanded=sections[0]+sum([v+refrain for v in sections[1:]],[])
    return {"source_order":literal,"repeated_refrain":expanded}

def transcribe(engine,pcm):
    seg,_=engine.transcribe(pcm.astype(np.float32),language="pt",word_timestamps=True,
       beam_size=5,temperature=0,condition_on_previous_text=False,vad_filter=False)
    out=[]
    for s in seg:
        if s.no_speech_prob>.6 or s.avg_logprob<-1:continue
        for w in s.words or []:
            ts=tokens(w.word)
            if not ts or not math.isfinite(w.start+w.end) or not 0<=w.start<w.end:continue
            # Split only normalized lexical tokens; no synthetic subword timing.
            out.extend((t,float(w.start),float(w.end),float(w.probability)) for t in ts)
    return out

def hits(line,words):
    ts=tokens(line);n=len(ts)
    if n<2 or len(set(ts))<2:return []
    out=[]
    for i in range(len(words)-n+1):
        block=words[i:i+n]
        if [w[0] for w in block]!=ts:continue
        a,b=block[0][1],block[-1][2]
        if .35<=b-a<=18 and min(w[3] for w in block)>=.20 and all(x[2]<=y[1]+.35 for x,y in zip(block,block[1:])):
            out.append((a,b))
    return out

def witnesses(line,views,negative):
    if hits(line,negative):return []
    a,b=[hits(line,v) for v in views]
    # A unique pairing between acoustic views, never reuse an ambiguous repeat.
    result=[]
    for x in a:
        near=[y for y in b if max(abs(x[j]-y[j]) for j in (0,1))<=.35]
        if len(near)!=1:continue
        if sum(max(abs(z[j]-near[0][j]) for j in (0,1))<=.35 for z in a)!=1:continue
        if x not in result:result.append(x)
    return result

def solve(lines,views,negative):
    nodes=[(i,a,b) for i,line in enumerate(lines) for a,b in witnesses(line,views,negative)]
    nodes.sort()
    if len(nodes)>1800:raise ValueError("ambiguous occurrence graph")
    n=len(nodes);f=[1]*n;fc=[1]*n;g=[1]*n;gc=[1]*n
    def edge(j,k):
        return nodes[j][0]<nodes[k][0] and nodes[j][2]<=nodes[k][1]
    for k in range(n):
        for j in range(k):
            if edge(j,k):
                if f[j]+1>f[k]:f[k],fc[k]=f[j]+1,fc[j]
                elif f[j]+1==f[k]:fc[k]+=fc[j]
    for j in range(n-1,-1,-1):
        for k in range(j+1,n):
            if edge(j,k):
                if g[k]+1>g[j]:g[j],gc[j]=g[k]+1,gc[k]
                elif g[k]+1==g[j]:gc[j]+=gc[k]
    best=max(f,default=0);paths=sum(fc[i] for i in range(n) if f[i]==best)
    # Only nodes present on EVERY maximum-cardinality monotone path.
    fixed={i:(a,b) for k,(i,a,b) in enumerate(nodes) if f[k]+g[k]-1==best and fc[k]*gc[k]==paths}
    return fixed,dict(matched_optimum=best,unique_occurrences=len(fixed),candidate_nodes=n,optimal_paths=str(paths))

def choose(forms,views,negative):
    scored={name:solve(lines,views,negative) for name,lines in forms.items()}
    ranked=sorted(scored,key=lambda name:scored[name][1]["unique_occurrences"],reverse=True)
    choice=ranked[0]
    if len(ranked)>1:
        # Refrain repetitions need actual extra unique witnesses, not just a better coverage ratio.
        other=ranked[1]
        if scored[choice][1]["unique_occurrences"]-scored[other][1]["unique_occurrences"]<2:
            return None,scored
        # A shorter source order can omit recorded repeats; do not assert it is complete.
        if choice!="repeated_refrain":return None,scored
    return choice,scored

def tests():
    a=[("alpha",1,1.5,.9),("beta",1.5,2,.9),("alpha",4,4.5,.9),("beta",4.5,5,.9)]
    assert solve(["alpha beta","alpha beta"],[a,a],[])[0]=={0:(1,2),1:(4,5)}
    assert solve(["alpha beta"],[a,a],[])[0]=={}
    assert solve(["alpha beta"],[a,a],a)[0]=={}
    assert solve(["alpha beta"],[a,[]],[])[0]=={}
tests()
song=int(sys.argv[1])
old_fetch=pt_clock.fetch
def retry(url,dest):
    for attempt in range(3):
        try:return old_fetch(url,dest)
        except subprocess.CalledProcessError as ex:
            if attempt==2 or ex.returncode not in (6,7,28,52,56):raise
            time.sleep(2**attempt)
with patch.object(pt_clock,"fetch",retry):
    for n in range(3):pt_clock.load(n)
def audio(path):
    # Decode entire pinned recording, without the historical 300/330 s trim.
    raw=subprocess.check_output(["ffmpeg","-nostdin","-v","error","-protocol_whitelist","file",
        "-i",str(path),"-map","0:a:0","-vn","-ac","1","-ar","22050","-f","s16le","-"],timeout=120)
    x=np.frombuffer(raw,dtype="<i2").copy()
    if not 30*22050<=len(x)<=600*22050:raise ValueError("duration outside pilot scope")
    wavfile.write(path.with_suffix(".wav"),22050,x)
    return x.astype(np.float32)/32768
refs={str(i):audio(Path(f"voice{i}.mp3")) for i in range(3)}
backs={str(i):audio(Path(f"music{i}.mp3")) for i in range(3)}
raw=refs[str(song)];back=backs[str(song)]
winner,hits_clock,counts=identify(back,refs)
assert winner==str(song) and all(n<2 for k,n in counts.items() if k!=winner)
forms=arrangements(Path(f"source{song}.html").read_bytes(),song)
model_dir=snapshot_download(repo_id="Systran/faster-whisper-small",revision="536b0662742c02347bc0e980a01041f333bce120",local_dir="small",allow_patterns=["model.bin","config.json","tokenizer.json","vocabulary.txt"])
assert sha(Path(model_dir)/"model.bin")=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
engine=WhisperModel(str(model_dir),device="cpu",compute_type="int8",cpu_threads=2,local_files_only=True)
voice=resample_poly(raw,320,441).astype(np.float32)
music=resample_poly(back,320,441).astype(np.float32)
# Distinct preprocessing contexts. If the historical global clock is not safe,
# do not force subtraction across a drift/cut; use band-limited vocal view.
try:
    aligned,_=align(voice,music,hits_clock,16000)
    filtered=mask(voice,aligned)
    if filtered.shape!=voice.shape or not np.isfinite(filtered).all():raise ValueError("bad residual")
    view_kind="verified_backing_attenuation"
except ValueError:
    filtered=sosfiltfilt(butter(4,[180,3800],btype="bandpass",fs=16000,output="sos"),voice).astype(np.float32)
    view_kind="bandlimited_original"
views=[transcribe(engine,voice),transcribe(engine,filtered)]
negative=transcribe(engine,music)
choice,scored=choose(forms,views,negative)
audit=dict(song=song,source_seconds=len(raw)/22050,target_seconds=len(back)/22050,
     view_kind=view_kind,words=[len(x) for x in views],negative_words=len(negative),
     forms={k:dict(total=len(forms[k]),text_sha256=digest(forms[k]),**v[1]) for k,v in scored.items()},
     selected=choice,full_audio=True,review_only=True)
print("V383_FULL_SOURCE",json.dumps(audit,sort_keys=True),flush=True)
Path("full-source-report.json").write_text(json.dumps(audit),encoding="utf8")
if choice is None:raise ValueError("recorded structure not uniquely supported")
lines=forms[choice];found=scored[choice][0]
rows=[dict(line_id=str(k),start=s,end=e) for k,(s,e) in sorted(found.items())]
if not rows:raise ValueError("no supported full-song source lines")
Path("fixtures").mkdir(exist_ok=True)
Path("fixtures/text.json").write_text(json.dumps(lines),encoding="utf8")
for j in range(3):
    root=Path("fixtures",str(j));root.mkdir(parents=True,exist_ok=True)
    a,b=Path(f"voice{song}.wav"),Path(f"music{j}.wav")
    ref="PTBRSRC000"+str(song);tgt="PTBRTGT000"+str(j)
    (root/"reference.wav").write_bytes(a.read_bytes());(root/"target.wav").write_bytes(b.read_bytes())
    ann=root/"reference.json"
    ann.write_text(json.dumps(dict(recording_id=ref,lines=rows,phrase_count=len(lines),machine_estimates=True)))
    pid=hashlib.sha256("|".join([ref,tgt,sha(a),sha(b),sha(ann)]).encode()).hexdigest()
    pair=dict(pair_id=pid,reference=dict(video_id=ref,wav="reference.wav",sha256=sha(a),duration_seconds=len(raw)/22050,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id=tgt,wav="target.wav",sha256=sha(b),duration_seconds=len(backs[str(j)])/22050))
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[pair])))
    (root.parent/(str(j)+".json")).write_text(json.dumps([None]*len(lines)))
