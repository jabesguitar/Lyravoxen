"""Exact-audio CTC evidence for review only. Never use reference timings."""
import json,hashlib,sys,wave
from pathlib import Path
from vocal390 import draft,tokens
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def recover(wav,plain,cache):
    import numpy as np
    from ctc390 import align
    lines=json.loads(plain.read_bytes())
    with wave.open(str(wav)) as f:duration=f.getnframes()/f.getframerate()
    with np.load(cache,allow_pickle=False) as d:
        if str(d['wav'])!=digest(wav):raise ValueError('different recording')
        p=d['logp'];v=json.loads(str(d['vocab']));blank=int(d['blank'])
        if abs(len(p)*.02-duration)>1:raise ValueError('clock')
        rows=align(p,blank,v,lines)
        alt=align(p,blank,v,lines,bounded=False)
        if any(not 0<=r['start']<r['end']<=duration+.04 for r in rows):raise ValueError('time')
        for r,b in zip(rows,alt):
            r['disagreement']=abs(r['start']-b['start'])
        return dict(wav=digest(wav),textSha256=digest(plain),model=str(d['model']),
                    projection_authority=False,kind='ctc_review',rows=rows)
if __name__=='__main__':
    wav=Path('fixture/choir.wav');plain=Path('fixture/plain.json')
    lines=json.loads(plain.read_bytes());words=json.loads(Path('recognized.json').read_bytes())
    with wave.open(str(wav)) as f:duration=f.getnframes()/f.getframerate()
    keys=[t for w in words for t in tokens(w['text'])]
    print('ASR420',len(words),len(keys),len(lines),sum(len(tokens(s)) for s in lines),
          'overlap',len(set(keys)&set(tokens(' '.join(lines)))))
    req=dict(video='MECchoir001',reference='MECchoir001',duration=duration,targetDuration=duration,
             revision='MEC',cards=[],words=words,plain=lines)
    try:
        result=draft(req,wav,wav)
        print('EXACT420',len(result['phrases']))
    except ValueError as exc:
        if str(exc)!='insufficient unique matches':raise
        print('EXACT420',str(exc))
        cache=Path('prior/emissions.npz')
        assert digest(cache)=='f0fd16f9ef53cd85fbb733c65a68762fc06bd4e5e9a33c6ce1f54dd64f967884'
        result=recover(wav,plain,cache)
        path=Path('ctc420.json')
        path.write_text(json.dumps(result,allow_nan=False))
        restored=json.loads(path.read_bytes())
        assert restored==result and restored['projection_authority'] is False
        ref=json.loads(Path(__file__).with_name('mec-reference.json').read_bytes())
        assert ref['wavSha256']==restored['wav'] and len(ref['starts'])==len(restored['rows'])
        errors=[abs(t-r['start']) for t,r in zip(ref['starts'],restored['rows'])]
        print('CTC420',len(errors),'within500',sum(e<=.5 for e in errors),'max',max(errors),
              'disagree500',sum(r['disagreement']>.5 for r in restored['rows']))
