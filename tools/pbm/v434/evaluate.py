"""Private Windows lab. Observe a complete WPF review before downloading annotations."""
from pathlib import Path
import csv,json,hashlib,sys,subprocess,re,statistics,os
root='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def get(part,p):
    subprocess.run(['curl.exe','--proto','=https','-fsSL','--retry','2','--max-filesize','30000000','--max-time','70',root+part,'-o',str(p)],check=True)
    return sha(p)
def read(p):return json.loads(p.read_bytes())
def save(p,v):p.write_bytes(json.dumps(v,allow_nan=False).encode())
stem='The.madpix.project_-_One_Way_Street'
cache=Path('posterior')/(stem+'.npz')
manifest=read(cache.with_suffix('.json'))
assert sha(cache)==manifest['cache']=='78fa29f3fe6a1feb87ec208d86fec7126a15dc5220876e1ad2e456da0e754607'
assert manifest['model']=='8aa76ab2243c81747a1f832954586bc566090c83a0ac167df6f31f0fa917d74a'
assert manifest['audio']=='380d1f7721374359c300f992f35f2aa44f9c68552d351a4671426accc77779d9'
assert manifest['text']=='8e758a97bb01e658dd4866b82254f7a50d989adc0dc4a0fa0f04c168a37fd216'
home=Path('session434');inputs=home/'fixture';inputs.mkdir(parents=True,exist_ok=True)
song=inputs/'song393.mp3';plain=inputs/'plain393.json';plan=home/'estimate.json'
seal=Path('evidence/seal434.json')
screen=home/'evidence/independent393.json'
if sys.argv[1]=='generate':
    import numpy as np
    sys.path.insert(0,str(Path('artifacts/field-distribution/ai/acoustic-shadow').resolve()))
    if '--pause-review' in sys.argv:
        sys.path.insert(0,str(Path('tools/pbm/v390').resolve()))
        sys.path.insert(0,str(Path('tools/pbm/v435').resolve()))
    from ctc390 import align
    source=inputs/'untimed.txt'
    assert get('subsets/en/mp3/'+stem+'.mp3',song)==manifest['audio']
    assert get('lyrics/'+stem+'.txt',source)==manifest['text']
    lines=[s.strip() for s in source.read_text(encoding='utf-8-sig').splitlines() if s.strip()]
    save(plain,lines)
    with np.load(cache,allow_pickle=False) as d:
        assert str(d['model'])==manifest['model'] and str(d['wav'])==manifest['pcm']
        p=d['logp'];v={k.lower():i for k,i in json.loads(str(d['vocab'])).items()}
        blank=int(d['blank'])
        rows=align(p,blank,v,lines)
        reverse=align(p,blank,v,lines[::-1])
        assert len(rows)==len(lines)==manifest['lines']
        assert statistics.mean(r['support'] for r in rows)>statistics.mean(r['support'] for r in reverse)+.04
        assert all(0<=r['start']<r['end']<=manifest['seconds']+.02 for r in rows)
        assert all(a['end']<=b['start'] for a,b in zip(rows,rows[1:]))
        if '--pause-review' in sys.argv:
            from reentry import reconsider,opportunities
            assert reconsider(p*0-100,blank,v,lines,rows)==rows
            original=rows
            rows=reconsider(p,blank,v,lines,original)
            changed=[i for i,(a,b) in enumerate(zip(original,rows)) if a['start']!=b['start']]
            print('V435 review only, changed onsets',changed,'silence rejected')
            save(Path('evidence/delta435.json'),dict(changed=changed,original=original,review=rows,projection_authority=False))
        save(plan,dict(wav=sha(song),textSha256=sha(plain),projection_authority=False,rows=rows))
        save(seal,dict(**manifest,estimate=sha(plan),plain=sha(plain),rows=rows))
        print('ESTIMATE434 sealed',sha(plan),len(rows),'review only')
elif sys.argv[1]=='score':
    binding=read(seal)
    assert sha(plan)==binding['estimate'] and sha(plain)==binding['plain'] and sha(song)==binding['audio']
    replay=read(screen)
    assert replay['total']==binding['lines'] and not replay['projection_authority'] and replay['sha']==binding['audio']
    assert all(r['index']==i and r['pixels'] for i,r in enumerate(replay['receipt']))
    # No evaluation file exists during production of the candidate or its projection.
    path=home/'reference.csv'
    identity=get('annotations/lines/'+stem+'.csv',path)
    raw=path.read_text(encoding='utf-8-sig').strip().splitlines()
    times=[]
    for i,line in enumerate(raw):
        cols=next(csv.reader([line],delimiter='\t' if '\t' in line else ';' if ';' in line else ','))
        vals=[float(x.strip()) for x in cols if re.fullmatch(r'[0-9]+(?:\.[0-9]+)?',x.strip())]
        if not vals and i==0:continue
        assert vals,('reference schema',i,len(cols))
        times.append(vals[0])
    assert len(times)==len(binding['rows']) and 0<=times[0]<times[-1]<=binding['seconds']
    assert all(a<b for a,b in zip(times,times[1:]))
    rows=[dict(index=i,reference=t,start=r['start'],error=r['start']-t,lead=t-replay['receipt'][i]['time'])
        for i,(t,r) in enumerate(zip(times,binding['rows']))]
    errors=sorted(abs(r['error']) for r in rows)
    result=dict(referenceSha256=identity,seal=sha(plan),count=len(rows),within500=sum(x<=.5 for x in errors),
        median=statistics.median(errors),p90=errors[int(.9*len(rows)+.999)-1],maximum=max(errors),
        leadMedian=statistics.median(r['lead'] for r in rows),projection_authority=False)
    print('INDEPENDENT434',json.dumps(result))
    save(Path('evidence/independent434.json'),dict(**result,rows=rows))
else:raise ValueError('mode')
