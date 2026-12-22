"""Offline, bounded evidence only. No remote media access or automatic publication."""
import json, math, re, sys, unicodedata
from pathlib import Path
from statistics import median

def tokens(s):
    return re.findall('[a-z0-9]+',unicodedata.normalize('NFKD',s.casefold()).encode('ascii','ignore').decode())

def require(ok,reason):
    if not ok: raise ValueError(reason)

def transfer(source,target,residual=None):
    from scipy.io import wavfile
    from scipy.signal import resample_poly
    from shared_backing_matcher import prepare
    from v98_verified_backing import VerifiedBackingMatcher
    def read(path):
        sr,x=wavfile.read(path)
        require(sr==16000 and x.ndim==1 and x.dtype.name=='int16' and 12*sr<=len(x)<=600*sr,'pcm')
        return x
    a,b=read(source),read(target)
    if residual is not None:
        sr,stereo=wavfile.read(residual)
        require(sr==16000 and stereo.ndim==2 and stereo.shape[1]==2 and stereo.dtype.name=='int16' and abs(len(stereo)-len(a))<=320,'residual pcm')
        # Off-centre accompaniment from the same locked source, no stem inference.
        a=(stereo[:,0].astype(float)-stereo[:,1].astype(float))*.5
        require(float((a*a).mean())**.5/32768>.005,'residual absent')
    def features(x):
        return prepare(resample_poly(x.astype(float)/32768,441,320),22050)
    x,y=features(a),features(b)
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

def consensus(groups, size):
    """Only matches shared by every maximum-cardinality monotone chain.
    Each group consumes at most one line. Word spans are half-open.
    """
    def ranks(reverse):
        tree=[0]*(size+2)
        scores={}
        for row in (reversed(groups) if reverse else groups):
            pending=[]
            for node in row:
                _,a,b=node
                if reverse:a,b=size-b,size-a
                i=a+1
                rank=1
                while i:
                    rank=max(rank,tree[i]+1)
                    i-=i&-i
                scores[node]=rank
                pending.append((b+1,rank))
            for i,rank in pending:
                while i<len(tree):
                    tree[i]=max(tree[i],rank)
                    i+=i&-i
        return scores
    forward,backward=ranks(False),ranks(True)
    length=max(forward.values(),default=0)
    levels=[[] for _ in range(length)]
    for node,r in forward.items():
        if r+backward[node]-1==length:levels[r-1].append(node)
    return [level[0] for level in levels if len(level)==1]


def phonetic420(word):
    # PT-BR conservative spelling equivalences. No edit-distance guessing.
    s=re.sub('qu(?=[ei])','k',word)
    s=re.sub('c(?=[ei])','s',s).replace('ch','x').replace('c','k')
    s=re.sub('^h','',s).replace('ss','s')
    s=re.sub('e$','i',s)
    return re.sub('o$','u',s)

def secondary420(lines,words,duration):
    # Same local recording only. Preserve actual token endpoints and gaps.
    # Two independent long lines with unique, ordered spans are mandatory.
    index={}
    for i,(word,a,b) in enumerate(words):
        index.setdefault(word[:1],[]).append(i)
    groups=[];budget=0
    for row,(key,text,left,right) in enumerate(lines):
        joined=''.join(key)
        if not 3<=len(key)<=35 or not 12<=len(joined)<=220:continue
        wanted=''.join(map(phonetic420,key))
        if len(wanted)<11:continue
        options=[]
        for i in sorted(set(index.get(key[0][:1],[])+index.get('h',[])+index.get(wanted[:1],[]))):
            raw=phon=''
            a=words[i][1]
            if not left-6<=a<=right+6:continue
            for j in range(i,min(i+40,len(words))):
                budget+=1
                if budget>400000:raise ValueError('secondary budget')
                w,t,b=words[j]
                if b-a>18 or b>duration or (j>i and t-words[j-1][2]>2.5):break
                raw+=w;phon+=phonetic420(w)
                if not joined.startswith(raw) and not wanted.startswith(phon):break
                if j-i>=2 and b-a>=.35 and (raw==joined or phon==wanted):
                    options.append((row,i,j+1))
        groups.append(options)
    chain=consensus(groups,len(words))
    phrases=[dict(text=lines[r][1],start=words[i][1],end=words[j-1][2]) for r,i,j in chain]
    require(len({''.join(map(phonetic420,tokens(p['text']))) for p in phrases})>=2,'insufficient unique matches')
    return phrases

def supplement431(exact,ctc,lines,duration):
    """Conservative union by occurrence, never replace an accepted word anchor.
    At least two agreeing CTC anchors are required; additions must be bracketed.
    """
    known={row['index']:row for row in exact}
    if len(known)!=len(exact) or len(known)<2:return None
    offered={}
    for row in ctc:
        i=row['index']
        if type(i)!=int or not 0<=i<len(lines) or i in offered or row['text']!=lines[i][1]:
            return None
        if not 0<=row['start']<row['end']<=duration:return None
        offered[i]=row
    common=sorted(known.keys() & offered.keys())
    if len(common)<2 or any(abs(known[i]['start']-offered[i]['start'])>.5 or
                            abs(known[i]['end']-offered[i]['end'])>.5 for i in common):
        return None
    additions={}
    for i,r in offered.items():
        if i in known or not common[0]<i<common[-1]:continue
        a=max(k for k in common if k<i)
        b=min(k for k in common if k>i)
        if known[a]['end']<=r['start']<r['end']<=known[b]['start']:
            additions[i]=r
    if not additions:return None
    joined=[r for _,r in sorted({**known,**additions}.items())]
    if any(a['end']>b['start'] for a,b in zip(joined,joined[1:])):return None
    return joined

def draft(req,source,target,residual=None):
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
    require(len(words)<=5000,'missing vocal words')
    # Empty/short ASR can still be reviewed by a provisioned, audio-bound CTC cache.
    # No cross-recording or screen-only fallback is permitted here.
    ctc_only=len(words)<6
    lines=[]
    last_card=-1
    for card in req['cards']:
        require(card['start']>=last_card,'card order')
        last_card=card['start']
        require(0<=card['start']<card['end']<=duration+.5,'screen interval')
        for line in card['text'].splitlines():
            key=tokens(line)
            if not key: continue
            if lines and key==lines[-1][0] and card['start']<=lines[-1][3]+2:
                lines[-1][3]=card['end']
            else: lines.append([key,line.strip(),card['start'],card['end']])
    # A partial caption sequence must not silently replace the full manual
    # lyric. Keep screen bounds only when every occurrence agrees in order.
    registered=[(tokens(line),line.strip()) for line in req.get('plain',[]) if tokens(line)]
    if registered:
        if [l[0] for l in lines]==[q[0] for q in registered]:
            for l,q in zip(lines,registered):l[1]=q[1]
        else:
            lines=[]
    if not lines:
        # Untimed independent lyrics may be used without a screen or a saved timeline.
        # Missing screen bounds offer no disambiguation of repeated occurrences.
        lines=[[tokens(line),line.strip(),0,duration] for line in req.get('plain',[]) if tokens(line)]
    require(2<=len(lines)<=400,'structure')
    def ctc_result(rows):
        return dict(video=video,reference=reference,duration=duration,revision=req['revision'],
            phrases=rows,lines=len(lines),kind='ctc_review',segmented=False,projection_authority=False)
    if ctc_only:
        require(req.get('localReview420') is True and video==reference and registered and
                source==target and residual is None and isinstance(source,Path) and source.is_file(),'missing vocal words')
        from ctc424 import local
        rows=local(source,[line[1] for line in lines],duration,required=True)
        require(bool(rows),'missing vocal words')
        return ctc_result(rows)
    regions=[]
    residual_used=False
    if video!=reference:
        require(source!=target,'unverified pair')
        try:
            delta,hits=transfer(source,target)
        except ValueError as exc:
            if str(exc)=='insufficient shared accompaniment' and residual is not None:
                # Never use residual to override a known inconsistent clock or a successful mono result.
                delta,hits=transfer(source,target,residual)
                residual_used=True
            else:
                if str(exc)!='inconsistent offsets' or req.get('allowSegments') is not True:raise
                from scipy.io import wavfile
                from segments392 import regions as discover
                # A changing clock is a reason to investigate, never to interpolate.
                regions=discover(wavfile.read(source)[1],wavfile.read(target)[1])
                require(len(regions)>=2,'unverified edit')
                delta,hits=None,[]
    else:
        require(source==target and residual is None,'wrong recording')
        delta,hits=0,[]
    phrases=[]
    keys=[w[0] for w in words]
    starts={}
    for i,key in enumerate(keys):starts.setdefault(key,[]).append(i)
    groups=[]
    count=0
    last_unique=0
    from collections import Counter
    multiplicity=Counter(tuple(line[0]) for line in lines)
    def offset(a,b):
        if regions:
            candidates=[r['offset'] for r in regions if r['start']<=a<b<=r['end']]
            return candidates[0] if len(candidates)==1 else None
        if hits:
            edge=a
            for h in hits:
                if h['referenceStart']>edge:break
                edge=max(edge,h['referenceEnd'])
                if edge>=b:return delta
            return None
        return delta
    for row,(k,line,left,right) in enumerate(lines):
        if not 3<=len(k)<=35: continue
        # OCR bounds disambiguate occurrences only. Both endpoints come from ASR.
        options=[]
        for i in starts.get(k[0],()):
            if keys[i:i+len(k)]!=k:continue
            a,b=words[i][1],words[i+len(k)-1][2]
            shift=offset(a,b)
            if shift is None or not .35<=b-a<=18 or not 0<=a+shift<b+shift<=duration:continue
            if any(words[j+1][1]-words[j][2]>2.5 for j in range(i,i+len(k)-1)):continue
            if not left-6<=a+shift<=right+6:continue
            count+=1
            require(count<=60000,'ambiguous search space')
            options.append((row,i,i+len(k)))
        if len(options)==1 and multiplicity[tuple(k)]==1:
            require(options[0][1]>=last_unique,'order or reuse')
            last_unique=options[0][2]
        groups.append(options)
    for row,i,j in consensus(groups,len(words)):
        a,b=words[i][1],words[j-1][2]
        shift=offset(a,b)
        require(not phrases or phrases[-1]['end']<=a+shift,'target overlap')
        phrases.append(dict(index=row,start=a+shift,end=b+shift,text=lines[row][1]))
    secondary=False
    if req.get('localReview420') is True and video==reference and registered and len({tuple(tokens(p['text'])) for p in phrases})<2:
        try:
            phrases=secondary420(lines,words,duration)
            secondary=True
        except ValueError as exc:
            if str(exc)!='insufficient unique matches' or not isinstance(source,Path) or not source.is_file():raise
            from ctc424 import local
            rows=local(source,[line[1] for line in lines],duration)
            if not rows:raise
            return ctc_result(rows)
    # Only supplement incomplete exact matches on the identical recording.
    # Avoid the model path entirely when exact coverage is complete.
    if (not secondary and req.get('localReview420') is True and video==reference and registered
        and 2<=len(phrases)<len(lines) and isinstance(source,Path) and source.is_file()):
        try:
            from ctc424 import local
            rows=local(source,[line[1] for line in lines],duration)
            joined=supplement431(phrases,rows,lines,duration) if rows else None
            if joined:return ctc_result(joined)
        except (ValueError,OSError,ImportError,RuntimeError,KeyError):
            pass # Optional specialist failure cannot erase existing exact review.
    # Preserve the legacy output contract when no supplementary evidence was accepted.
    if not secondary:
        phrases=[{k:v for k,v in row.items() if k!='index'} for row in phrases]
    require(len(phrases)>=2 and len({tuple(tokens(p['text'])) for p in phrases})>=2,'insufficient unique matches')
    return dict(video=video,reference=reference,duration=duration,revision=req['revision'],
        phrases=phrases,lines=len(lines),anchors=hits,regions=regions,offset=delta,segmented=bool(regions),kind='residual_review' if residual_used else 'phonetic_review' if secondary else 'whisper_words_review',
        projection_authority=False)

if __name__=='__main__':
    try:
        req=json.load(sys.stdin)
        result=draft(req,Path(sys.argv[1]),Path(sys.argv[2]),Path(sys.argv[3]) if len(sys.argv)==4 else None)
        print(json.dumps(result,allow_nan=False))
    except ValueError as e:
        print(str(e)[:100],file=sys.stderr)
        sys.exit(2)
