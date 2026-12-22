"""Licensed-source research. No arbitrary URL, export of lyrics/media, or projection."""
from pathlib import Path
import json,hashlib,subprocess,html,re,sys,time
from urllib.parse import urlsplit,parse_qs
ROOT='https://commons.wikimedia.org/wiki/'
NAME='Hino_de_Soure_%28Par%C3%A1%29.ogg'
SOURCE=ROOT+'File:'+NAME
TIMED=ROOT+'TimedText:'+NAME+'.pt-br.srt'
AUDIO='https://upload.wikimedia.org/wikipedia/commons/6/61/'+NAME
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def fetch(url,p):
    subprocess.run(['curl','-fsSL','--proto','=https','--max-time','45','--retry','1','--max-filesize','6000000','-A','LyraVoxenReview/1.0 (https://github.com/jabesguitar/Lyravoxen)',url,'-o',p],check=True)
def lines_from(s):
    # Extract only text from numbered captions. Boundaries never reach acoustic scoring.
    body=html.unescape(re.sub('<[^>]*>','',s)).replace('\r','').splitlines()
    lines=[]
    for i,t in enumerate(body):
        if re.match(r'\s*\d+:\d\d:\d\d[,.]\d+\s*-->',t):
            if body[i-1].strip()!=str(len(lines)+1):raise ValueError('caption sequence')
            lines.append(body[i+1].strip())
    # Restrict to the checked one-line text structure and exact lyrics revision.
    if hashlib.sha256(json.dumps(lines).encode()).hexdigest()!='2b290562063251f06c9ebcd31836d3db8b0f72d909747e322847b6aba0df14b3':
        raise ValueError('unknown text revision')
    return lines
def acquire(url):
    if url not in (SOURCE,'https://www.youtube.com/watch?v=EM_uuPvWSQU'):raise ValueError('no authorized mapping')
    fetch(SOURCE,'page')
    page=Path('page').read_text()
    if 'EM_uuPvWSQU' not in page or 'publicdomain/zero/1.0' not in page:raise ValueError('source or license changed')
    fetch(TIMED,'captions')
    lines=lines_from(Path('captions').read_text())
    print('SOURCE401',len(lines),sha('captions'),flush=True)
    if len(lines)!=36:raise ValueError('text structure changed')
    Path('plain.json').write_text(json.dumps(lines))
    fetch(AUDIO,'source.ogg')
    assert sha('source.ogg')=='505df9660c145abd8b412e77e3818ab19f0b5ead3eba45374f681f8da7507037'
    subprocess.run(['ffmpeg','-v','error','-i','source.ogg','-t','330','-ar','16000','-ac','1','-c:a','pcm_s16le','source.wav'],check=True)
    assert 321<len(Path('source.wav').read_bytes())/32000<325
    print('ACQUIRED401',sha('source.ogg'),sha('source.wav'),sha('plain.json'),flush=True)
def predict():
    import numpy as np
    from ctc390 import align
    from asym393 import select
    with np.load('emissions.npz',allow_pickle=False) as z:
        assert str(z['wav'])==sha('source.wav')
        p=z['logp'];blank=int(z['blank']);v=json.loads(str(z['vocab']))
        lines=json.loads(Path('plain.json').read_bytes())
        a=align(p,blank,v,lines,bounded=False)
        b=align(p,blank,v,lines)
        selection=select(lines,a,b)
        obj=dict(source=SOURCE,audio=sha('source.ogg'),wav=sha('source.wav'),textSha256=sha('plain.json'),
            model=str(z['model']),rows=b,selection=selection,projection_authority=False,youtube_equivalence=False)
        Path('draft.json').write_text(json.dumps(obj,allow_nan=False))
        assert obj==json.loads(Path('draft.json').read_bytes())
        print('SEALED401',len(b),len(selection['rows']),float((p.argmax(1)!=blank).mean()),float(np.median([x['support'] for x in b])),sha('draft.json'))
if __name__=='__main__':
    if sys.argv[1]=='get':acquire(sys.argv[2])
    else:predict()
