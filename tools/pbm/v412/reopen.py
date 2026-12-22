"""Temporary research input only. The sealed receipt, never annotations, supplies times."""
import json, sys, hashlib, re, subprocess
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'v390'))
from vocal390 import tokens
root='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def fetch(source,path,sha):
    subprocess.run(['curl.exe','--proto','=https','-fsSL','--retry','2','--max-time','70','--max-filesize','30000000',root+source,'-o',str(path)],check=True)
    if digest(path)!=sha:raise ValueError('identity')
folder=Path('fixture')
folder.mkdir(exist_ok=True)
d=json.loads(Path(sys.argv[1]).read_bytes())
stem=d['stem']
assert re.fullmatch('[a-zA-Z0-9_.-]+',stem) and '..' not in stem and d['projection_authority'] is False
assert d['track']==Path(sys.argv[1]).stem
text=folder/'source.txt'
song=folder/'song393.mp3'
fetch('lyrics/'+stem+'.txt',text,d['text'])
fetch('subsets/en/mp3/'+stem+'.mp3',song,d['pcm'])
lines=[l.strip() for l in text.read_text(encoding='utf-8-sig').splitlines() if tokens(l)]
rows=d['selected']
assert len(rows)==len(lines)==d['count'] and len(rows)>1
end=0
for i,r in enumerate(rows):
    assert r['index']==i and end<=r['start']<r['end']<=600
    end=r['end']
plain=folder/'plain393.json'
plain.write_bytes(json.dumps(lines).encode())
p=folder/'review.json'
p.write_bytes(json.dumps(dict(rows=rows,wav=d['pcm'],textSha256=digest(plain),projection_authority=False),allow_nan=False).encode())
assert json.loads(p.read_bytes())['rows']==rows
print("NEW414",d["track"],len(rows),digest(p))
