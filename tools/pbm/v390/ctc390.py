"""Monotone full-text CTC alignment. No caption times, interpolation or reference clock."""
import json
from pathlib import Path
import unicodedata
import numpy as np

def align(logp,blank,vocab,lines,*,bounded=True,frame_cost=.08,edge_credit=1,separator=True,onset_bands=None):
    if not 2<=len(lines)<=400 or not np.isfinite(logp).all():raise ValueError('input')
    seq=[]; offsets=[]
    for line in lines:
        if seq and separator:seq.append(vocab['|'])
        offsets.append(len(seq))
        for word in line.split():
            letters=[]
            for c in word.casefold():
                if not c.isalpha():continue
                if c not in vocab:c=unicodedata.normalize('NFD',c)[0]
                if c not in vocab:raise ValueError('alphabet')
                letters.append(vocab[c])
            if not letters:continue
            if len(seq)>offsets[-1]:seq.append(vocab['|'])
            seq.extend(letters)
        if len(seq)==offsets[-1]:raise ValueError('empty line')
    T=len(logp)
    n=2*len(seq)+1
    if len(seq)>T or T*n>95000000:raise ValueError('bounds')
    ids=np.full(n,blank,dtype=np.int32);ids[1::2]=seq
    can_skip=np.zeros(n,dtype=bool)
    can_skip[2:]=(ids[2:]!=blank)&(ids[:-2]!=ids[2:])
    route=np.zeros((T,n),np.uint8)
    best=np.full(n,-np.inf,dtype=np.float32);best[0]=0
    # Free leading/trailing non-lyric frames and inter-line blanks.
    # Discourage stretching a syllable over an instrumental break.
    penalty=np.full(n,frame_cost if bounded else 0,dtype=np.float32)
    penalty[np.array(offsets)*2]=0
    penalty[-1]=0
    # Research-only constraint on first letter transitions, never create a time.
    # Blank dwell and continuation of the same letter remain possible.
    bands=[]
    for line,(a,b) in (onset_bands or {}).items():
        if not (0<=line<len(offsets) and 0<=a<=b<T):raise ValueError('onset band')
        bands.append((2*offsets[line]+1,a,b))
    for t,x in enumerate(logp):
        nxt=best.copy()
        take=best[:-1]>best[1:]
        nxt[1:]=np.maximum(best[:-1],best[1:])
        route[t,1:]=take
        jump=can_skip[2:]&(best[:-2]>nxt[2:])
        nxt[2:]=np.where(jump,best[:-2],nxt[2:])
        route[t,2:][jump]=2
        for state,a,b in bands:
            if not a<=t<=b:
                nxt[state]=best[state]
                route[t,state]=0
        best=nxt+x[ids]-penalty
        if bounded:
            bonus=edge_credit*(x.max()-x[blank])
            best[0]+=bonus
            best[-1]+=bonus
    j=n-1 if best[-1]>=best[-2] else n-2
    if not np.isfinite(best[j]):raise ValueError('unreachable')
    first=np.full(len(seq),-1);last=first.copy();peak=np.zeros(len(seq))
    for t in reversed(range(T)):
        if j%2:
            k=j//2
            first[k]=t
            if last[k]<0:last[k]=t
            peak[k]=max(peak[k],np.exp(logp[t,seq[k]]))
        j-=int(route[t,j])
    if j or min(first)<0:raise ValueError('trace')
    result=[]
    for i,a in enumerate(offsets):
        b=offsets[i+1]-int(separator) if i+1<len(offsets) else len(seq)
        result.append(dict(index=i,start=float(first[a]*.02),end=float((last[b-1]+1)*.02),
             support=float(np.mean(peak[a:b])),first=float(peak[a])))
    return result

if __name__=='__main__':
    import sys,hashlib
    p=Path('fixture/choir.wav')
    with np.load('emissions.npz',allow_pickle=False) as d:
        assert str(d['wav'])==hashlib.sha256(p.read_bytes()).hexdigest()
        lines=json.loads(Path('fixture/plain.json').read_text())
        rows=align(d['logp'],int(d['blank']),json.loads(str(d['vocab'])),lines)
        baseline=align(d['logp'],int(d['blank']),json.loads(str(d['vocab'])),lines,bounded=False) if '--score' in sys.argv else []
        out=dict(method='bounded392',textSha256=hashlib.sha256(Path('fixture/plain.json').read_bytes()).hexdigest(),wav=str(d['wav']),model=str(d['model']),projection_authority=False,rows=rows)
        Path('measured.json').write_text(json.dumps(out))
        print('CTC measured',len(rows),float(np.mean([x['support'] for x in rows])))
    if '--score' in sys.argv:
        ref=json.loads(Path(__file__).with_name('mec-reference.json').read_text())
        assert out['wav']==ref['wavSha256'] and len(rows)==len(ref['starts'])
        errors=np.abs(np.array([x['start'] for x in rows])-ref['starts'])
        before=np.abs(np.array([x['start'] for x in baseline])-ref['starts'])
        print('BASE390',sum(before<=.50),np.median(before),np.percentile(before,90),max(before))
        print('AURAL392',len(errors),'median',np.median(errors),'p90',np.percentile(errors,90),'max',max(errors),'within500',int(sum(errors<=.50)))
