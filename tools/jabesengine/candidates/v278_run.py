"""Batch, resumable evidence channels. Review candidates only."""
import time
t0=time.perf_counter()
from v278 import *
from v278_ctc import posterior,greedy
import argparse,tempfile,importlib.metadata as md
def elapsed():return round(time.perf_counter()-t0,5)
def atomic(path,data):
    with tempfile.NamedTemporaryFile(dir=path.parent,delete=False,mode='w',encoding='utf8') as fp:
        json.dump(data,fp,allow_nan=False)
    os.replace(fp.name,path)
def cached(path,fn):
    if path.exists():
        raw=json.loads(path.read_text())
        if raw['key']==path.stem and raw['digest']==hashlib.sha256(json.dumps(raw['data']).encode()).hexdigest():return raw['data'],True
    result=fn()
    atomic(path,dict(key=path.stem,data=result,digest=hashlib.sha256(json.dumps(result).encode()).hexdigest()))
    return result,False
def main():
    arg=argparse.ArgumentParser()
    arg.add_argument('--mode',choices=['screen','deep','negative'],default='deep')
    arg.add_argument('--media',type=Path,default=Path('media'))
    arg.add_argument('--cache',type=Path,default=Path('cache'))
    arg.add_argument('--model',type=Path,default=Path('model'))
    arg.add_argument('--ctc',type=Path,default=Path('pt'))
    arg.add_argument('--out',type=Path,required=True)
    arg.add_argument('--manifest',type=Path)
    a=arg.parse_args()
    if a.out.suffix!='.json' or a.out.exists() or a.out.with_suffix('.preview.json').exists():
        raise ValueError('choose a new .json draft path')
    a.cache.mkdir(exist_ok=True,parents=True)
    src=[a.media/k for k in ('choral.ogg','instrumental.ogg')]
    hashes=[digest(f) for f in src]
    if hashes[0]==hashes[1]:raise ValueError('same file')
    if a.manifest:
        m=json.loads(a.manifest.read_text(encoding='utf8'))
        if m['authorized'] is not True or not m['provenance'].strip() or hashes!=m['sha256']:raise ValueError('scope')
        lines=m['lines'];sections=m['sections']
    else:
        if [digest(p,'sha1') for p in src]!=['2c833a237214afa98c09c244dc6715b88feb70f7','61f67b1f444a46e3dac05a22b5f4ababe2f67a5a']:raise ValueError('MEC identity')
        lines=inventory();sections=[1]*24+[2]*24
    if not 1<=len(lines)<=300 or len(lines)!=len(sections) or any(not clean(l) or len(l)>500 for l in lines):raise ValueError('inventory')
    p=pair(a.media)
    if hashes!=[digest(f) for f in src]:raise ValueError('media changed')
    x=p[1] if a.mode=='negative' else p[0]
    times={'pcm_backing':elapsed()};hits={};preview=[]
    def key(s):return a.cache/(hashlib.sha256(x.tobytes()+s.encode()).hexdigest()+'.json')
    deep=a.mode!='screen'
    modelhash=digest(a.model/'model.bin')
    if not (not deep and modelhash=='d01c3014881c9c6f3133c182f3d2887eb6ca1c789a7538c5c007196857a0a6a9') and modelhash!='3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671':raise ValueError('ASR model')
    k=modelhash+digest(a.model/'tokenizer.json')+digest(a.model/'config.json')+md.version('faster-whisper')+md.version('ctranslate2')+'-pt-v1'
    if deep and (digest(a.ctc/'model_q4.onnx')!='deb83887f3ef7af9b9a103ae243fcca3cff6704f10738258128a4db62e780704' or digest(a.ctc/'vocab.json')!='c556e19617e216947d0a0a6f5b029ba4bf2cc54c005854e0960a1bf64bf0320b'):raise ValueError('CTC model')
    def ctc():
        def fresh():return greedy(posterior(x,a.ctc),a.ctc)
        return cached(key('pt-6f425223-ctc1'+md.version('onnxruntime')),fresh)
    def whisper():
        model=None
        def run(beam):
            nonlocal model
            if model is None:
                from faster_whisper import WhisperModel
                model=WhisperModel(str(a.model),device='cpu',compute_type='int8',cpu_threads=4,local_files_only=True)
            segs,_=model.transcribe(x,language='pt',word_timestamps=True,beam_size=beam,condition_on_previous_text=False,vad_filter=False,temperature=0)
            words=[];marker=0.
            for segment in segs:
                words.extend([w.word,w.start,w.end,w.probability] for w in segment.words or [])
                if beam==1 and not preview and segment.end>=marker+12:
                    marker=segment.end
                    # Only a provisional preview. Re-evaluate against the complete inventory later.
                    z=lattice(lines,words)
                    for i,(s,e,v) in z.items():
                        if v>=.90 and i+1 in z and z[i+1][2]>=.82 and acoustic_transfer(s,e,p):
                            preview.append(i);times['first_provisional']=elapsed()
                            atomic(a.out.with_suffix('.preview.json'),dict(line=i,start=s,tier='provisional',projection_authority=False,source=hashes))
                            break
            return words
        w,hits['beam1']=cached(key(k+'1'),lambda:run(1))
        times['first_pass']=elapsed()
        u=None
        if deep:u,hits['beam2']=cached(key(k+'2'),lambda:run(2))
        return w,u
    with ThreadPoolExecutor(2) as pool:
        f=pool.submit(ctc) if deep else None
        w,u=whisper()
        chars=None
        if deep:chars,hits['ctc']=f.result()
    times['evidence']=elapsed()
    candidates=fuse(lines,w,p,u,chars,sections)
    from collections import Counter
    counts=Counter(map(clean,lines))
    eligible={i for i,l in enumerate(lines,1) if counts[clean(l)]==1 and len(re.findall('[a-z0-9]+',unicodedata.normalize('NFKD',l.lower()).encode('ascii','ignore').decode()))>=4}
    ids={r['line'] for r in candidates}
    result=dict(model_sha=modelhash,mode=a.mode,source=hashes,cache_hits=hits,seconds=times,n=len(lines),eligible=len(eligible),eligible_hits=len(ids&eligible),
       total=len(ids),abstain=len(lines)-len(ids),global_shift=p[2],local_windows=len(p[4]),duration=len(x)/SR,
       projection_authority=False,human_truth=False,candidates=candidates)
    atomic(a.out,result)
    times['through_first_write']=elapsed()
    result['speed']=round(len(x)/SR/elapsed(),2)
    atomic(a.out,result)
    print(json.dumps({k:v for k,v in result.items() if k!='candidates'}),flush=True)
if __name__=='__main__':main()
