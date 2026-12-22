"""Isolated Windows replay of previously sealed JamendoLyrics estimates, no reference times."""
import json,hashlib,subprocess
from pathlib import Path
here=Path(__file__).parent
report=here/'sealed393.json'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
assert sha(report)=='85875fbf2616f228b4240c95e0dac2f4db727650e99193ebb7523681eb93e3ff'
data=json.loads(report.read_bytes())
assert data['track']=='1481500' and data['projection_authority'] is False
inputs=json.loads((here/'inputs.json').read_bytes())
for i in [1,2]:
    name,url,digest=inputs[i]
    target=Path('fixture')/('song393.mp3' if i==1 else 'text393.txt')
    subprocess.run(['curl.exe','--proto','=https','-fsSL','--max-time','60','--retry','2',url,'-o',str(target)],check=True)
    assert sha(target)==digest
lines=[x.strip() for x in target.read_text(encoding='utf-8-sig').splitlines() if x.strip()]
assert data['text']==sha(target) and len(lines)==len(data['rows'])
plain=Path('fixture/plain393.json')
plain.write_bytes(json.dumps(lines).encode())
data.update(textSha256=sha(plain),wav=inputs[1][2])
Path('fixture/review393.json').write_bytes(json.dumps(data).encode())
