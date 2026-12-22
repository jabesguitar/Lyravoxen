"""Public-domain MEC choir control. No pre-timed lyrics. No media redistribution."""
from pathlib import Path
from html import unescape
import json, re, hashlib, sys, urllib.request, wave
from difflib import SequenceMatcher
from vocal390 import tokens

def fetch(url,limit):
    req=urllib.request.Request(url,headers={'User-Agent':'Lyravoxen-Acoustic-Review/1.0 (https://github.com/jabesguitar/Lyravoxen)'})
    with urllib.request.urlopen(req,timeout=30) as r:
        data=r.read(limit+1)
    if len(data)>limit:raise ValueError('size')
    return data

if sys.argv[1]=='get':
    folder=Path('fixture')
    audio=fetch('https://upload.wikimedia.org/wikipedia/commons/e/ee/Hino-Nacional-Brasil-coral-mec.ogg',4500000)
    assert hashlib.sha256(audio).hexdigest()=='77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7'
    print('MEC390',hashlib.sha256(audio).hexdigest(),len(audio))
    Path('choir.ogg').write_bytes(audio)
    raw=fetch('https://pt.wikisource.org/wiki/Hino_Nacional_Brasileiro',900000).decode()
    lines=[unescape(re.sub('<[^>]*>','',s)).strip() for s in re.split(r'<br\s*/?>|\n',raw)]
    start=next(i for i,s in enumerate(lines) if 'ouviram do ipiranga' in ' '.join(tokens(s)))
    lines=[line for line in lines[start:start+100] if 2<=len(tokens(line))<=14 or tokens(line) in (['brasil'],['idolatrada'])]
    end=[i for i,s in enumerate(lines) if tokens(s)==['brasil']]
    if len(end)>=2: lines=lines[:end[1]+1]
    assert len(lines)==52, len(lines)
    (folder/'plain.json').write_text(json.dumps(lines),encoding='utf8')
else:
    from vocal390 import draft
    lines=json.loads(Path('fixture/plain.json').read_text())
    words=json.loads(Path('recognized.json').read_text())
    with wave.open('fixture/choir.wav') as f: duration=f.getnframes()/f.getframerate()
    key='MECchoir001'
    req=dict(video=key,reference=key,revision='MEC',duration=duration,targetDuration=duration,words=words,
             cards=[],plain=lines)
    print('VOCAL390',len(lines),len(words),duration)
    result=draft(req,Path('fixture/choir.wav'),Path('fixture/choir.wav'))
    path=Path('choir-review.json')
    path.write_text(json.dumps(result),encoding='utf8')
    restored=json.loads(path.read_text())
    assert not restored['projection_authority']
    print('MEASURE390',len(restored['phrases']),restored['lines'],[round(p['start'],2) for p in restored['phrases']])
