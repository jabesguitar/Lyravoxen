"""Jason Miller, Crowdpleaser, Jamendo 1144143 BY-NC-SA. Temporary research inputs only."""
import json,hashlib,subprocess
from pathlib import Path
root='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
path=Path(__file__).with_name('1144143.json')
assert sha(path)=='ddce4f3a0ff09f5b6afb29111b3005ff3c17c962cdfc81a5060b51b66dab88d1'
d=json.loads(path.read_bytes())
assert d['track']=='1144143' and d['projection_authority'] is False
for kind,name,local in [('pcm','subsets/en/mp3/JASON_MILLER_-_CROWD_PLEASER.mp3','song396.mp3'),('text','lyrics/JASON_MILLER_-_CROWD_PLEASER.txt','text396.txt')]:
    target=Path('fixture')/local
    subprocess.run(['curl.exe','--proto','=https','-fsSL','--max-time','70','--retry','2',root+name,'-o',str(target)],check=True)
    assert sha(target)==d[kind]
import re,unicodedata
lines=[x.strip() for x in target.read_text(encoding='utf-8-sig').splitlines() if re.findall('[a-z0-9]+',unicodedata.normalize('NFKD',x.casefold()).encode('ascii','ignore').decode())]
assert len(lines)==len(d['selected'])==82
plain=Path('fixture/plain396.json')
plain.write_bytes(json.dumps(lines).encode())
d.update(textSha256=sha(plain),wav=d['pcm'],rows=d['selected'])
Path('fixture/review396.json').write_bytes(json.dumps(d).encode())
