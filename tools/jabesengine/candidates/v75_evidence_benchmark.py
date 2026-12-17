import json,sys,pathlib
import numpy as np
from scipy.io import wavfile
from v75_musical_evidence import RATE,pitch,compare_pitch,structure
from v74_fastsync_cache import sha,load_verified_receipt,events,Gate
lane=sys.argv[1]
def tone(m,d):
    t=np.arange(round(d*RATE))/RATE
    return .2*np.sin(2*np.pi*440*2**((m-69)/12)*t)
def melody(notes):return np.concatenate([tone(n,1) for n in notes])
if lane=="melody":
    a=melody([60,62,64,67,65,64,62,60]);b=melody([n+3 for n in [60,62,64,67,65,64,62,60]])
    p=compare_pitch(pitch(a),pitch(b))
    wrong=compare_pitch(pitch(a),pitch(melody([60,67,61,66,59,71,64,60])))
    assert abs(p["shift"]-3)<.3 and p["p95Residual"]<.5 and wrong["p95Residual"]>1
    result=dict(lane=lane,transposition=p,unrelated=wrong,synthetic=True)
elif lane=="structure":
    x=np.concatenate([tone(60,6),tone(66,6),tone(60,6),tone(69,6)])
    hits=structure(x);expected=[6,12,18]
    found=sum(any(abs(q["seconds"]-t)<=.3 for q in hits) for t in expected)
    assert found==3 and len(hits)==3
    result=dict(lane=lane,expected=expected,found=found,boundaries=hits,synthetic=True)
elif lane=="real-vocal":
    sr,x=wavfile.read(pathlib.Path(sys.argv[2])/"vocal.wav")
    assert sr==RATE and x.ndim==1 and x.dtype==np.int16
    x=x[12*RATE:32*RATE].astype(np.float64)/32768
    a=pitch(x);b=pitch(x*.4)
    p=compare_pitch(a,b)
    assert p["paired"]>=10 and abs(p["shift"])<.05 and p["p95Residual"]<.05
    result=dict(lane=lane,realRecording=True,amplitudeInvariance=p,frames=len(a),absolutePitchTruth=False)
else:
    a=b"synthetic reference";b=b"synthetic target"
    d=dict(summary=dict(tested=3,prior=55,total=64,new=0),rows=[dict(status="tested",sourceHash=sha(a),targetHash=sha(b),hymn="fixture",total=2,prior=1,rows=[dict(s=0,e=8,status="exact",start=1,end=9),dict(s=8,e=16,status="unresolved",start=None,end=None)])])
    blob=json.dumps(d).encode();h=sha(blob)
    rec=load_verified_receipt(blob,h,a,b,20,20)
    def rejects(f):
        try:f()
        except ValueError:return True
        return False
    ev=list(events(rec,"new"));old=list(events(rec,"old"))
    g=Gate("new",sha(b),h)
    checks=[rejects(lambda:load_verified_receipt(blob,"0"*64,a,b,20,20)),rejects(lambda:load_verified_receipt(blob,h,a,b+b"x",20,20)),rejects(lambda:load_verified_receipt(blob,h,a+b"x",b,20,20)),rejects(lambda:load_verified_receipt(blob,h,a,b,20,1)),not g.accept(old[0]),not g.accept(ev[1]),g.accept(ev[0]),not g.accept(ev[0]),not g.accept(dict(ev[1],automaticProjection=True)),all(g.accept(e) for e in ev[1:]),not g.accept(ev[-1]),all(e["automaticProjection"] is False for e in ev)]
    assert all(checks);result=dict(lane=lane,passed=sum(checks),total=len(checks),synthetic=True)
result.update(automaticProjection=False,independentLyrics=False)
pathlib.Path("v75-"+lane+".json").write_text(json.dumps(result,allow_nan=False))
print("V75_EVIDENCE",json.dumps(result,allow_nan=False),flush=True)
