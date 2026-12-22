"""Integrated cold acquisition + gated, content-bound, partial CTC repairs. Review only."""
import time,json,os,sys,tempfile
from pathlib import Path
from link401 import sha,acquire,predict
from pt_emissions import emissions,WEIGHTS
from partial400 import repair
from ctc390 import align
from asym393 import select
import numpy as np
def patch(saved,i,lines,features,source,text):
    if features['wav']!=source or features['text']!=text or features['model']!=WEIGHTS:return None,'foreign'
    if len(saved)!=len(lines) or i<0 or i>=len(lines) or saved[i] is not None:return None,'intact'
    p,b,v=features['args']
    r=repair(p,b,v,lines,saved,i)
    if r and r['support']>=.2:
        lo=max(0,round(saved[i-1]['start']*50)-5)
        hi=min(len(p),round(saved[i+1]['end']*50)+5)
        alt=align(p[lo:hi],b,v,lines[i-1:i+2],bounded=False)[1]
        if alt['support']>=.2 and abs(alt['start']+lo*.02-r['start'])<=.1:
            return r,'local'
    if 'fallback' not in features:
        full=align(p,b,v,lines)
        other=align(p,b,v,lines,bounded=False)
        features['fallback']={q['index']:q for q in select(lines,other,full)['rows']}
    r=features['fallback'].get(i)
    if r is None or not 0<i<len(lines)-1 or not saved[i-1] or not saved[i+1]:return None,'abstain'
    if not saved[i-1]['end']<=r['start']<r['end']<=saved[i+1]['start']:return None,'abstain'
    return r,'full-cache'
def commit(path,data):
    tmp=path.with_suffix('.tmp')
    tmp.write_text(json.dumps(data,allow_nan=False))
    os.replace(tmp,path)
    assert json.loads(path.read_bytes())==data
def main():
    t=time.perf_counter()
    acquire(sys.argv[1])
    read=time.perf_counter()
    emissions(Path('source.wav'),Path('pt'),Path('emissions.npz'))
    inferred=time.perf_counter()
    predict()
    d=json.loads(Path('draft.json').read_bytes())
    lines=json.loads(Path('plain.json').read_bytes())
    assert d['textSha256']==sha('plain.json') and d['wav']==sha('source.wav')
    cold=time.perf_counter()
    with np.load('emissions.npz',allow_pickle=False) as z:
        f=dict(wav=str(z['wav']),model=str(z['model']),text=d['textSha256'],args=(z['logp'],int(z['blank']),json.loads(str(z['vocab']))))
    cached=time.perf_counter()
    ref=d['selection']['rows']
    assert len(ref)==len(lines)==36
    stats={};errors=[]
    for i in range(1,len(lines)-1):
        saved=ref.copy();saved[i]=None
        assert patch(saved,i,lines,f,'bad',d['textSha256'])[0] is None
        assert patch(ref,i,lines,f,d['wav'],d['textSha256'])[0] is None
        clock=time.perf_counter()
        row,mode=patch(saved,i,lines,f,d['wav'],d['textSha256'])
        if row:saved[i]=row
        assert all(saved[j] is ref[j] for j in range(len(ref)) if j!=i)
        commit(Path('repair.json'),dict(rows=saved,projection_authority=False,mode=mode))
        stats.setdefault(mode,[]).append((time.perf_counter()-clock)*1000)
        if row:errors.append(abs(row['start']-ref[i]['start']))
    print('TIMING410 read/inference/alignSave/reloadMs',*[round((a-b)*1000,2) for a,b in [(read,t),(inferred,read),(cold,inferred),(cached,cold)]])
    print('PATCH410',[(k,len(v),round(float(np.median(v)),3),round(max(v),3)) for k,v in stats.items()],'worstDelta',max(errors))
    assert max(errors)<=.02001
    commit(Path('clock.json'),dict(coldMs=(cold-t)*1000,cacheMs=(cached-cold)*1000,stats=stats,projection_authority=False))
if __name__=='__main__':main()
