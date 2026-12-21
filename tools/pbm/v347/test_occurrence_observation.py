"""V347 test discrimination on actual catalogue text variants, not real audio.
Fragments are taken from the candidate texts themselves; this tests identifiability,
not whether any candidate matches a YouTube recording. Export aggregate metrics only.
"""
import concurrent.futures,json,pathlib,urllib.request,hashlib
from variant_observation import tokens
from occurrence_observation import classify
from v238_gospel_discovery import clean
CASES=[("Farao ou Deus","Shirley Carvalhaes",[23999977,23275835,11625341,10250580,34588350,39362781]),("Deixa","Maria Marcal",[10903080,12670068,24850242,25782391,34180299,34224909,40368701,42621951])]
def fetch(t,a,i):
    req=urllib.request.Request("https://lrclib.net/api/get/"+str(i),headers={"User-Agent":"Lyravoxen/1.0","Accept":"application/json"})
    with urllib.request.urlopen(req,timeout=8) as r:raw=r.read(200001)
    assert len(raw)<=200000
    x=json.loads(raw)
    assert x["id"]==i and x["instrumental"] is False and clean(x["trackName"])==clean(t) and clean(x["artistName"])==clean(a)
    assert isinstance(x["plainLyrics"],str) and x["plainLyrics"].strip()
    return x["plainLyrics"]
# Minimal synthetic negative/positive controls first.
a=" ".join("alpha"+str(i) for i in range(48))
b=" ".join("beta"+str(i) for i in range(48))
assert classify([a,b],a)["winner"]==0
assert classify([a,b],b)["winner"]==1
assert classify([a,b]," ".join(a.split()[:24]+b.split()[:24]))["winner"] is None
assert classify([a,b]," ".join("other"+str(i) for i in range(48)))["winner"] is None
assert classify([a,b]," ".join(a.split()[:12]))["winner"] is None
assert classify([a,a],a)["winner"] is None
reports=[]
for title,artist,ids in CASES:
    with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
        data=list(pool.map(lambda i:fetch(title,artist,i),ids))
    distinct={}
    for s in data:distinct.setdefault(tuple(tokens(s)),s)
    variants=list(distinct.values());seqs=list(distinct)
    counts={};wrong=0
    for size in (96,192,384):
        row=dict(tested=0,correct=0,abstained=0,wrong=0)
        for j,seq in enumerate(seqs):
            for p in range(0,max(0,len(seq)-size+1),max(1,size//2)):
                obs=" ".join(seq[p:p+size])
                v=classify(variants,obs)["winner"]
                row["tested"]+=1
                row["abstained" if v is None else "correct" if v==j else "wrong"]+=1
        counts[str(size)]=row;wrong+=row["wrong"]
    full=dict(tested=len(seqs),correct=0,abstained=0,wrong=0)
    for j,seq in enumerate(seqs):
        v=classify(variants," ".join(seq))["winner"]
        full["abstained" if v is None else "correct" if v==j else "wrong"]+=1
    counts["full"]=full;wrong+=full["wrong"]
    # A fragment genuinely shared by two variants may not uniquely identify either.
    shared=0
    if len(seqs)>1:
        right={tuple(seqs[1][p:p+48]) for p in range(max(0,len(seqs[1])-47))}
        for p in range(max(0,len(seqs[0])-47)):
            w=tuple(seqs[0][p:p+48])
            if w in right:
                shared+=1;assert classify(variants," ".join(w))["winner"] is None
    rep=dict(title=title,records=len(data),variants=len(variants),fragment_counts=counts,shared_negative_controls=shared,wrong=wrong,actual_recording_observed=False,projection_authority=False)
    print("V347B_OCCURRENCE_TEST "+json.dumps(rep),flush=True);reports.append(rep)
    assert wrong==0
pathlib.Path("evidence").mkdir(exist_ok=True)
pathlib.Path("evidence/v347b.json").write_text(json.dumps(reports,indent=2))
