"""Compose existing contextual phrase proposals with verified backing-to-backing
edit transfer. Existing proposals are NOT independent human truth."""
import json,pathlib,sys,wave,math
import numpy as np
from shared_backing_matcher import prepare,SharedBackingMatcher
folder=pathlib.Path(sys.argv[1]); prior=pathlib.Path(sys.argv[2]); lane=sys.argv[3]
data=json.loads(prior.read_text())
assert data["variant"]=="published-pair" and data["lines"]==39 and data["mapped"]==20
with wave.open(str(folder/"instrumental.wav"),"rb") as f:
    assert f.getnchannels()==1 and f.getsampwidth()==2
    original=prepare(np.frombuffer(f.readframes(f.getnframes()),dtype="<i2"),f.getframerate())
rate=4410
if lane=="baseline": target=original.copy()
elif lane=="delay": target=np.r_[np.zeros(2*rate),original]
elif lane=="cut": target=np.r_[original[:60*rate],original[70*rate:]]
elif lane=="negative": target=original[::-1].copy()
else: raise ValueError("unknown lane")
matcher=SharedBackingMatcher(target)
rows=[]
for line in data["rows"]:
    a,b=line["targetStart"],line["targetEnd"]
    row={"id":line["line"],"start":a,"end":b}
    if a is None or b is None:
        row["status"]="prior_unresolved";rows.append(row);continue
    # Cover the entire interval, including long phrases. Discovery is independent
    # of the artificial edit boundaries and expected offset.
    last=max(0.,min(len(original)/rate-6,b-6))
    first=max(0.,min(a,last))
    starts=list(np.arange(first,last,3.))+[last] if last>=first else [first]
    # For a short phrase, the last window must actually cover its entire end.
    if not starts or starts[0]>a+1e-7 or starts[-1]+6<b-1e-7:
        row["status"]="window_uncovered";rows.append(row);continue
    matches=[matcher.match(original,float(s)) for s in starts]
    valid=all(m is not None for m in matches)
    offsets=[m["playbackStart"]-m["referenceStart"] for m in matches if m]
    consistent=valid and max(offsets)-min(offsets)<=.025
    if not consistent:
        row["status"]="abstained";rows.append(row);continue
    offset=float(np.median(offsets))
    row.update(status="mapped",offset=offset,mappedStart=a+offset,mappedEnd=b+offset)
    rows.append(row)
pathlib.Path("composed-phrase-evidence.json").write_text(json.dumps({"lane":lane,"lines":39,"priorMapped":20,"rows":rows}))
