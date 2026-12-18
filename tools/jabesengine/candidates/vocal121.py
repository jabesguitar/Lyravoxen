"""Alinhamento fonético experimental. Uso offline com pesos locais."""
import re, numpy as np
from ctc_segmentation import (CtcSegmentationParameters,prepare_token_list,
                              ctc_segmentation,determine_utterance_segments)

class Vocal:
    def __init__(self,path):
        from transformers import Wav2Vec2ForCTC,Wav2Vec2Processor
        self.proc=Wav2Vec2Processor.from_pretrained(path,local_files_only=True)
        self.net=Wav2Vec2ForCTC.from_pretrained(path,local_files_only=True).eval()

    def posterior(self,audio):
        import torch
        x=self.proc(audio,sampling_rate=16000,return_tensors='pt').input_values
        with torch.inference_mode():
            return self.net(x).logits[0].log_softmax(-1).numpy()

    def segment(self,p,lines):
        tok=self.proc.tokenizer
        cfg=CtcSegmentationParameters()
        cfg.char_list=[tok.convert_ids_to_tokens(i) for i in range(p.shape[1])]
        cfg.blank=tok.pad_token_id
        cfg.index_duration=self.net.config.inputs_to_logits_ratio/16000
        ids=[np.array(tok(re.sub(r"[^a-zà-ü ]","",s.lower()).strip()).input_ids,dtype=np.int64) for s in lines]
        if any(len(a)==0 or tok.unk_token_id in a for a in ids):raise ValueError("texto incompatível")
        ground,bounds=prepare_token_list(cfg,ids)
        times,probs,_=ctc_segmentation(cfg,p,ground)
        return determine_utterance_segments(cfg,bounds,probs,times,lines)

if __name__=='__main__':
    from v120_review import Path,first_stanza,decode,resample_poly
    import sys,json
    v=Vocal(sys.argv[1])
    for n in sys.argv[2:]:
        d=Path(n)
        lines=first_stanza((d/'lyrics.html').read_bytes())
        for k in ('vocal','playback'):
            a=resample_poly(decode(d/(k+'.mp3'),'ffmpeg')[0][:22050*58],320,441).astype('f')
            p=v.posterior(a)
            print(json.dumps([d.name,k,v.segment(p,lines),v.segment(p,lines[::-1])[::-1]],default=float),flush=True)
