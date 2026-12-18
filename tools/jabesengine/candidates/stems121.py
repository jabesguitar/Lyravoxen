"""Separação e verificação de melodia nas janelas vocais."""
import torch,torchaudio,torchcrepe,numpy as np,sys
from demucs.pretrained import get_model
from demucs.apply import apply_model
from pathlib import Path
from scipy.io.wavfile import write
from basic_pitch.inference import predict
from basic_pitch import ICASSP_2022_MODEL_PATH
from v120_review import decode
def separate(net,src,dest,seconds=None):
    x=decode(src,'ffmpeg')[0]
    if seconds:x=x[:22050*seconds]
    audio=torchaudio.functional.resample(torch.tensor(x,dtype=torch.float32),22050,net.samplerate)
    with torch.inference_mode():
        stems=apply_model(net,audio.repeat(1,2,1),shifts=0,split=True,overlap=.25)[0]
        voice=stems[net.sources.index('vocals')].mean(0)
        dest.mkdir(parents=True,exist_ok=False)
        for key,data in [('voice',voice),('instrumental',audio-voice)]:
            write(dest/(key+'.wav'),net.samplerate,data.numpy())
        y=torchaudio.functional.resample(voice,net.samplerate,16000)
        pitch,conf=torchcrepe.predict(y[None],16000,320,60,850,model='tiny',batch_size=256,return_periodicity=True)
        np.savez(dest/'pitch.npz',hz=pitch.numpy(),periodicity=conf.numpy())
        _,_,notes=predict(str(dest/'voice.wav'),model_or_model_path=str(Path(ICASSP_2022_MODEL_PATH).with_suffix('.onnx')))
        print(dest,len(notes),int((conf>.5).sum()),flush=True)
if __name__=='__main__':
    net=get_model('htdemucs').eval()
    for n in sys.argv[1:]:separate(net,Path(n)/'vocal.mp3',Path(n)/'stems',60)
