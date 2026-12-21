"""conta-astra V365. Review-only consensus for near-identical waveforms."""
import numpy as np
from scipy.fft import rfft, irfft, next_fast_len
from consensus_worker import crosses_edit
from shared_backing_matcher import prepare


SR = 4410
N = SR // 4


def consensus(x, y, intervals, ratio):
    """Globally unique quarter seconds vote. Verify other samples locally."""
    n = N
    size = next_fast_len(len(y)+n-1)
    spectrum = rfft(y, size)
    power = np.r_[0., np.cumsum(y*y, dtype=np.float64)]
    norm = np.sqrt(np.maximum(0, power[n:]-power[:-n]))
    points = np.linspace(SR, len(x)-2*SR, 36, dtype=int)
    votes = []
    diag = dict(quiet=0, weak=0, repeated=0, offsets=[], ratio=float(ratio))
    for j in points:
        q = x[j:j+n]
        d = np.linalg.norm(q)
        if d < .001:
            diag["quiet"] += 1
            continue
        raw = irfft(spectrum*rfft(q[::-1],size),size)[n-1:len(y)]
        score = np.abs(np.divide(raw,d*norm,out=np.zeros_like(raw),where=norm>.001))
        i = int(score.argmax())
        peak = score[i]
        score[max(0,i-SR//2):i+SR//2] = 0
        gap = peak-score.max()
        if peak < .90:
            diag["weak"] += 1
        elif gap < .12:
            diag["repeated"] += 1
        else:
            votes.append((int(j),int(i-j),float(peak),float(gap)))
    diag["offsets"] = [v[1] for v in votes]
    if len(votes)<10:
        return {},diag
    off = int(round(np.median(diag["offsets"])))
    support = [v for v in votes if v[1]==off]
    diag["support"] = len(support)
    if len(support)<max(10,.85*len(votes)) or len({4*v[0]//len(x) for v in support})<4:
        return {},diag
    # Exclude discovery blocks in both signals, including rejected peaks.
    excluded = [(j,j+n) for j in points]+[(j+t-off,j+t-off+n) for j,t,_,_ in votes]
    out = {}
    for key,(s,e) in intervals.items():
        a,b = s*float(ratio), e*float(ratio)
        if a+off/SR<0 or b+off/SR>len(y)/SR:
            continue
        checks = []
        for t in np.linspace(a,b,max(3,int(np.ceil((b-a)*2))+1)):
            # Retry with half-width blocks only when the original evidence fails.
            # Keep at least as much verified audio and require a higher good fraction.
            for divisor,radius,minimum,fraction in ((16,7,4,.70),(32,14,9,.85)):
                valid = []
                width = SR//divisor
                for k in range(-radius,radius):
                    j = round(t*SR)+k*width
                    i = j+off
                    if min(i,j)<0 or j+width>len(x) or i+width>len(y):
                        continue
                    if any(j<hi and j+width>lo for lo,hi in excluded):
                        continue
                    u,v = x[j:j+width],y[i:i+width]
                    den = np.linalg.norm(u)*np.linalg.norm(v)
                    if den>1e-6:
                        valid.append(abs(float(u@v/den)))
                good = [z for z in valid if z>=.94]
                if len(good)>=minimum and len(good)>=fraction*len(valid):
                    checks.append(min(good))
                    break
            else:
                break
        else:
            start = a+off/SR
            out[key] = dict(line_id=key,status="review",start=start,end=b+off/SR,
                display_at=max(0,start-1),method="distributed_waveform_review",
                discovery=min(v[2] for v in support),margin=min(v[3] for v in support),
                heldout=min(checks),agreement_seconds=0.)
    diag["verified"] = len(out)
    return out,diag


