"""Offline, bounded evidence only. No remote media access or automatic publication."""
import json, math, re, sys, unicodedata
from pathlib import Path
from statistics import median

def tokens(s):
    return re.findall('[a-z0-9]+',unicodedata.normalize('NFKD',s.casefold()).encode('ascii','ignore').decode())

def require(ok,reason):
    if not ok: raise ValueError(reason)

def transfer(source,target):
    from scipy.io import wavfile
    from scipy.signal import resample_poly
    from shared_backing_matcher import prepare
    from v98_verified_backing import VerifiedBackingMatcher
    def read(path):
        sr,x=wavfile.read(path)
        require(sr==16000 and x.ndim==1 and x.dtype.name=='int16' and 12*sr<=len(x)<=600*sr,'pcm')
        return prepare(resample_poly(x.astype(float)/32768,441,320),22050)
    x,y=read(source),read(target)
    matcher=VerifiedBackingMatcher(y)
    matches=[]
    # Non-overlapping discovery and held-out windows. Never infer through an edit.
    for start in range(0,int(len(x)/4410)-5,6):
        hit=matcher.match(x,start)
        if hit: matches.append(hit)
    require(len(matches)>=3,'insufficient shared accompaniment')
    offsets=[h['playbackStart']-h['referenceStart'] for h in matches]
    require(max(offsets)-min(offsets)<.12,'inconsistent offsets')
    return median(offsets),matches

def draft(req,source,target):
    video,reference=req['video'],req['reference']
    require(all(re.fullmatch('[A-Za-z0-9_-]{11}',s) for s in (video,reference)),'id')
    duration=req['duration']
    require(0<duration<=600 and abs(req['targetDuration']-duration)<.75,'target duration')
    words=[]
    for w in req['words']:
        a,b=w['start'],w['end']
        require(0<=a<b<=600 and (not words or a>=words[-1][1]),'asr order')
        k=tokens(w['text'])
        if k: words.append((''.join(k),a,b))
    require(6<=len(words)<=5000,'missing vocal words')
    lines=[]
    for card in req['cards']:
        require(0<=card['start']<card['end']<=duration+.5,'screen interval')
        for line in card['text'].splitlines():
            key=tokens(line)
            if not key: continue
            if lines and key==lines[-1][0] and card['start']<=lines[-1][3]+2:
                lines[-1][3]=card['end']
            else: lines.append([key,line.strip(),card['start'],card['end']])
    if not lines:
        # Untimed independent lyrics may be used without a screen or a saved timeline.
        # Missing screen bounds offer no disambiguation of repeated occurrences.
        lines=[[tokens(line),line.strip(),0,duration] for line in req.get('plain',[]) if tokens(line)]
    require(2<=len(lines)<=400,'structure')
    if video!=reference:
        require(source!=target,'unverified pair')
        delta,hits=transfer(source,target)
    else:
        require(source==target,'wrong recording')
        delta,hits=0,[]
    phrases=[]
    keys=[w[0] for w in words]
    for k,line,left,right in lines:
        if not 3<=len(k)<=35: continue
        # OCR bounds disambiguate occurrences only. Both endpoints come from ASR.
        options=[]
        for i in range(len(keys)-len(k)+1):
            if keys[i:i+len(k)]!=k:continue
            a,b=words[i][1],words[i+len(k)-1][2]
            if not .35<=b-a<=18 or not 0<=a+delta<b+delta<=duration:continue
            if any(words[j+1][1]-words[j][2]>2.5 for j in range(i,i+len(k)-1)):continue
            if not left-6<=a+delta<=right+6:continue
            if hits and any(not any(h['referenceStart']<=t<=h['referenceEnd'] for h in hits)
                            for t in (a,b)):continue
            options.append((a+delta,b+delta))
        if len(options)!=1:continue
        a,b=options[0]
        require(not phrases or a>=phrases[-1]['end'],'order or reuse')
        phrases.append(dict(start=a,end=b,text=line))
    require(len(phrases)>=2 and len({tuple(tokens(p['text'])) for p in phrases})>=2,'insufficient unique matches')
    return dict(video=video,reference=reference,duration=duration,revision=req['revision'],
        phrases=phrases,lines=len(lines),anchors=hits,offset=delta,kind='whisper_words_review',
        projection_authority=False)

if __name__=='__main__':
    try:
        req=json.load(sys.stdin)
        result=draft(req,Path(sys.argv[1]),Path(sys.argv[2]))
        print(json.dumps(result,allow_nan=False))
    except ValueError as e:
        print(str(e)[:100],file=sys.stderr)
        sys.exit(2)
