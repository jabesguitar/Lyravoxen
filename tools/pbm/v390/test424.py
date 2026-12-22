from pathlib import Path
from vocal390 import draft
import hashlib,json,os,wave,shutil,sys
from ctc424 import evidence
wav=Path('fixture/choir.wav')
plain=json.loads(Path('fixture/plain.json').read_bytes())
cache=Path('blind/emissions.npz')
with wave.open(str(wav)) as f:duration=f.getnframes()/16000
root=Path('sandbox').resolve()
os.environ['LOCALAPPDATA']=str(root)
dest=root/'Lyravoxen'/'Models'/'CTC-PT'
dest.mkdir(parents=True,exist_ok=True)
(root/'duration.json').write_text(json.dumps(duration))
name=hashlib.sha256(wav.read_bytes()).hexdigest()
from ctc424 import local
if not (dest/(name+'.npz')).exists() and not (dest/'pytorch_model.bin').exists():
    try:local(wav,plain,duration,required=True)
    except ValueError as e:assert str(e)=='ctc_model_missing'
    else:raise AssertionError('absent model')
shutil.copyfile(cache,dest/(name+'.npz'))
# Force the insufficiency branch without manufacturing any vocal match.
req=dict(video='MECchoir001',reference='MECchoir001',duration=duration,targetDuration=duration,
    cards=[],plain=plain,localReview420=True,revision='test',
    words=[dict(start=i,end=i+.1,text='zzzzz') for i in range(6)])
r=draft(req,wav,wav)
assert r['kind']=='ctc_review' and not r['projection_authority']
path=root/'sealed.json'
path.write_text(json.dumps(r,allow_nan=False))
sealed=json.loads(path.read_bytes())
assert sealed==r
# Real cached acoustic posterior, no words supplied. This is not a new independent recording.
empty=draft(dict(req,words=[]),wav,wav)
assert empty==r and not empty['projection_authority']
for request,a,b in [(dict(req,words=[],localReview420=False),wav,wav),
                    (dict(req,words=[],reference='REF00000001'),wav,wav)]:
    try:draft(request,a,b)
    except ValueError:pass
    else:raise AssertionError('unqualified empty ASR')
print('CTC431_NO_WORDS',len(empty['phrases']),'same sealed result; no projection authority')
try:evidence(wav,cache,plain[::-1],duration)
except ValueError as e:assert str(e)=='weak identity contrast'
else:raise AssertionError('reversed')
altered=root/'changed.wav'
b=bytearray(wav.read_bytes());b[-10]^=1;altered.write_bytes(b)
try:evidence(altered,cache,plain,duration)
except ValueError as e:assert str(e)=='wrong signal'
else:raise AssertionError('wrong recording')
reference=Path(sys.argv[1]).resolve(strict=True) if len(sys.argv)==2 else Path(__file__).with_name('mec-reference.json')
ref=json.loads(reference.read_bytes())
assert ref['wavSha256']==name
errors=[abs(x['start']-ref['starts'][x['index']]) for x in sealed['phrases']]
print('SELECT424',len(errors),'within500',sum(e<=.5 for e in errors),'max',max(errors),'reversed=false altered=false forcedAsrMiss=true')
