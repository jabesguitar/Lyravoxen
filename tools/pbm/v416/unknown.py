"""Private test. Catalogue assignment sees samples only. No user-supplied IDs.
Split discovery windows from verification and release no lyrics/audio."""
import csv,hashlib,json,math,re,subprocess,sys,unicodedata
from pathlib import Path
from urllib.parse import quote
import numpy as np
from scipy.signal import resample_poly,correlate
import soundfile as sf
ROOT='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
def get(path):
    if '..' in path or path.startswith('/') or '\\' in path:raise ValueError('relative')
    if path.startswith('annotations/') and sys.argv[1]!='score':raise ValueError('sealed')
    dest=Path('cache')/path
    dest.parent.mkdir(exist_ok=True,parents=True)
    if not dest.exists():
        tmp=dest.with_suffix('.part')
        subprocess.run(['curl','-fsSL','--retry','2','--max-time','65','--max-filesize','30000000','--proto','=https',ROOT+quote(path),'-o',str(tmp)],check=True)
        tmp.replace(dest)
    return dest
def read(path):return list(csv.DictReader(path.open(encoding='utf-8-sig',newline='')))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def ascii_text(x):
    s=unicodedata.normalize('NFKD',x.casefold()).encode('ascii','ignore').decode()
    return ''.join(re.findall('[a-z]',s))
def features(x):
    # Contrast changes in log band energy, independent of absolute gain.
    a=np.lib.stride_tricks.sliding_window_view(x,1024)[::640]
    bins=np.unique(np.geomspace(6,470,40).astype(int))
    v=np.abs(np.fft.rfft(a*np.hanning(1024).astype('f'),axis=1)).astype('f')
    z=np.diff(np.log(1e-4+np.add.reduceat(v,bins,axis=1)),axis=0)
    z-=z.mean(axis=1,keepdims=True)
    return z/np.maximum(1e-6,np.linalg.norm(z,axis=1,keepdims=True))
def identify(samples,index):
    a=features(samples)
    # Nominate with early audio only. Check disjoint later windows independently.
    h=320
    cuts=[int(len(a)*p) for p in (.12,.47,.76)]
    def match(t,b):
        piece=a[t:t+h]
        if len(piece)!=h or len(b)<h:return (-1,0)
        scores=correlate(b,piece,mode='valid',method='fft')[:,0]/h
        best=int(np.argmax(scores))
        return float(scores[best]),t-best
    ranked=sorted([(match(cuts[0],b),k) for k,b in index.items()],reverse=True)
    (top,offset),k=ranked[0]
    if len(ranked)<2 or top<.55 or top-ranked[1][0][0]<.22:return None
    rest=[match(t,index[k]) for t in cuts[1:]]
    if any(q<.55 or abs(d-offset)>1 for q,d in rest):return None
    return dict(id=k,margin=top-ranked[1][0][0],minimum=min([top]+[x[0] for x in rest]),offset=offset*.04)
def lines_for(stem):
    return [x.strip() for x in get('lyrics/'+stem+'.txt').read_text(encoding='utf-8-sig').splitlines() if ascii_text(x)]
def catalog():
    # Resolve identifiers from inventory, not an operator list.
    return {r['URL'].split('/')[4]:Path(r['Filepath']).stem for r in read(get('JamendoLyrics.csv'))
        if r['Language']=='Spanish' and r['LicenseType'] in ('CC BY','CC BY-SA','CC BY-NC-SA') and r['Polyphonic'].lower()=='false'}
def decode(p):
    x,sr=sf.read(p,always_2d=True,dtype='float32')
    assert 45<len(x)/sr<490
    return resample_poly(x.mean(axis=1),16000,sr)
def measure():
    import torch,torchaudio
    torch.set_num_threads(3)
    ids=catalog()
    audio={};index={}
    for k,stem in list(ids.items())[:6]:
        try:
            p=get('subsets/es/mp3/'+stem+'.mp3')
            raw=decode(p)
            index[k]=features(raw);audio[k]=p
            print('INDEX416',k,stem,sha(p),flush=True)
        except (ValueError,subprocess.CalledProcessError) as e:print('UNAVAILABLE',k,type(e).__name__)
    assert len(index)>=3
    pending=[]
    rng=np.random.default_rng(416)
    for k in rng.permutation(list(audio)):
        raw=decode(audio[k])
        # Remove all tags and names, introduce gain, noise, delay. Same recording,
        # never call this an independent instrumental or an unseen cover.
        pad=int(rng.integers(11,64))*640
        anonymous=np.pad(raw*.63,(pad,0))
        anonymous+=rng.normal(0,.00012,len(anonymous)).astype('f')
        found=identify(anonymous,index)
        print('MATCH416',k,found,flush=True)
        if found is None:continue
        assert found['id']==k and abs(found['offset']-pad/16000)<.041
        pending.append(found)
    assert len(pending)>=2
    a,b=list(audio)[:2]
    foreign=decode(audio[b]);u=decode(audio[a]);n=min(len(u),len(foreign))
    assert identify(np.r_[u[:n//3],foreign[n//3:n]],index) is None
    assert identify(np.zeros(16000*100,'f'),index) is None
    print('VETO416 mixed_recordings=true silence=true',flush=True)
    bundle=torchaudio.pipelines.MMS_FA
    model=bundle.get_model(with_star=False).eval()
    labels=bundle.get_dict(star=None)
    from ctc390 import align
    Path('out').mkdir(exist_ok=True)
    for match in pending:
        k=match['id'];stem=ids[k]
        try:
            lines=lines_for(stem)
            x=decode(audio[k])
            frames=[]
            with torch.inference_mode():
                for i in range(0,len(x)-399,16*16000):
                    s=max(0,i-32000);j=(i-s)//320
                    w=torch.from_numpy(x[s:i+18*16000])[None]
                    frames.append(model(w)[0][0,j:j+800].log_softmax(-1).numpy())
            scores=np.concatenate(frames)
            # MMS has no separator token. Use the same frame-level CTC trace.
            rows=align(scores,0,labels,[ascii_text(l) for l in lines],separator=False)
            text=get('lyrics/'+stem+'.txt')
            receipt=dict(match=match,wav=sha(audio[k]),text=sha(text),stem=stem,track=k,rows=rows,
                         target=[r['start']+match['offset'] for r in rows],projection_authority=False)
            path=Path('out')/(k+'.json')
            path.write_text(json.dumps(receipt,allow_nan=False))
            assert json.loads(path.read_bytes())==receipt
            print('SEALED416',k,len(rows),sha(path),flush=True)
        except (ValueError,subprocess.CalledProcessError) as e:print('ABSTAIN416',k,str(e)[:80],flush=True)
def audit():
    for path in Path('out').glob('*.json'):
        d=json.loads(path.read_bytes());k=d['track'];stem=d['stem']
        truth=read(get('annotations/lines/'+stem+'.csv'))
        if [ascii_text(l) for l in lines_for(stem)]!=[ascii_text(x['lyrics_line']) for x in truth]:
            print('MISMATCH416',k);continue
        assert len(d['target'])==len(truth)
        diff=[abs(t-(float(x['start_time'])+d['match']['offset'])) for t,x in zip(d['target'],truth)]
        print('SCORE416',k,len(diff),sum(v<=.5 for v in diff),max(diff),flush=True)
if __name__=='__main__':
    if sys.argv[1]=='measure':measure()
    elif sys.argv[1]=='score':audit()
