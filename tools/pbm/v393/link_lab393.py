"""Research adapter for licensed Jamendo track links only. No arbitrary URLs, no YouTube aliasing."""
import json,sys,hashlib,os,time
from pathlib import Path
from urllib.parse import urlsplit
import numpy as np
from scipy.signal import stft,istft,resample_poly
from independent import IDS,SOURCES,fetch,lines_for,align,infer,digest
from asym393 import select
from repeat392 import contrasted

WEIGHTS='488fd4f16de84438ffc945334278c1b9fb9b7159a806c1080b16111a958c945d'
RECEIPTS=['85875fbf2616f228b4240c95e0dac2f4db727650e99193ebb7523681eb93e3ff',
          '3a94085c0ee9d668feda57da2c3abd97538f7c3950d2b345ea9b7881a74568c4',
          '1e73721e4bba84e87f0303a8026bc206e5a0d745a2bfb8a427c6a8c8e4ac8037']
HIDDEN=['3265bed5cb35e21a7d11e3c6f2aed73567583591d74f5f58616b376679a5310b',
        '5d94f078e2fc1fb9e66f5f1cd9fae871369000e5ce65d8840184c76413bd19d1',
        '352ce11a1aad2690468d44b83b545c03845ecf704189ef147554ce9f33dcc972']
def identify(url):
    u=urlsplit(url)
    pieces=u.path.split('/')
    if (u.scheme!='https' or u.netloc!='www.jamendo.com' or len(pieces) not in (3,4)
        or pieces[1]!='track' or pieces[2] not in IDS):raise ValueError('no licensed association')
    return IDS.index(pieces[2])

def centered(i):
    import soundfile as sf
    stereo,sr=sf.read(fetch(i,1),dtype='float32',always_2d=True)
    if stereo.shape[1]!=2 or not 30<len(stereo)/sr<600:raise ValueError('stereo required')
    x=resample_poly(stereo,16000,sr,axis=0)
    def spec(channel):return stft(channel,16000,nperseg=1024,noverlap=768)
    f,_,mid=spec(x.mean(axis=1))
    _,_,side=spec((x[:,0]-x[:,1])*.5)
    # Wiener-style central component, same grid and zero group delay on reconstruction.
    power=np.abs(mid)**2
    mask=power/(power+3*np.abs(side)**2+1e-10)
    mask[(f<95)|(f>7200)]=0
    _,y=istft(mid*mask,16000,nperseg=1024,noverlap=768)
    y=y[:len(x)]
    assert len(y)==len(x)
    return np.clip(y*32768,-32768,32767).astype(np.int16)

def support(rows):return float(np.mean([r['support'] for r in rows]))

def prepare(root,url,allow_model):
    i=identify(url)
    path=root/'results'/f'{i}.json'
    hidden=root/'hidden'/f'{i}.npz'
    if digest(path)!=RECEIPTS[i] or digest(hidden)!=HIDDEN[i]:raise ValueError('unsealed')
    d=json.loads(path.read_bytes())
    if d['track']!=IDS[i] or d['model']!=WEIGHTS or d['projection_authority']:raise ValueError('scope')
    lines=lines_for(i)
    if digest(fetch(i,2))!=d['text']:raise ValueError('lyrics')
    (root/f'{i}.txt').write_bytes(fetch(i,2).read_bytes())
    with np.load(hidden,allow_pickle=False) as z:
        if str(z['model'])!=WEIGHTS:raise ValueError('model')
        p=z['p'];vocab=json.loads(str(z['vocab']))
    density=float(np.mean(p.argmax(1)!=0))
    original=select(lines,d['base'],d['current'])
    original.update(track=IDS[i],text=d['text'],pcm=d['pcm'])
    (root/f'{i}.review.json').write_text(json.dumps(original,allow_nan=False))
    out=dict(track=IDS[i],url=url,density=density,projection_authority=False,alternate=None,
             text=d['text'],pcm=d['pcm'],sourceReceipt=RECEIPTS[i],selected='original',review=original)
    if density<.08 and allow_model:
        import torch,torchaudio
        torch.set_num_threads(2)
        model=torchaudio.pipelines.WAV2VEC2_ASR_BASE_960H.get_model().eval()
        if digest(next((Path(torch.hub.get_dir())/'checkpoints').glob('*.pth')))!=WEIGHTS:raise ValueError('weights')
        t=time.monotonic()
        alt=infer(model,centered(i))
        if alt.shape!=p.shape:raise ValueError('clock')
        new=align(alt,0,vocab,lines)
        out['alternate']=new
        print('CENTER393',i,density,float(np.mean(alt.argmax(1)!=0)),support(d['current']),support(new),time.monotonic()-t)
        try:
            contrasted(alt,0,vocab,lines)
            if support(new)>1.10*support(d['current']):
                out.update(selected='center',review=select(lines,align(alt,0,vocab,lines,bounded=False),new))
        except ValueError:out['veto']='contrast'
    dst=root/f'{i}.proposal.json'
    tmp=dst.with_suffix('.tmp')
    tmp.write_text(json.dumps(out,allow_nan=False))
    os.replace(tmp,dst)
    if json.loads(dst.read_bytes())!=out:raise ValueError('reopen')
    print('LINKLAB393',i,out['selected'],len(out['review']['rows']),len(lines),digest(dst),flush=True)

if __name__=='__main__':
    import csv
    root=Path(sys.argv[1])
    if sys.argv[2]=='score':
        for i in range(3):
            ref=fetch(i,0)
            (root/f'{i}.csv').write_bytes(ref.read_bytes())
            truth=list(csv.DictReader(ref.open(encoding='utf-8-sig',newline='')))
            proposal=json.loads((root/f'{i}.proposal.json').read_bytes())
            for name,rows in [('alternate',proposal['alternate']),('chosen',proposal['review']['rows'])]:
                if not rows:continue
                e=np.array([abs(q['start']-float(truth[q['index']]['start_time'])) for q in rows])
                print('SCORE393',i,name,len(e),len(truth),int(sum(e<=.5)),np.round([np.median(e),np.percentile(e,90),max(e)],4))
    else:
        for url in sys.argv[2:]:prepare(root,url,True)
