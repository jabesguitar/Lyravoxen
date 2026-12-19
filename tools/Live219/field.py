"""Generate an original calibration clip, bind a cache, run or summarize."""
import argparse,subprocess,tempfile
from live import *
from v216_causal_audio_cache import cache
here=Path(__file__).resolve().parent

def signal():
    rng=np.random.default_rng(219)
    t=np.arange(12000)/48000
    envelope=np.minimum(1,np.minimum(t,.25-t)*100)
    for i in range(144):
        f=220*2**(rng.integers(-5,26,3)/12)
        yield (.115*envelope*np.sin(2*np.pi*t[:,None]*f).sum(axis=1)).astype('<f4')

def bind(video,x):
    if not re.fullmatch('[A-Za-z0-9_-]{11}',video):raise ValueError('ID')
    folder=here/'refs'
    folder.mkdir(exist_ok=True)
    if (folder/(video+'.json')).exists():raise FileExistsError('existing reference')
    if x:
        blob=Path(x).read_bytes()
    else:
        raw=np.concatenate(list(signal()))
        blob=cache(resample_poly(raw,147,320),'LV219-test',hashlib.sha256(raw.tobytes()).hexdigest())
    m=json.loads(blob)
    digest=hashlib.sha256(blob).hexdigest()
    open_cache(blob,digest,m['recording'],m['source_sha256'])
    (folder/(video+'.cache')).write_bytes(blob)
    (folder/(video+'.json')).write_text(json.dumps(dict(video=video,sha256=digest,
        recording=m['recording'],source_sha256=m['source_sha256'])),encoding='utf8')
    print('Bound',video,digest)

def devices(mode):
    import winreg as w
    flow,prefix=('Render','0') if mode=='render' else ('Capture','1')
    base=r'SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio'
    result=[]
    with w.OpenKey(w.HKEY_LOCAL_MACHINE,base+'\\'+flow) as root:
        for i in range(w.QueryInfoKey(root)[0]):
            k=w.EnumKey(root,i)
            with w.OpenKey(root,k) as item:
                if w.QueryValueEx(item,'DeviceState')[0]&1:
                    with w.OpenKey(item,'Properties') as p:
                        try:name=w.QueryValueEx(p,'{a45c254e-df1c-4efd-8020-67d146a850e0},14')[0]
                        except OSError:name=k
                    result.append(('{0.0.'+prefix+'.00000000}.'+k,name))
    return result

def report(path):
    from collections import Counter
    rows=[json.loads(l) for l in Path(path).read_text(encoding='utf-8-sig').splitlines() if l.strip()]
    print(Counter(r.get('result',r)['reason'] for r in rows))
    frames=[r for r in rows if 'sent' in r.get('result',{})]
    if not frames:raise SystemExit('NO PCM EVIDENCE')
    print('sessions/video/epoch',set((r['result']['session'],r['result']['video'],r['result']['epoch']) for r in frames))
    for k in ['sent','first']:
        print(k,'to receipt ms p50/p95',np.percentile([(r['received']-r['result'][k])*1000 for r in frames],[50,95]))
    print('dBFS p50',np.median([r['result']['rmsDb'] for r in frames]))
    valid=[r['result'] for r in frames if r['result']['reason']=='candidate']
    if valid:print('ONLY for identical calibration master: abs offset s p50/p95',np.percentile([abs(d['referenceSeconds']-d['pos']) for d in valid],[50,95]))
    print('candidate count / all packets',len(valid),len(frames))

if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('action',choices=['clip','bind','run','report'])
    p.add_argument('value',nargs='?')
    p.add_argument('--cache')
    p.add_argument('--mode',choices=['line','render'],default='line')
    args=p.parse_args()
    if args.action=='clip':
        subprocess.run(['ffmpeg','-v','error','-n','-f','f32le','-ar','48000','-ac','1','-i','pipe:0',
            '-f','lavfi','-i','testsrc2=size=640x360:rate=25:duration=36','-shortest',
            '-c:v','libx264','-preset','veryfast','-c:a','aac','-b:a','192k','LV219.mp4'],
            input=np.concatenate(list(signal())).tobytes(),check=True)
    if args.action=='bind':bind(args.value,args.cache)
    if args.action=='report':report(args.value)
    if args.action=='run':
        read_ref(here/'refs',args.value)
        opts=devices(args.mode)
        for i,(k,name) in enumerate(opts):print(i,name,k)
        index=int(input('Numero da fonte dedicada: '))
        if not 0<=index<len(opts):raise ValueError('device')
        print('Somente fonte autorizada e isolada. O dispositivo fica aberto enquanto o app estiver em uso.')
        if input('Permissao para esta analise confirmada? Digite SIM: ')!='SIM':sys.exit(1)
        env=dict(os.environ,LV_DEVICE=opts[index][0],LV_VIDEO=args.value,LV_INPUT=args.mode,
                 LV_DIR=str(here),LV_PYTHON=sys.executable,LV_PERMIT='AUTHORIZED_SOURCE')
        app=here.parent/'Lyravoxen.exe'
        proc=subprocess.Popen([str(app)],env=env,cwd=app.parent)
        log=Path(tempfile.gettempdir())/('LV219-'+str(proc.pid)+'.jsonl')
        print(log,flush=True)
        proc.wait()
        if log.exists():report(log)
        else:raise SystemExit('app produced no log')
