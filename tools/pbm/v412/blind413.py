"""Additional noncommercial research, no media or text exported. Frozen V393 gate."""
import csv,sys,hashlib,json,subprocess,io
from pathlib import Path
import numpy as np
import independent as lab
import link_lab393 as link
from vocal390 import tokens
from asym393 import select
from repeat392 import contrasted
from ctc390 import align

ROOT='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/'
IDS=['1465148','1530532','1144143','1492699']
def get(name):
    if '..' in name or not all(c.isalnum() or c in '._/-' for c in name):raise ValueError(name)
    dest=Path('research')/name
    dest.parent.mkdir(exist_ok=True,parents=True)
    if not dest.exists():
        subprocess.run(['curl','-fsSL','--proto','=https','--retry','2','--max-time','80','--max-filesize','30000000',ROOT+name,'-o',str(dest)],check=True)
    return dest
def read(path):
    return list(csv.DictReader(path.open(encoding='utf-8-sig',newline='')))
tracks={r['URL'].split('/')[4]:r for r in read(get('JamendoLyrics.csv')) if r['Language']=='English'}
# Fix eligibility before opening any annotation. Exclude prior V393/V395.
excluded=set(IDS+lab.IDS)
IDS=sorted(k for k,v in tracks.items() if k not in excluded and k.isdigit()
    and v['LicenseType'] in ('BY','BY-SA','BY-NC','BY-NC-SA','BY-ND','BY-NC-ND')
    and all(c.isalnum() or c in '._-' for c in Path(v['Filepath']).stem))[:13]
assert IDS,'no additional recordings'
print('BATCH413',IDS,flush=True)
def media(i,kind):
    rec=tracks[IDS[i]]
    assert rec['LicenseType'] in ('BY','BY-SA','BY-NC','BY-NC-SA','BY-ND','BY-NC-ND')
    stem=Path(rec['Filepath']).stem
    if kind==0 and sys.argv[1]!='score':raise ValueError('sealed')
    return get(['annotations/lines/'+stem+'.csv','subsets/en/mp3/'+stem+'.mp3','lyrics/'+stem+'.txt'][kind])
lab.fetch=link.fetch=media
def selective(p,vocab,lines):
    a=align(p,0,vocab,lines,bounded=False)
    b=align(p,0,vocab,lines)
    return b,select(lines,a,b)['rows']
def predict(i):
    lines=lab.lines_for(i)
    x=lab.decode(i)
    p=lab.infer(model,x)
    current,base=selective(p,vocab,lines)
    den=float((p.argmax(1)!=0).mean())
    chosen=base
    reason='original'
    if den<.08:
        alt=lab.infer(model,link.centered(i))
        assert alt.shape==p.shape
        new,other=selective(alt,vocab,lines)
        try:
            contrasted(alt,0,vocab,lines)
            if link.support(new)>1.10*link.support(current):
                chosen=other
                reason='center'
            else:reason='support-veto'
        except ValueError:reason='contrast-veto'
    print('TITLE413',IDS[i],Path(tracks[IDS[i]]['Filepath']).stem,flush=True)
    report=dict(stem=Path(tracks[IDS[i]]['Filepath']).stem,track=IDS[i],text=lab.digest(media(i,2)),pcm=lab.digest(media(i,1)),density=den,
        count=len(lines),current=current,original=base,selected=chosen,reason=reason,projection_authority=False)
    path=Path('blind')/(IDS[i]+'.json')
    path.write_text(json.dumps(report,allow_nan=False))
    assert json.loads(path.read_bytes())==report
    print('SEALED413',IDS[i],tracks[IDS[i]]['LicenseType'],len(lines),round(den,4),reason,len(chosen),lab.digest(path),flush=True)
if sys.argv[1]=='predict':
    import torch,torchaudio
    torch.set_num_threads(2)
    bundle=torchaudio.pipelines.WAV2VEC2_ASR_BASE_960H
    model=bundle.get_model().eval()
    assert lab.digest(next((Path(torch.hub.get_dir())/'checkpoints').glob('*.pth')))==link.WEIGHTS
    vocab={c.lower():i for i,c in enumerate(bundle.get_labels())}
    Path('blind').mkdir()
    for i in range(len(IDS)):
        try:predict(i)
        except (ValueError,subprocess.CalledProcessError) as ex:print('ABSTAIN413',IDS[i],type(ex).__name__,str(ex)[:130])
else:
    for i,key in enumerate(IDS):
        path=Path('blind')/(key+'.json')
        if not path.exists():continue
        d=json.loads(path.read_bytes())
        ref=read(media(i,0))
        if [tokens(l) for l in lab.lines_for(i)]!=[tokens(t['lyrics_line']) for t in ref]:
            print('MISMATCH413',key);continue
        assert lab.digest(media(i,2))==d['text'] and d['track']==key
        for mode in ['current','original','selected']:
            e=[abs(r['start']-float(ref[r['index']]['start_time'])) for r in d[mode]]
            print('SCORE413',key,mode,len(ref),len(e),sum(v<=.5 for v in e),max(e,default=None))

            if mode=="selected" and len(e)==len(ref) and e and max(e)<=.5:
                print("QUALIFIED413",key,len(e),max(e))
                Path("qualified").mkdir(exist_ok=True)
                Path("qualified",key+".json").write_text(json.dumps(dict(**d,maximum=max(e))))
