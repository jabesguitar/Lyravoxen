"""PT-BR holdout. No timed lyrics. Research only, no audio/text export."""
from pathlib import Path
import json,sys,re,subprocess,urllib.request,html,hashlib
from vocal390 import tokens
def get(url,limit):
    req=urllib.request.Request(url,headers={'User-Agent':'Lyravoxen-Research/1.0 (https://github.com/jabesguitar/Lyravoxen)'})
    with urllib.request.urlopen(req,timeout=50) as r:b=r.read(limit+1)
    if len(b)>limit:raise ValueError('oversize')
    return b
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
if sys.argv[1]=='get':
    import imageio_ffmpeg
    # Exército Brasileiro coral, Medeiros e Albuquerque / Leopoldo Miguez
    p=Path('test.ogg')
    p.write_bytes(get('https://upload.wikimedia.org/wikipedia/commons/a/a6/Hino_%C3%A0_Proclama%C3%A7%C3%A3o_da_Rep%C3%BAblica_-_Ex%C3%A9rcito_Brasileiro_-_Coral.ogg',6000000))
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-loglevel','error','-i',str(p),'-ar','16000','-ac','1','anonymous.wav'],check=True)
    print('SOURCE422',sha(p),sha(Path('anonymous.wav')))
    raw=get('https://pt.wikisource.org/wiki/Hino_da_Proclama%C3%A7%C3%A3o_da_Rep%C3%BAblica',900000).decode()
    lines=[html.unescape(re.sub('<[^>]*>','',s)).strip() for s in re.split(r'<br\s*/?>|\n',raw)]
    lines=[s for s in lines if tokens(s)]
    i=next(i for i,s in enumerate(lines) if tokens(s)[:4]==['seja','um','palio','de'])
    lines=lines[i:i+48]
    assert len(lines)==48 and all(tokens(lines[i])==['liberdade','liberdade'] for i in range(8,48,12))
    Path('lines.json').write_text(json.dumps(lines))
    print('UNTIMED422',len(lines),sha(Path('lines.json')))
elif sys.argv[1]=='identify':
    from nominate421 import nominate, np, wavfile
    def stereo(name,x):
        p=Path(name+'.wav')
        wavfile.write(p,16000,np.repeat(x[:,None],2,axis=1))
        return p
    x=wavfile.read('anonymous.wav')[1]
    bank=[stereo('other',wavfile.read('fixture/choir.wav')[1]),stereo('donor',x)]
    y=np.pad((x*.6).astype('int16'),(17280,0))
    assert nominate(stereo('query',y),bank)==1
    assert nominate(stereo('negative',x[::-1]),bank) is None
    assert nominate(stereo('cut',np.delete(y,slice(len(y)//2,len(y)//2+16000))),bank) is None
    print('INDEX422 identified=1 reverseRejected=true editRejected=true closed=true')
else:
    from recover420 import recover
    import numpy as np
    p=Path('lines.json')
    original=json.loads(p.read_bytes())
    def run(lines):
        target=Path('trial.json')
        target.write_text(json.dumps(lines))
        return recover(Path('anonymous.wav'),target,Path('p.npz'))
    positive=run(original)
    wrong=run(original[::-1])
    foreign=run(json.loads(Path('fixture/plain.json').read_bytes()))
    def support(x):return float(np.mean([r['support'] for r in x['rows']]))
    scores=list(map(support,[positive,wrong,foreign]))
    print('SUPPORT422',scores,'unstable',sum(r['disagreement']>.5 for r in positive['rows']))
    if scores[0]<=max(scores[1:]):raise ValueError('identity contrast failed')
    dst=Path('review422.json')
    dst.write_text(json.dumps(positive,allow_nan=False))
    assert json.loads(dst.read_bytes())==positive
    print('REVIEW422',len(positive['rows']),sha(dst),'authority=false accuracy=unknown')
