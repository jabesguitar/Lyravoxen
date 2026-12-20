"""Test exact runtime bridge on synthetic features, not musical certification."""
from unittest.mock import patch
import numpy as np
from v283_dense_worker import prediction
from v279_dense_clock import FR
rng=np.random.default_rng(283)
a=np.repeat(rng.random((12,40))**4,25,axis=1)
b=a.copy()
ref={"0":(4.,5.),"1":(10.,11.),"2":(15.,16.)}
with patch("v283_dense_worker.extract",side_effect=[(a,0),(b,0)]):
    p=prediction(np.zeros(1),np.zeros(1),ref,["0","1","2"],[(6.,6.),(13.,13.)])
assert set(p)=={10.,11.} and max(abs(p[k]-k) for k in p)<=.1,p
with patch("v283_dense_worker.extract",side_effect=[(a,0),(b[:,::-1],0)]):
    p=prediction(np.zeros(1),np.zeros(1),ref,["1"],[(6.,6.),(13.,13.)])
assert not p,p
assert prediction(None,None,ref,["1"],[])=={}
print("V283_DENSE_GUARDS PASS")
