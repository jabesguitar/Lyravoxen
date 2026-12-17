"""Public-domain score excerpt transcribed from the visible Cyber Hymnal PDF.
No download of denied MIDI; approximate local transcription, not independent recording.
First system, pickup through the first accented quarter note. No lyrics.
"""
import numpy as np
from score_arrangement_matcher import RATE
SOURCE="https://hymnary.org/media/fetch/111342"
# (soprano, alto, tenor, bass, length in quarter-note beats)
EVENTS=[
(63,60,56,44,.5),(63,60,56,44,.5),
(68,60,51,44,.5),(68,60,51,44,.5),(68,60,51,44,.5),
(70,61,51,44,.5),(72,63,56,44,.5),(68,60,56,44,.5),
(68,60,56,44,.5),(63,60,56,44,.5),
(65,61,56,49,.5),(68,61,53,49,.5),(68,61,53,49,.5),
(65,61,56,49,.5),(63,60,56,44,1.)]
def notes():
    out=[];t=0.
    for p,a,v,b,d in EVENTS:
        z=t+d*60/112
        for n in (p,a,v,b):out.append((t,z,n))
        t=z
    return out,t
def render(shift=0,scale=1.,offset=1.,style=0,repeat=False):
    ns,d=notes();end=offset+d*scale
    offsets=[offset,end+2] if repeat else [offset]
    x=np.zeros(int((offsets[-1]+d*scale+1)*RATE))
    for delay in offsets:
        for a,b,n in ns:
            lo=int((a*scale+delay)*RATE);hi=int((b*scale+delay)*RATE)
            t=np.arange(hi-lo)/RATE;f=440*2**((n+shift-69)/12);phase=2*np.pi*f*t
            env=np.minimum(1,t/.015)*np.minimum(1,(len(t)-np.arange(len(t)))/RATE/.025)
            wave=np.sin(phase) if style==0 else .96*np.sin(phase)+.04*np.sin(2*phase)
            x[lo:hi]+=env*wave
    return x/max(1,np.max(np.abs(x)))
