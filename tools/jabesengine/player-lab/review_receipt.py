"""Read-only evaluator for the isolated PlayerLab JSONL receipt.
No network, credentials, lyrics or media. A clock receipt is not acoustic proof."""
import argparse,json,math,pathlib
from datetime import datetime
def timestamp(row):
    return datetime.fromisoformat(row["utc"].replace("Z","+00:00")).timestamp()
def evaluate(rows):
    results=[]; active=None
    def finish():
        if active is not None:
            active["clock_verified"]=active["max_run"]>=4 and not active["errors"] and active["valid"]
            active["outcome"]="clock_only" if active["clock_verified"] else "embed_refused" if any(x in (101,150) for x in active["errors"]) else "not_verified"
            results.append({k:v for k,v in active.items() if k not in ("previous","run")})
    for row in rows:
        if not isinstance(row,dict): raise ValueError("Invalid row")
        kind=row.get("kind"); video=row.get("videoId")
        if kind=="load":
            finish()
            active=dict(video_id=video,runtime=row.get("runtime"),ready=False,errors=[],max_run=0,run=0,previous=None,valid=True)
            continue
        if active is None: continue
        if video!=active["video_id"]:active["valid"]=False;continue
        if kind=="ready" and not active["errors"]:active["ready"]=True
        if kind=="player_error":
            error=row.get("error")
            if not isinstance(error,int):active["valid"]=False
            else:active["errors"].append(error)
            active["previous"]=None;active["run"]=0
        if kind!="time":continue
        if active["errors"] or not active["ready"]:active["valid"]=False;continue
        if row.get("state")!=1:active["previous"]=None;active["run"]=0;continue
        t=row.get("seconds")
        if not isinstance(t,(int,float)) or not math.isfinite(t) or t<0:active["valid"]=False;continue
        now=timestamp(row); previous=active["previous"]
        if previous is not None:
            dt=now-previous[0]; dp=t-previous[1]
            # Separate progression from paused, seeking, duplicated or synthetic jumps.
            if .7<=dt<=4 and .35*dt<=dp<=1.65*dt:
                active["run"]+=1
            else:active["run"]=1
        else:active["run"]=1
        active["max_run"]=max(active["max_run"],active["run"])
        active["previous"]=(now,t)
    finish()
    return dict(attempts=len(results),clock_verified=sum(x["clock_verified"] for x in results),
                embed_refused=sum(x["outcome"]=="embed_refused" for x in results),results=results,
                acoustic_verified=False,lyrics_verified=False,source="PlayerLab receipt; environment not independently attested")
def selftest():
    from datetime import timezone,timedelta
    base=datetime(2026,12,16,tzinfo=timezone.utc)
    def row(kind,i,**extra):
        return dict(kind=kind,videoId="iMVVcwvyiPI",utc=(base+timedelta(seconds=i)).isoformat(),**extra)
    start=[row("load",0),row("ready",1)]
    times=[row("time",i,seconds=float(i-1),state=1) for i in range(2,6)]
    cases=[
        ("advancing",start+times,1,0),
        ("terminal",start+times+[row("player_error",6,error=150)],0,1),
        ("no_ready",[row("load",0)]+times,0,0),
        ("paused",start+[dict(r,state=2) for r in times],0,0),
        ("seek",start+[dict(r,seconds=r["seconds"]*50) for r in times],0,0),
        ("duplicate",start+[dict(r,seconds=1) for r in times],0,0),
        ("wrong_id",start+times+[dict(times[-1],videoId="Yd1QaMhz6ac")],0,0),
        ("new_load_reset",start+times+[row("load",8),row("ready",9)],1,0),
        ("short",start+times[:3],0,0),
        ("refusal_before_play",start+[row("player_error",2,error=150)],0,1)
    ]
    for name,rows,clock,refused in cases:
        d=evaluate(rows)
        assert (d["clock_verified"],d["embed_refused"])==(clock,refused),name
        assert not d["acoustic_verified"] and not d["lyrics_verified"]
    print(json.dumps(dict(verified=True,passed=len(cases),total=len(cases),synthetic=True)))
if __name__=="__main__":
    p=argparse.ArgumentParser()
    p.add_argument("receipt",nargs="?");p.add_argument("--selftest",action="store_true")
    args=p.parse_args()
    if args.selftest:selftest()
    elif args.receipt:
        path=pathlib.Path(args.receipt)
        if path.stat().st_size>8*1024*1024:raise ValueError("Receipt exceeds limit")
        print(json.dumps(evaluate([json.loads(x) for x in path.read_text(encoding="utf-8-sig").splitlines() if x.strip()]),indent=2))
    else:p.error("Provide a receipt or --selftest")
