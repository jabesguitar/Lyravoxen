"""Same authorized acquisition as V410. Independent of player and field DLL."""
from pathlib import Path
import json,time,resource,wave
import numpy as np
from pt_emissions import emissions
from link401 import acquire,predict

t=time.perf_counter()
acquire('https://www.youtube.com/watch?v=EM_uuPvWSQU')
wav=Path('source.wav')
cache={}
def run(mode,quant=False):
    before=time.perf_counter()
    count=emissions(wav,Path('pt'),Path('emissions.npz'),cache=cache,int8=quant)
    infer=time.perf_counter()
    predict()
    rows=json.loads(Path('draft.json').read_bytes())['selection']['rows']
    now=time.perf_counter()
    print('V411_METRIC',mode,'inferred',count,'read_model_compute_save_s',round(infer-before,3),
          'align_save_s',round(now-infer,3),'total_s',round(now-(t if mode=='cold' else before),3),
          'peak_KiB',resource.getrusage(resource.RUSAGE_SELF).ru_maxrss,'cpu_s_cumulative',round(time.process_time(),3),flush=True)
    return count,{r['index']:r['start'] for r in rows}
def compare(label,rows):
    diff=[abs(base[k]-v) for k,v in rows.items() if k in base]
    print('V411_DELTA',label,len(rows),len(diff),sum(x<=.25 for x in diff),max(diff,default=None),flush=True)
original=wav.read_bytes()
n,base=run('cold')
assert len(base)==36
assert run('reuse')==(0,base)
# Change one second on the boundary: both overlapping windows must be invalidated.
with wave.open(str(wav)) as f:
    params=f.getparams()
    samples=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2').copy()
samples[16000*80:16000*81]//=2
with wave.open(str(wav),'wb') as f:
    f.setparams(params)
    f.writeframes(samples.tobytes())
count,changed=run('edit')
assert count==2
compare('edit',changed)
wav.write_bytes(original)
assert run('restore')==(2,base)
count,q=run('int8',True)
assert count==n
compare('int8',q)
