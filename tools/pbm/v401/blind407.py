"""Independent model agreement is not reference truth. No transcript export."""
import json,sys,time,subprocess
from pathlib import Path
from link401 import lines_from,fetch,sha,AUDIO,TIMED
from vocal390 import tokens
import numpy as np,soundfile as sf
from scipy.signal import resample_poly
from math import gcd
from ctc390 import align
from pt_emissions import WEIGHTS
fetch(AUDIO,'source.ogg')
assert sha('source.ogg')=='505df9660c145abd8b412e77e3818ab19f0b5ead3eba45374f681f8da7507037'
x,sr=sf.read('source.ogg',dtype='float32',always_2d=True)
g=gcd(sr,16000)
sf.write('recognize.wav',resample_poly(x.mean(axis=1),16000//g,sr//g),16000,subtype='PCM_16')
tick=time.perf_counter()
subprocess.run(['dotnet','run','--no-build','--project','tools/pbm/v390/speech.csproj','-c','Release','--','recognize.wav','model.bin','words.json'],check=True)
print('BLIND407',sha('words.json'),round(time.perf_counter()-tick,2))
fetch(TIMED,'page')
lines=lines_from(Path('page').read_text(encoding='utf8'))
with np.load('emissions.npz',allow_pickle=False) as z:
    assert str(z['model'])==WEIGHTS and str(z['wav'])=='bc42b22a0d8e48a98c318030df6a5659bc4c61416ffab371a66e79cf82c17730'
    c=align(z['logp'],int(z['blank']),json.loads(str(z['vocab'])),lines)
speech=json.loads(Path('words.json').read_bytes())
seq=[(k,w['start']) for w in speech for k in tokens(w['text'])]
keys=[k for k,t in seq]
flat=[k for line in lines for k in tokens(line)]
matches=[]
for i,line in enumerate(lines):
    target=tokens(line)
    for n in (5,4,3):
        first=target[:n]
        if len(first)<n or sum(flat[j:j+n]==first for j in range(len(flat)))!=1:continue
        idx=[j for j in range(len(seq)) if keys[j:j+n]==first]
        if len(idx)==1:
            t=seq[idx[0]][1]
            matches.append(dict(index=i,prefix=n,blind=t,ctc=c[i]['start'],delta=t-c[i]['start']))
            break
print('CHECK407','words',len(speech),'unique',len(matches),'agree500',sum(abs(m['delta'])<=.5 for m in matches),'outliers',[m['index'] for m in matches if abs(m['delta'])>.5])
Path('consistency.json').write_text(json.dumps(dict(pairs=matches,projection_authority=False,human_truth=False)))
