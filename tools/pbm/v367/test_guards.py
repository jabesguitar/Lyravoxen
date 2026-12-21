"""Controlled guard tests for the distributed expert. No application or human labels."""
from fractions import Fraction
import numpy as np
from scipy.signal import resample_poly
from short_worker import consensus, crosses_edit, prepare, SR


def run():
    rng = np.random.default_rng(765)
    x = rng.normal(0,.09,32*22050)
    intervals = {str(i):(i,i+1.2) for i in range(1,30,2)}
    source = prepare(x,22050)
    for label,y in (
        ("reversed",x[::-1]),("unrelated",rng.normal(0,.09,len(x))),
        ("silent",np.zeros_like(x)),("different_halves",np.r_[x[:len(x)//2],np.zeros(22050),x[len(x)//2:]])
    ):
        rows,diag = consensus(source,prepare(y,22050),intervals,Fraction(1))
        assert not rows,(label,diag)
    repeat = np.tile(source[:2*SR],16)
    assert not consensus(repeat,repeat,intervals,Fraction(1))[0]
    for q in [Fraction(1),Fraction(9,10),Fraction(13,12)]:
        ref = resample_poly(x,q.numerator,q.denominator)
        z = ref*.55*np.where(np.arange(len(ref))//12500%2,1,-1)
        y = np.r_[np.zeros(3810),z]
        rows,d = consensus(prepare(ref,22050),prepare(y,22050),intervals,q)
        assert len(rows)>=12,(q,d)
        for k,v in rows.items():
            assert v["status"]=="review"
            assert abs(v["start"]-intervals[k][0]*float(q)-3810/22050)<1e-6
            assert abs(v["display_at"]-max(0,v["start"]-1))<1e-6
    for sec in (5,11,17,23):
        at = sec*SR
        y = np.r_[source[:at],np.zeros(SR),source[at:]]
        offsets = [0]*7+[SR]*9
        assert crosses_edit(source,y,sec-.5,sec+.5,offsets)
        assert not crosses_edit(source,y,sec-1,sec,offsets)
        assert not crosses_edit(source,y,sec,sec+1,offsets)
    print("PASS 5 negatives, 3 ratios, 4 edits, 8 adjacent controls")


if __name__=="__main__":
    run()
