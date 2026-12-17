import json,pathlib,sys
import numpy as np
import imageio_ffmpeg
import subprocess
from v60_bass_recovery import recover_bass,rate
root=pathlib.Path(sys.argv[1])
def read(name):
    p=root/(name+".mp3")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(rate),"-t","300","-f","f32le","-"])
    return np.frombuffer(raw,dtype="<f4").copy()
reports=[]
for k in ("1","3","36"):
    x=read(k+"-v");y=read(k+"-b")
    orig=recover_bass(x,y);delay=recover_bass(x,np.r_[np.zeros(2*rate,np.float32),y])
    neg=recover_bass(x,y[::-1].copy())
    cross=recover_bass(x,read("unknown"))
    verified=0;wrong=0
    for a,b in zip(orig,delay):
        if a["status"]=="bass_review":
            if b["status"]=="bass_review":
                err=1000*max(abs(a["start"]+2-b["start"]),abs(a["end"]+2-b["end"]))
                a["delayErrorMs"]=float(err)
                if err<=250:verified+=1
                else:wrong+=1
    row=dict(title=k,windows=len(orig),exact=sum(z["status"]=="exact" for z in orig),priorProposals=sum(z["status"] in ("context_review","edge_review") for z in orig),newProposals=sum(z["status"]=="bass_review" for z in orig),delayVerified=verified,wrongRelative=wrong,negativeProposals=sum(z["status"]!="unresolved" for z in neg+cross),rows=orig)
    reports.append(row);print("V60_RECOVERY_PAIR",json.dumps({k:v for k,v in row.items() if k!="rows"}),flush=True)
summary={key:sum(x[key] for x in reports) for key in ("windows","exact","priorProposals","newProposals","delayVerified","wrongRelative","negativeProposals")}
summary.update(independentLyricTruth=False,automaticProjection=False)
pathlib.Path("v60-bass-recovery.json").write_text(json.dumps(dict(summary=summary,rows=reports),allow_nan=False))
print("V60_RECOVERY_SUMMARY",json.dumps(summary),flush=True)
assert summary["exact"]==35 and summary["windows"]==64 and summary["priorProposals"]==18 and summary["delayVerified"]>0 and summary["delayVerified"]==summary["newProposals"] and summary["wrongRelative"]==0 and summary["negativeProposals"]==0
