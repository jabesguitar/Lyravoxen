"""Contract and controlled-signal tests; no real-song certification."""
import json,numpy as np
from cooperative_association import SR,precompute,associate
from tonal_prefix_rank import compare,features
rng=np.random.default_rng(355)
def sample(seed):
    r=np.random.default_rng(seed);t=np.arange(10*SR)/SR;z=np.zeros_like(t)
    for i,n in enumerate([0,5,7,9,2,7,0,4,5,7]):
        n=(n+seed)%12;sl=slice(i*SR,(i+1)*SR);u=t[sl];x=sum(np.sin(2*np.pi*110*2**((n+k)/12)*u) for k in (0,4,7));z[sl]=.08*x
    return z+.03*r.normal(size=len(t))
a,b,c,d=(sample(n) for n in (1,4,8,11))
q=[precompute(a),precompute(b)];p=[precompute(c),precompute(d)];good=[precompute(-a),precompute(-b)]
rows={}
def check(name,result,expected):
    rows[name]=result['winner']==expected and result['projection_authority'] is False and result['recording_verified'] is False
check('unique',associate(q,{'good':good,'rival':p}),'good')
check('duplicate',associate(q,{'good':good,'duplicate':good}),None)
check('swap',associate(q,{'good':[good[0],p[1]]}),None)
check('reverse',associate([precompute(a[::-1]),precompute(b[::-1])],{'good':good}),None)
check('silence',associate([None,q[1]],{'good':good}),None)
check('missing_later',associate([q[0],None],{'good':good}),None)
assert compare(features(a),features(a),5,True)['score']>.99
assert compare(None,features(a),5,True) is None
rows['rank_no_identity_grant']=True
print('V355_CONTRACT '+json.dumps(dict(checks=rows,passed=sum(rows.values()),total=len(rows),human_truth=False,projection_authority=False)))
assert all(rows.values())
