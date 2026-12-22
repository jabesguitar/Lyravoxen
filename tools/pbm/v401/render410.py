from pathlib import Path
import json,soundfile as sf
from link401 import sha,AUDIO,TIMED,fetch,lines_from,SOURCE
d=json.loads(Path('draft.json').read_bytes())
assert d['source']==SOURCE and not d['projection_authority'] and not d['youtube_equivalence']
fetch(TIMED,'page');lines=lines_from(Path('page').read_text(encoding='utf8'))
fetch(AUDIO,'live.ogg')
assert sha('live.ogg')==d['audio']=='505df9660c145abd8b412e77e3818ab19f0b5ead3eba45374f681f8da7507037'
accepted=d['selection']['rows']
seconds=323.33
key=d['textSha256']
assert len(accepted)==36 and not d['selection']['projection_authority']
root=Path('fixture');root.mkdir(exist_ok=True)
x,sr=sf.read('live.ogg',dtype='float32')
assert abs(len(x)/sr-seconds)<.1
wav=root/'instrumental.wav';sf.write(wav,x,sr,subtype='PCM_16')
plain=root/'instrumental-text.json'
plain.write_bytes(json.dumps([lines[r['index']] for r in accepted]).encode())
out=dict(wav=sha(wav),sourceAudio=d['audio'],sourceText=key,textSha256=sha(plain),projection_authority=False,
         rows=[dict(r,sourceIndex=r['index'],index=j) for j,r in enumerate(accepted)])
path=Path('evidence/accepted404.json');path.parent.mkdir(exist_ok=True)
path.write_bytes(json.dumps(out,allow_nan=False).encode())
assert json.loads(path.read_bytes())==out
assert sha(plain)==key
