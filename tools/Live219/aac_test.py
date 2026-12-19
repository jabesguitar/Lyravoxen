"""Lossy encode and decode control. This does not use YouTube."""
from field import *
from live import Stream
with tempfile.TemporaryDirectory() as folder:
    os.chdir(folder)
    subprocess.run([sys.executable,str(here/'field.py'),'clip'],check=True)
    audio=subprocess.check_output(['ffmpeg','-v','error','-i','LV219.mp4','-f','f32le','-ac','1','-ar','48000','pipe:1'])
    x=np.frombuffer(audio,'<f4')
    import field
    field.here=Path(folder)
    video='TestTone001'
    bind(video,None)
    def measure(offset):
        a=Stream(video,Path(folder)/'refs')
        data=[]
        for i in range((len(x)-offset)//12000):
            j=i*12000+offset
            d=dict(session='AAC',video=video,epoch=1,device='sim',seq=i,sr=48000,age=.05,state=1,
                pos=j/48000,pcm=base64.b64encode(x[j:j+12000]).decode())
            r=a.accept(d)
            if i>=15:data.append(r)
        good=[r for r in data if r['reason']=='candidate']
        errors=[abs(r['referenceSeconds']-r['pos']) for r in good]
        print('offset_ms',offset/48,'candidates',len(good),'of',len(data),'p95_s',np.percentile(errors,95) if errors else None)
        return len(good)
    assert measure(0)>=120
    for offset in (2400,6000,9600):assert measure(offset)>=120
