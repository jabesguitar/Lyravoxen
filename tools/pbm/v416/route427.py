"""Audit the seam between local nomination and actual FastSync verification.
No lyrics, labelled timestamps or target names are given to either stage."""
import json
from pathlib import Path
from unknown import get,sha,np
from backing417 import stereo
from nominate421 import nominate,wavfile
from vocal390 import transfer
def write(name,x):
    p=Path(name+'.wav')
    wavfile.write(p,16000,(np.clip(x,-1,1)*32000).astype('int16'))
    return p
bank=[];items=[]
for f in sorted(Path('prior').rglob('*.json')):
    r=json.loads(f.read_bytes())
    assert r['projection_authority'] is False
    stem=r['stem']
    audio=get('subsets/es/mp3/'+stem+'.mp3')
    assert sha(audio)==r['wav']
    pair=stereo(audio)
    if pair is None:continue
    mid,side=pair
    bank.append(write('bank'+str(len(bank)),np.column_stack((mid+side,mid-side))))
    items.append((audio,r['rows']))
    if len(bank)==4:break
assert len(bank)>=2
report=[]
for i,(p,rows) in enumerate(items):
    mid,side=stereo(p)
    delay=16631+i*171
    for method,x in [('gain',mid*.68),('backing',side*.70+mid*.055)]:
        y=np.pad(x,(delay,0))
        q=write('target',np.repeat(y[:,None],2,axis=1))
        guess=nominate(q,bank)
        assert guess is None or guess==i
        result=dict(slot=i,method=method,nominated=guess is not None,lines=len(rows),projection_authority=False)
        if guess is not None:
            target=write('b',y)
            for label,source in [('mono',mid),('residual',side)]:
                if method=='gain' and label=='residual':continue
                try:
                    dt,hits=transfer(write('a',source),target)
                except ValueError as e:
                    result[label]=str(e)
                    continue
                assert abs(dt-delay/16000)<.05
                def covered(row):
                    edge=row['start']
                    for h in hits:
                        if h['referenceStart']>edge:break
                        edge=max(edge,h['referenceEnd'])
                        if edge>=row['end']:return True
                    return False
                result[label]=dict(anchors=len(hits),offsetError=abs(dt-delay/16000),covered=sum(map(covered,rows)))
        report.append(result)
        print('ROUTE427',json.dumps(result),flush=True)
Path('route427.json').write_text(json.dumps(report))
