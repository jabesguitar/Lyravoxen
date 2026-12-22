"""Development experiment. Only isolated weak spots bounded by two accepted spans.
No access to evaluation files during prediction. Never grant projection authority."""
from pathlib import Path
import json,hashlib,sys,csv,subprocess
from statistics import median
SHA={'1465148':'870688821e445f37cbf86014cfd42e3ed80c8ba1c3c7800cad8acc26048312ea',
     '1530532':'468431750e360871aea968865b2c9856faa66a3c8a214f88273d3fcbf03e2a38',
     '1144143':'ddce4f3a0ff09f5b6afb29111b3005ff3c17c962cdfc81a5060b51b66dab88d1',
     '1492699':'2f3052e1fca1f5c839c1418278e3946e5c9cee1a57ed12aa974482e7090b6aac'}
def gate(d):
    rows=d['current']
    if d['projection_authority'] or len(rows)!=d['count'] or not 2<=len(rows)<=400:raise ValueError('scope')
    chosen={r['index']:r for r in d['selected']}
    if len(chosen)<2 or median(r['support'] for r in rows)<.1:return []
    if d['reason']=='center':return d['selected']
    added={}
    for i,r in enumerate(rows):
        if i in chosen or r['support']<.2 or r['first']<.02:continue
        left=next((chosen[j] for j in range(i-1,i-5,-1) if j in chosen),None)
        right=next((chosen[j] for j in range(i+1,i+5) if j in chosen),None)
        if not left or not right or right['index']-left['index']>4:continue
        if left['support']<.25 or right['support']<.25:continue
        if not left['end']<=r['start']<r['end']<=right['start']:continue
        if abs(left['start']-rows[left['index']]['start'])>.25 or abs(right['start']-rows[right['index']]['start'])>.25:continue
        added[i]=r
    out=[v for _,v in sorted((chosen|added).items())]
    if any(a['end']>b['start'] for a,b in zip(out,out[1:])):raise ValueError('overlap')
    return out
if __name__=='__main__':
    for key,sha in SHA.items():
        p=Path(__file__).with_name(key+'.json')
        assert hashlib.sha256(p.read_bytes()).hexdigest()==sha
        d=json.loads(p.read_bytes())
        dest=Path(key+'.results')
        if sys.argv[1]=='predict':
            result=gate(d)
            dest.write_text(json.dumps(dict(track=key,rows=result,projection_authority=False),allow_nan=False))
            print('RECOVER398',key,len(d['selected']),len(result),hashlib.sha256(dest.read_bytes()).hexdigest())
        else:
            name={'1465148':'Avercage_-_Embers','1530532':'The.madpix.project_-_One_Way_Street','1144143':'JASON_MILLER_-_CROWD_PLEASER','1492699':'LUNABLIND_-_Vision__Radio_Edit_'}[key]
            url='https://huggingface.co/datasets/jamendolyrics/jamendolyrics/resolve/de188c963fd4539bc769b3feb83582e5a9595e36/annotations/lines/'+name+'.csv'
            raw=subprocess.check_output(['curl','--proto','=https','-fsSL','--max-time','45','--retry','2',url])
            ref=list(csv.DictReader(raw.decode('utf-8-sig').splitlines()))
            assert len(ref)==d['count']
            for mode,rows in [('previous',d['selected']),('test',json.loads(dest.read_bytes())['rows'])]:
                e=[abs(r['start']-float(ref[r['index']]['start_time'])) for r in rows]
                print('SCORE398',key,mode,len(rows),sum(x<=.5 for x in e),max(e,default=None))
