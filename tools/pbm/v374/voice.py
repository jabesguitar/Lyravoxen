"""First-stanza ablation. Only counts leave the temporary CI workspace."""
import hashlib,json,sys,time
from pathlib import Path
import numpy as np
from faster_whisper import WhisperModel
from huggingface_hub import snapshot_download
from scipy.signal import resample_poly
from v120_review import (identify,fit_clock,decode,align,mask,onset,attention,
                         candidates,first_stanza)
from clock import load


def repair(model,voice,music,lines,old):
    # Only fill gaps. Require corroboration across distinct text contexts
    # and three independently rendered views per context.
    entrance=onset(voice,music)
    residual=mask(voice,music)
    out=dict(old)
    stats={}
    if not old:return out,{"no_baseline":1}
    def reject(key):
        stats[key]=stats.get(key,0)+1
    for i in range(len(lines)):
        if i in old:continue
        prior=max([k for k in old if k<i],default=None)
        following=min([k for k in old if k>i],default=None)
        votes=[]
        contexts=set()
        for n in (3,4,5,6):
            lo=max(0,min(i-1,len(lines)-n))
            hi=min(len(lines),lo+n)
            if (lo,hi) in contexts:continue
            contexts.add((lo,hi))
            if lo==0:left=entrance
            elif lo in old:left=old[lo][0]
            else:continue
            start=max(2,int(left)-3)
            if start+30>len(voice)/16000:continue
            group=lines[lo:hi]
            j=i-lo
            views=[attention(model,z,group,start-k) for k,z in enumerate((voice,voice,residual))]
            raw=np.array([p[0] for p in views])
            rev=np.array([p[1] for p in views])
            if not np.isfinite(raw).all() or not np.isfinite(rev).all():continue
            if np.mean(raw[:,:,2]-rev[:,:,2])<.04:reject("order");continue
            starts,ends,prob=raw[:,j,:].T
            a,b=float(np.median(starts)),float(np.median(ends))
            if i==0:
                if not np.any(abs(starts-entrance)<=.35):reject("onset");continue
                a=entrance
            elif np.ptp(starts)>.35 or a<=start+.15:reject("start");continue
            if b>=start+27.9 or np.ptp(ends)>.35 or not .45<=b-a<=12:reject("end");continue
            control=attention(model,music,group,start)[0][j]
            if np.median(prob)<.15 or np.median(prob)-control[2]<.08:reject("backing");continue
            if np.median(prob-rev[:,j,2])<-.05:reject("reverse");continue
            if (prior is not None and old[prior][1]>a) or (following is not None and b>old[following][0]):
                reject("overlap");continue
            votes.append((a,b))
        if len(votes)>=2 and np.max(np.ptp(votes,axis=0))<=.25:
            a,b=map(float,np.median(votes,axis=0))
            if all((k<i and end<=a) or (k>i and start>=b) for k,(start,end) in out.items()):
                out[i]=(a,b)
        else:reject("insufficient_consensus")
    return out,stats


def main():
    for i in range(3):load(i)
    refs={str(i):decode(Path(f"voice{i}.mp3"),"ffmpeg")[0] for i in range(3)}
    texts=[first_stanza(Path(f"source{i}.html").read_bytes()) for i in range(3)]
    assert list(map(len,texts))==[6,4,8]
    out=snapshot_download(repo_id="Systran/faster-whisper-small",
        revision="536b0662742c02347bc0e980a01041f333bce120",local_dir="small",
        allow_patterns=["model.bin","config.json","tokenizer.json","vocabulary.txt"])
    with (Path(out)/"model.bin").open("rb") as f:
        assert hashlib.file_digest(f,"sha256").hexdigest()=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
    model=WhisperModel(str(out),device="cpu",compute_type="int8",cpu_threads=4,local_files_only=True)
    reports=[]
    for i in range(3):
        start=time.monotonic()
        raw=decode(Path(f"music{i}.mp3"),"ffmpeg")[0]
        winner,anchors,hits=identify(raw,refs)
        assert winner==str(i)
        anchors=fit_clock(anchors)
        voice,back=[resample_poly(z[:22050*80],320,441).astype("f") for z in (refs[winner],raw)]
        music,clock=align(voice,back,anchors,16000)
        for j,lines in enumerate(texts):
            old=candidates(model,voice,music,lines)
            new,stats=repair(model,voice,music,lines,old)
            def supported(found):
                return sum(min(abs(h["referenceStart"]+3-a) for h in anchors)<=6
                    and 1<=a*(1+clock["driftPPM"]/1e6)+clock["offset"]<b*(1+clock["driftPPM"]/1e6)+clock["offset"]<=len(raw)/22050
                    for a,b in found.values())
            d=dict(song=i,text=j,baseline=supported(old),after=supported(new),count=len(lines),
                   retained=all(new[k]==v for k,v in old.items()),reasons=stats)
            print("VOICE_COUNTS "+json.dumps(d),flush=True)
            reports.append(d)
        print("ELAPSED",i,time.monotonic()-start,flush=True)
    Path("report.json").write_text(json.dumps(dict(results=reports,human_truth=False,projection=False)))
    assert all(r["retained"] and (r["song"]==r["text"] or r["after"]==0) for r in reports)

if __name__=="__main__":main()
