"""V70: verify V56 original hashes and immutable V58 per-window receipts.
Materialize V67 individual proposals, then apply qualified MUSDB fallback.
No independent lyric truth or automatic projection."""
import json,sys,pathlib,time,subprocess,hashlib
import numpy as np
import torch,torchaudio,imageio_ffmpeg
from scipy import signal
from v59_occurrence_core import recover_edges,rate
from v61_short_recovery import ShortBackingMatcher,prepare
root=pathlib.Path(sys.argv[1]); evidence=pathlib.Path(sys.argv[2])
torch.set_num_threads(2)
def read(p):
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(rate),"-t","300","-f","f32le","-"])
    x=np.frombuffer(raw,dtype="<f4").copy()
    assert len(x)>54*rate and np.isfinite(x).all()
    return x
model=None
def separate(x):
    y=signal.resample_poly(x,2,1).astype(np.float32)
    width=441000; stride=352800; overlap=width-stride
    accum=np.zeros(len(y),np.float32); weights=np.zeros(len(y),np.float32)
    for start in range(0,len(y),stride):
        seg=y[start:start+width]; length=len(seg)
        if length<width:seg=np.pad(seg,(0,width-length))
        inp=torch.from_numpy(np.stack([seg,seg]))[None]
        with torch.inference_mode():out=model(inp)[0,:3].sum(dim=0).mean(dim=0).cpu().numpy()[:length]
        w=np.ones(length,np.float32)
        if start:w[:min(overlap,length)]=np.linspace(0,1,min(overlap,length),dtype=np.float32)
        if start+length<len(y):w[-overlap:]=np.linspace(1,0,overlap,dtype=np.float32)
        accum[start:start+length]+=out*w;weights[start:start+length]+=w
    assert np.all(weights>0)
    z=signal.resample_poly(accum/weights,1,2)[:len(x)]
    assert len(z)==len(x) and np.isfinite(z).all()
    return z

def fill(rows,x,y,status="neural_review"):
    output=[dict(q) for q in rows];ref=prepare(x,rate);m=ShortBackingMatcher(prepare(y,rate))
    for q in output:
        if q["status"]!="unresolved":continue
        a,b=q["s"],q["e"]
        starts=np.linspace(a,b-4,max(2,int(np.ceil((b-a-4)/2))+1))
        hits=[m.match(ref,float(s)) for s in starts]
        if not all(hits):continue
        offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
        if max(offsets)-min(offsets)>.025:continue
        u=a+float(np.median(offsets));v=b+float(np.median(offsets))
        if not 0<=u<v<=len(y)/rate:continue
        if any(p["start"] is not None and ((p["e"]<=a and p["end"]>u+.001) or (p["s"]>=b and p["start"]<v-.001) or (u<p["end"]-.001 and p["start"]<v-.001)) for p in output if p is not q):continue
        q.update(status=status,start=u,end=v,discovery=min(h["discovery"] for h in hits),heldout=min(h["heldout"] for h in hits),margin=min(h["margin"] for h in hits))
    return output

v56=json.loads((evidence/"v56-real-acceptance.json").read_text())
v58=json.loads((evidence/"v58-edge-recovery.json").read_text())
prior={q["title"]:q["rows"] for q in v58["rows"]}
assert v58["summary"]["exact"]==35 and v58["summary"]["priorProposals"]==8 and v58["summary"]["newProposals"]==10
base="https://hinos-times.com.br/harpa/wp-content/uploads/"
names={"1":("2016/08/001..-Chuva-De-Graca.mp3","2022/11/1.Chuva-De-Graca-playback.mp3",19,15,0),"3":("2016/08/003..-Plena-Paz.mp3","2022/11/3.Plena-Paz-playback.mp3",23,20,1),"36":("2016/08/036..-O-Exilado.mp3","2022/11/36.O-Exilado-playback.mp3",22,18,1)}
root.mkdir(parents=True,exist_ok=True); reports=[];models={}
def load(name,url):
    p=root/(name+".mp3")
    subprocess.run(["curl","--fail","--location","--connect-timeout","10","--max-time","40","--max-filesize","20000000","-o",str(p),base+url],check=True)
    digest=hashlib.sha256(p.read_bytes()).hexdigest()
    if digest!=v56["hashes"][name]:raise ValueError("source hash changed: "+name)
    return read(p),digest
def verify(a,b,status):
    A=[q for q in a if q["status"]==status]; B={(q["s"],q["e"]):q for q in b if q["status"]==status}
    errors=[]
    for q in A:
        p=B.get((q["s"],q["e"]))
        if p is None:raise ValueError("delay missing "+status)
        e=1000*max(abs(q["start"]+2-p["start"]),abs(q["end"]+2-p["end"]))
        if e>250:raise ValueError("relative clock "+status)
        errors.append(e)
    return errors
for k,(u,v,total,covered,prior_new) in names.items():
    try:
        x,hx=load(k+"-v",u); y,hy=load(k+"-b",v)
        old=recover_edges(x,y); delay=recover_edges(x,np.r_[np.zeros(2*rate,np.float32),y])
        assert len(old)==total and sum(q["status"]!="unresolved" for q in old)==covered
        for q,p in zip(old,prior[k]):
            assert q["status"]==p["status"] and abs(q["s"]-p["s"])<1e-6 and abs(q["e"]-p["e"])<1e-6
            if q["start"] is not None:assert max(abs(q["start"]-p["start"]),abs(q["end"]-p["end"]))<=.001
        # Reuse immutable V58 original times, reconstruct V67 PLUS receipts because they were not saved individually.
        old=[dict(q) for q in prior[k]]
        blank=[dict(s=q["s"],e=q["e"],status="unresolved",start=None,end=None) for q in old]
        for name,bundle,status in (("plus",torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS,"neural_review"),("musdb",torchaudio.pipelines.HDEMUCS_HIGH_MUSDB,"musdb_review")):
            if name not in models:
                models[name]=bundle.get_model().eval()
                assert list(models[name].sources)==["drums","bass","other","vocals"]
            model=models[name]
            t=time.perf_counter(); z=separate(x)
            a=fill(old,z,y,status); d=fill(delay,z,np.r_[np.zeros(2*rate,np.float32),y],status)
            errors=verify(a,d,status)
            neg=fill(blank,z,y[::-1].copy(),status)+fill(blank,z,np.zeros_like(y),status)
            assert all(q["status"]=="unresolved" for q in neg),"negative acceptance"
            assert all(q==p for q,p in zip(a,old) if p["status"]!="unresolved"),"prior mutated"
            if name=="plus":assert len(errors)==prior_new,"V67 count mismatch"
            old,delay=a,d
            print("V70_HARPA_STAGE",json.dumps(dict(hymn=k,method=name,new=len(errors),maxRelativeMs=max(errors,default=None),seconds=time.perf_counter()-t)),flush=True)
        row=dict(hymn=k,status="tested",sourceHash=hx,targetHash=hy,total=total,prior=covered+prior_new,new=sum(q["status"]=="musdb_review" for q in old),rows=old)
    except (subprocess.CalledProcessError,ValueError,AssertionError) as e:
        row=dict(hymn=k,status="blocked_or_rejected",reason=str(e)[:500])
    reports.append(row)
    print("V70_HARPA",json.dumps({k:v for k,v in row.items() if k!="rows"}),flush=True)
tested=[q for q in reports if q["status"]=="tested"]
summary=dict(tested=len(tested),prior=sum(q["prior"] for q in tested),new=sum(q["new"] for q in tested),total=sum(q["total"] for q in tested),independentLyrics=False,automaticProjection=False)
pathlib.Path("v70-harpa.json").write_text(json.dumps(dict(summary=summary,rows=reports),allow_nan=False))
print("V70_HARPA_SUMMARY",json.dumps(summary),flush=True)
assert len(tested)==3 and summary["prior"]==55
