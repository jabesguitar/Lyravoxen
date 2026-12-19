import json,itertools,pathlib
p=pathlib.Path("receipts");files={x.stem.split("-")[-1]:json.loads(x.read_text()) for x in p.rglob("v256-*.json")}
if set(files)!={"asr","ctc"}:raise SystemExit("both agent receipts required")
A=files["asr"]["rows"];C=files["ctc"]["rows"];names=("exact","partial","phones");rows=[]
for mask in range(1,8):
    enabled=[name for i,name in enumerate(names) if mask&(1<<i)]
    by={}
    for lane in A:
        source=dict(exact=A[lane]["exact"],partial=A[lane]["partial"],phones=C[lane]["phones"])
        candidates=[]
        for i in range(1,5):
            hits=[next((r for r in source[k] if r["line"]==i),None) for k in enabled]
            if any(h is None for h in hits):continue
            if max(h["start"] for h in hits)-min(h["start"] for h in hits)>.35:continue
            candidates.append(i)
        by[lane]=candidates
    rows.append(dict(agents=enabled,lines=by,false_on_instrumental=len(by["instrumental_negative"]),independent_model_agreement="phones" in enabled and ("exact" in enabled or "partial" in enabled)))
report=dict(combinations=rows,controlled_mix=True,independent_timing=False,projection_authority=False)
pathlib.Path("v256-combinations.json").write_text(json.dumps(report,indent=2))
print("V256_MATRIX "+json.dumps(report))
