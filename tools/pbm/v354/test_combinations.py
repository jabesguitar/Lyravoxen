"""V354 controlled combinations; no human truth or projection authority."""
import itertools,json,time
import numpy as np
from shared_backing_matcher import SharedBackingMatcher
R=SharedBackingMatcher.rate
def run():
    counts={}; wrong=[]; start=time.perf_counter()
    for seed,polarity,gain,delay,snr,mode in itertools.product((354,355,356),(-1,1),(.25,.7,1.),(0.,.2,1.3),(None,20,10),('unique','opposite_repeat','same_repeat','wrong_holdout')):
        rng=np.random.default_rng(seed);q=rng.normal(size=6*R);other=rng.normal(size=6*R)
        x=polarity*gain*q;pad=np.zeros(round(delay*R));gap=np.zeros(R)
        if mode=='unique': y=np.r_[pad,x,gap,other,gap]
        elif mode=='opposite_repeat': y=np.r_[pad,x,gap,-x,gap]
        elif mode=='same_repeat': y=np.r_[pad,x,gap,x,gap]
        else: y=np.r_[pad,x[:3*R],other[3*R:],gap]
        if snr is not None: y=y+rng.normal(0,gain*10**(-snr/20),len(y))
        hit=SharedBackingMatcher(y).match(q,0.)
        actual=None if hit is None else hit['playbackStart']
        ok=(actual is not None and abs(actual-delay)<=1/R+1e-12) if mode=='unique' else actual is None
        counts.setdefault(mode,[0,0]);counts[mode][0]+=int(ok);counts[mode][1]+=1
        if not ok: wrong.append(dict(seed=seed,polarity=polarity,gain=gain,delay=delay,snr=snr,mode=mode,actual=actual))
    return dict(counts=counts,passed=sum(x[0] for x in counts.values()),total=sum(x[1] for x in counts.values()),errors=wrong,seconds=time.perf_counter()-start,human_truth=False,projection_authority=False)
if __name__=='__main__':
    r=run()
    print('V354_COMBINATIONS '+json.dumps(r,allow_nan=False),flush=True)
    assert r['passed']==r['total']==648 and not r['errors']
