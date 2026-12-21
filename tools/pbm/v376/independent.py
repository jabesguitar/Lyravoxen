"""Unprompted vocal cross-check. Counts only, no transcript or cue export."""
from collections import Counter
import numpy as np
from difflib import SequenceMatcher
from v105_follow import tokens
from v120_review import mask,onset

def listen(model,wave):
    segments,_=model.transcribe(wave[:60*16000],language="pt",beam_size=4,temperature=0,
                                word_timestamps=True,condition_on_previous_text=False,
                                vad_filter=False,no_speech_threshold=.6)
    return [(token,w.start,w.end,w.probability) for seg in segments for w in seg.words or ()
            for token in tokens(w.word)]

def locate(words,text,lo,hi):
    key=tokens(text)
    if len(key)<3:return None,"short"
    paths=[]
    for i,row in enumerate(words):
        if not lo<=row[1]<hi:continue
        for n in range(max(3,len(key)-2),len(key)+3):
            seq=words[i:i+n]
            if len(seq)!=n or seq[-1][2]>hi or not .45<=seq[-1][2]-row[1]<=12:continue
            rendered=[w[0] for w in seq]
            if any(b[1]-a[2]>1.2 for a,b in zip(seq,seq[1:])):continue
            lexical=SequenceMatcher(None,key,rendered,autojunk=False).ratio()
            chars=SequenceMatcher(None,"".join(key),"".join(rendered),autojunk=False).ratio()
            paths.append((.5*lexical+.5*chars,row[1],seq[-1][2],float(np.median([w[3] for w in seq]))))
    if not paths:return None,"empty"
    score,a,b,confidence=max(paths)
    if score<.82 or confidence<.45:return None,"weak"
    if any(s>=score-.10 and (e<=a or t>=b) for s,t,e,c in paths):return None,"repeat"
    return (a,b),"pass"

def independent(model,voice,music):
    residual=mask(voice,music).astype("f")
    return [listen(model,v) for v in (voice,residual)],onset(voice,music)

def review(evidence,lines,old):
    views,entrance=evidence
    found=dict(old)
    stats=Counter()
    for i,line in enumerate(lines):
        before=max([b for k,(a,b) in old.items() if k<i],default=1.)
        after=min([a for k,(a,b) in old.items() if k>i],default=60.)
        matches=[]
        for v in views:
            hit,reason=locate(v,line,before,after)
            stats[reason]+=1
            if hit:matches.append(hit)
        if len(matches)!=2:continue
        if np.max(np.ptp(matches,axis=0))>.35:stats["disagreement"]+=1;continue
        a,b=map(float,np.median(matches,axis=0))
        if i==0:
            if abs(a-entrance)>.35:stats["onset"]+=1;continue
            a=entrance
        if not 1<=a<b or b-a<.45:continue
        if i in old:
            stats["agreed_prior" if max(abs(a-old[i][0]),abs(b-old[i][1]))<=.35 else "prior_difference"]+=1
        elif all((k<i and end<=a) or (k>i and start>=b) for k,(start,end) in found.items()):
            # A second matched phrase must already establish the text identity.
            if len(old)>=2:found[i]=(a,b)
            else:stats["missing_context"]+=1
    return found,dict(stats)
