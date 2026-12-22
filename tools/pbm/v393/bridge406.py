"""Independent concurrent decoders. Do not feed the standby the future loss time."""
import subprocess as sp,time,threading
import numpy as np
from monitor393 import SR,decode,fetch,evaluate

def switch(track,ready):
    # Decoder output is streamed. Measure the cost until 10 ms of PCM becomes available.
    return sp.Popen(['ffmpeg','-loglevel','error','-i',str(track),'-ss',str(ready),'-t','12',
                     '-ac','1','-ar',str(SR),'-f','s16le','-'],stdout=sp.PIPE,pipesize=4096)

def run(track,source,mode):
    readers=[]
    def open_at(t):
        p=switch(track,t)
        readers.append(p)
        return p
    online=open_at(45)
    reserve=open_at(45)
    if mode=='replace':
        stale=reserve
        stale.kill();stale.wait(timeout=3)
        reserve=open_at(45)
    if mode=='failed':
        reserve.kill();reserve.wait(timeout=3)
    def block(p):
        data=p.stdout.read(960)
        if len(data)!=960:raise RuntimeError('incomplete decoder block')
        return data
    # Only the primary is connected to the writer. A standby is advanced by consumption.
    loss,back={'replace':(199,396),'ready':(205,403),'failed':(196,402)}[mode]
    path=[];rescued=False;first=0
    prior=0
    with open('cold.pcm','wb') as f:
        rec=sp.Popen(['parec','--raw','--format=s16le','--rate=48000','--channels=1',
                      '--latency-msec=30','--device=lyra393.monitor'],stdout=f)
        time.sleep(.35)
        player=sp.Popen(['pacat','--playback','--raw','--format=s16le','--rate=48000',
                         '--channels=1','--latency-msec=60','--device=lyra393'],
                         stdin=sp.PIPE,pipesize=4096,bufsize=0)
        try:
            written=[]
            for n in range(1100):
                if n==loss:
                    t=time.perf_counter()
                    online.kill();online.wait(timeout=2)
                    online=None
                    if reserve.poll() is not None:
                        reserve=open_at(45+n/100)
                        rescued=True
                if n==back-100:
                    online=open_at(45+(n+40)/100)
                x=block(online) if online is not None and (n<loss or n>=back-60) else None
                y=block(reserve) if reserve.poll() is None else None
                if n==loss:first=(time.perf_counter()-t)*1000
                if n>=back-60 and n<=back:
                    if x is not None and y is not None and np.max(np.abs(np.frombuffer(x,dtype="<i2").astype(float)-np.frombuffer(y,dtype="<i2")))<3:prior+=1
                    else:prior=0
                local=n>=loss and (n<back or prior<10)
                b=y if local else x
                assert b is not None
                path.append(local)
                if n==600:
                    for _ in range(12):assert player.stdin.write(bytes(960))==960
                written.append(b)
                wave=np.frombuffer(b,dtype='<i2')
                gain=0 if 800<=n<900 else .37
                assert player.stdin.write(np.rint(wave*gain).astype('<i2').tobytes())==960
            player.stdin.close()
            assert player.wait(timeout=12)==0
            time.sleep(.35)
        finally:
            if player.poll() is None:player.kill()
            rec.terminate();rec.wait(timeout=5)
            for p in readers:
                if p.poll() is None:p.kill()
                p.wait(timeout=5)
    y=np.fromfile('cold.pcm',dtype='<i2').astype(float)
    raw=np.frombuffer(b''.join(written),dtype='<i2')
    deviation=np.abs(raw.astype(float)-source[:len(raw)])
    print('WRITER406',mode,'expectedBlocks',back-loss,'observed',sum(path),'maximumDelta',deviation.max(),'first',first,flush=True)
    assert deviation.max()<3
    delta=evaluate(source,y)
    assert sum(path)==back-loss and rescued==(mode=='failed')
    print('BRIDGE406',mode,loss,back,'fallback',rescued,'firstMs',round(first,3),'deltaMs',delta.tolist(),flush=True)
    return delta
if __name__=='__main__':
    track=fetch(0,1)
    source=decode(track)
    for mode in ['ready','replace','failed']:run(track,source,mode)
