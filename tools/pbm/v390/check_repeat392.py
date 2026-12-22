"""Fixture regression and counterfactuals. No network or new inference."""
from pathlib import Path
import json
import numpy as np
from repeat392 import contrasted,generate

if __name__=='__main__':
    out=generate(Path('fixture'),Path('emissions.npz'))
    assert not out['projection_authority']
    assert all(a['end']<=b['start'] for a,b in zip(out['rows'],out['rows'][1:]))
    print('CONTRAST392',out['contrast'])
    lines=json.loads(Path('fixture/plain.json').read_bytes())
    n=len(lines)//2
    with np.load('emissions.npz',allow_pickle=False) as d:
        for label,lyrics in [('reverse',lines[::-1]),('swapped',lines[n:]+lines[:n]),
            ('shift',lines[10:]+lines[:10]),('scrambled',list(np.random.default_rng(392).permutation(lines[:n]))*2)]:
            try:contrasted(d['logp'],int(d['blank']),json.loads(str(d['vocab'])),lyrics)
            except ValueError as exc:
                if str(exc)!='unresolved text order':raise
                print('VETO392',label)
            else:raise AssertionError(label)
