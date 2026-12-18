"""Vincula as saídas auxiliares às entradas originais para conferência local."""
import json,hashlib,sys
from pathlib import Path
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def manifest(root):
    names=['ctc.out','small/model.bin','model/pytorch_model.bin']
    names+=[n+'/'+p for n in ('1','36','3') for p in ('vocal.mp3','playback.mp3','lyrics.html','stems/voice.wav')]
    return {name:sha(root/name) for name in names}
if __name__=='__main__':
    print(json.dumps(manifest(Path('.')),indent=2))
