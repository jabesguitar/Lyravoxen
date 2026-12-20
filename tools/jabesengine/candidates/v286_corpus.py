"""Use real human structural annotations for orders, generated features for decoder tests."""
import collections,hashlib,json,time
from pathlib import Path
import numpy as np
from v231_untimed_structural_clock import Binding
from v286_open_arrangement import decode
root=Path("external/harmonix/dataset/segments")
files=sorted(root.glob("*.txt"))
assert len(files)==912,len(files)
inventory=[];labels=collections.Counter();transitions=collections.Counter();forms={}
for f in files:
    seq=[]
    for line in f.read_text(encoding="utf-8-sig").splitlines():
        z=line.split(maxsplit=1)
        if len(z)==2:seq.append(z[1].strip().lower())
    body=tuple(s for s in seq if s not in ("silence","end"))
    if not body:continue
    labels.update(body);transitions.update(zip(body,body[1:]))
    forms.setdefault(body,f.name);inventory.append((f.name,body))
# Deterministic diversity selection: first cover actual adjacent section pairs,
# then fill up to 24 different forms. No target order supplied to decoder.
valid=[(k,v) for k,v in inventory if 3<=len(v)<=20 and len(set(v))<=12]
pool=list(dict((v,k) for k,v in valid).items())
selected=[];seen=set()
while pool and len(selected)<24:
    seq,name=max(pool,key=lambda z:(len(set(zip(z[0],z[0][1:]))-seen),len(z[0]),z[1]))
    pool.remove((seq,name));selected.append((name,seq));seen.update(zip(seq,seq[1:]))
assert len(selected)==24
rng=np.random.default_rng(286);b=Binding("test","target","reference","session","revision")
rows=[];t0=time.perf_counter()
for name,seq in selected:
    # Functional labels are not musical identities: each verse gets a different
    # signature; repeated chorus signatures are a controlled synthetic condition.
    counts=collections.Counter();order=[]
    for tag in seq:
        counts[tag]+=1
        order.append(tag+":"+str(counts[tag]) if tag.startswith("verse") else tag)
    keys=sorted(set(order))
    def unique_signature():
        # Continuous sparse random chroma; eliminate accidental exact cyclic shifts.
        a=rng.random((4,12))**7
        return a/np.linalg.norm(a,axis=1,keepdims=True)
    templates={k:unique_signature() for k in keys}
    for variant in ("original","edited"):
        o=list(order)
        if variant=="edited":
            if len(o)>4:del o[2]
            o.insert(min(3,len(o)),o[-1])
            if len(o)>5:o[1],o[2]=o[2],o[1]
        chords=np.concatenate([templates[k] for k in o])
        dwell=rng.integers(3,7,len(chords))
        target=np.repeat(chords,dwell,axis=0)
        if variant=="edited":target=np.roll(target,3,axis=1)
        target=np.concatenate([np.zeros((3,12)),target,np.zeros((3,12))])
        z=decode(b,templates,target,2,8)
        got=[v["section"] for v in z["sections"]]
        correct=got==o
        # Boundaries of identical adjacent sections remain separately represented.
        bounds=np.cumsum([3]+list(dwell))[::4]
        err=[abs(v["start_frame"]-bounds[j]) for j,v in enumerate(z["sections"])] if correct else []
        rows.append(dict(annotation=name,variant=variant,expected=o,actual=got,correct=correct,wrong=bool(got) and not correct,reason=z["reason"],max_boundary_frames=int(max(err)) if err else None))
        assert not z["projectionAuthority"]
# Exact duplicate section signatures must abstain, as must silence or unknown blocks.
a=np.eye(12)[[0,2,7,4]];q=np.eye(12)[[1,5,8,3]]
neg=[]
for label,ts,x in [
    ("silence",{"A":a},np.zeros((40,12))),
    ("ambiguous",{"A":a,"B":a},np.repeat(a,4,axis=0)),
    ("unseen_interior",{"A":a},np.repeat(np.concatenate([a,q,a]),4,axis=0))]:
    z=decode(b,ts,x);neg.append(dict(case=label,reason=z["reason"],accepted=bool(z["sections"])))
    assert not z["sections"],label
report=dict(source_commit="64abeb509429e73d74559fb98e621dac866efea1",annotation_files=len(files),usable=len(inventory),distinct_forms=len(forms),labels=dict(labels),selected=len(selected),cases=len(rows),correct=sum(r["correct"] for r in rows),wrong=sum(r["wrong"] for r in rows),abstained=sum(not r["actual"] for r in rows),negatives=neg,generated_features=True,real_audio=False,humanTruth=False,projectionAuthority=False,seconds=time.perf_counter()-t0,rows=rows)
Path("evidence").mkdir(exist_ok=True);Path("evidence/v286.json").write_text(json.dumps(report,indent=2))
print("V286_OPEN "+json.dumps({k:v for k,v in report.items() if k!="rows"}),flush=True)
assert report["wrong"]==0 and report["correct"]>=44,report["correct"]
