"""Bounded local nomination. Disjoint verification, no media retrieval, no timing authority."""
import sys
from pathlib import Path
import numpy as np
from scipy.signal import correlate
from scipy.io import wavfile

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
def search(x,bank):
    # Search sub-frame shifts against each reference's off-centre energy.
    hits=[identify(x[i:],bank) for i in range(0,640,160)]
    good=[(v['minimum'],v['id'],v['offset']+i*.01) for i,v in enumerate(hits) if v]
    if not good or len({v[1] for v in good})!=1 or np.ptp([v[2] for v in good])>.045:return
    return max(good)


def channels(path):
    sr,x=wavfile.read(path,mmap=True)
    if sr!=16000 or x.dtype!=np.int16 or x.ndim!=2 or x.shape[1]!=2 or not 60*sr<=len(x)<=480*sr:
        raise ValueError('pcm')
    a,b=x.T.astype('f')/32768
    return (a+b)*.5,(a-b)*.5

def nominate(target,donors):
    if not 2<=len(donors)<=4: return None
    mid,side=channels(target)
    banks=[{},{}]
    for i,path in enumerate(donors):
        for j,x in enumerate(channels(path)):
            if np.std(x)>.005:banks[j][i]=features(x)
    hits=[]
    for x,bank in [(mid,banks[0]),(side,banks[1]),(mid,banks[1])]:
        if len(bank)<2 or np.std(x)<.005:continue
        h=search(x,bank)
        if h:hits.append(h)
    if not hits or len({h[1] for h in hits})!=1 or np.ptp([h[2] for h in hits])>.08:return None
    return max(hits)[1]

if __name__=='__main__':
    choice=nominate(Path(sys.argv[1]),[Path(p) for p in sys.argv[2:]])
    print(-1 if choice is None else choice)
