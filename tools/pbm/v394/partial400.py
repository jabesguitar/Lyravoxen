"""Recover one missing interior estimate using immutable neighbors. No truth in proposal path."""
from pathlib import Path
import hashlib,json,statistics,time
import numpy as np
from ctc390 import align

def repair(p,blank,vocab,lines,saved,k):
    if len(lines)!=len(saved) or not 0<k<len(lines)-1 or saved[k] is not None:return None
    a,b=saved[k-1],saved[k+1]
    if not a or not b or a['index']!=k-1 or b['index']!=k+1:return None
    if not 0<=a['start']<a['end']<b['start']<b['end']<=len(p)*.02:return None
    if b['end']-a['start']>20 or min(a['support'],b['support'])<.1:return None
    lo=max(0,round(a['start']*50)-5)
    hi=min(len(p),round(b['end']*50)+5)
    try:left,row,right=align(p[lo:hi],blank,vocab,lines[k-1:k+2])
    except ValueError:return None
    if any(abs(x[field]+lo*.02-y[field])>.12 for x,y in [(left,a),(right,b)] for field in ['start','end']):return None
    row.update(index=k,start=round(row['start']+lo*.02,2),end=round(row['end']+lo*.02,2))
    if row['support']<.1 or not a['end']-1e-8<=row['start']<row['end']<=b['start']+1e-8:return None
    return row

def main():
    sha=lambda x:hashlib.sha256(Path(x).read_bytes()).hexdigest()
    d=json.loads(Path('measured.json').read_bytes())
    assert d['textSha256']==sha('plain.json') and d['wav']==sha('choir.wav') and d['projection_authority'] is False
    lines=json.loads(Path('plain.json').read_bytes())
    with np.load('emissions.npz',allow_pickle=False) as z:
        assert str(z['wav'])==d['wav'] and str(z['model'])==d['model']
        p,blank,vocab=z['logp'],int(z['blank']),json.loads(str(z['vocab']))
    args=p,blank,vocab,lines
    times=[]
    for _ in range(3):
        t=time.perf_counter();base=align(*args);times.append(time.perf_counter()-t)
        assert [r['start'] for r in base]==[r['start'] for r in d['rows']]
    hits=[];cost=[]
    for k in range(1,len(lines)-1):
        saved=base.copy();saved[k]=None
        assert repair(*args,base,k) is None
        for _ in range(3):
            t=time.perf_counter();r=repair(*args,saved,k);elapsed=time.perf_counter()-t
            if r:cost.append(elapsed)
        if r:hits.append(r)
    assert len(hits)>0
    path=Path('partial400.json')
    path.write_text(json.dumps(dict(rows=hits,wav=d['wav'],text=d['textSha256'],projection_authority=False)))
    print('SEALED400',sha(path),len(hits),len(lines)-2)
    ref=json.loads((Path(__file__).parent.parent/'v390'/'mec-reference.json').read_bytes())
    assert d['wav']==ref['wavSha256']
    delta=[abs(r['start']-base[r['index']]['start']) for r in hits]
    errors=[abs(r['start']-ref['starts'][r['index']]) for r in hits]
    med=statistics.median
    print('CACHED400 fullMs localMs ratio p95LocalMs',med(times)*1000,med(cost)*1000,med(times)/med(cost),np.percentile(cost,95)*1000)
    print('ONSET400 sameWithin20ms',sum(x<=.02001 for x in delta),'maxDelta',max(delta),'manualWithin500',sum(x<=.50 for x in errors),'maxError',max(errors))
if __name__=='__main__':main()
