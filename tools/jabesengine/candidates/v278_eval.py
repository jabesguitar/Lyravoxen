"""JamendoLyrics, annotated songs. Reference voice only, no backing available."""
from v278 import *
import csv
def run(mode):
    from faster_whisper import WhisperModel
    from v278_ctc import greedy,posterior,refine
    model=WhisperModel('model',device='cpu',compute_type='int8',cpu_threads=4,local_files_only=True)
    root=Path('hold')
    result={}
    tracks=['Cortez_-_Feel__Stripped_','Rxbyn_-_Bad_Side']
    if mode=='blind':tracks=['Lower_Loveday_-_Is_It_Right_','Cortez_-_Feel__Stripped_']
    for name in (tracks[:1] if mode=='blind' else tracks):
        t=time.perf_counter()
        _,x=decode(root/(name+'.mp3'))
        lines=[l for l in (root/(name+'.txt')).read_text().splitlines() if clean(l)]
        segs,_=model.transcribe(x,language='en',word_timestamps=True,beam_size=1,temperature=0,condition_on_previous_text=False,vad_filter=False)
        words=[[w.word,w.start,w.end,w.probability] for s in segs for w in s.words or []]
        pred={i:(s,e,v) for i,(s,e,v) in lattice(lines,words).items() if v>=.76}
        if mode=='refined':
            root_en=Path('en')
            chars=greedy(posterior(x,root_en,'model_quantized.onnx'),root_en)
            pred={i:(*refine(chars,lines[i-1],s,e),v) for i,(s,e,v) in pred.items()}
        if mode=='blind':
            train=json.loads(Path('results/baseline_holdout.json').read_text())
            bias=-float(np.median([d[k] for song in train.values() for d in song['details'] for k in ('start_error','end_error')]))
            corrected={i:(s+bias,e+bias,v) for i,(s,e,v) in pred.items() if 0<=s+bias<e+bias<=len(x)/SR}
        elapsed=time.perf_counter()-t
        # Load independent labels only AFTER predictions are frozen.
        with (root/(name+'.csv')).open() as f:truth=list(csv.DictReader(f))
        assert [clean(x) for x in lines]==[clean(r['lyrics_line']) for r in truth],(name,len(lines),len(truth))
        other=[l for l in (root/(tracks[1-tracks.index(name)]+'.txt')).read_text().splitlines() if clean(l)]
        wrong=sum(v>=.76 for s,e,v in lattice(other,words).values())
        detail=[dict(i=i,score=v,start_error=s-float(truth[i-1]['start_time']),end_error=e-float(truth[i-1]['end_time'])) for i,(s,e,v) in pred.items()]
        def summary(which):
            err=np.abs([d[which+'_error'] for d in detail])
            return dict(median=float(np.median(err)),p95=float(np.percentile(err,95)),within250=int(sum(err<=.25)),within500=int(sum(err<=.5)))
        result[name]=dict(n=len(lines),duration=len(x)/SR,seconds=elapsed,count=len(pred),wrong_song_hits=wrong,
          start=summary('start'),end=summary('end'),both250=sum(max(abs(d['start_error']),abs(d['end_error']))<=.25 for d in detail),
          hashes={ext:digest(root/(name+'.'+ext)) for ext in ['txt','mp3','csv']})
        if mode=='blind':
            result[name]['bias']=bias
            for k in ('start','end'):
                err=np.abs([d[k+'_error']+bias for d in detail if d['i'] in corrected])
                result[name]['adjusted_'+k]=dict(n=len(err),within250=int(sum(err<=.25)),median=float(np.median(err)),p95=float(np.percentile(err,95)))
            result[name]['adjusted_both250']=sum(max(abs(d['start_error']+bias),abs(d['end_error']+bias))<=.25 for d in detail if d['i'] in corrected)
        print(name,result[name],flush=True);result[name]['details']=detail
        Path('results/'+mode+'.json').write_text(json.dumps(result,indent=2))
if __name__=='__main__':
    if sys.argv[1] not in ('blind','refined','baseline_holdout'):raise ValueError()
    run(sys.argv[1])
