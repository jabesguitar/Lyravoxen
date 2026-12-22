"""Measure virtual output from the same decoder experiment with a pre-read only.
The OS cache is shared. These trials do not measure cold physical storage or WPF."""
from cold393 import run,decode,fetch
from pathlib import Path
import os
import numpy as np
track=fetch(0,1)
source=decode(track)
tests={'cold':[],'cache':[],'timeout':[]}
for mode in ('cold','cache','timeout','cache','cold','cache','cold'):
    if mode=='cache':
        with open(track,'rb') as f:
            first=f.read(131072)
            f.seek(max(131072,os.fstat(f.fileno()).st_size-131072))
            assert 0<len(first)+len(f.read(131072))<=262144
    v=run(track,source,mode)
    tests[mode].append(v[:2])
for key,val in tests.items():
    print('GAPS398',key,'n',len(val),'lossReturnMedianMs',np.median(val,axis=0).tolist(),'trials',np.round(val,3).tolist())
