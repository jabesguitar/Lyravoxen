"""Public-domain historical hymn scores; symbolic test, not actual YouTube audio.
Remove highest distinct note from query frames to imitate accompaniment.
"""
import io,json,hashlib,urllib.request,urllib.parse,time
from pathlib import Path
import mido,numpy as np
from v243_harmony_identification import Candidate,rank
SOURCES=[
("tullar","https://hymnary.org/media/fetch/109222/hymnary/audio/CYBER/mid/f/a/c/face_to_face_with_Christ_my_Savior.mid?dl=1","https://hymnary.org/hymn/CYBER/1406"),
("stebbins","https://hymnary.org/media/fetch/122730/hymnary/audio/CYBER/mid/s/i/l/silver_cord.mid?dl=1","https://hymnary.org/hymn/CYBER/5938")]
def get(url):
    with urllib.request.urlopen(urllib.request.Request(url,headers={"User-Agent":"LYRAVOXEN-hymn-research/1.0"}),timeout=20) as f:
        if urllib.parse.urlparse(f.geturl()).hostname not in ("hymnary.org","www.hymnary.org"):raise ValueError("redirect")
        raw=f.read(1000001)
    if len(raw)>1000000 or not raw.startswith(b"MThd"):raise ValueError("not bounded MIDI")
    return raw
def extract(raw,remove=False):
    midi=mido.MidiFile(file=io.BytesIO(raw));step=midi.ticks_per_beat/4
    notes={};intervals=[];t=0
    for m in mido.merge_tracks(midi.tracks):
        t+=m.time
        if m.type not in ("note_on","note_off") or m.channel==9:continue
        key=(m.channel,m.note)
        if m.type=="note_on" and m.velocity:
            if key in notes:intervals.append((notes[key],t,m.note))
            notes[key]=t
        elif key in notes:intervals.append((notes.pop(key),t,m.note))
    n=min(1320,int(np.ceil(t/step)))
    out=np.zeros((n,2,12))
    for i in range(n):
        x=(i+.5)*step
        active=sorted({p for a,b,p in intervals if a<=x<b})
        if remove and len(active)>1:active=active[:-1]
        if not active:continue
        for p in active:out[i,0,p%12]+=1
        out[i,1,active[0]%12]=1
    return out
def main():
    refs=[];targets=[];provenance=[]
    for name,url,source in SOURCES:
        raw=get(url);x=extract(raw);y=extract(raw,True)
        refs.append(Candidate(name,source,x));targets.append((name,y))
        provenance.append(dict(id=name,source=source,url=url,sha256=hashlib.sha256(raw).hexdigest(),bytes=len(raw),frames=len(x)))
    rows=[]
    for name,x in targets:
        # fixed contiguous window, avoid cherry-picking by scoring all windows.
        for start in range(0,max(0,len(x)-63),64):
            q=x[start:start+64]
            for shift in (0,5):
                st=time.perf_counter();r=rank(np.roll(q,shift,axis=2),refs)
                rows.append(dict(expected=name,start=start,shift=shift,proposal=r["composition_candidate"],reason=r["reason"],margin=r["margin"],ms=(time.perf_counter()-st)*1000))
    a=sum(x["proposal"]==x["expected"] for x in rows);w=sum(x["proposal"] is not None and x["proposal"]!=x["expected"] for x in rows)
    result=dict(symbolic_score=True,real_youtube_audio=False,independent_arrangements=False,lead_removed=True,cases=len(rows),correct=a,wrong=w,abstain=len(rows)-a-w,rows=rows,provenance=provenance)
    print("V243_PILOT "+json.dumps({k:v for k,v in result.items() if k!="rows"},allow_nan=False),flush=True)
    Path("evidence/harmony-pilot.json").write_text(json.dumps(result,indent=2,allow_nan=False))
    # Keep threshold failures visible. No promotion on wrong ID or zero useful coverage.
    return int(w!=0 or a==0)
if __name__=="__main__":raise SystemExit(main())
