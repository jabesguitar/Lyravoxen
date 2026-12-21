"""Experimental shared-accompaniment anchor finder for authorized local recordings.
Not a cover/tempo matcher. No lyrics generated, no network or automatic projection.
Training and verification use disjoint audio windows; only a unique match is returned.
"""
import numpy as np
from scipy import signal
from scipy.fft import rfft, irfft, next_fast_len

def prepare(x, rate):
    if rate != 22050: raise ValueError("expected 22050 Hz PCM")
    if len(x) > rate*600: raise ValueError("bounded 10 minute recording")
    x = signal.resample_poly(np.asarray(x,dtype=np.float64),1,5)
    # Remove slowly varying DC and emphasize shared acoustic detail.
    return signal.sosfilt(signal.butter(2,100,fs=4410,btype="highpass",output="sos"),x)

class SharedBackingMatcher:
    rate=4410
    def __init__(self, target):
        self.target=np.asarray(target,dtype=np.float64)
        self.n=3*self.rate
        if not self.n<=len(target)<=600*self.rate or not np.isfinite(self.target).all():
            raise ValueError("invalid target")
        self.size=next_fast_len(len(target)+self.n-1)
        self.spectrum=rfft(self.target,self.size)
        p=np.r_[0.,np.cumsum(self.target**2)]
        self.norm=np.sqrt(np.maximum(0,p[self.n:]-p[:-self.n]))
    def scores(self, query):
        q=np.asarray(query,dtype=np.float64)
        if len(q)!=self.n or not np.isfinite(q).all() or np.linalg.norm(q)<1e-8:
            return None
        raw=irfft(self.spectrum*rfft(q[::-1],self.size),self.size)[self.n-1:len(self.target)]
        den=self.norm*np.linalg.norm(q)
        return np.divide(raw,den,out=np.zeros_like(raw),where=den>1e-8)
    def match(self, reference, start_seconds):
        # Prefer positive polarity only when the location is unique across both signs.
        hit=self._positive_match(reference,start_seconds)
        if hit is not None:return hit
        # Rescue only a unique negative correlation, ranked against BOTH signs
        # at other locations, with the same negative sign in held-out audio.
        a=round(start_seconds*self.rate);n=self.n
        q=reference[a:a+n];held=reference[a+n:a+2*n]
        if a<0 or len(q)!=n or len(held)!=n:return None
        score=self.scores(q)
        if score is None:return None
        i=int(np.argmin(score));best=float(-score[i])
        if i+2*n>len(self.target):return None
        exclusion=self.rate//2
        rival=max(float(np.max(np.abs(score[:max(0,i-exclusion)]),initial=0)),
                  float(np.max(np.abs(score[i+exclusion:]),initial=0)))
        segment=self.target[i+n:i+2*n]
        norm=np.linalg.norm(held)*np.linalg.norm(segment)
        verify=float(-np.dot(held,segment)/norm) if norm>1e-8 else 0.
        if best<.32 or best-rival<.08 or verify<.32:return None
        support=0
        for offset in range(0,n,self.rate):
            x=held[offset:offset+self.rate];y=segment[offset:offset+self.rate]
            den=np.linalg.norm(x)*np.linalg.norm(y)
            if den>1e-8 and -np.dot(x,y)>=.32*den:support+=1
        if support<2:return None
        return {"referenceStart":a/self.rate,"referenceEnd":(a+2*n)/self.rate,
                "playbackStart":i/self.rate,"playbackEnd":(i+2*n)/self.rate,
                "discovery":best,"margin":best-rival,"heldout":verify,"polarity":-1}
    def _positive_match(self, reference, start_seconds):
        a=round(start_seconds*self.rate); n=self.n
        # A 3 second discovery window and a distinct 3 second verification window.
        q=reference[a:a+n]; held=reference[a+n:a+2*n]
        if len(q)!=n or len(held)!=n:return None
        score=self.scores(q)
        if score is None:return None
        index=int(np.argmax(score)); best=float(score[index])
        if index+2*n>len(self.target):return None
        exclusion=self.rate//2
        # A polarity inversion is a valid acoustic hypothesis, so an equally
        # strong inverted occurrence elsewhere is an ambiguous location too.
        rival=max(float(np.max(np.abs(score[:max(0,index-exclusion)]),initial=0)),
                  float(np.max(np.abs(score[index+exclusion:]),initial=0)))
        segment=self.target[index+n:index+2*n]
        norm=np.linalg.norm(held)*np.linalg.norm(segment)
        verify=float(np.dot(held,segment)/norm) if norm>1e-8 else 0.
        # Frozen gates, never derived from expected offset.
        if best<.32 or best-rival<.08 or verify<.32:return None
        return {"referenceStart":a/self.rate,"referenceEnd":(a+2*n)/self.rate,
                "playbackStart":index/self.rate,"playbackEnd":(index+2*n)/self.rate,
                "discovery":best,"margin":best-rival,"heldout":verify}
