"""Two-sided local transposition search. No global origin, song order or tempo supplied."""
from v203_tonal_clock_alignment import extract,checked_path
from pathlib import Path
import numpy as np,librosa,hashlib,json,time
from scipy.signal import fftconvolve
from scipy.ndimage import uniform_filter1d

def features(x):
    c=extract(x)[0]
    c=uniform_filter1d(c,5,axis=1)[:,::5]
    c-=c.mean(axis=0)
    return c/np.maximum(.1,np.linalg.norm(c,axis=0))
def chain(rows,lines):
    # Resolve ordering after collecting evidence. Keep only links common to every longest chain.
    if not rows:return []
    def follows(a,b):
        dt=lines[b['index']]['start']-lines[a['index']]['start']
        dy=b['start']-a['start']
        if dt<=0 or dy<=0:return False
        return abs(dy-dt)<=.09*dt+.25 or (dt>8 and abs(dy-dt)<24)
    n=len(rows);left=[1]*n;right=[1]*n
    for i in range(n):
        left[i]=1+max((left[j] for j in range(i) if follows(rows[j],rows[i])),default=0)
    for i in reversed(range(n)):
        right[i]=1+max((right[j] for j in range(i+1,n) if follows(rows[i],rows[j])),default=0)
    width=max(left)
    good=[i for i in range(n) if left[i]+right[i]-1==width]
    unique=[i for i in good if sum(left[j]==left[i] for j in good)==1]
    def agrees(a,b):
        dx=lines[b['index']]['start']-lines[a['index']]['start']
        dy=b['start']-a['start']
        return abs(dx)<=35 and abs(dy-dx)<=.09*abs(dx)+.2 and a['shift']==b['shift']
    return [rows[i] for i in unique if sum(agrees(rows[i],rows[j]) for j in unique if i!=j)>=2]

def propose(A,B,lines):
    results=[];last=0
    # Correlate all key rotations by FFT along pitch. Index by observed onset, never by text display.
    for r in lines:
        t=r['start'];k=int(round(t*10))
        if k<55 or k+56>A.shape[1]:continue
        best=np.full((12,B.shape[1]),-np.inf)
        rate=np.zeros_like(best)
        for speed in np.arange(.92,1.09,.02):
            sig=A[:,k+np.rint(np.arange(-50,51)*speed).astype(int)]
            cc=fftconvolve(np.vstack([B,B[:-1]]),sig[::-1,::-1],mode='valid')/101
            rate[:,50:-50][cc>best[:,50:-50]]=speed
            np.maximum(best[:,50:-50],cc,out=best[:,50:-50])
        shift,j=map(int,np.unravel_index(np.argmax(best),best.shape))
        score=best[shift,j]
        if score<.48:continue
        speed=rate[shift,j]
        best[:,max(0,j-10):j+11]=-np.inf
        if score-best.max()<.055:continue
        src=np.roll(A[:,k-50:k+51],shift,axis=0)
        target=B[:,j-50:j+51]
        # Refine on a short path rather than forcing alignment across an edit.
        a,b=checked_path(src,target)
        sim=np.sum(src[:,a]*target[:,b],axis=0)
        if min(np.mean(sim[(a>=l)&(a<l+20)]) for l in (10,30,50,70))<.32:continue
        center=float(np.median(b[a==50]))
        if abs(center-50)>2:continue
        pos=(j+center-50)/10+(t-k/10)/speed

        last=pos
        results.append(dict(index=r['index'],start=pos,shift=shift,speed=float(speed),score=float(score)))
    return chain(results,lines)
def main():
    root=Path(__file__).parent
    baseline=json.loads((root/'full397.json').read_bytes())
    lines=json.loads((root/'mec397.json').read_bytes())['rows']
    x,y=[Path('media/'+n+'.ogg') for n in ('choral','instrumental')]
    assert [hashlib.sha256(f.read_bytes()).hexdigest() for f in (x,y)]==baseline['source']
    sr=22050
    a=features(librosa.load(x,sr=sr)[0]);y=librosa.load(y,sr=sr)[0]
    forecasts={}
    for name,z in [('tempo',librosa.effects.time_stretch(y,rate=1.04)),
                   ('key',np.r_[y[:100*sr],librosa.effects.pitch_shift(y[100*sr:],sr=sr,n_steps=2)]),
                   ('repeat',np.r_[np.zeros(3*sr),y[:90*sr],y[72*sr:]]),('slow',librosa.effects.time_stretch(y,rate=.965)),('reverse',y[::-1].copy())]:
        start=time.monotonic()
        forecasts[name]=propose(a,features(z),lines)
        print('CHAIN409',name,len(forecasts[name]),round(time.monotonic()-start,2),flush=True)
    path=Path('local.json')
    path.write_text(json.dumps(dict(rows=forecasts,human_truth=False,projection_authority=False),allow_nan=False))
    print('SEALED409',hashlib.sha256(path.read_bytes()).hexdigest())
    truth={r['index']:r for r in baseline['rows']}
    for name,rows in forecasts.items():
        if name=='reverse':
            assert not rows
            continue
        errs=[];amb=[];unknown=[]
        for v in rows:
            i=v['index']
            if i not in truth:unknown.append(i);continue
            r=truth[i];t=r['start']
            if name=='repeat' and t<90 and r['end']>72:amb.append(i);continue
            ref=t/.965 if name=='slow' else t/1.04 if name=='tempo' else t+(3 if t<90 else 21) if name=='repeat' else t
            errs.append(abs(v['start']-ref))
        print('CONSISTENCY409',name,len(errs),sum(e<=.25 for e in errs),max(errs,default=None),'ambiguous',amb,'unknown',unknown)
if __name__=='__main__':main()
