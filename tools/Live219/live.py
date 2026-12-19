"""Opt-in diagnostic, independent authorized input. Never writes audio or cues."""
import os,sys,json,math,time,hashlib,base64,re
from pathlib import Path
os.environ['OPENBLAS_NUM_THREADS']='1'
import numpy as np
from scipy.signal import resample_poly
from v216_causal_audio_cache import frame,open_cache,SR
from v217_context_clock import ContextClock

def read_ref(root,video):
    if not re.fullmatch('[A-Za-z0-9_-]{11}',video): raise ValueError('invalid video')
    manifest=root/(video+'.json')
    if not manifest.exists():return None,None
    m=json.loads(manifest.read_text(encoding='utf-8-sig'))
    if m['video']!=video:raise ValueError('identity')
    blob=(root/(video+'.cache')).read_bytes()
    return open_cache(blob,m['sha256'],m['recording'],m['source_sha256']),m['sha256']

class Stream:
    def __init__(self,video,root):
        self.video=video
        self.ref,self.digest=read_ref(root,video)
        self.key=None
        self.previous=None
    def accept(self,d):
        start=time.perf_counter()
        key=(d['session'],d['video'],d['epoch'],d['device'])
        if not key[0] or key[1]!=self.video or not key[3] or d['state']!=1 or not 0<=d['age']<=.55:
            self.key=None
            return dict(reason='rejected',projectionAuthority=False)
        sr=d['sr']
        if sr not in (44100,48000,96000):raise ValueError('rate')
        x=np.frombuffer(base64.b64decode(d.pop('pcm'),validate=True),dtype='<f4')
        if len(x)!=sr//4 or not np.isfinite(x).all():raise ValueError('bad PCM')
        if key!=self.key or d['seq']!=self.seq+1 or not .15<=d['pos']-self.pos<=.4:
            self.previous=None
            self.clock=ContextClock(self.ref,key[0],self.video,16) if self.ref is not None else None
            self.alt=ContextClock(self.ref,key[0],self.video,16) if self.ref is not None else None
            self.tail=None
        self.key,self.seq,self.pos=key,d['seq'],d['pos']
        g=math.gcd(sr,SR)
        y=resample_poly(x,SR//g,sr//g)[:5512+self.seq%2]
        chroma=frame(y)
        rms=float(np.sqrt(np.mean(x.astype(float)**2)))
        spectrum=np.abs(np.fft.rfft(y*np.hanning(len(y)),8192))
        # Positive spectral flux, not BPM. Peak is not a vocal F0.
        flux=float(np.maximum(spectrum-self.previous,0).sum()/(1e-9+spectrum.sum())) if self.previous is not None else None
        self.previous=spectrum
        peak=float((41+np.argmax(spectrum[41:491]))*SR/8192) if any(chroma) else None
        if self.clock:
            r=self.clock.step(key[0],self.video,self.pos,'playing',chroma)
            half=len(x)//2
            if not any(chroma):
                self.alt.step(key[0],self.video,self.pos,'silence',chroma)
                self.tail=None
            else:
                if self.tail is not None:
                    shifted=np.concatenate((self.tail,x[:half]))
                    delta=len(self.tail)/sr
                    c=frame(resample_poly(shifted,SR//g,sr//g)[:5512+self.seq%2])
                    other=self.alt.step(key[0],self.video,self.pos-delta,'playing',c)
                    if other['reason']=='candidate':
                        if r['reason']=='candidate' and (r['rotation']!=other['rotation'] or
                            abs(r['referenceSeconds']-other['referenceSeconds']-delta)>.5):
                            r=dict(reason='phase_conflict',projectionAuthority=False)
                        elif r['reason']!='candidate' or other['score']>r['score']:
                            r=other
                            d['pos']-=delta
                            d["phaseSeconds"]=delta
                            d["first"]=d.get("first",self.pos)-delta
                self.tail=x[half:].copy()
        else:r=dict(reason='no_reference' if any(chroma) else 'silence',projectionAuthority=False)
        return dict(**d,**r,refHash=self.digest,rmsDb=20*math.log10(max(1e-9,rms)),
                    flux=flux,peakHz=peak,dspMs=(time.perf_counter()-start)*1000)

def emit(d):print(json.dumps(d,allow_nan=False,separators=(',',':')),flush=True)
if __name__=='__main__':
    a=Stream(sys.argv[1],Path(sys.argv[2]))
    emit(dict(reason='ready',reference=a.digest,projectionAuthority=False))
    for line in sys.stdin:
        if len(line)>150000:raise ValueError('oversize')
        emit(a.accept(json.loads(line)))
