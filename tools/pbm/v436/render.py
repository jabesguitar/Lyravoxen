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
def review(manifest):
    stem=manifest['stem']
    home=Path('samples')/stem
    inputs=home/'fixture';inputs.mkdir(parents=True)
    song=inputs/'song393.mp3';plain=inputs/'plain393.json';plan=home/'estimate.json'
    screen=home/'evidence/independent393.json'
    source=inputs/'untimed.txt'
    assert get('subsets/en/mp3/'+stem+'.mp3',song)==manifest['audio']
    assert get('lyrics/'+stem+'.txt',source)==manifest['text']
    lines=[s.strip() for s in source.read_text(encoding='utf-8-sig').splitlines() if s.strip()]
    save(plain,lines)
    save(plan,dict(wav=sha(song),textSha256=sha(plain),projection_authority=False,rows=manifest['rows']))
    binding=dict(**manifest,estimate=sha(plan),plain=sha(plain))
    subprocess.run(['dotnet','run','--no-build','--project',sys.argv[1],'-c','Release','--','estimate.json','fresh'],cwd=home,check=True,timeout=160)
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
    result['originalWithin500']=sum(abs(r['start']-t)<=.5 for r,t in zip(binding['original'],times))
    save(Path('evidence')/(stem+'.json'),dict(**result,rows=rows,surface=replay))
    return dict(**result,status='scored')
results=[]
for path in sorted(Path('sealed').glob('*.json')):
    manifest=read(path)
    r={k:v for k,v in manifest.items() if k not in ('rows','original')}
    if r['status']=='review':
        try:r.update(review(manifest))
        except Exception as e:
            import traceback
            traceback.print_exc()
            r.update(status='failed '+type(e).__name__)
    results.append(r)
    print('RESULT436',json.dumps(r))
save(Path('evidence/result436.json'),results)
assert len(results)==5 and all(not r['status'].startswith('failed') for r in results)
