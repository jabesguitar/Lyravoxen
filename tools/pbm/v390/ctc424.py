"""Selective PT CTC. Same decoded recording, review only, no download or external process."""
import hashlib,json,os,wave,zipfile
from pathlib import Path
import numpy as np
from ctc390 import align
from pt_emissions import WEIGHTS

def evidence(wav,cache,lines,duration):
    if not 4<=len(lines)<=300 or len(set(lines))<3:raise ValueError('structure')
    with wave.open(str(wav)) as f:
        if (f.getnchannels(),f.getframerate(),f.getsampwidth())!=(1,16000,2) or abs(f.getnframes()/16000-duration)>.5:
            raise ValueError('clock')
    if cache.stat().st_size>16000000:raise ValueError('cache size')
    with zipfile.ZipFile(cache) as z:
        if len(z.infolist())>8 or sum(x.file_size for x in z.infolist())>24000000:raise ValueError('cache bounds')
    with np.load(cache,allow_pickle=False) as d:
        if str(d['model'])!=WEIGHTS or str(d['wav'])!=hashlib.sha256(wav.read_bytes()).hexdigest():
            raise ValueError('wrong signal')
        p=d['logp']; v=json.loads(str(d['vocab'])); blank=int(d['blank'])
        if p.ndim!=2 or not 25<=p.shape[1]<=128 or abs(len(p)*.02-duration)>.55 or p.max()>.001:
            raise ValueError('shape')
        if not np.allclose(np.exp(p).sum(axis=1),1,atol=.002):raise ValueError('posterior')
        if not 0<=blank<p.shape[1] or not all(type(x)==int and 0<=x<p.shape[1] for x in v.values()):
            raise ValueError('vocabulary')
        primary=align(p,blank,v,lines)
        control=align(p,blank,v,lines[::-1])
        mean=lambda rows:float(np.mean([r['support'] for r in rows]))
        if mean(primary)<mean(control)+.04:raise ValueError('weak identity contrast')
        other=align(p,blank,v,lines,bounded=False)
    result=[]
    for i,(a,b) in enumerate(zip(primary,other)):
        if abs(a['start']-b['start'])>.30 or a['support']<.25 or a['first']<.10:continue
        if not 0<=a['start']<a['end']<=duration or not .35<=a['end']-a['start']<=18:continue
        result.append(dict(index=i,start=a['start'],end=a['end'],text=lines[i]))
    if len(set(r['text'] for r in result))<2:raise ValueError('insufficient CTC coverage')
    return result

def local(wav,lines,duration,*,required=False):
    def unavailable(reason):
        if required:raise ValueError('ctc_'+reason)
        return None
    if not 4<=len(lines)<=300 or len(set(lines))<3:return unavailable('structure')
    root=Path(os.environ['LOCALAPPDATA'])/'Lyravoxen'/'Models'/'CTC-PT'
    if not root.is_dir():return unavailable('not_provisioned')
    key=hashlib.sha256(wav.read_bytes()).hexdigest()
    cache=root/(key+'.npz')
    if cache.exists():
        try:return evidence(wav,cache,lines,duration)
        except (KeyError,OSError,ValueError,zipfile.BadZipFile) as e:
            raise ValueError('ctc_rejected: '+str(e)[:70]) from e
    import importlib.util,contextlib,io,subprocess,tempfile
    if not (root/'pytorch_model.bin').is_file():return unavailable('model_missing')
    embedded=all(importlib.util.find_spec(n) for n in ('torch','transformers'))
    runner=root/'runtime434'/'Scripts'/'python.exe'
    if not embedded and not (runner.is_file() and (root/'enabled434').is_file()):
        return unavailable('runtime_missing')
    for name,expected in [('config.json','ea1d581f043b854671b11d6b7db606e1ec5aafbfdd6b964c3f2f5975e335761c'),
                          ('vocab.json','66b0813833e1536fb028f675e10ceda8254e6ee400d8cfd48359f39982190696')]:
        path=root/name
        if not path.is_file() or path.stat().st_size>100000 or hashlib.sha256(path.read_bytes()).hexdigest()!=expected:
            return unavailable('config_mismatch')
    from pt_emissions import emissions
    with tempfile.TemporaryDirectory(dir=root) as tmp:
        path=Path(tmp)/'new.npz'
        try:
            if embedded:
                with contextlib.redirect_stdout(io.StringIO()):emissions(wav,root,path)
            else:
                env=dict(os.environ,HF_HUB_OFFLINE='1',TRANSFORMERS_OFFLINE='1')
                result=subprocess.run([str(runner),'-I','-B',str(Path(__file__).with_name('pt_emissions.py')),
                    str(wav),str(root),str(path)],env=env,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,timeout=100)
                if result.returncode:return unavailable('inference_failed_'+str(result.returncode))
            rows=evidence(wav,path,lines,duration)
            # Bound persistent work. Never evict a user's existing evidence.
            if sum(1 for f in root.glob('*.npz'))<12 and not cache.exists():
                os.replace(path,cache)
            return rows
        except (ValueError,OSError,RuntimeError,ImportError,subprocess.TimeoutExpired) as e:
            raise ValueError('ctc_unavailable: '+str(e)[:65]) from e
