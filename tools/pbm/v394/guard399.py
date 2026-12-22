"""Review-only discontinuity guard. No cut location, expected offset or target truth in filter."""
from pathlib import Path
import hashlib,json
here=Path(__file__).parent
def filter_spans(source,rows):
    last=None
    kept=[]
    for r in rows:
        i=r['index']
        if not (0<=i<len(source) and source[i]['index']==i and 0<=r['start']<r['end']<=600):raise ValueError('scope')
        offset=r['start']-source[i]['start']
        if last is not None:
            j,prior,edge=last
            if j>=i or edge>r['start']:raise ValueError('nonmonotone')
        last=i,offset,r['end']
        if kept and abs(offset-prior)>.5:
            # A timestamp on the far side of a jump cannot prove the onset survived.
            continue
        kept.append(r)
    return kept
def load(name):return json.loads((here/name).read_bytes())
def review():
    src=load('mec397.json')
    assert not src['projection_authority']
    full,cut=[load(k+'397.json') for k in ['full','cut']]
    assert full['source']==cut['source'] and not (full['projection_authority'] or cut['projection_authority'])
    a,b=[filter_spans(src['rows'],data['rows']) for data in (full,cut)]
    assert a==full['rows'] and len(a)==51
    # Compare only AFTER filtering. This measures edit consistency, not musical truth.
    expected={x['index']:x for x in a if x['end']<=90 or x['start']>=96}
    assert {r['index'] for r in b}==set(expected)
    errors=[]
    for r in b:
        e=expected[r['index']]
        for k in ['start','end']:
            errors.append(abs(r[k]-e[k]+(6 if e['start']>=96 else 0)))
    assert max(errors)<.25
    print('CUT399',len(a),len(cut['rows']),len(b),max(errors),flush=True)
    return a
if __name__=='__main__':review()
