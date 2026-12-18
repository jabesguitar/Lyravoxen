"""Generated chord sequences with known offsets. No music recognition claims."""
import numpy as np
from v107_chroma import rank,chroma

def synth(roots,shift,beats):
    frames=[]
    for r,n in zip(roots,beats):
        t=np.arange(5512*n)/22050
        x=sum(np.sin(2*np.pi*440*2**((r+shift+k-12)/12)*t) for k in [0,4,7])
        frames.append(x*np.hanning(len(t)))
    return np.concatenate(frames).astype("f")


def main():
    rng=np.random.default_rng(7821)
    variants=[(False,False),(False,True),(True,False),(True,True)]
    totals=np.zeros(len(variants),int)
    negatives=wrong=0
    for i in range(24):
        seq=rng.integers(0,12,(4,18))
        catalog={j:chroma(synth(s,0,[3]*18)) for j,s in enumerate(seq)}
        key=i%4
        q=chroma(synth(seq[key,3:15],(i%5)-2,rng.integers(2,5,12)))
        for j,(oti,sub) in enumerate(variants):
            h=rank(q,catalog,oti,sub)
            totals[j]+=int(h is not None and h["reference"]==key)
            if j==3 and h and h["reference"]!=key:
                wrong+=1
        negatives+=int(rank(chroma(synth(rng.integers(0,12,12),0,[3]*12)),catalog) is not None)
        assert rank(q,{"one":catalog[key],"duplicate":catalog[key]}) is None
    print("DTW, subseq, OTI+DTW, OTI+subseq",totals,"wrong",wrong,"unrelated accepted",negatives)
    assert not negatives and not wrong

if __name__=="__main__":
    main()
