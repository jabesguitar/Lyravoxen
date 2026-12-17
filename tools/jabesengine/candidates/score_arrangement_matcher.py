"""Score-to-audio diagnostic matching, no lyric timing or projection authority.
Score is a local validated MIDI. Separate melody, bass and full harmony.
Search global pitch shift and a small bounded tempo grid before any timing use.
"""
import numpy as np
from scipy import signal
RATE=22050
HOP=2205
FFT=8192
def score_features(notes, duration, step=.1):
    n=int(np.ceil(duration/step))
    if not 20<=n<=6000:raise ValueError("score length")
    a=np.zeros((n,3,12))
    for i in range(n):
        t=(i+.5)*step
        pitches=[p for s,e,p in notes if s<=t<e]
        if pitches:
            a[i,0,max(pitches)%12]=1
            a[i,1,min(pitches)%12]=1
            for p in pitches:a[i,2,p%12]+=1
    return normalize(a)
def normalize(a):
    norm=np.linalg.norm(a,axis=2,keepdims=True)
    return np.divide(a,norm,out=np.zeros_like(a),where=norm>1e-8)
def audio_features(audio):
    x=np.asarray(audio,dtype=np.float64)
    if x.ndim!=1 or not np.isfinite(x).all() or not RATE*2<=len(x)<=RATE*600:raise ValueError("PCM")
    n=len(x)//HOP
    out=np.zeros((n,3,12))
    padded=np.pad(x,(FFT//2,FFT//2))
    window=np.hanning(FFT)
    f=np.fft.rfftfreq(FFT,1/RATE)
    for i in range(n):
        center=round((i+.5)*HOP)
        y=padded[center:center+FFT]
        if len(y)!=FFT or np.sqrt(np.mean(y*y))<1e-5:continue
        power=np.abs(np.fft.rfft(y*window))
        peaks,_=signal.find_peaks(power)
        peaks=peaks[(f[peaks]>=55)&(f[peaks]<=1600)]
        if not len(peaks):continue
        peaks=peaks[power[peaks]>.025*power[peaks].max()]
        if not len(peaks):continue
        # Quadratic log-magnitude interpolation before pitch-class conversion.
        l=np.log(np.maximum(power[peaks-1],1e-12));m=np.log(np.maximum(power[peaks],1e-12));q=np.log(np.maximum(power[peaks+1],1e-12))
        delta=np.divide(.5*(l-q),l-2*m+q,out=np.zeros_like(m),where=np.abs(l-2*m+q)>1e-9)
        midi=np.rint(69+12*np.log2((peaks+np.clip(delta,-.5,.5))*RATE/FFT/440)).astype(int)
        # High and low pitch-class evidence plus a weighted harmonic histogram.
        # Real audio with strong overtones may make either voice ambiguous.
        strong=power[peaks]>=.12*power[peaks].max()
        if strong.any():
            out[i,0,midi[strong].max()%12]=1
            out[i,1,midi[strong].min()%12]=1
        for p,v in zip(midi,power[peaks]):out[i,2,p%12]+=v**.6
    return normalize(out)
def compare(score,target):
    if score.ndim!=3 or target.ndim!=3 or score.shape[1:]!=(3,12) or target.shape[1:]!=(3,12):raise ValueError("features")
    if not np.isfinite(score).all() or not np.isfinite(target).all():raise ValueError("finite")
    if len(score)<20 or len(target)<20 or not np.any(target):return dict(candidate=False,reason="no_signal",automatic_projection=False)
    rows=[]
    for scale in (.8,.9,1.,1.1,1.2,1.3):
        n=round(len(score)*scale)
        if n>len(target):continue
        indices=np.minimum((np.arange(n)/scale).astype(int),len(score)-1)
        ref=score[indices]
        active=np.any(ref[:,2,:]>0,axis=1)
        if active.sum()<20:continue
        for shift in range(12):
            a=np.roll(ref,shift,axis=2)
            # Vectorized cross-correlation evaluates every possible start.
            from scipy.signal import correlate
            sums=np.zeros((len(target)-n+1,3))
            for k in range(3):
                sums[:,k]=sum(correlate(target[:,k,p],a[:,k,p],mode="valid",method="fft") for p in range(12))/active.sum()
            combined=sums@np.array([.25,.25,.5])
            i=int(np.argmax(combined))
            rows.append((float(combined[i]),float(sums[i,0]),float(sums[i,1]),float(sums[i,2]),shift,scale,i))
            # Check another distinct occurrence with the same pitch and tempo.
            # Keeping only one maximum would hide repeated passages.
            rival=combined.copy()
            rival[max(0,i-15):min(len(rival),i+16)]=-np.inf
            if np.isfinite(rival).any():
                j=int(np.argmax(rival))
                rows.append((float(combined[j]),float(sums[j,0]),float(sums[j,1]),float(sums[j,2]),shift,scale,j))
    if not rows:return dict(candidate=False,reason="insufficient_duration",automatic_projection=False)
    rows.sort(reverse=True);best=rows[0]
    # Exclude near-duplicate tempo/start hypotheses for the same shift.
    rivals=[r for r in rows[1:] if r[4]!=best[4] or abs(r[6]-best[6])>15]
    margin=best[0]-max((r[0] for r in rivals),default=0.)
    good=best[0]>=.66 and best[1]>=.45 and best[2]>=.45 and best[3]>=.60 and margin>=.035
    return dict(candidate=bool(good),score=best[0],melody=best[1],bass=best[2],harmony=best[3],shift=best[4],scale=best[5],startSeconds=best[6]*.1,margin=margin,automatic_projection=False)
