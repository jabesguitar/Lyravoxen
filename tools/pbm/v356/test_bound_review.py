"""Controlled complete PCM fixture; no human truth or production certification."""
import copy,json,pathlib,tempfile,time
import numpy as np
from scipy.io import wavfile
from bound_review import SR,bound_review,json_digest,digest
rng=np.random.default_rng(356)
def sample(seed):
    r=np.random.default_rng(seed);x=np.zeros(42*SR)
    for i in range(168):
        a=i*SR//4;n=min((i+1)*SR//4,len(x))-a;t=np.arange(n)/SR
        f=55*2**(r.integers(0,25)/12);env=np.exp(-t*r.uniform(4,18))
        x[a:a+n]=.32*np.sin(2*np.pi*f*t)*env+.12*r.normal(size=n)*np.exp(-t*r.uniform(15,55))+.08*np.sin(2*np.pi*f*r.integers(3,9)*t)*env
    return np.clip(x*32767,-32767,32767).astype(np.int16)
checks={};timings=[];start=time.perf_counter()
with tempfile.TemporaryDirectory() as td:
    root=pathlib.Path(td).resolve();ids=["a","b","c","d","e"];spans=[3.,12.,19.,31.,37.];rev="synthetic-revision";size=5
    h=json_digest([rev,size,ids])
    def audio(name,id,x):
        p=root/name;wavfile.write(p,SR,x)
        return dict(video_id=id,wav=name,sha256=digest(p),duration_seconds=len(x)/SR)
    def ref(name,id,x,order=ids):
        a=audio(name+".wav",id,x);f=root/(name+".json");f.write_text(json.dumps(dict(recording_id=id,lines=[dict(line_id=k,start=s,end=s+1) for k,s in zip(order,spans)])),encoding="utf-8")
        a.update(annotations=f.name,annotations_sha256=digest(f))
        a["text_review_receipt"]=dict(target_revision=rev,inventory_sha256=h,annotations_sha256=a["annotations_sha256"],state="caller_reviewed")
        return a
    x=sample(11);a=ref("ref","REFERENCE01",x);b=ref("rival","REFERENCE02",sample(22));dup=ref("duplicate","REFERENCE03",x)
    prefix=np.zeros(round(.2*SR),np.int16)
    # A late 2-second insertion cannot be predicted by the two early association windows.
    y=np.r_[prefix,(x[:28*SR]*.7).astype(np.int16),np.zeros(2*SR,np.int16),(x[28*SR:]*.7).astype(np.int16)]
    target=audio("target.wav","TARGET00001",y)
    doc=dict(schema="lyravoxen-v356-local-review-v1",authorized_local_inputs=True,target_revision=rev,lines_per_slide=size,occurrence_ids=ids,inventory_sha256=h,candidates=[a,b],target=target)
    r=bound_review(root,doc);checks["full_chain"]=r["state"]=="timing_review_ready" and r["reference_id"]==a["video_id"] and r["proposed"]==5
    if "review" in r:
        timings=[dict(id=z["line_id"],start=z.get("start"),expected=s+(.2 if s<28 else 2.2),status=z["status"]) for z,s in zip(r["review"]["rows"],spans)]
    checks["late_insertion_not_fixed_offset"]=len(timings)==5 and all(z["status"]=="review" and abs(z["start"]-z["expected"])<=.05 for z in timings)
    checks["lead"]= "review" in r and all(abs(z["display_at"]-max(0,z["start"]-1))<1e-8 for z in r["review"]["rows"] if z["status"]=="review")
    checks["no_authority"]=not r["automatic_projection"] and not r["recording_verified"] and not r["text_identity_verified"]
    checks["duplicate_ambiguous"]=bound_review(root,dict(doc,candidates=[a,dup]))["state"]=="association_unresolved"
    checks["wrong_pair"]=bound_review(root,dict(doc,candidates=[b]))["state"]=="association_unresolved"
    short=audio("short.wav","TARGET00002",y[:20*SR])
    checks["short_unresolved"]=bound_review(root,dict(doc,target=short))["state"]=="insufficient_target_windows"
    def reject(key,fn):
        try:fn()
        except ValueError:checks[key]=True
        else:checks[key]=False
    reject("authorization",lambda:bound_review(root,dict(doc,authorized_local_inputs=False)))
    reject("stale_revision",lambda:bound_review(root,dict(doc,target_revision="other")))
    reject("target_truth",lambda:bound_review(root,dict(doc,target=dict(target,annotations="truth.json"))))
    reject("duration",lambda:bound_review(root,dict(doc,target=dict(target,duration_seconds=99))))
    reject("bad_hash",lambda:bound_review(root,dict(doc,target=dict(target,sha256="0"*64))))
    bad=copy.deepcopy(a);bad["text_review_receipt"]["state"]="unreviewed"
    reject("text_receipt",lambda:bound_review(root,dict(doc,candidates=[bad])))
    bad=ref("order","REFERENCE04",sample(33),list(reversed(ids)))
    reject("occurrence_order",lambda:bound_review(root,dict(doc,candidates=[bad])))
    reject("duplicate_id",lambda:bound_review(root,dict(doc,candidates=[a,a])))
print("V356_BRIDGE "+json.dumps(dict(checks=checks,passed=sum(checks.values()),total=len(checks),timings=timings,seconds=time.perf_counter()-start,scope="synthetic complete PCM, review only",independent_song_truth=False)))
assert all(checks.values()),checks
