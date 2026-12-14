"""Original synthetic audio stress; no copyrighted recordings or lyrics."""
import numpy as np
from scipy.io import wavfile
from pathlib import Path
from tempfile import TemporaryDirectory
import librosa
SR=16000; HOP=512
NOTES=[60,64,67,62,69,65,71,63,66,60,67,65]
DUR=[.48,.65,.72,.53,.68,.49,.77,.59,.66,.5,.8,.62]

def render(path,notes,durs,shift=0,cover=False):
    chunks=[]
    for n,d in zip(notes,durs):
        t=np.arange(round(d*SR))/SR; f=440*2**((n+shift-69)/12)
        env=np.minimum(t/.018,1)*np.clip((d-t)/.035,0,1)
        phase=2*np.pi*f*t
        if cover:
            phase += .3*np.sin(2*np.pi*5.2*t)
            y=.21*np.sin(phase)+.09*np.sin(2*phase)+.07*np.sin(3*phase)+.04*np.sin(4*phase)
        else:
            y=.29*np.sin(phase)+.06*np.sin(2*phase)+.025*np.sin(3*phase)
        chunks.append(y*env)
    wavfile.write(path,SR,(np.clip(np.concatenate(chunks),-1,1)*32767).astype(np.int16))
    return np.r_[0,np.cumsum([round(x*SR)/SR for x in durs])]

def extract(path):
    sr,x=wavfile.read(path); assert sr==SR
    return librosa.feature.chroma_stft(y=x.astype(np.float32)/32768,sr=SR,n_fft=4096,hop_length=HOP)

def align(a,b):
    best=None
    a=a/np.maximum(np.linalg.norm(a,axis=0),1e-8)
    b=b/np.maximum(np.linalg.norm(b,axis=0),1e-8)
    for k in range(12):
        cost=1-np.clip(a.T@np.roll(b,-k,axis=0),0,1)
        acc,path=librosa.sequence.dtw(C=cost,global_constraints=True,band_rad=.35)
        val=float(acc[-1,-1]/len(path))
        if best is None or val<best[0]:best=(val,k,path[::-1])
    val,k,path=best
    x=np.unique(path[:,0]);y=np.array([np.median(path[path[:,0]==i,1]) for i in x])
    return val,k,x*HOP/SR,y*HOP/SR

def main():
    with TemporaryDirectory() as td:
        p=Path(td); ref=p/'ref.wav'; src=render(ref,NOTES,DUR); a=extract(ref)
        dst=[d*x for d,x in zip(DUR,[1.17,.85,1.23,.91,1.07,.79,1.18,.95,1.11,.85,1.15,.92])]
        for shift in range(-4,5):
            target=p/'target.wav'; truth=render(target,NOTES,dst,shift,True)
            cost,k,x,y=align(a,extract(target)); error=np.abs(np.interp(src[1:-1],x,y)-truth[1:-1])*1000
            print(f'shift={shift:+d} recovered={k} p95_ms={np.percentile(error,95):.1f} cost={cost:.4f}',flush=True)
        neg=p/'negative.wav';render(neg,[67,60,65,63,70,61,64,68,62,71,66,69],dst,0,True)
        cost,k,_,_=align(a,extract(neg));print(f'negative_cost={cost:.4f} (forced path, not accepted identity)',flush=True)
if __name__=='__main__':main()
