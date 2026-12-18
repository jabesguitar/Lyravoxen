"""Seeded mixtures for preprocessing only. Not a test of lyrics or live projection."""
import numpy as np
from scipy.signal import butter,sosfilt
from v102_vozguia import align,subtract,mask


def score(estimate, target):
    projection=target * (target@estimate)/(target@target)
    return float(10*np.log10((projection@projection)/np.sum((estimate-projection)**2)))


def test_pairs():
    rate=16000
    samples=np.arange(38*rate)
    results=[]
    for i in range(24):
        rng=np.random.default_rng(1900+i)
        music=sosfilt(butter(3,2500,fs=rate,output="sos"),rng.normal(0,.14,len(samples))).astype("f")
        lead=sosfilt(butter(3,[180,1250],fs=rate,btype="bandpass",output="sos"),
                     rng.normal(0,.14,len(samples))).astype("f")
        lead[:6*rate]=0
        d=rng.uniform(-.03,.03)
        slope=rng.uniform(-.00015,.00015)
        paired=np.interp((samples-rate*d)/(1+slope),samples,music,left=0,right=0).astype("f")
        # Positions supplied by the synthetic clock, quantized to the lab matcher rate.
        anchors=[dict(referenceStart=t,playbackStart=t+round((d+(t+3)*slope)*4410)/4410)
                 for t in range(0,36,6)]
        mix=music+lead
        aligned,_=align(mix,paired,anchors,rate)
        residual,_=subtract(mix,aligned,rate)
        tail=slice(6*rate,-rate)
        results.append([score(v[tail],lead[tail]) for v in
                        (mix,mix-paired,mix-aligned,mask(mix,aligned),residual)])
    rows=np.array(results)
    print("Median SI-SDR (dB): raw, naive, aligned, masked, fitted",np.round(np.median(rows,axis=0),3))
    print("improved vs raw",np.sum(rows>rows[:,0,None],axis=0))
    assert np.isfinite(rows).all()
    for bad in [anchors[:4],anchors[::-1],anchors[:-1]+[dict(referenceStart=30,playbackStart=31)]]:
        try:
            align(mix,paired,bad,rate)
        except ValueError:
            continue
        raise AssertionError("invalid anchors accepted")


if __name__=="__main__":
    test_pairs()
