"""Measure only alignment compute. Frozen emissions loaded once, no decoder/model time."""
from partial400 import repair,align,Path,time,statistics,json,np
from independent import lines_for,fetch,digest,IDS
from link_lab393 import RECEIPTS,HIDDEN,WEIGHTS
from vocal390 import tokens
import csv
for i in range(3):
    root=Path('sealed')
    meta=root/'results'/f'{i}.json'
    path=root/'hidden'/f'{i}.npz'
    assert digest(meta)==RECEIPTS[i] and digest(path)==HIDDEN[i]
    d=json.loads(meta.read_bytes())
    lines=lines_for(i)
    assert d['text']==digest(fetch(i,2)) and d['track']==IDS[i]
    with np.load(path,allow_pickle=False) as z:
        assert str(z['model'])==WEIGHTS==d['model']
        args=z['p'],0,json.loads(str(z['vocab'])),lines
    times=[];cost=[];hits=[]
    for _ in range(3):
        start=time.perf_counter();base=align(*args);times.append(time.perf_counter()-start)
        assert [v['start'] for v in base]==[v['start'] for v in d['current']]
    for k in range(1,len(lines)-1):
        saved=base.copy();saved[k]=None
        for rep in range(3):
            t=time.perf_counter();q=repair(*args,saved,k);secs=time.perf_counter()-t
            if q:cost.append(secs)
        if q:hits.append(q)
    sealed=Path(f'{i}.partial.json')
    sealed.write_text(json.dumps(dict(track=IDS[i],projection_authority=False,rows=hits),allow_nan=False))
    print('SEALED400',i,digest(sealed),flush=True)
    ref=list(csv.DictReader(fetch(i,0).open(encoding='utf-8-sig',newline='')))
    assert [tokens(x) for x in lines]==[tokens(x['lyrics_line']) for x in ref]
    deviations=[abs(v['start']-base[v['index']]['start']) for v in hits]
    errors=[abs(v['start']-float(ref[v['index']]['start_time'])) for v in hits]
    med=statistics.median
    print('PARTIAL400',i,'eligible',len(lines)-2,'recovered',len(hits),'same20ms',sum(v<=.02001 for v in deviations),
          'correct500ms',sum(v<=.5 for v in errors),'fullMs',med(times)*1000,'localMs',med(cost)*1000 if cost else None,
          'ratio',med(times)/med(cost) if cost else None,flush=True)
