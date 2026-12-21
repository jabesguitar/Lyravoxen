"""V353: deterministic location ambiguity controls; not musical certification."""
import json
import numpy as np
from shared_backing_matcher import SharedBackingMatcher

R = SharedBackingMatcher.rate

def cases(seed):
    rng = np.random.default_rng(seed)
    q = rng.normal(size=6*R)
    z = np.zeros(R)
    other = rng.normal(size=6*R)
    return q, {
        'positive_unique': (np.r_[z,q,z,other,z], 1.),
        'negative_unique': (np.r_[z,-q,z,other,z], 1.),
        'positive_delayed': (np.r_[z,z,other,z,q,z], 9.),
        'positive_gain': (np.r_[z,.3*q,z,other,z], 1.),
        'negative_gain': (np.r_[z,-.3*q,z,other,z], 1.),
        'cross_sign_duplicate': (np.r_[z,q,z,-q,z], None),
        'cross_sign_duplicate_reversed': (np.r_[z,-q,z,q,z], None),
        'same_sign_duplicate': (np.r_[z,q,z,q,z], None),
        'negative_duplicate': (np.r_[z,-q,z,-q,z], None),
        'unrelated': (np.r_[z,other,z], None),
        'silence': (np.zeros(8*R), None),
        'heldout_mismatch': (np.r_[z,q[:3*R],other[3*R:],z], None),
    }

def run(matcher):
    errors=[]; counts={}; total=0
    for seed in range(353,361):
        q, fixture=cases(seed)
        for name,(target,expected) in fixture.items():
            hit=matcher(target).match(q,0.)
            actual=hit['playbackStart'] if hit is not None else None
            good=actual is None if expected is None else actual is not None and abs(actual-expected)<=1/R
            total+=1; counts[name]=counts.get(name,0)+int(good)
            if not good: errors.append(dict(seed=seed,case=name,expected=expected,actual=actual))
    return dict(total=total,passed=total-len(errors),counts=counts,errors=errors,human_truth=False,projection_authority=False)

if __name__=='__main__':
    report=run(SharedBackingMatcher)
    print('V353_AMBIGUITY '+json.dumps(report,allow_nan=False))
    assert not report['errors']
