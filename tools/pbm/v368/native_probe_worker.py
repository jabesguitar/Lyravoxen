"""conta-astra V365. Review-only consensus for near-identical waveforms."""
import json
import sys
from pathlib import Path
from fractions import Fraction
import numpy as np
from scipy.signal import resample_poly
from scipy.fft import rfft, irfft, next_fast_len
from phase_selective import review as phase_review
from scale_specialist import review as scale_review
from shared_backing_matcher import prepare
from private_pair_batch import lines
from v211_tonal_shadow_worker import pcm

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
                # High fidelity magnitude check for polarity boundaries. Exclude
                # all discovery samples and require variance in both signals.
                idx = np.arange(round(t*SR)-SR//2,round(t*SR)+SR//2)
                mask = (idx>=0)&(idx<len(x))&(idx+off>=0)&(idx+off<len(y))
                for lo,hi in excluded:
                    mask &= (idx<lo)|(idx>=hi)
                idx = idx[mask]
                if len(idx)<SR//2:
                    break
                u,v = np.abs(x[idx]),np.abs(y[idx+off])
                u -= u.mean()
                v -= v.mean()
                norm = np.linalg.norm(u)*np.linalg.norm(v)
                score = float(u@v/norm) if norm>1e-5 else 0.
                if score<.99:
                    break
                checks.append(score)
        else:
            start = a+off/SR
            out[key] = dict(line_id=key,status="review",start=start,end=b+off/SR,
                display_at=max(0,start-1),method="distributed_waveform_review",
                discovery=min(v[2] for v in support),margin=min(v[3] for v in support),
                heldout=min(checks),agreement_seconds=0.)
    diag["verified"] = len(out)
    return out,diag


def crosses_edit(x,y,s,e,offsets):
    """Two strong displacement modes must not both occur inside a phrase."""
    from collections import Counter
    modes = [i for i,n in Counter(offsets).most_common(2) if n>=3]
    if len(modes)<2 or abs(modes[0]-modes[1])<SR//4:
        return False
    width = SR//40
    support = [0,0]
    for j in range(round(s*SR),round(e*SR)-width+1,width):
        q = x[j:j+width]
        scores = []
        for offset in modes:
            i = j+offset
            if i<0 or i+width>len(y):
                scores.append(0.)
                continue
            v = y[i:i+width]
            den = np.linalg.norm(q)*np.linalg.norm(v)
            scores.append(abs(float(q@v/den)) if den>1e-6 else 0.)
        if max(scores)>.94 and abs(scores[0]-scores[1])>.12:
            support[int(scores[1]>scores[0])] += 1
        if min(support)>=2:
            return True
    return False


def review(root,p):
    ref,tgt = p["reference"],p["target"]
    ratio = tgt["duration_seconds"]/ref["duration_seconds"]
    scaled = abs(ratio-1)>=.025
    r = (scale_review if scaled else phase_review)(root,p)
    if r["automatic_projection"] or r["target_truth_used"] or not r["requires_review"]:
        raise ValueError("unsafe receipt")
    diag = r["v365"] = dict(route="scale" if scaled else "phase",attempts=[],veto=[],applied=False)
    x,y = pcm(root,ref),pcm(root,tgt)
    _,spans = lines(root,ref,len(x)/22050)
    ratio = len(y)/len(x)
    proposals = {}
    if len(x)>=22050*20 and .82<=ratio<=1.22:
        choices = [Fraction(1)] if not scaled else sorted({
            Fraction(n,d) for d in range(2,33) for n in range(1,40)
            if abs(n/d-ratio)<=.008 and .82<=n/d<=1.22
        },key=lambda q:(abs(float(q)-ratio),q.denominator))[:5]
        target = prepare(y,22050)
        winners = []
        for q in choices:
            signal = x if q==1 else resample_poly(x,q.numerator,q.denominator)
            prepared = prepare(signal,22050)
            rows,detail = consensus(prepared,target,spans,q)
            diag["attempts"].append(detail)
            if rows:
                winners.append(rows)
        if len(winners)==1:
            proposals = winners[0]
    original = r["rows"]
    # Only bare machine conflicts from blind_phrase_draft can be reconsidered.
    # Complete independent map required, no user annotations or extra metadata.
    complete = len(proposals)==len(spans)==len(original) and set(proposals)==set(spans)
    conflicts = [v["line_id"] for v in original if complete and v["status"]=="conflict"
                 and set(v)=={"line_id","status"}]
    merged = [proposals.get(v["line_id"],v) if v["status"] in ("review","unresolved")
              or v["line_id"] in conflicts else v for v in original]
    active = [v for v in merged if v["status"]=="review"]
    if proposals and all(0<=v["start"]<v["end"]<=len(y)/22050 for v in active) and all(
        a["start"]<b["start"] and a["end"]<=b["end"] for a,b in zip(active,active[1:])):
        r["rows"] = merged
        diag["applied"] = True
        diag["resolved_machine_conflicts"] = conflicts
    # An interval joining two different offsets across an edit is unsafe.
    if not proposals and abs(len(y)-len(x))>22050*.5 and not r.get("v363",{}).get("ratio"):
        for i,v in enumerate(r["rows"]):
            if v["status"]!="review":
                continue
            s,e = spans[v["line_id"]]
            jump = not scaled and diag["attempts"] and crosses_edit(
                prepared,target,s,e,diag["attempts"][0]["offsets"])
            if jump or abs((v["end"]-v["start"])-(e-s))>.25:
                diag["veto"].append(v["line_id"])
                r["rows"][i] = dict(line_id=v["line_id"],status="unresolved",reason="offset_discontinuity")
    r["proposed"] = sum(v["status"]=="review" for v in r["rows"])
    return r


if __name__=="__main__":
    f = Path(sys.argv[1]).resolve(strict=True)
    if f.stat().st_size>2_000_000:
        raise ValueError("manifest limit")
    d = json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:
        raise ValueError("single authorized pair")
    result = review(f.parent,d["pairs"][0])
    Path(sys.argv[2]).write_text(json.dumps([result],allow_nan=False),encoding="utf-8")
    # Only this test entry point writes a minimal independent diagnostic.
    summary = dict(pair=d["pairs"][0]["pair_id"],count=len(result["rows"]),
                   proposed=result["proposed"],review=sum(v["status"]=="review" for v in result["rows"]),
                   safe=result["requires_review"] and not result["automatic_projection"] and not result["target_truth_used"])
    Path(__file__).with_name("diagnostic.json").write_text(json.dumps(summary,allow_nan=False),encoding="utf-8")
