"""FastSync VozGuia. Offline experiments with a verified matching backing."""
import numpy as np
from scipy.signal import stft, istft


def align(reference, backing, anchors, rate):
    if len(anchors) < 6:
        raise ValueError("not enough anchors")
    x = np.array([h["referenceStart"]+3 for h in anchors])
    d = np.array([h["playbackStart"]-h["referenceStart"] for h in anchors])
    if not np.isfinite(x+d).all() or np.any(np.diff(x)<6) or np.ptp(d)>.025:
        raise ValueError("incoherent clock")
    slope, offset = np.polyfit(x,d,1)
    if np.max(abs(d-(slope*x+offset)))>.002 or abs(slope)>.001:
        raise ValueError("unstable drift")
    sample = np.arange(len(reference))
    aligned = np.interp(sample*(1+slope)+rate*offset, np.arange(len(backing)), backing,
                        left=0, right=0).astype(np.float32)
    return aligned, dict(driftPPM=float(slope*1e6), offset=float(offset))


def subtract(voice, aligned, rate):
    # Estimate a single gain on the intro, with a separate validation interval.
    n = rate*3
    if len(voice)<2*n or voice.shape != aligned.shape:
        raise ValueError("incomplete pair")
    a, b = voice[:n], aligned[:n]
    gain = float(a@b/max(float(b@b),1e-9))
    u, v = voice[n:2*n], aligned[n:2*n]
    check = float(u@v/max(float(np.linalg.norm(u)*np.linalg.norm(v)),1e-9))
    if not .05 < gain < 4 or check < .3:
        raise ValueError("insufficient intro agreement")
    residual = voice-gain*aligned
    return residual, dict(gain=gain,validation=check)


def mask(voice, aligned):
    # Local spectral attenuation, preserving phase of the original mix.
    params=dict(nperseg=2048,noverlap=1536)
    mix=stft(voice,**params)[2]
    music=stft(aligned,**params)[2]
    ratio=np.clip(1-(np.abs(music)/(np.abs(mix)+1e-7))**2,.025,1)
    return istft(mix*ratio,**params)[1][:len(voice)]
