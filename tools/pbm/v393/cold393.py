"""Virtual real-time cold-start experiment. Never connect to an external audio endpoint."""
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
    active=open_at(45)
    reserve=open_at(47) if mode=='warm' else None
    online=open_at(49)
    with open('cold.pcm','wb') as f:
        rec=sp.Popen(['parec','--raw','--format=s16le','--rate=48000','--channels=1',
                      '--latency-msec=30','--device=lyra393.monitor'],stdout=f)
        time.sleep(.35)
        player=sp.Popen(['pacat','--playback','--raw','--format=s16le','--rate=48000',
                         '--channels=1','--latency-msec=60','--device=lyra393'],
                         stdin=sp.PIPE,pipesize=4096,bufsize=0)
        try:
            for n in range(1100):
                if n==200:
                    start=time.perf_counter()
                    if mode=='timeout':threading.Event().wait(.300)
                    active=reserve or open_at(47)
                if n==400:active=online
                if n==600:
                    for _ in range(12):assert player.stdin.write(bytes(960))==960
                b=active.stdout.read(960)
                if n==200:print('SWITCH393',mode,'firstBlockMs',round((time.perf_counter()-start)*1000,2),flush=True)
                assert len(b)==960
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
    delta=evaluate(source,y)
    print('CAPTURE393',mode,delta.tolist(),flush=True)
    return delta
if __name__=='__main__':
    track=fetch(0,1)
    source=decode(track)
    for mode in ['warm','cold','timeout']:run(track,source,mode)
