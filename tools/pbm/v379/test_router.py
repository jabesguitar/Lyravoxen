import copy,json,tempfile,pathlib,hashlib
from router import review
calls=[]
def test(root,marker=None,count=None):
    a=dict(recording_id="REF00000001",lines=[dict(line_id="0",start=1,end=2),dict(line_id="2",start=3,end=4)])
    if marker is not None:a["machine_estimates"]=marker
    if count is not None:a["phrase_count"]=count
    raw=json.dumps(a).encode();(root/"a.json").write_bytes(raw)
    p=dict(pair_id="pair",reference=dict(video_id="REF00000001",sha256="a"*64,annotations="a.json",annotations_sha256=hashlib.sha256(raw).hexdigest(),duration_seconds=10),target=dict(video_id="TGT00000001",sha256="b"*64,duration_seconds=10))
    return p
def receipt(p,pt=False):
    rows=[dict(line_id="0",status="review",start=1.2,end=2.2,display_at=.2),dict(line_id="2",status="review",start=3.2,end=4.2,display_at=2.2)]
    if pt:rows.insert(1,dict(line_id="1",status="unresolved"))
    return dict(schema="jabesengine-blind-phrase-draft-v1",pair_id=p["pair_id"],reference_id=p["reference"]["video_id"],target_id=p["target"]["video_id"],target_sha256=p["target"]["sha256"],reference_annotation_sha256=p["reference"]["annotations_sha256"],target_duration=10,total=len(rows),proposed=2,rows=rows,requires_review=True,automatic_projection=False,target_truth_used=False)
def general(root,p):calls.append("general");return receipt(p)
def pt(root,p):calls.append("pt");return receipt(p,True)
def deny(f):
    try:f()
    except (ValueError,KeyError):return
    raise AssertionError("unsafe input accepted")
with tempfile.TemporaryDirectory() as d:
    root=pathlib.Path(d)
    p=test(root);assert review(root,p,general,pt)["v379"]["route"]=="general_consensus";assert calls==["general"]
    p=test(root,True,3);assert review(root,p,general,pt)["v379"]["route"]=="pt_witness";assert calls==["general","pt"]
    for k,v in [("automatic_projection",True),("target_truth_used",True),("requires_review",False),("pair_id","wrong"),("proposed",3),("total",2),("target_duration",11)]:
        def bad(root,p,k=k,v=v):
            r=receipt(p,True);r[k]=v;return r
        deny(lambda:review(root,p,general,bad))
    def missing(root,p):
        r=receipt(p,True);r["rows"].pop(1);return r
    deny(lambda:review(root,p,general,missing))
    def fabricate(root,p):
        r=receipt(p,True);r["rows"][1]=dict(line_id="1",status="review",start=2.3,end=3,display_at=1.3);r["proposed"]=3;return r
    deny(lambda:review(root,p,general,fabricate))
    def lead(root,p):
        r=receipt(p,True);r["rows"][0]["display_at"]=0;return r
    deny(lambda:review(root,p,general,lead))
    def abstain(root,p):
        r=receipt(p,True);r["rows"]=[dict(line_id=str(i),status="unresolved") for i in range(3)];r["proposed"]=0;return r
    assert review(root,p,general,abstain)["proposed"]==0
    deny(lambda:review(root,test(root,"yes",3),general,pt))
    deny(lambda:review(root,test(root,True,2),general,pt))
    p=test(root,True,3);p["reference"]["annotations_sha256"]="0"*64;deny(lambda:review(root,p,general,pt))
    p=test(root,True,3);p["target"]["video_id"]=p["reference"]["video_id"];deny(lambda:review(root,p,general,pt))
    assert calls==["general","pt"]
print("V379_ROUTER 17/17 contract controls; mocked specialists, no native or acoustic claim")
