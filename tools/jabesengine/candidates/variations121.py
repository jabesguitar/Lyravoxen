"""Teste de perturbação sobre arquivos reais. Não corresponde a covers reais."""
from pathlib import Path
from full121 import chroma,align,decode
import numpy as np,json,sys,subprocess
for n in sys.argv[1:]:
    d=Path(n)
    ref=np.array(list(chroma(decode(d/'vocal.mp3','ffmpeg')[0])))
    factor=2**(2/12)
    raw=subprocess.check_output(['ffmpeg','-v','error','-i',str(d/'playback.mp3'),'-af',f'aresample=22050,asetrate={round(22050*factor)},aresample=22050,atempo={1.06/factor}','-ac','1','-f','f32le','-'])
    z=align(ref,np.array(list(chroma(np.frombuffer(raw,dtype='<f4')))))
    print(json.dumps(dict(track=d.name,shift=z.shift,similarity=z.similarity,p95=float(np.percentile(abs(z.target_s-np.arange(len(z.target_s))*.1/1.06),95)))),flush=True)
