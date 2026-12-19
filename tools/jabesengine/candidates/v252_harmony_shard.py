"""Independent generated harmonic-arrangement stress matrix, no external music."""
import json,sys,time
import numpy as np
from v243_harmony_identification import Candidate,rank
def arrange(seq,rng,tempo=1.,shift=0,jitter=0,bass=True):
    frames=[]
    for root in seq:
        x=np.zeros((2,12));root=(root+shift)%12
        x[0,[(root+i)%12 for i in (0,4,7)]]=1
        if bass:x[1,root]=1
        count=max(2,round(5*tempo)+(int(rng.integers(-jitter,jitter+1)) if jitter else 0))
        frames.extend([x.copy() for _ in range(count)])
    return np.asarray(frames)
def main(shard):
    rng=np.random.default_rng(190612+shard);rows=[]
    for case in range(48):
        seq=rng.integers(0,12,size=14).tolist()
        # distinct negative, or deliberately identical chord progression
        other=seq.copy() if case%4==0 else rng.integers(0,12,size=14).tolist()
        ref=arrange(seq,rng);neg=arrange(other,rng)
        tempo=(.9,1.,1.1)[case%3];shift=(case+shard)%12
        q=arrange(seq[1:-1],rng,tempo,shift,case%2,case%3!=0)
        st=time.perf_counter()
        result=rank(q,[Candidate("expected","original-generated-A",ref),Candidate("rival","original-generated-B",neg)])
        rows.append(dict(case=case,ambiguous=case%4==0,tempo=tempo,shift=shift,bass=case%3!=0,proposal=result["composition_candidate"],reason=result["reason"],ms=(time.perf_counter()-st)*1000))
    pos=[r for r in rows if not r["ambiguous"]];amb=[r for r in rows if r["ambiguous"]]
    out=dict(schema="lyravoxen-v252-kaggle-harmony",shard=shard,synthetic=True,wpf_executed=False,real_audio=False,cases=len(rows),
        correct=sum(r["proposal"]=="expected" for r in pos),wrong=sum(r["proposal"]=="rival" for r in pos),
        ambiguous_rejected=sum(r["proposal"] is None for r in amb),ambiguous_total=len(amb),rows=rows)
    from pathlib import Path
    Path("/kaggle/working/v252-harmony.json").write_text(json.dumps(out))
    print("V252_RESULT",json.dumps({k:v for k,v in out.items() if k!="rows"}))
if __name__=="__main__":main(int(sys.argv[1]))
