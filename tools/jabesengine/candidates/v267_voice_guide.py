"""Bounded Qwen TTS phonetic calibration, no artist cloning or musical timing claims."""
import hashlib,json,math,sys,time,resource,re,unicodedata
from pathlib import Path
import numpy as np
import torch
import soundfile as sf
from scipy.signal import resample_poly
from qwen_tts import Qwen3TTSModel
root=Path(sys.argv[1])
torch.set_num_threads(3)
torch.manual_seed(267)
phrases=["A luz chegou antes da manhã.","A voz surgiu depois da canção.","O caminho começa perto da ponte."]
t=time.perf_counter()
model=Qwen3TTSModel.from_pretrained(str(root/"tts"),device_map="cpu",dtype=torch.float32,attn_implementation="eager")
print("V267_LOAD",time.perf_counter()-t,flush=True)
rows=[]
for voice in ("Ryan","Serena"):
    for idx,phrase in enumerate(phrases):
        t=time.perf_counter()
        waves,sr=model.generate_custom_voice(text=phrase,language="Portuguese",speaker=voice,max_new_tokens=256,do_sample=False)
        x=np.asarray(waves[0],dtype=np.float32).reshape(-1)
        if not 8000<=sr<=48000 or not .5<=len(x)/sr<=20 or not np.isfinite(x).all() or np.max(np.abs(x))<.0001:raise ValueError("invalid guide")
        g=math.gcd(sr,16000);x=resample_poly(x,16000//g,sr//g)
        path=root/f"guide-{voice}-{idx}.wav";sf.write(path,x,16000,subtype="PCM_16")
        row=dict(voice=voice,phrase=idx,duration=len(x)/16000,seconds=time.perf_counter()-t,peak_rss_kib=resource.getrusage(resource.RUSAGE_SELF).ru_maxrss)
        rows.append(row);print("V267_GUIDE "+json.dumps(row),flush=True)
        (root/"guides.json").write_text(json.dumps(rows))
Path("v267-generation.json").write_text(json.dumps(rows))
