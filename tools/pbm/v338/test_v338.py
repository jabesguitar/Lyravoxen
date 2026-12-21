"""V338 specialist controls: original synthetic signals, not song certification."""
import json,time
import numpy as np
from v338_bass_rhythm_review import features,scores,witness,recover,augment,CORE,SR
from numpy.lib.stride_tricks import sliding_window_view
rng=np.random.default_rng(338)
q=rng.normal(size=(140,8));t=rng.normal(size=(700,8))
w=sliding_window_view(t,len(q),axis=0).transpose(0,2,1)
a=q-q.mean(0);b=w-w.mean(1,keepdims=True)
truth=np.einsum("ij,kij->k",a,b)/(np.linalg.norm(a)*np.linalg.norm(b,axis=(1,2)))
assert np.max(abs(scores(q,t)-truth))<1e-10
# Diverse bass notes and transient textures, independently generated.
x=np.zeros(30*SR)
for i in range(120):
    start=i*SR//4;n=min(SR//4,len(x)-start);tt=np.arange(n)/SR
    f=55*2**(rng.integers(0,25)/12)
    envelope=np.exp(-tt*rng.uniform(4,22))
    z=.32*np.sin(2*np.pi*f*tt)*envelope
    z+=.12*rng.normal(size=n)*np.exp(-tt*rng.uniform(15,65))
    z+=.06*np.sin(2*np.pi*f*rng.integers(3,13)*tt)*envelope
    x[start:start+n]=z
y=np.r_[np.zeros(2*SR),-x,np.zeros(SR)]
r=features(x);target=features(y);j=round(9/.02)
hit=witness([v[j:j+CORE] for v in r],target)
assert hit and abs((hit["index"]-j)*.02-2)<=.04,hit
assert witness([v[j:j+CORE] for v in r],features(np.zeros_like(y))) is None
assert witness([v[j:j+CORE] for v in r],features(y[::-1])) is None
assert witness([v[j:j+CORE] for v in r],features(np.r_[y,y])) is None
# Supplied fixture anchors stand in for previously validated baseline rows.
ref={"a":(5.,6.),"b":(11.,12.),"c":(18.,19.)}
def row(k,s):return dict(line_id=k,status="review",start=s,discovery=.9,heldout=.9,margin=.5)
old=[row("a",7.),row("c",20.)]
rows=[old[0],dict(line_id="b",status="unresolved"),old[1]]
start=time.perf_counter()
extra,n=recover(x,y,ref,rows,old)
assert n==1 and "b" in extra and abs(extra["b"]["start"]-13)<=.04,extra
assert recover(x,y,ref,rows,[old[0]])==({},0)
assert recover(x,y,ref,rows,[old[0],row("c",21.)])==({},0)
assert recover(x,np.zeros_like(y),ref,rows,old)[0]=={}
assert recover(x,y,ref,[old[0],dict(line_id="b",status="conflict"),old[1]],old)==({},0)
base=dict(rows=old.copy(),proposed=2)
assert augment(None,None,base,old)["v338"]["reason"]=="baseline_complete"
assert base["rows"]==old and base["proposed"]==2
print("V338_SPECIALIST "+json.dumps(dict(controls=10,passed=10,synthetic=True,feature_parity=True,review_only=True,projectionAuthority=False,known_offset_seconds=2.,recovered_start=extra["b"]["start"],seconds=time.perf_counter()-start,hit=hit)))
