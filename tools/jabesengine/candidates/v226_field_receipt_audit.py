"""Read-only V222 field log audit for the original 36 s calibration clip.
No PCM, no player changes, no projection authority. Standard library only.
Expected video, cache hash and session must be independently established.
"""
import argparse
import collections
import json
import math
import pathlib
import re

def finite(x):
    return type(x) in (int,float) and math.isfinite(x)

def percentile(values,p):
    if not values:return None
    x=sorted(values)
    i=(len(x)-1)*p
    n=int(i)
    return x[n]+(x[min(n+1,len(x)-1)]-x[n])*(i-n)

def audit(rows,video,cache,session,duration=36.0):
    if not re.fullmatch(r"[A-Za-z0-9_-]{11}",video) or not re.fullmatch(r"[a-fA-F0-9]{64}",cache) or not session or not 8<=duration<=330:
        raise ValueError("invalid expected identity or duration")
    # Only a continuous, from-start, 1x run of the identical original master.
    total=int(duration*4)
    eligible=total-15
    epochs=set()
    received={}
    duplicates=invalid=foreign=0
    errors=[]
    delays=[]
    candidate_slots=set()
    notes=collections.Counter()
    for row in rows:
        if not isinstance(row,dict):
            invalid+=1;continue
        d=row.get("result",row)
        if not isinstance(d,dict):
            invalid+=1;continue
        reason=d.get("reason","unknown")
        if not isinstance(reason,str):
            invalid+=1;continue
        notes[reason]+=1
        if "sent" not in d:
            if reason=="rejected":invalid+=1
            continue
        if d.get("video")!=video or d.get("session")!=session or d.get("refHash")!=cache:
            foreign+=1;continue
        if d.get("projectionAuthority") is not False or d.get("state")!=1:
            invalid+=1;continue
        seq=d.get("seq");epoch=d.get("epoch");pos=d.get("pos")
        phase=d.get("phaseSeconds",0)
        if type(seq) is not int or not 0<=seq<total or type(epoch) is not int or epoch<0 or not finite(pos) or not finite(phase) or not 0<=phase<=.126:
            invalid+=1;continue
        epochs.add(epoch)
        nominal=pos+phase
        if abs(nominal-seq*.25)>.20:
            invalid+=1;continue
        if seq in received:
            duplicates+=1;continue
        received[seq]=reason
        sent=d.get("sent");arrival=row.get("received")
        if not finite(sent) or not finite(arrival) or arrival<sent:
            invalid+=1;continue
        delays.append((arrival-sent)*1000)
        if reason=="candidate":
            estimate=d.get("referenceSeconds")
            if seq<15 or not finite(estimate) or not 0<=estimate<duration:
                invalid+=1;continue
            errors.append(abs(estimate-pos)*1000)
            candidate_slots.add(seq)
    gaps=total-len(received)
    correct=sum(e<=250.001 for e in errors)
    p95=percentile(errors,.95)
    delay95=percentile(delays,.95)
    gates=dict(single_epoch=len(epochs)==1,full_span=0 in received and total-1 in received,
        coverage=correct/eligible>=.90,zero_wrong=correct==len(errors),
        accuracy=p95 is not None and p95<=250.001,
        receipt_delay=delay95 is not None and delay95<=100,
        clean_receipts=invalid==foreign==duplicates==0,
        no_packet_faults=notes["no_packets"]==0 and notes["stale_clock"]==0)
    return dict(schema="lyravoxen-field-audit-v226",expectedFrames=total,expectedPostWarmup=eligible,
        receivedFrames=len(received),missingFrames=gaps,candidateFrames=len(candidate_slots),
        correctFrames=correct,wrongFrames=len(errors)-correct,correctCoverage=correct/eligible,
        errorP95Ms=p95,receiptDelayP95Ms=delay95,duplicateFrames=duplicates,foreignFrames=foreign,
        invalidFrames=invalid,epochs=len(epochs),reasons=dict(notes),gates=gates,
        receiptCriteriaPassed=all(gates.values()),physicalSourceVerified=False,
        youtubeAudioVerified=False,projectionAuthority=False,
        note="Receipt criteria only; independent playback, isolation, identity, and calibration evidence still required.")

def selftest():
    video="CALIB000001";cache="a"*64;session="test-session"
    def row(i,reason=None):
        reason=reason or ("warming" if i<15 else "candidate")
        return {"received":10+i*.25+.01,"result":{"video":video,"session":session,"refHash":cache,"projectionAuthority":False,
            "state":1,"seq":i,"epoch":1,"pos":i*.25,"sent":10+i*.25,"reason":reason,
            "referenceSeconds":i*.25 if reason=="candidate" else None}}
    full=[row(i) for i in range(144)]
    def a(x):return audit(x,video,cache,session)
    checks={
        "full_calibration":a(full)["receiptCriteriaPassed"],
        "missing_middle_counted":a(full[:20]+full[80:])["missingFrames"]==60 and not a(full[:20]+full[80:])["receiptCriteriaPassed"],
        "one_candidate_not_success":not a([row(143)])["receiptCriteriaPassed"],
        "duplicate_rejected":not a(full+[row(143)])["receiptCriteriaPassed"],
        "missing_start_rejected":not a(full[1:])["receiptCriteriaPassed"],
        "wrong_reference_rejected":not a(full[:-1]+[{"received":50,"result":dict(row(143)["result"],refHash="b"*64)}])["receiptCriteriaPassed"],
        "bad_time_rejected":not a(full[:-1]+[{"received":50,"result":dict(row(143)["result"],referenceSeconds=3.)}])["receiptCriteriaPassed"],
        "epoch_reset_rejected":not a(full[:-1]+[{"received":50,"result":dict(row(143)["result"],epoch=2)}])["receiptCriteriaPassed"],
        "driver_not_inferred":not a(full)["physicalSourceVerified"],
        "no_authority":not a(full)["projectionAuthority"]
    }
    print(json.dumps(dict(checks=checks,passed=sum(checks.values()),total=len(checks),synthetic=True)))
    return int(not all(checks.values()))

if __name__=="__main__":
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("log",nargs="?")
    p.add_argument("--video");p.add_argument("--cache");p.add_argument("--session")
    p.add_argument("--duration",type=float,default=36)
    p.add_argument("--selftest",action="store_true")
    a=p.parse_args()
    if a.selftest:raise SystemExit(selftest())
    if not all((a.log,a.video,a.cache,a.session)):p.error("log, --video, --cache, --session required")
    path=pathlib.Path(a.log)
    if path.stat().st_size>5_000_000:raise ValueError("log too large")
    with path.open(encoding="utf-8-sig") as f:
        rows=[json.loads(line) for line in f if line.strip()]
    print(json.dumps(audit(rows,a.video,a.cache,a.session,a.duration),indent=2,allow_nan=False))
