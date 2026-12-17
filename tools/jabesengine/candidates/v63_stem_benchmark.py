"""V63 controlled stem comparison on actual public tutorial recordings.
NightOwl by A Classic Education, MedleyDB CC BY-NC-SA 4.0, research only.
No redistribution, no human lyric annotation, no promotion."""
import argparse,hashlib,json,pathlib,subprocess,time
import numpy as np
from scipy import signal
from scipy.io import wavfile
from v61_short_recovery import ShortBackingMatcher,prepare
from v62_percussion_recovery import percussion
RATE=22050
def fetch(root):
    root.mkdir(parents=True,exist_ok=True)
    out={}
    for stem in ("drums","bass","vocals","other"):
        p=root/(stem+".wav")
        url="https://download.pytorch.org/torchaudio/tutorial-assets/hdemucs_"+stem+"_segment.wav"
        subprocess.run(["curl","--fail","--location","--connect-timeout","10","--max-time","40","--max-filesize","5000000","--output",str(p),url],check=True)
        sr,x=wavfile.read(p)
        assert sr==44100 and x.ndim==2 and x.shape[1]==2 and 4*sr<=len(x)<=6*sr
        if np.issubdtype(x.dtype,np.integer):x=x.astype(np.float32)/max(abs(np.iinfo(x.dtype).min),np.iinfo(x.dtype).max)
        else:x=x.astype(np.float32)
        assert np.isfinite(x).all()
        out[stem]=x
        print("V63_INPUT",stem,hashlib.sha256(p.read_bytes()).hexdigest(),flush=True)
    assert len({len(x) for x in out.values()})==1
    return out
def mono(x):return signal.resample_poly(x.mean(axis=1),1,2)
def check(x,y,fn):
    # A 2s delay is independently constructed; reverse/silence are controls.
    src=prepare(fn(x),RATE)
    out=[]
    for name,z in (("delay",np.r_[np.zeros(2*RATE),y]),("reverse",y[::-1].copy()),("silence",np.zeros_like(y))):
        m=ShortBackingMatcher(prepare(fn(z),RATE))
        h=m.match(src,.5)
        err=abs(h["playbackStart"]-.5-2)*1000 if h and name=="delay" else None
        out.append(dict(lane=name,accepted=h is not None,errorMs=err))
    return out
def main():
    p=argparse.ArgumentParser();p.add_argument("root");p.add_argument("method",choices=["hpss","demucs"]);a=p.parse_args()
    stems=fetch(pathlib.Path(a.root))
    backing=stems["drums"]+stems["bass"]+stems["other"]
    voice=stems["vocals"];mix=backing+voice
    # Known ground truth on actual recorded stems, controlled gains.
    rows=[]
    if a.method=="hpss":
        for gain in (1.,2.,4.):
            x=mono(backing+gain*voice);y=mono(backing)
            for name,fn in (("raw",lambda x:x),("hpss",percussion)):
                t=time.perf_counter();checks=check(x,y,fn)
                rows.append(dict(gain=gain,method=name,checks=checks,seconds=time.perf_counter()-t))
    else:
        import torch,torchaudio
        torch.set_num_threads(2)
        torch.manual_seed(0)
        bundle=torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS
        # Official model bundle; Torch >=2.6 defaults to weights_only loading.
        t=time.perf_counter();model=bundle.get_model().eval()
        model_seconds=time.perf_counter()-t
        assert list(model.sources)==["drums","bass","other","vocals"]
        for gain in (1.,2.,4.):
            inp=torch.from_numpy((backing+gain*voice).T.copy())[None]
            t=time.perf_counter()
            with torch.inference_mode():out=model(inp)[0].detach().cpu().numpy()
            estimate=out[:3].sum(axis=0).T
            assert estimate.shape==backing.shape and np.isfinite(estimate).all()
            def sdr(a,b):
                return float(10*np.log10((np.sum(b*b)+1e-12)/(np.sum((a-b)**2)+1e-12)))
            raw=sdr(backing+gain*voice,backing);sep=sdr(estimate,backing)
            checks=check(mono(estimate),mono(backing),lambda x:x)
            rows.append(dict(gain=gain,method="HDemucs",rawSDR=raw,separatedSDR=sep,gainDB=sep-raw,modelLoadSeconds=model_seconds,seconds=time.perf_counter()-t,checks=checks))
    for row in rows:print("V63_STEM_ROW",json.dumps(row,allow_nan=False),flush=True)
    summary=dict(method=a.method,rows=len(rows),knownStemTruth=True,realRecording=True,controlledMix=True,language="not Portuguese",automaticProjection=False,positive=sum(r["checks"][0]["accepted"] and r["checks"][0]["errorMs"]<=250 for r in rows),falseAccepts=sum(x["accepted"] for r in rows for x in r["checks"][1:]))
    pathlib.Path("v63-"+a.method+".json").write_text(json.dumps(dict(summary=summary,rows=rows),allow_nan=False))
    print("V63_STEM_SUMMARY",json.dumps(summary),flush=True)
    assert summary["falseAccepts"]==0
    if a.method=="demucs":assert all(r["gainDB"]>0 for r in rows)
if __name__=="__main__":main()
