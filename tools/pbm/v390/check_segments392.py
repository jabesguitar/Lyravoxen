"""Measure transfer alone on transformed audio, never claim a second independent recording."""
from pathlib import Path
from scipy.io import wavfile
import numpy as np
import hashlib,json
from segments392 import transfer_review

if __name__=='__main__':
    path=Path('fixture/choir.wav')
    evidence=json.loads(Path('repeat-review.json').read_bytes())
    assert evidence['wav']==hashlib.sha256(path.read_bytes()).hexdigest()
    rate,x=wavfile.read(path)
    assert rate==16000
    rows=evidence['rows']
    for kind,y in [('insert',np.r_[x[:96*rate],np.zeros(2*rate,np.int16),x[96*rate:]]),
                   ('cut',np.r_[x[:96*rate],x[102*rate:]])]:
        r=transfer_review(rows,x,y)
        assert r['projection_authority'] is False
        errors=[]
        for p in r['phrases']:
            row=rows[p['index']]
            if row['end']<=96:delta=0
            elif row['start']>=(102 if kind=='cut' else 96):delta=-6 if kind=='cut' else 2
            else:raise AssertionError('bridged edit')
            errors.append(abs(p['start']-row['start']-delta))
        print(kind,len(errors),len(rows),max(errors),r['regions'],flush=True)
        assert len(errors)>=40 and max(errors)<.02
