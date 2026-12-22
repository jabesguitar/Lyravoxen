"""Two independent FFmpeg decoders, one virtual sink. Never access a microphone or host outputs."""
from pathlib import Path
import subprocess as sp
import numpy as np
from scipy.signal import correlate
from independent import fetch
import time,os

SR=48000
def decode(track):
    raw=sp.check_output(['ffmpeg','-loglevel','error','-i',str(track),'-ss','45','-t','15',
                         '-ac','1','-ar',str(SR),'-f','s16le','-'])
    return np.frombuffer(raw,dtype='<i2')

def locate(signal,pattern):
    pattern=pattern.astype(float)
    corr=correlate(signal,pattern,mode='valid',method='fft')
    idx=int(np.argmax(corr))
    block=signal[idx:idx+len(pattern)]
    mag=np.linalg.norm(pattern)*np.linalg.norm(block)
    similarity=corr[idx]/mag if mag>1e-7 else 0
    if similarity<.94:raise ValueError(('unreliable monitor',idx,similarity))
    return idx,float(np.dot(block,pattern)/np.dot(pattern,pattern)),float(similarity)

def evaluate(x,y):
    # Cross-correlate disjoint windows adjacent to each switch and check amplitude.
    windows=[(a,b) for a,b in [(0.6,1.9),(2.1,3.9),(4.1,5.9),(6.1,7.9),(9.1,10.8)]]
    points=[]
    for a,b in windows:
        i=round(a*SR);j=round(b*SR)
        k,gain,score=locate(y,x[i:j])
        points.append(k-i)
        if abs(gain-.37)>.015:raise ValueError(('volume',gain))
        print('MONITOR393',a,'offset',k-i,'gain',round(gain,5),'corr',round(score,5))
    delta=np.diff(points)/SR*1000
    print('GAP393 ms',delta.tolist(),'loss/return/positiveControl/afterMute',flush=True)
    assert abs(delta[2]-120)<15
    quiet=y[points[-1]+round(8.2*SR):points[-1]+round(8.8*SR)]
    print('MUTE393',len(quiet),int(np.max(np.abs(quiet))))
    assert len(quiet)>SR*.55 and np.max(np.abs(quiet))<=2
    return delta

def cycle(x,b):
    if not np.array_equal(x,b):raise ValueError('alternate decoder mismatch')
    rec=sp.Popen(['parec','--raw','--format=s16le','--rate=48000','--channels=1',
                  '--latency-msec=30','--device=lyra393.monitor'],stdout=open('capture.pcm','wb'))
    try:
        time.sleep(.4)
        play=sp.Popen(['pacat','--playback','--raw','--format=s16le','--rate=48000',
                       '--channels=1','--latency-msec=60','--device=lyra393'],stdin=sp.PIPE)
        try:
            for block in range(1100):
                if block==600:play.stdin.write(bytes(5760*2))
                source=b if 200<=block<400 else x
                data=source[block*480:(block+1)*480]
                gain=0 if 800<=block<900 else .37
                play.stdin.write(np.rint(data*gain).astype('<i2').tobytes())
            play.stdin.close()
            assert play.wait(timeout=20)==0
            time.sleep(.35)
        finally:
            if play.poll() is None:play.kill()
    finally:
        rec.terminate();rec.wait(timeout=5)
    return evaluate(x,np.fromfile('capture.pcm',dtype='<i2').astype(float))

if __name__=='__main__':
    track=fetch(0,1)
    cycle(decode(track),decode(track))
