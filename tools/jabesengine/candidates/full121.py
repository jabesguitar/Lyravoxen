"""FastSync experimental de faixa completa. Executar após identificar a referência."""
from pathlib import Path
import json,sys,numpy as np
from v120_review import decode, digest
from align import align
import essentia.standard as es
from matchmaker.dp.oltw_arzt import OnlineTimeWarpingArztFrame

def chroma(x):
    win=es.Windowing(type='hann')
    spec=es.Spectrum(size=4096)
    peaks=es.SpectralPeaks(sampleRate=22050,minFrequency=65,maxFrequency=4200,maxPeaks=80,orderBy='magnitude')
    h=es.HPCP(size=12,sampleRate=22050,minFrequency=65,maxFrequency=4200)
    for frame in es.FrameGenerator(x.astype('f'),frameSize=4096,hopSize=2205,startFromZero=False):
        yield h(*peaks(spec(win(frame))))

def follow(ref,stream,shift=0):
    positions=np.arange(len(ref),dtype='f')/10
    tracker=OnlineTimeWarpingArztFrame(np.roll(ref,shift,axis=1).copy(),positions,frame_rate=10,start_window_size=2,ref_frame_to_beat=positions)
    for vec in stream:
        tracker.step(vec[None])
        yield float(positions[tracker.current_index])

def measure(d):
    x,y=[np.array(list(chroma(decode(d/(s+'.mp3'),'ffmpeg')[0]))) for s in ('vocal','playback')]
    z=align(x,y)
    online=np.array(list(follow(x,y)))
    t=np.arange(len(y))/10
    return dict(track=d.name,vocal_sha256=digest((d/"vocal.mp3").read_bytes()),playback_sha256=digest((d/"playback.mp3").read_bytes()),frames=len(y),semitones=z.shift,similarity=z.similarity,
        offlineDeltaP95=float(np.percentile(abs(z.target_s-np.arange(len(z.target_s))/10),95)),
        onlineDeltaP95=float(np.percentile(abs(online-t),95)),automaticProjection=False)

if __name__=='__main__':
    for arg in sys.argv[1:]: print(json.dumps(measure(Path(arg))),flush=True)
