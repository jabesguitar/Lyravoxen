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

from short_worker import consensus as refined
from test_guards import run
run()
report = dict(song=name,eligible=len(spans))
for mode in ['phase_alt','combined','reversed','repeat']:
    q=Fraction(12,13) if mode=='combined' else Fraction(1)
    z=resample_poly(x,q.numerator,q.denominator)
    if mode=='combined':
        z*=np.where(np.arange(len(z))//8039%2,1,-1)
    elif mode=='phase_alt':
        lo,hi=int(len(z)*.25),int(len(z)*.55)
        z[lo:hi]*=np.where(np.arange(hi-lo)//(sr//3)%2,1,-1)
    elif mode=='reversed':
        z=z[::-1]
    else:
        z=np.resize(z[sr:3*sr],len(z))
    delay=3020 if mode=='combined' else sr//5
    y=quant(np.r_[np.zeros(delay),z*(.57 if mode=='combined' else .72)])
    ref=prepare(resample_poly(quant(x),q.numerator,q.denominator),sr)
    dst=prepare(y,sr)
    pair={}
    for label,fn in [('prior',consensus),('refined',refined)]:
        t=time.perf_counter()
        out,detail=fn(ref,dst,spans,q)
        errors=[max(abs(a*float(q)+delay/sr-v[k]) for a,k in zip(spans[i],['start','end'])) for i,v in out.items()]
        pair[label]=dict(ids=list(out),errors=sum(e>.25 for e in errors),maximum=max(errors,default=None),seconds=time.perf_counter()-t)
    report[mode]=pair
    assert not set(pair['prior']['ids'])-set(pair['refined']['ids'])
    assert not pair['refined']['errors']
    if mode in ('reversed','repeat'):assert not pair['refined']['ids']
Path('report.json').write_text(json.dumps(report,allow_nan=False))
print('STRESS_RESULT '+json.dumps(report,allow_nan=False))
