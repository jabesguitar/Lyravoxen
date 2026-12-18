"""Execute the actual CPU synchronization probes, not package-presence checks.

Only local assets explicitly supplied by the operator are used. No automatic
projection, paid service, or private recording upload. The synthetic controls
qualify a runtime, not real singing accuracy or integration into WPF.
"""
import argparse
import hashlib
import importlib.metadata as md
import json
import os
from pathlib import Path
import wave

os.environ.update(HF_HUB_OFFLINE="1", TRANSFORMERS_OFFLINE="1")
os.environ.setdefault("OMP_NUM_THREADS", "2")
os.environ.setdefault("OPENBLAS_NUM_THREADS", "2")


def checked(path, digest):
    p = Path(path).resolve(strict=True)
    with p.open("rb") as f:
        if hashlib.file_digest(f,"sha256").hexdigest()!=digest:
            raise ValueError("model file hash mismatch")
    return p


def ctc():
    import numpy as np
    import ctc_segmentation as c
    p=c.CtcSegmentationParameters();p.char_list=["","a","b"];p.index_duration=.1
    mat,beg=c.prepare_text(p,["a","b"],p.char_list)
    x=np.full((30,3),.005);x[:,0]=.99
    x[5:10]=[.005,.99,.005];x[16:21]=[.005,.005,.99]
    t,prob,_=c.ctc_segmentation(p,np.log(x),mat)
    rows=c.determine_utterance_segments(p,beg,prob,t,["a","b"])
    assert len(rows)==2 and 0<=rows[0][0]<rows[0][1]<rows[1][0]<rows[1][1]<3
    return {"intervals":[list(map(float,row)) for row in rows],"syntheticPosteriors":True}


def pitch():
    import numpy as np,onnxruntime as ort
    d=md.distribution("basic-pitch")
    f=next(d.locate_file(p) for p in d.files if str(p).endswith("icassp_2022/nmp.onnx"))
    checked(f,"2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec")
    s=ort.InferenceSession(str(f),providers=["CPUExecutionProvider"])
    x=(.2*np.sin(2*np.pi*440*np.arange(43844)/22050)).astype("f")[None,:,None]
    y=s.run(["StatefulPartitionedCall:1"],{s.get_inputs()[0].name:x})[0]
    note=int(y.mean(axis=1).argmax())+21
    assert note==69 and np.isfinite(y).all() and float(y.max())>.3
    return {"midiNote":note,"maxActivation":float(y.max()),"backend":"ONNX CPU"}


def essentia_pitch():
    import numpy as np
    import essentia.standard as es
    x=(.2*np.sin(2*np.pi*440*np.arange(2048)/44100)).astype("f")
    f,c=es.PitchYinFFT(frameSize=2048)(es.Spectrum()(es.Windowing(type="hann")(x)))
    assert abs(f-440)<5 and c>.8
    return {"hz":float(f),"confidence":float(c)}


def crepe():
    import torch,torchcrepe
    x=torch.sin(2*torch.pi*440*torch.arange(16000)/16000)[None]*.2
    p,c=torchcrepe.predict(x,16000,320,60,850,model="tiny",batch_size=64,return_periodicity=True)
    f,confidence=float(p.median()),float(c.median())
    assert abs(f-440)<10 and confidence>.7
    return {"hz":f,"confidence":confidence}


def oltw():
    import numpy as np
    from matchmaker.dp.oltw_arzt import OnlineTimeWarpingArztFrame
    ref=np.random.default_rng(124).random((80,12),dtype=np.float32)
    pos=np.arange(80,dtype=np.float32)/10
    tracker=OnlineTimeWarpingArztFrame(ref.copy(),pos,frame_rate=10,start_window_size=2,ref_frame_to_beat=pos)
    for vec in ref[:60]:tracker.step(vec[None])
    p=float(tracker.get_current_position())
    assert abs(p-5.9)<.21
    return {"trackedSeconds":p,"expectedSeconds":5.9,"identicalFeatureControl":True}


def whisper_model(path):
    path=Path(path)
    checked(path/"model.bin","3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671")
    return str(path.resolve())


def samples(path):
    import numpy as np
    with wave.open(str(path),"rb") as f:
        if (f.getnchannels(),f.getframerate(),f.getsampwidth())!=(1,16000,2):
            raise ValueError("use mono 16 kHz PCM16 WAV")
        return np.frombuffer(f.readframes(f.getnframes()),dtype="<i2").astype("f")/32768


def whisper(path,speech):
    import numpy as np
    from faster_whisper import WhisperModel
    from faster_whisper.vad import get_speech_timestamps
    model=WhisperModel(whisper_model(path),device="cpu",compute_type="int8",cpu_threads=2,local_files_only=True)
    x=samples(speech)
    def decode(clip):
        seg,_=model.transcribe(clip,language="pt",vad_filter=True,beam_size=3,temperature=0)
        return " ".join(q.text for q in seg)
    a,b=decode(x),decode(np.zeros_like(x))
    regions=get_speech_timestamps(x)
    assert a.strip() and not b.strip() and regions and not get_speech_timestamps(np.zeros_like(x))
    return {"speechNonempty":True,"silenceEmpty":True,"vadRegions":len(regions),"words":len(a.split())}


def stable(path,speech):
    import stable_whisper
    model=stable_whisper.load_faster_whisper(whisper_model(path),device="cpu",compute_type="int8",cpu_threads=2,local_files_only=True)
    r=model.transcribe_stable(samples(speech),language="pt",beam_size=3,vad=False,verbose=None)
    assert r.text.strip() and r.segments
    return {"segments":len(r.segments),"words":len(r.text.split())}


def wav2vec(path,speech,transcript,align=False):
    import numpy as np,torch
    from transformers import Wav2Vec2Processor,Wav2Vec2ForCTC
    p=str(Path(path).resolve())
    checked(Path(p)/"pytorch_model.bin","c244caf8395a0c333bdc877e7b62ce5efea12ad8cfec0851c0fe6efb844b834e")
    x=samples(speech)
    proc=Wav2Vec2Processor.from_pretrained(p,local_files_only=True)
    m=Wav2Vec2ForCTC.from_pretrained(p,local_files_only=True).eval()
    if not align:
        with torch.inference_mode(): z=m(proc(x,sampling_rate=16000,return_tensors="pt").input_values).logits
        words=proc.batch_decode(z.argmax(dim=-1))[0].split()
        assert torch.isfinite(z).all() and words
        return {"frames":z.shape[1],"words":len(words),"language":"pt"}
    import whisperx
    text=Path(transcript).read_text(encoding="utf8").strip()
    meta={"language":"pt","dictionary":{k.lower():v for k,v in proc.tokenizer.get_vocab().items()},"type":"huggingface"}
    result=whisperx.align([{"start":0.,"end":len(x)/16000,"text":text}],m,meta,x,"cpu",return_char_alignments=False)
    words=result["word_segments"]
    timed=[w for w in words if "start" in w and "end" in w]
    assert timed and all(0<=w["start"]<=w["end"]<=len(x)/16000+.05 for w in timed)
    return {"words":len(words),"timedWords":len(timed),"textSupplied":True}


def demucs(source,weights):
    import numpy as np, torch
    # Use the exact checked local Torch cache; no automatic weight fetching.
    p=checked(weights,"8726e21a993978c7ba086d3872e7608d7d5bfca646ca4aca459ffda844faa8b4")
    if p.name!="955717e8-8726e21a.th" or p.parent.name!="checkpoints" or p.parent.parent.name!="hub":
        raise ValueError("use the verified Torch hub/checkpoints layout")
    torch.hub.set_dir(str(p.parent.parent))
    from demucs.pretrained import get_model
    from demucs.apply import apply_model
    model=get_model("htdemucs").eval()
    with wave.open(str(source),"rb") as f:
        if (f.getnchannels(),f.getframerate(),f.getsampwidth())!=(2,44100,2):
            raise ValueError("use stereo PCM16 44.1 kHz")
        x=np.frombuffer(f.readframes(44100*8),dtype="<i2").astype("f").reshape(-1,2).T/32768
    with torch.inference_mode(): y=apply_model(model,torch.from_numpy(x)[None],device="cpu",shifts=0,split=True,progress=False)
    assert y.shape==(1,4,2,x.shape[-1]) and torch.isfinite(y).all()
    return {"sources":model.sources,"shape":list(y.shape)}


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("case",choices=["ctc","basic-pitch","essentia","crepe","oltw","whisper","stable-ts","wav2vec","whisperx","demucs","structure"])
    for name in ("speech","transcript","whisper-model","wav2vec-model","source","stems","weights","harmonix"):
        p.add_argument("--"+name,type=Path)
    p.add_argument("--acknowledge-noncommercial",action="store_true")
    a=p.parse_args()
    if a.case=="structure":
        from v122_structure import run
        r=run(a.source,a.stems,a.harmonix,acknowledge_noncommercial=a.acknowledge_noncommercial)
        detail={"bpm":r["bpm"],"beats":len(r["beats"]),"downbeats":len(r["downbeats"]),"sections":len(r["sections"])}
    else:
        tasks={"ctc":ctc,"basic-pitch":pitch,"essentia":essentia_pitch,"crepe":crepe,"oltw":oltw,
               "whisper":lambda:whisper(a.whisper_model,a.speech),"stable-ts":lambda:stable(a.whisper_model,a.speech),
               "wav2vec":lambda:wav2vec(a.wav2vec_model,a.speech,a.transcript),
               "whisperx":lambda:wav2vec(a.wav2vec_model,a.speech,a.transcript,True),
               "demucs":lambda:demucs(a.source,a.weights)}
        detail=tasks[a.case]()
    print(json.dumps({"case":a.case,"executionVerified":True,"automaticProjection":False,
                      "singingAccuracyVerified":False,"detail":detail},allow_nan=False))


if __name__=="__main__":
    main()
