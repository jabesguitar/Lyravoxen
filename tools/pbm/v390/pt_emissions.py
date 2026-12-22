"""Isolated evaluation of the same Portuguese acoustic model as tools/whisperx-aligner.
Only waveform and model enter this pass. Never supply lyrics or reference times here.
"""
import hashlib, json, os, wave, sys
from pathlib import Path
import numpy as np

WEIGHTS='c244caf8395a0c333bdc877e7b62ce5efea12ad8cfec0851c0fe6efb844b834e'
def emissions(wav,folder,output,*,cache=None,int8=False):
    with open(folder/'pytorch_model.bin','rb') as f:
        if hashlib.file_digest(f,'sha256').hexdigest()!=WEIGHTS:raise ValueError('model SHA')
    return infer434(wav,folder,output,WEIGHTS,cache=cache,int8=int8)

def infer434(wav,folder,output,weights,*,cache=None,int8=False,model=None):
    # The cache belongs to the current process and is replaced after each successful pass.
    # Include all model inputs and the two context shoulders, never just the centre.
    cfg=(folder/'config.json').read_bytes()
    vocab=(folder/'vocab.json').read_bytes()
    tag=(weights,hashlib.sha256(cfg).digest(),hashlib.sha256(vocab).digest(),int8)
    blank=json.loads(cfg).get('pad_token_id',0)
    import torch
    fresh={}
    misses=0
    with wave.open(str(wav)) as f:
        assert (f.getframerate(),f.getnchannels(),f.getsampwidth())==(16000,1,2)
        assert 10<=f.getnframes()/16000<=600
        samples=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2').astype(np.float32)/32768
    stride=320
    clock=[]
    # 2 seconds of context per side. The feature encoder consumes 400 samples per frame.
    for i in range(0,len(samples)-399,16*16000):
        start=max(0,i-32000)
        a=samples[start:i+18*16000]
        j=(i-start)//stride
        key=(tag,j,len(a),hashlib.sha256(a.tobytes()).digest())
        block=cache.get(key) if cache is not None else None
        if block is None:
            if model is None:
                import torch
                from transformers import Wav2Vec2ForCTC
                torch.set_num_threads(min(4,os.cpu_count() or 1))
                model=Wav2Vec2ForCTC.from_pretrained(str(folder),local_files_only=True,weights_only=True).eval()
                if blank!=model.config.pad_token_id:raise ValueError('pad token')
                if int8:
                    model=torch.ao.quantization.quantize_dynamic(model,{torch.nn.Linear},dtype=torch.qint8,inplace=True)
            with torch.inference_mode():
                a=(a-a.mean())/np.sqrt(a.var()+1e-7)
                p=model(torch.from_numpy(a)[None]).logits[0].log_softmax(-1)
                block=p[j:j+800].numpy().copy()
                block.flags.writeable=False
                misses+=1
        fresh[key]=block
        clock.append(block)
    p=np.vstack(clock)
    assert len(p)==1+(len(samples)-400)//stride and np.isfinite(p).all()
    vocab=json.loads(vocab)
    np.savez_compressed(output,logp=p,vocab=json.dumps(vocab),blank=blank,
         wav=hashlib.sha256(wav.read_bytes()).hexdigest(),model=weights,seconds=len(samples)/16000)
    if cache is not None:
        cache.clear()
        cache.update(fresh)
    print('CTC390',p.shape,blank,'windows',len(clock),'inferred',misses,flush=True)
    return misses
if __name__=='__main__':emissions(*map(Path,sys.argv[1:]))
