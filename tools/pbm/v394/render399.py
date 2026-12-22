"""Build an ephemeral WPF rehearsal using the real instrumental and linked choir text."""
from guard399 import here,load,review,Path,json,hashlib
import subprocess,soundfile as sf
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
rows=review()
source=load('mec397.json')
root=Path('fixture')
plain=root/'plain.json'
assert digest(plain)==source['textSha256']
lines=json.loads(plain.read_bytes())
assert len(lines)==52
ogg=root/'instrumental.ogg'
subprocess.run(['curl.exe','--proto','=https','-fLsS','--retry','2','--max-time','60','https://upload.wikimedia.org/wikipedia/commons/0/0d/Hino-Nacional-Brasil-instrumental-mec.ogg','-o',str(ogg)],check=True)
assert digest(ogg)==load('full397.json')['source'][1]
x,sr=sf.read(ogg,dtype='float32')
wav=root/'instrumental.wav'
sf.write(wav,x,sr,subtype='PCM_16')
assert 200<len(x)/sr<203
out=root/'instrumental-text.json'
out.write_bytes(json.dumps([lines[r['index']] for r in rows]).encode())
payload=dict(wav=digest(wav),textSha256=digest(out),projection_authority=False,
             rows=[dict(r,sourceIndex=r['index'],index=i) for i,r in enumerate(rows)])
(root/'review399.json').write_bytes(json.dumps(payload).encode())
