"""Análises auxiliares sem autoridade para editar os candidatos."""
import json,sys,numpy as np, soundfile as sf, stable_whisper
from pathlib import Path
from v120_review import decode,digest
import librosa

def check(d,out):
    data=json.loads((out/'prediction.json').read_bytes())
    receipt=json.loads((out/'receipt.json').read_bytes())
    if digest((d/'vocal.mp3').read_bytes())!=receipt['reference']:raise ValueError('source')
    voice,sr=sf.read(d/'stems/voice.wav',dtype='float32')
    c=receipt['clock']
    sec=lambda t:(t-c['offset'])/(1+c['driftPPM']/1e6)
    rows=[dict(start=sec(r['start']),end=sec(r['end']),text=r['line_id']) for r in data['rows'] if r['start'] is not None]
    w=stable_whisper.WhisperResult(dict(segments=rows))
    w.adjust_by_silence(voice,sample_rate=sr,word_level=False)
    y=decode(d/'vocal.mp3','ffmpeg')[0]
    # Segmentação exploratória por mudanças em timbre e harmonia, sem rótulos.
    h=2205
    chroma=librosa.feature.chroma_stft(y=y,sr=22050,hop_length=h,n_fft=4096)
    mfcc=librosa.feature.mfcc(y=y,sr=22050,hop_length=h,n_fft=4096,n_mfcc=14)[1:]
    features=np.vstack([chroma,librosa.util.normalize(mfcc,axis=1,norm=np.inf)])
    boundaries=librosa.segment.agglomerative(features,k=max(2,round(len(y)/22050/15)))
    return dict(track=d.name,stableReference=[[s.start,s.end] for s in w.segments],structuralHypotheses=(boundaries*.1).round(2).tolist())
if __name__=='__main__':
    for i,n in enumerate(sys.argv[2:]):print(json.dumps(check(Path(n),Path(sys.argv[1])/str(i))),flush=True)
