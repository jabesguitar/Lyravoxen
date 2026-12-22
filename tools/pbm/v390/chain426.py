"""Verify the actual NoAVX word stream through the review worker, without exporting words."""
from pathlib import Path
from vocal390 import draft
import hashlib,os,sys,json,wave,shutil
wav=Path('fixture/choir.wav')
plain=json.loads(Path('fixture/plain.json').read_bytes())
words=json.loads(Path('recognized.json').read_bytes())
with wave.open(str(wav)) as f:duration=f.getnframes()/16000
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
req=dict(video='MECchoir001',reference='MECchoir001',duration=duration,targetDuration=duration,
    cards=[],plain=plain,localReview420=True,revision='test',words=words)
print('INPUT426',len(words),sha(wav),sha(Path('recognized.json')))
root=Path(os.environ['LOCALAPPDATA'])/'Lyravoxen'/'Models'/'CTC-PT'
assert not root.exists()
try:
    r=draft(req,wav,wav)
    print('LIGHT426',r['kind'],len(r['phrases']))
except ValueError as exc:
    if str(exc)!='insufficient unique matches':raise
    print('LIGHT426',str(exc))
root.mkdir()
cache=Path('prior/emissions.npz')
assert sha(cache)=='f0fd16f9ef53cd85fbb733c65a68762fc06bd4e5e9a33c6ce1f54dd64f967884'
shutil.copyfile(cache,root/(sha(wav)+'.npz'))
r=draft(req,wav,wav)
assert not r['projection_authority'] and r['lines']==len(plain)
assert all(x['end']<=y['start'] for x,y in zip(r['phrases'],r['phrases'][1:]))
path=Path('private.json')
path.write_text(json.dumps(r,allow_nan=False))
sealed=json.loads(path.read_bytes())
assert sealed==r
ref=json.loads(Path(__file__).with_name('mec-reference.json').read_bytes())
assert ref['wavSha256']==sha(wav)
def index(x):
    if 'index' in x:return x['index']
    if plain.count(x['text'])==1:return plain.index(x['text'])
errors=[abs(x['start']-ref['starts'][index(x)]) for x in sealed['phrases'] if index(x) is not None]
stats=dict(inputWords=len(words),kind=r['kind'],rows=len(r['phrases']),assessable=len(errors),within500=sum(e<=.5 for e in errors),
    maximum=max(errors) if errors else None,projection_authority=False,sha=sha(path))
print('CHAIN426',json.dumps(stats))
Path('chain426.json').write_text(json.dumps(stats))
