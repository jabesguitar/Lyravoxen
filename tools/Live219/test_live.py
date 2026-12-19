import tempfile,subprocess
from live import *
from v216_causal_audio_cache import cache
rng=np.random.default_rng(497)
video='TestTone001'
notes=rng.integers(0,24,(96,3))
def tone(sr,n,shift=0):
    f=220*2**((np.array(n)+shift)/12)
    return (.12*np.sin(2*np.pi*np.arange(sr//4)[:,None]*f/sr).sum(axis=1)).astype('<f4')
def packet(i,x,**kwargs):
    d=dict(session='A',video=video,epoch=1,device='id',seq=i,sr=len(x)*4,age=.1,state=1,
           pos=i*.25,pcm=base64.b64encode(x).decode())
    d.update(kwargs)
    return d
with tempfile.TemporaryDirectory() as folder:
    root=Path(folder)
    sample=packet(0,tone(48000,notes[0]))
    assert Stream(video,root).accept(sample.copy())['reason']=='no_reference'
    # Generate reference continuously at 44.1 kHz, then convert once.
    raw=np.concatenate([tone(44100,n) for n in notes])
    sha=hashlib.sha256(raw.tobytes()).hexdigest()
    blob=cache(resample_poly(raw,1,2),'test',sha)
    (root/(video+'.cache')).write_bytes(blob)
    (root/(video+'.json')).write_text(json.dumps(dict(video=video,sha256=hashlib.sha256(blob).hexdigest(),recording='test',source_sha256=sha)))
    for sr in [44100,48000,96000]:
        a=Stream(video,root)
        result=[a.accept(packet(i,tone(sr,n,2))) for i,n in enumerate(notes)]
        good=[r for r in result if r['reason']=='candidate']
        assert len(good)>=75 and all(r['rotation']==2 and abs(r['pos']-r['referenceSeconds'])<.26 for r in good)
        assert not any(r['projectionAuthority'] for r in result)
        print(sr,len(good),'of 81 p95_ms',round(np.percentile([r['dspMs'] for r in result[15:]],95),3))
        for kw in [dict(state=2),dict(state=3),dict(video='WrongId0000'),dict(age=.6),dict(session='')]:
            assert a.accept(dict(sample,**kw))['reason']=='rejected'
        for kw in [dict(session='B'),dict(epoch=2),dict(seq=10),dict(pos=77)]:
            assert a.accept(dict(sample,**kw))['reason']=='warming'
        assert a.accept(packet(1,np.zeros(sr//4,'<f4')))['reason']=='insufficient_evidence'
        assert not any(a.accept(packet(i,tone(sr,rng.integers(0,24,3))))['reason']=='candidate' for i in range(60))
    pipe=subprocess.run([sys.executable,'live.py',video,folder],input=json.dumps(sample)+'\n',capture_output=True,text=True,check=True)
    assert [json.loads(l)['reason'] for l in pipe.stdout.splitlines()]==['ready','warming']
    (root/(video+'.cache')).write_bytes(blob+b' ')
    try: Stream(video,root)
    except ValueError: pass
    else:raise AssertionError('tampered cache')
    print('negative controls and stdin OK')
