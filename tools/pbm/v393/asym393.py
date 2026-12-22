"""Selective review only. Non-symmetric repeated blocks and abstention on timing disagreement."""
from vocal390 import tokens

def blocks(lines):
    # Maximal, non-overlapping exact runs, even after a solo or an omitted verse.
    keys=[tuple(tokens(s)) for s in lines]
    if len(keys)>400:raise ValueError('bound')
    for a in range(len(keys)-1):
        for b in range(a+2,len(keys)-1):
            if a and keys[a-1]==keys[b-1]:continue
            length=0
            while b+length<len(keys) and a+length<b and keys[a+length] and keys[a+length]==keys[b+length]:
                length+=1
            if length>=2 and len(set(keys[a:a+length]))>=2:
                yield a,b,length

def select(lines,base,current):
    if not 2<=len(lines)==len(base)==len(current)<=400:raise ValueError('shape')
    for rows in (base,current):
        end=0
        for i,r in enumerate(rows):
            if not (r['index']==i and end<=r['start']<r['end']<=600 and 0<=r['support']<=1.00001):
                raise ValueError('order')
            end=r['end']
    # Related views are not independent measurements. Keep only actually observed onsets.
    picked={i:r for i,r in enumerate(current) if abs(r['start']-base[i]['start'])<=.25
            and min(r['support'],base[i]['support'])>=.2}
    spans=list(blocks(lines))
    promoted={}
    for a,b,length in spans:
        pairs=[(a+j,b+j) for j in range(length) if a+j in picked and b+j in picked]
        if len(pairs)<3:continue
        for left,right in [(a+j,b+j) for j in range(length)]:
            if (left in picked)==(right in picked):continue
            # Two-sided local span only, no extrapolation over an unseen section.
            lo=[u for u in pairs if u[0]<left];hi=[u for u in pairs if u[0]>left]
            if not lo or not hi:continue
            (l0,r0),(l1,r1)=lo[-1],hi[0]
            slope=(picked[r1]['start']-picked[r0]['start'])/(picked[l1]['start']-picked[l0]['start'])
            if not .9<=slope<=1.1:continue
            k=right if left in picked else left
            options={}
            for row in [current[k],base[k]]:
                if row['support']<.2:continue
                u=picked[left] if left in picked else row
                v=picked[right] if right in picked else row
                if abs((u['start']-picked[l0]['start'])*slope-(v['start']-picked[r0]['start']))<=.25:
                    options[row['start']]=row
            if len(options)==1:promoted.setdefault(k,{}).update(options)
    recovered=[]
    for k,options in sorted(promoted.items()):
        if len(options)!=1:continue
        r=next(iter(options.values()))
        if any((i<k and other['end']>r['start']) or (i>k and other['start']<r['end']) for i,other in picked.items()):continue
        picked[k]=r
        recovered.append(k)
    return dict(rows=[picked[i] for i in sorted(picked)],spans=[list(span) for span in spans],recovered=recovered,
                abstained=sorted(set(range(len(lines)))-picked.keys()),projection_authority=False)

if __name__=='__main__':
    from pathlib import Path
    import json,hashlib,sys
    root=Path(sys.argv[1])
    for i in range(3):
        data=json.loads((root/'results'/f'{i}.json').read_bytes())
        plain=(root/f'{i}.txt').read_bytes()
        assert hashlib.sha256(plain).hexdigest()==data['text']
        lines=[s for s in plain.decode('utf-8-sig').splitlines() if tokens(s)]
        result=select(lines,data['base'],data['current'])
        result.update(track=data['track'],text=data['text'],pcm=data['pcm'])
        path=root/f'{i}.review.json'
        path.write_text(json.dumps(result,allow_nan=False))
        print('ASYM393',i,len(result['spans']),len(result['rows']),len(lines),result['recovered'],hashlib.sha256(path.read_bytes()).hexdigest())
