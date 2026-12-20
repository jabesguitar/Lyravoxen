"""Qwen independent lexical evidence with qualified matched-backing subtraction.
No stems claimed. No lyric prompting, forced timing, or projection authority."""
import sys,json,time,hashlib,re,unicodedata,subprocess,resource
from pathlib import Path
import numpy as np
from scipy import signal
import torch,imageio_ffmpeg
from qwen_asr import Qwen3ASRModel
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher
from v102_vozguia import mask
root=Path(sys.argv[1]);sr=16000
torch.set_num_threads(3)
def tok(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
lines=[tok(s) for s in ("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")]
def read(name,sha,rate):
    p=root/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=sha:raise ValueError("source identity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(rate),"-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if not 60*rate<=len(x)<=330*rate or not np.isfinite(x).all():raise ValueError("PCM")
    return x
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7",sr);b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a",sr)
q=prepare(read("choral","2c833a237214afa98c09c244dc6715b88feb70f7",22050),22050)
m=VerifiedBackingMatcher(prepare(read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a",22050),22050))
# Fixed early region, held-out later region. Do not fit to recognized words.
hits=[h for sec in range(2,17,2) if (h:=m.match(q,float(sec))) is not None]
if len(hits)<2:raise ValueError("no qualified backing")
offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
if np.ptp(offsets)>.1:raise ValueError("unstable backing")
guess=round(float(np.median(offsets))*sr);lo=guess-1600;hi=guess+1600
start,end=3*sr,11*sr
x=a[start:end].astype(np.float64);search=b[start+lo:end+hi].astype(np.float64)
raw=signal.correlate(search,x,mode="valid",method="fft");cs=np.r_[0.,np.cumsum(search**2)]
den=np.sqrt(np.maximum(1e-12,cs[len(x):]-cs[:-len(x)]))*np.linalg.norm(x)
lag=int(np.argmax(raw/den))+lo
p=b[start+lag:end+lag].astype(np.float64)
gain=float(x@p/max(1e-12,p@p))
corr=lambda x,y:float(x@y/max(1e-12,np.linalg.norm(x)*np.linalg.norm(y)))
train=corr(x,p);held=corr(a[12*sr:20*sr],b[12*sr+lag:20*sr+lag])
eligible=.2<=gain<=3 and train>=.35 and held>=.25
print("V270_BACKING "+json.dumps(dict(anchors=len(hits),lag=lag,gain=gain,train=train,heldout=held,eligible=eligible)),flush=True)
if not eligible:raise ValueError("backing subtraction unqualified")
aligned=np.zeros_like(a);left=max(0,-lag);right=min(len(a),len(b)-lag)
aligned[left:right]=b[left+lag:right+lag]
residual=a-gain*aligned
# Only actual authorized audio. Two representations of the same recording
# aren't independent human labels. Wrong lyrics are fixed reordered controls.
variants={"raw":a,"residual":residual,"mask65":mask(a,aligned*gain*.65),"negative":aligned}
def dist(a,b):
    d=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        n=[i]
        for j,y in enumerate(b,1):n.append(min(n[-1]+1,d[j]+1,d[j-1]+(x!=y)))
        d=n
    return d[-1]
def scores(text):
    result=[]
    for line in lines:
        n=len(line)
        best=min((dist(line,text[i:i+k]) for k in range(max(1,n-2),n+3) for i in range(max(0,len(text)-k+1))),default=n)
        result.append(max(0.,1-best/n))
    return result
# Scan the entire authorized recording, not just the prior 65-second excerpt.
# Published anthem text is used for evaluation only, never ASR prompting.
from faster_whisper import WhisperModel
import gc
from collections import Counter
from v203_tonal_clock_alignment import compare
full="""Ouviram do Ipiranga as margens plácidas
De um povo heroico o brado retumbante
E o sol da liberdade em raios fúlgidos
Brilhou no céu da pátria nesse instante
Se o penhor dessa igualdade
Conseguimos conquistar com braço forte
Em teu seio ó liberdade
Desafia o nosso peito a própria morte
Ó pátria amada
Idolatrada
Salve salve
Brasil um sonho intenso um raio vívido
De amor e de esperança à terra desce
Se em teu formoso céu risonho e límpido
A imagem do Cruzeiro resplandece
Gigante pela própria natureza
És belo és forte impávido colosso
E o teu futuro espelha essa grandeza
Terra adorada
Entre outras mil
És tu Brasil
Ó pátria amada
Dos filhos deste solo és mãe gentil
Pátria amada Brasil
Deitado eternamente em berço esplêndido
Ao som do mar e à luz do céu profundo
Fulguras ó Brasil florão da América
Iluminado ao sol do Novo Mundo
Do que a terra mais garrida
Teus risonhos lindos campos têm mais flores
Nossos bosques têm mais vida
Nossa vida no teu seio mais amores
Ó pátria amada
Idolatrada
Salve salve
Brasil de amor eterno seja símbolo
O lábaro que ostentas estrelado
E diga o verde-louro dessa flâmula
Paz no futuro e glória no passado
Mas se ergues da justiça a clava forte
Verás que um filho teu não foge à luta
Nem teme quem te adora a própria morte
Terra adorada
Entre outras mil
És tu Brasil
Ó pátria amada
Dos filhos deste solo és mãe gentil
Pátria amada Brasil""".splitlines()
all_lines=[tuple(tok(t)) for t in full]
counts=Counter(all_lines)
# repeated refrains require occurrence binding, not a guessed time
inventory={i+1:list(q) for i,q in enumerate(all_lines) if counts[q]==1 and len(q)>=4}
duration=len(a)/sr
starts=sorted(set([0,16,19,22,25]+list(range(0,max(1,int(duration)-5),15))))
starts=[x for x in starts if x+5<=duration]
rows=[];wh=[];transfers=[]
def save():
    Path("v275-evidence.json").write_text(json.dumps(dict(reference_seconds=duration,target_seconds=len(b)/sr,expected_lines=len(full),unique_eligible=len(inventory),qwen=rows,whisper=wh,transfers=transfers,review_only=True,human_truth=False),indent=2,allow_nan=False))
def unique_hits(text):
    return {i:ix[0] for i,line in inventory.items() if len(ix:=[j for j in range(len(text)-len(line)+1) if text[j:j+len(line)]==line])==1}
def clip(start,variant):
    stop=min(len(a),(start+30)*sr);begin=start*sr
    raw=a[begin:stop];back=aligned[begin:stop]
    # independently check local waveform support before residual use.
    # no claim of absent vocal from failed correlation.
    mid=len(raw)//2
    support=corr(raw[:mid],back[:mid])>=.25 and corr(raw[mid:],back[mid:])>=.25
    x=(raw-gain*back if variant=="residual" and support else raw if variant=="residual" else back).astype(np.float32)
    return x/max(1.,float(np.max(np.abs(x)))),bool(support)
t0=time.perf_counter()
qwen=Qwen3ASRModel.from_pretrained(str(root/"asr"),dtype=torch.float32,device_map="cpu",local_files_only=True,max_inference_batch_size=1,max_new_tokens=128)
for start in starts:
    x,used=clip(start,"residual");t=time.perf_counter()
    text=tok(qwen.transcribe(audio=(x,sr),language="Portuguese")[0].text)
    row=dict(offset=start,end=start+len(x)/sr,residual_used=used,exact=list(unique_hits(text)),seconds=time.perf_counter()-t)
    rows.append(row);save();print("V275_QWEN "+json.dumps(row),flush=True)
del qwen;gc.collect()
model=WhisperModel(str(root/"whisper"),device="cpu",compute_type="int8",cpu_threads=3,num_workers=1,local_files_only=True)
for variant,windows in (("residual",starts),("negative",list(range(0,int(duration)-5,30)))):
    for start in windows:
        x,used=clip(start,variant);t=time.perf_counter()
        seg,_=model.transcribe(x,language="pt",beam_size=5,temperature=0,word_timestamps=True,vad_filter=False,condition_on_previous_text=False)
        words=[(k,float(w.start)+start,float(w.end)+start) for z in seg for w in z.words or [] if w.start is not None and w.end is not None for k in tok(w.word)]
        hits=[]
        for i,j in unique_hits([w[0] for w in words]).items():
            a0,b0=words[j][1],words[j+len(inventory[i])-1][2]
            if np.isfinite(a0+b0) and start<=a0<b0<=start+len(x)/sr+.05:hits.append(dict(line=i,start=a0,end=b0))
        row=dict(variant=variant,offset=start,residual_used=used,hits=hits,seconds=time.perf_counter()-t)
        wh.append(row);save();print("V275_WHISPER "+json.dumps(row),flush=True)
if any(r["hits"] for r in wh if r["variant"]=="negative"):raise ValueError("instrumental exact phrase")
candidates=[]
for i in inventory:
    z=[h for r in wh if r["variant"]=="residual" for h in r["hits"] if h["line"]==i]
    if len(z)<2 or max(np.ptp([h[k] for h in z]) for k in ("start","end"))>.35:continue
    start=float(np.median([h["start"] for h in z]));end=float(np.median([h["end"] for h in z]))
    if not any(i in r["exact"] and r["offset"]<=start<end<=r["end"]+.05 for r in rows):continue
    candidates.append(dict(line=i,start=start,end=end,whisper_views=len(z)))
# Don't resolve conflicts using the known text ordering after the fact.
if any(a["end"]>b["start"]+.05 for a,b in zip(candidates,candidates[1:])):raise ValueError("crossed phrase inventory")
if candidates:
    ref22=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7",22050)
    tgt22=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a",22050)
    points=[t for c in candidates for t in (c["start"],c["end"])]
    tonal=compare(ref22,tgt22,points)
    print("V275_TONAL "+json.dumps(dict(status=tonal["status"],points=len(points))),flush=True)
    if tonal["status"]=="candidate":
        for j,c in enumerate(candidates):
            t1,t2=tonal["proposals"][2*j:2*j+2]
            # local matched waveform direct and disjoint support per endpoint.
            endpoints=[]
            for t in (c["start"],c["end"]):
                local=[h for sec in range(max(0,int(t)-8),min(int(duration)-6,int(t)+8)+1,2) if (h:=m.match(q,float(sec))) is not None]
                valid=[a1["playbackStart"]-a1["referenceStart"] for a1 in local for b1 in local if a1["referenceStart"]<=t<=a1["referenceEnd"] and (a1["referenceEnd"]<=b1["referenceStart"] or b1["referenceEnd"]<=a1["referenceStart"]) and abs((a1["playbackStart"]-a1["referenceStart"])-(b1["playbackStart"]-b1["referenceStart"]))<=.1]
                endpoints.append(t+float(np.median(valid)) if valid and np.ptp(valid)<=.1 else None)
            if None not in endpoints and max(abs(x-y) for x,y in zip(endpoints,(t1,t2)))<=.25 and 0<=endpoints[0]<endpoints[1]<=len(b)/sr:
                transfers.append(dict(**c,target_start=endpoints[0],target_end=endpoints[1],display_at=max(0,endpoints[0]-1),review_only=True))
                save()
save();print("V275_COMPLETE "+json.dumps(dict(reference_seconds=duration,target_seconds=len(b)/sr,inventory=len(full),unique_eligible=len(inventory),reference_candidates=len(candidates),target_candidates=len(transfers),elapsed=time.perf_counter()-t0)),flush=True)
