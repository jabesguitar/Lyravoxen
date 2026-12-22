"""Isolated evaluation of the same Portuguese acoustic model as tools/whisperx-aligner.
Only waveform and model enter this pass. Never supply lyrics or reference times here.
"""
import hashlib, json, os, wave, sys
from pathlib import Path
import numpy as np

WEIGHTS='c244caf8395a0c333bdc877e7b62ce5efea12ad8cfec0851c0fe6efb844b834e'
def emissions(wav,folder,output):
    with open(folder/'pytorch_model.bin','rb') as f:
        if hashlib.file_digest(f,'sha256').hexdigest()!=WEIGHTS:raise ValueError('model SHA')
    import torch
    from transformers import Wav2Vec2ForCTC
    torch.set_num_threads(min(4,os.cpu_count() or 1))
    model=Wav2Vec2ForCTC.from_pretrained(str(folder),local_files_only=True,weights_only=True).eval()
    with wave.open(str(wav)) as f:
        assert (f.getframerate(),f.getnchannels(),f.getsampwidth())==(16000,1,2)
        assert 10<=f.getnframes()/16000<=600
        samples=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2').astype(np.float32)/32768
    stride=320
    clock=[]
    # 2 seconds of context per side. The feature encoder consumes 400 samples per frame.
    with torch.inference_mode():
        for i in range(0,len(samples)-399,16*16000):
            start=max(0,i-32000)
            a=samples[start:i+18*16000]
            a=(a-a.mean())/np.sqrt(a.var()+1e-7)
            p=model(torch.from_numpy(a)[None]).logits[0].log_softmax(-1)
            j=(i-start)//stride
            clock.append(p[j:j+800].numpy())
    p=np.vstack(clock)
    assert len(p)==1+(len(samples)-400)//stride and np.isfinite(p).all()
    vocab=json.loads((folder/'vocab.json').read_text())
    np.savez_compressed(output,logp=p,vocab=json.dumps(vocab),blank=model.config.pad_token_id,
         wav=hashlib.sha256(wav.read_bytes()).hexdigest(),model=WEIGHTS,seconds=len(samples)/16000)
    print('CTC390',p.shape,model.config.pad_token_id,flush=True)
if __name__=='__main__':emissions(*map(Path,sys.argv[1:]))
