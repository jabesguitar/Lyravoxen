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


from independent import independent, review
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
        evidence=independent(model,voice,music)
        for j,lines in enumerate(texts):
            old=candidates(model,voice,music,lines) if i==j else {}
            new,stats=review(evidence,lines,old)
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
    assert all(r["retained"] and (r["song"]==r["text"] or r["after"]==0 and r["reasons"].get("missing_context",0)==0) for r in reports)

if __name__=="__main__":main()
