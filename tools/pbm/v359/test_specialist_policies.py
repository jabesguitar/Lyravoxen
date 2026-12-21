"""V359 ordered specialist ablation. Authorized synthetic PCM only.
Baseline always stays intact. This tests scheduling of actual timing specialists,
not all 11 families, full app integration, or independent song certification.
"""
import argparse,copy,itertools,json,pathlib,tempfile,time
import numpy as np
from scipy import signal
from test_matrix import sample,ref,wav,SPANS,IDS,SR
from blind_phrase_draft import propose
from v264_cooperative_review import cooperative
from v283_dense_worker import anchors_from_base
from v338_bass_rhythm_review import augment
from bound_review import pair_id

STAGES=("tonal","dense","bass")
POLICIES=[p for n in range(4) for p in itertools.permutations(STAGES,n)]
def fixture(root,seed,mode):
    x=sample(seed);r=np.random.default_rng(seed+900);y=x.astype(float)
    expected=list(SPANS)
    if mode=="voice_proxy":
        # Strong synthetic voiced harmonics, localized; not human backing vocals.
        t=np.arange(10*SR)/SR;v=sum(np.sin(2*np.pi*211*k*t)/k for k in range(1,7))
        y[8*SR:18*SR]+=.75*32767*v*(.5+.5*np.sin(2*np.pi*3*t))
    elif mode=="filtered":
        y[8*SR:18*SR]=signal.sosfilt(signal.butter(5,180,fs=SR,output="sos"),y[8*SR:18*SR])
    elif mode=="local_noise":
        y[8*SR:18*SR]+=r.normal(0,16000,10*SR)
    elif mode=="phase_change":
        y[8*SR:18*SR]*=np.where(np.arange(10*SR)//(SR//2)%2,1,-1)
    elif mode=="repeat":
        y=np.r_[y[:28*SR],y[28*SR:34*SR],y[28*SR:]]
        expected=[None if 28<=s<34 else s+6 if s>=34 else s for s in SPANS]
    elif mode=="cut":
        y=np.r_[y[:28*SR],y[34*SR:]]
        expected=[None if 28<=s<34 else s-6 if s>=34 else s for s in SPANS]
    elif mode=="wrong":
        y=sample(seed+1000).astype(float);expected=[None]*len(SPANS)
    elif mode!="clean":raise ValueError(mode)
    delay=.2
    y=np.r_[np.zeros(round(delay*SR)),np.clip(y*.72,-32767,32767)].astype(np.int16)
    a=ref(root,"reference","REFERENCE01",x,"synthetic-v359",5,IDS)
    a.pop("text_review_receipt")
    b=wav(root,"target.wav","TARGET00001",y)
    return dict(pair_id=pair_id(a,b),reference=a,target=b),[None if s is None else s+delay for s in expected]
def evaluate(rows,truth):
    good=bad=0;errors=[]
    for z,s in zip(rows,truth):
        if z["status"]!="review":continue
        if s is None or abs(z["start"]-s)>.125 or abs(z["end"]-(s+1))>.125 or abs(z["display_at"]-max(0,z["start"]-1))>1e-8:bad+=1
        else:good+=1;errors.append(abs(z["start"]-s)*1000)
    return dict(correct=good,incorrect=bad,expected=sum(s is not None for s in truth),max_error_ms=max(errors,default=0))
def merge(rows,extra):
    for i,r in enumerate(rows):
        k=r["line_id"]
        if r["status"]!="unresolved" or k not in extra:continue
        v=extra[k]
        prev=next((z["start"] for z in reversed(rows[:i]) if z["status"]=="review"),-1)
        after=next((z["start"] for z in rows[i+1:] if z["status"]=="review"),float("inf"))
        if prev<v["start"]<after:rows[i]=copy.deepcopy(v)
def case(seed,mode):
    with tempfile.TemporaryDirectory() as td:
        root=pathlib.Path(td).resolve();p,truth=fixture(root,seed,mode)
        t=time.perf_counter();base=propose(root,p);base_seconds=time.perf_counter()-t
        orig=[copy.deepcopy(r) for r in base["rows"] if r["status"]=="review"]
        assert [r["line_id"] for r in base["rows"]]==IDS
        assert base["automatic_projection"] is False and base["target_truth_used"] is False
        cache={};stage_calls={k:0 for k in STAGES};stage_seconds={k:0. for k in STAGES};failures=[]
        anchors=None;anchor_seconds=0.
        def apply(stage,rows):
            nonlocal anchors,anchor_seconds
            pending=tuple(r["line_id"] for r in rows if r["status"]=="unresolved")
            if not pending:return rows,0.,False
            # Include current rows: bass merge and monotonic bounds depend on prior results.
            key=(stage,json.dumps(rows,sort_keys=True))
            if key in cache:return copy.deepcopy(cache[key][0]),cache[key][1],True
            t=time.perf_counter();out=copy.deepcopy(rows);stage_calls[stage]+=1
            try:
                if stage=="tonal":merge(out,cooperative(root,p,list(pending)))
                elif stage=="dense":
                    if anchors is None:
                        ta=time.perf_counter();anchors=anchors_from_base(root,p,orig);anchor_seconds=time.perf_counter()-ta
                    if len(anchors)>=2:merge(out,cooperative(root,p,list(pending),anchors,dense_only=True))
                else:
                    d=augment(root,p,dict(rows=out,proposed=sum(z["status"]=="review" for z in out)),orig)
                    out=d["rows"]
                    if d.get("v338",{}).get("reason","").startswith("specialist_unavailable"):failures.append((stage,d["v338"]["reason"]))
            except (ValueError,OSError,ImportError,RuntimeError,ArithmeticError,KeyError,IndexError) as e:
                failures.append((stage,type(e).__name__))
                out=copy.deepcopy(rows)
            dt=time.perf_counter()-t
            stage_seconds[stage]+=dt
            # All existing approvals (including earlier specialist results) must survive unchanged.
            assert all(old==new for old,new in zip(rows,out) if old["status"]=="review")
            assert [r["line_id"] for r in out]==IDS
            cache[key]=(copy.deepcopy(out),dt)
            return out,dt,True
        results=[]
        for policy in POLICIES:
            rows=copy.deepcopy(base["rows"]);cost=base_seconds;invoked=[]
            for stage in policy:
                rows,dt,called=apply(stage,rows);cost+=dt
                if called:invoked.append(stage)
            z=evaluate(rows,truth)
            results.append(dict(policy="+".join(policy) or "baseline",**z,estimated_uncached_seconds=cost,invoked=invoked))
        return dict(seed=seed,mode=mode,policies=results,actual_stage_calls=stage_calls,actual_stage_seconds=stage_seconds,failures=failures)
def main():
    a=argparse.ArgumentParser();a.add_argument("--shard",type=int,required=True);a.add_argument("--output",required=True);o=a.parse_args()
    cases=list(itertools.product([359,1360],["clean","voice_proxy","filtered","local_noise","phase_change","repeat","cut","wrong"]))
    start=time.perf_counter();rows=[];errors=[]
    for i,(seed,mode) in enumerate(cases):
        if i%4!=o.shard:continue
        try:
            z=case(seed,mode);rows.append(z);print("V359_CASE "+json.dumps(z),flush=True)
        except Exception as e:errors.append(dict(seed=seed,mode=mode,error=type(e).__name__,detail=str(e)));print("V359_ERROR "+json.dumps(errors[-1]),flush=True)
    summary=dict(shard=o.shard,cases=len(rows),policy_evaluations=sum(len(r["policies"]) for r in rows),actual_stage_calls={k:sum(r["actual_stage_calls"][k] for r in rows) for k in STAGES},errors=errors,seconds=time.perf_counter()-start,scope="synthetic timing ablation; candidate association not tested; no projection")
    pathlib.Path(o.output).write_text(json.dumps(dict(summary=summary,rows=rows),indent=2))
    print("V359_SUMMARY "+json.dumps(summary),flush=True)
    assert not errors,errors
if __name__=="__main__":main()
