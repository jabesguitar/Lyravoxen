"""Inspect exact frozen gates and run an additional combined transformation.
Report numerical evidence only. No labels passed to the estimator.
"""
import sys
import json
import csv
import time
from pathlib import Path
import librosa
import numpy as np
from scipy.signal import resample_poly
from phase_selective import recover as phase
from scale_specialist import recover as scale
from consensus_worker import consensus, prepare, Fraction
from test_music_diversity import NAMES

sr = 22050
name = NAMES[int(sys.argv[1])]
x,_ = librosa.load(Path('hold',name+'.mp3'),sr=sr,mono=True)
with Path('hold',name+'.csv').open(encoding='utf-8-sig') as f:
    spans = {str(i):(float(v['start_time']),float(v['end_time'])) for i,v in enumerate(csv.DictReader(f))}
spans = {i:(s,e) for i,(s,e) in spans.items() if 0<=s<e<=len(x)/sr and e-s>=.6}
def quant(z):
    return (np.clip(z,-1,1)*32767).astype(np.int16).astype(float)/32768

def trace(frame,event,value):
    if event!='return':
        return
    d = frame.f_locals
    if frame.f_code.co_name=='anchor' and frame.f_code.co_filename.endswith('phase_selective.py'):
        stats.append([int(d['a']),round(float(np.linalg.norm(d['q'])),6),round(d['best'],4),
                      round(d['best']-d['rival'],4),int(d['i']-d['a']),value is not None])
    if frame.f_code.co_name=='_positive_match' and frame.f_code.co_filename.endswith('shared_backing_matcher.py'):
        stats.append([round(d['start_seconds'],3),round(float(np.linalg.norm(d['q'])),5),
                      round(d.get('best',0.),4),round(d.get('best',0.)-d.get('rival',0.),4),
                      round(d.get('verify',0.),4),int(d.get('index',0)-d['a']),value is not None])
    if frame.f_code is scale.__code__ and event=='return':
        report["choices"] = [str(q) for q in d["choices"]]

report = dict(song=name,eligible=len(spans))
for mode in ['phase','tempo','slower']:
    z=x.copy()
    if mode=='phase':
        lo,hi=int(len(z)*.25),int(len(z)*.55)
        z[lo:hi]*=np.where(np.arange(hi-lo)//(sr//2)%2,1,-1)
    else:
        z=resample_poly(z,10,11) if mode=='tempo' else resample_poly(z,11,10)
    y=quant(np.r_[np.zeros(sr//5),z*.72])
    stats=[]
    sys.setprofile(trace)
    try:
        out=(phase if mode=='phase' else scale)(quant(x),y,spans)
    finally:
        sys.setprofile(None)
    report[mode]=dict(windows=stats,proposals=len(out if mode=='phase' else out[0]))
    if mode!='phase':
        report[mode]['choices']=report.pop('choices')
# Combined stress, different ratio, delay and polarity cadence. Isolated expert only.
q=Fraction(12,13)
z=resample_poly(x,q.numerator,q.denominator)
z*=np.where(np.arange(len(z))//8039%2,1,-1)
y=quant(np.r_[np.zeros(3020),z*.57])
t=time.perf_counter()
out,detail=consensus(prepare(resample_poly(quant(x),12,13),sr),prepare(y,sr),spans,q)
errors=[max(abs(a*float(q)+3020/sr-v[k]) for a,k in zip(spans[i],['start','end'])) for i,v in out.items()]
report['combined']=dict(proposed=len(out),errors=sum(e>.25 for e in errors),maximum=max(errors,default=None),seconds=time.perf_counter()-t,detail=detail)
Path('report.json').write_text(json.dumps(report,allow_nan=False))
print('WINDOWS_RESULT '+json.dumps(report,allow_nan=False))
assert not any(e>.25 for e in errors)
