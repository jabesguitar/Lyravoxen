"""Isolated research. No line times, labels or reference profile. No media distribution."""
import sys,json,hashlib,subprocess,os,sysconfig,wave
from pathlib import Path
import imageio_ffmpeg,numpy as np
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'v390'))
from ctc390 import align
from pt_emissions import infer434
from transformers import Wav2Vec2ForCTC
from torch import set_num_threads
set_num_threads(3)
root='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
model='https://huggingface.co/facebook/wav2vec2-base-960h/resolve/main/'
weights='8aa76ab2243c81747a1f832954586bc566090c83a0ac167df6f31f0fa917d74a'
def get(url,dst):
    subprocess.run(['curl','--proto','=https','-fsSL','--retry','2','--max-time','150',url,'-o',str(dst)],check=True)
    with open(dst,'rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
for n in ('config.json','vocab.json'):
    print('PT434',n,get('https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese/resolve/main/'+n,'pt-'+n))
folder=Path('en434');folder.mkdir()
for n in ('config.json','vocab.json','model.safetensors'):
    sha=get(model+n,folder/n)
    print(n,sha)
    if n=='model.safetensors':assert sha==weights
outdir=Path('sealed');outdir.mkdir()
engine=Wav2Vec2ForCTC.from_pretrained(str(folder),local_files_only=True,use_safetensors=True).eval()
# JamendoLyrics, English, CC BY-NC-SA. Keep inputs in runner only.
for stem in ['Avercage_-_Embers','The.madpix.project_-_One_Way_Street']:
    song=Path('input.mp3');plain=Path('input.txt');wav=Path('input.wav')
    audio=get(root+'subsets/en/mp3/'+stem+'.mp3',song)
    txt=get(root+'lyrics/'+stem+'.txt',plain)
    lines=[s.strip() for s in plain.read_text(encoding='utf-8-sig').splitlines() if s.strip()]
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-y','-loglevel','error','-i',str(song),'-ar','16000','-ac','1',str(wav)],check=True)
    output=outdir/(stem+'.npz')
    infer434(wav,folder,output,weights,model=engine)
    with np.load(output,allow_pickle=False) as d:
        v={k.lower():i for k,i in json.loads(str(d['vocab'])).items()}
        p=d['logp'];blank=int(d['blank'])
        rows=align(p,blank,v,lines)
        other=align(p,blank,v,lines[::-1])
        score=lambda rows:round(float(np.mean([r['support'] for r in rows])),4)
        info=dict(stem=stem,audio=audio,text=txt,lines=len(lines),pcm=str(d['wav']),seconds=float(d['seconds']),model=weights,
                  cache=hashlib.sha256(output.read_bytes()).hexdigest(),support=score(rows),reverse=score(other),projection_authority=False)
        print('SEALED434',json.dumps(info))
        (outdir/(stem+'.json')).write_text(json.dumps(info))
