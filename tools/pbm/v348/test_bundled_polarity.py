import numpy as np
from shared_backing_matcher import SharedBackingMatcher
from v98_verified_backing import VerifiedBackingMatcher
rng=np.random.default_rng(348)
rate=4410
ref=rng.normal(0,1,6*rate)
padding=rng.normal(0,.01,rate)
target=np.r_[padding,ref,padding]
for cls in (SharedBackingMatcher,VerifiedBackingMatcher):
    good=cls(target).match(ref,0.)
    flip=cls(-target).match(ref,0.)
    assert good and flip and good["playbackStart"]==flip["playbackStart"]==1.
    assert flip["polarity"]==-1
    mixed=np.r_[-padding,-ref[:3*rate],ref[3*rate:],padding]
    assert cls(mixed).match(ref,0.) is None
    assert cls(target[::-1].copy()).match(ref,0.) is None
    assert cls(np.zeros_like(target)).match(ref,0.) is None
    repeated=np.r_[padding,-ref,padding,-ref,padding]
    assert cls(repeated).match(ref,0.) is None
print("V348_BUNDLED_POLARITY_OK")
