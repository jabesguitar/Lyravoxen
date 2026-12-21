"""Full recording pilot: occurrence-aware exact lexical witnesses, review only."""
import hashlib,json,math,re,sys,time,subprocess
from pathlib import Path
from unittest.mock import patch
from collections import defaultdict,Counter
from functools import lru_cache
import numpy as np
from scipy.io import wavfile
from scipy.signal import resample_poly,butter,sosfiltfilt
from bs4 import BeautifulSoup
from faster_whisper import WhisperModel
from huggingface_hub import snapshot_download
import pt_clock
from v105_follow import tokens
from v120_review import identify,fit_clock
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
    return solve_nodes(nodes)

def solve_nodes(nodes):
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
# Reuse the verified V120 backing clock before attention confirmation.
from faster_whisper.tokenizer import Tokenizer
from faster_whisper.audio import pad_or_trim
from statistics import median
from collections import Counter
tok=Tokenizer(engine.hf_tokenizer,True,task="transcribe",language="pt")
try:
    aligned,clock=align(voice,music,fit_clock(hits_clock),16000)
except ValueError as exc:
    raise ValueError("guided source requires verified backing alignment") from exc
filtered=mask(voice,aligned).astype(np.float32)
if filtered.shape!=voice.shape or not np.isfinite(filtered).all():raise ValueError("invalid residual")
pcm={"voice":voice,"residual":filtered,"backing":aligned.astype(np.float32)}
duration=len(voice)/16000
last=int(duration)-30
if last<3:raise ValueError("full song too short")
# Each encoder pass is reused across every lyric group in that time window.
@lru_cache(maxsize=12)
def encoded(kind,start):
    clip=pcm[kind][16000*start:16000*(start+30)]
    if len(clip)!=480000:raise ValueError("incomplete analysis window")
    return engine.encode(pad_or_trim(engine.feature_extractor(clip)))

@lru_cache(maxsize=256)
def chunks(group):
    return tuple(tuple(tok.encode(x)) for x in (" ...",)+tuple(" "+s for s in group))

def attention(kind,start,group,reverse=False):
    seq=chunks(group)
    if reverse:seq=seq[:1]+seq[:0:-1]
    flat=[t for c in seq for t in c]
    aligned=engine.find_alignment(tok,[flat],encoded(kind,start),3000)[0]
    out=[];ix=0
    for chunk in seq:
        piece=[];probs=[]
        while len(piece)<len(chunk) and ix<len(aligned):
            row=aligned[ix]
            if not piece:a=row["start"]
            piece+=row["tokens"];probs.extend([float(row["probability"])]*len(row["tokens"]))
            ix+=1
        if tuple(piece)!=chunk or not probs:return None
        out.append((float(start+a),float(start+row["end"]),float(np.mean(probs))))
    if ix!=len(aligned):return None
    result=np.array(out[1:])
    if not np.isfinite(result).all():return None
    return result[::-1] if reverse else result

groups=set()
for lyrics in forms.values():
    for i in range(0,len(lyrics)-2,2):groups.add(tuple(lyrics[i:i+3]))
    if len(lyrics)>=3:groups.add(tuple(lyrics[-3:]))
groups=sorted(groups)
windows=sorted(set(range(2,last+1,10))|{last})
diagnostic=Counter();proposals=defaultdict(list)
for start in windows:
    for group in groups:
        direct=attention("voice",start,group)
        rev=attention("voice",start,group,True)
        if direct is None or rev is None:diagnostic["token_boundary"]+=1;continue
        if np.mean(direct[:,2]-rev[:,2])<.04 or np.max(direct[:,2])<.15:
            diagnostic["order_screen"]+=1;continue
        diagnostic["screen_pass"]+=1
        # Confirm surviving hypotheses using V120 three views and reverse/backing controls.
        alt=attention("voice",start-1,group)
        alt_rev=attention("voice",start-1,group,True)
        res=attention("residual",start-2,group)
        res_rev=attention("residual",start-2,group,True)
        neg=attention("backing",start,group)
        if any(v is None for v in (alt,alt_rev,res,res_rev,neg)):
            diagnostic["verification_boundary"]+=1;continue
        views=np.array([direct,alt,res]);reversed_views=np.array([rev,alt_rev,res_rev])
        if np.mean(views[:,:,2]-reversed_views[:,:,2])<.04:
            diagnostic["verification_order"]+=1;continue
        for i,line in enumerate(group):
            starts,ends,probs=views[:,i,:].T
            a,b=float(np.median(starts)),float(np.median(ends))
            if np.ptp(starts)>.35 or np.ptp(ends)>.35 or a<=start+.15 or b>=start+27.9 or not .45<=b-a<=12:
                diagnostic["time_bounds"]+=1;continue
            if np.median(probs)<.15 or np.median(probs)-neg[i,2]<.08 or np.median(probs-reversed_views[:,i,2])<-.05:
                diagnostic["backing_or_probability"]+=1;continue
            proposals[tuple(tokens(line))].append((a,b,start,group))
    print("V384_WINDOW",json.dumps(dict(start=start,groups=len(groups),confirmed=sum(map(len,proposals.values())),counters=dict(diagnostic))),flush=True)
# Cluster only agreeing overlapping-context proposals. A single context is
# not enough; complete-link tolerance prevents chaining distant repetitions.
def clusters(votes):
    parts=[]
    for vote in sorted(votes,key=lambda p:(p[0],p[1])):
        matches=[c for c in parts if all(max(abs(vote[j]-q[j]) for j in (0,1))<=.35 for q in c)]
        if len(matches)==1:matches[0].append(vote)
        elif not matches:parts.append([vote])
        else:continue
    result=[]
    for c in parts:
        if len({(p[2],p[3]) for p in c})<2:continue
        # Require genuinely different analysis windows, not duplicate form IDs.
        if len({p[2] for p in c})<2:continue
        p=min(c,key=lambda x:sum(abs(x[j]-median(q[j] for q in c)) for j in (0,1)))
        result.append(p[:2])
    return result
accepted={key:clusters(v) for key,v in proposals.items()}
scored={}
for name,lyrics in forms.items():
    nodes=[(i,a,b) for i,line in enumerate(lyrics) for a,b in accepted.get(tuple(tokens(line)),[])]
    scored[name]=solve_nodes(nodes)
ranked=sorted(scored,key=lambda name:scored[name][1]["unique_occurrences"],reverse=True)
choice=ranked[0]
if len(ranked)>1 and (choice!="repeated_refrain" or scored[choice][1]["unique_occurrences"]-scored[ranked[1]][1]["unique_occurrences"]<2):choice=None
audit=dict(song=song,source_seconds=duration,target_seconds=len(back)/22050,
     windows=len(windows),groups=len(groups),confirmed_context_votes=sum(map(len,proposals.values())),
     confirmed_clusters=sum(map(len,accepted.values())),counters=dict(diagnostic),
     forms={k:dict(total=len(forms[k]),text_sha256=digest(forms[k]),**v[1]) for k,v in scored.items()},
     selected=choice,full_audio=True,review_only=True)
audit["source_seconds"]=duration
print("V384_GUIDED_FULL",json.dumps(audit,sort_keys=True),flush=True)
Path("full-source-report.json").write_text(json.dumps(audit),encoding="utf8")
if choice is None:raise ValueError("recorded structure not uniquely supported")
lines=forms[choice];found=scored[choice][0]
def write_fixtures(mapping,directory):
    rows=[dict(line_id=str(k),start=a,end=b) for k,(a,b) in sorted(mapping.items())]
    if not rows:raise ValueError("no supported full-song source lines")
    Path(directory).mkdir(exist_ok=True)
    Path(directory,"text.json").write_text(json.dumps(lines),encoding="utf8")
    for j in range(3):
        root=Path(directory,str(j));root.mkdir(parents=True,exist_ok=True)
        a,b=Path(f"voice{song}.wav"),Path(f"music{j}.wav")
        ref="PTBRSRC000"+str(song);tgt="PTBRTGT000"+str(j)
        (root/"reference.wav").write_bytes(a.read_bytes());(root/"target.wav").write_bytes(b.read_bytes())
        ann=root/"reference.json"
        ann.write_text(json.dumps(dict(recording_id=ref,lines=rows,phrase_count=len(lines),machine_estimates=True)))
        pid=hashlib.sha256("|".join([ref,tgt,sha(a),sha(b),sha(ann)]).encode()).hexdigest()
        pair=dict(pair_id=pid,reference=dict(video_id=ref,wav="reference.wav",sha256=sha(a),duration_seconds=len(raw)/22050,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id=tgt,wav="target.wav",sha256=sha(b),duration_seconds=len(backs[str(j)])/22050))
        (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[pair])))
        (root.parent/(str(j)+".json")).write_text(json.dumps([None]*len(lines)))

baseline=dict(found)
write_fixtures(baseline,"fixtures-baseline")
# Freeze the V384 same-run baseline before invoking an independent model.
from ctc_recovery import recover
found,ctc_report=recover(lines,baseline,proposals,pcm,solve_nodes,tokens)
assert all(found[k]==v for k,v in baseline.items())
write_fixtures(found,"fixtures")
