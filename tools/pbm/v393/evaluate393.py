from pathlib import Path
import csv,json,hashlib,sys
import numpy as np
from vocal390 import tokens
root=Path(sys.argv[1])
inputs=json.loads(Path(__file__).with_name('inputs.json').read_bytes())
for i in range(3):
    ref=root/f'{i}.csv'
    assert hashlib.sha256(ref.read_bytes()).hexdigest()==inputs[i*3][2]
    truth=list(csv.DictReader(ref.open(encoding='utf-8-sig',newline='')))
    out=json.loads((root/f'{i}.review.json').read_bytes())
    txt=(root/f'{i}.txt').read_bytes()
    assert hashlib.sha256(txt).hexdigest()==out['text']==inputs[i*3+2][2]
    assert [tokens(l) for l in txt.decode('utf-8-sig').splitlines() if tokens(l)]==[tokens(t['lyrics_line']) for t in truth]
    err=np.array([abs(r['start']-float(truth[r['index']]['start_time'])) for r in out['rows']])
    print('SELECT393',i,len(truth),len(err),int(sum(err<=.5)),np.round([np.median(err),np.percentile(err,90),max(err)],4))
