"""Windows hosted replica only. Serve the read side of the Pedidos protocol on loopback."""
import json,os,threading,subprocess,time,secrets
from pathlib import Path
from http.server import BaseHTTPRequestHandler,ThreadingHTTPServer
from urllib.parse import urlsplit

if os.environ.get("GITHUB_ACTIONS")!="true" or os.environ.get("RUNNER_ENVIRONMENT")!="github-hosted" or os.name!="nt":
    raise SystemExit("requires disposable GitHub Windows runner")
app=Path("artifacts/candidate-app/Lyravoxen.exe").resolve(strict=True)
root=Path(os.environ["LOCALAPPDATA"])/"Lyravoxen"
out=Path("evidence/entries432").resolve()
out.mkdir(parents=True)
ids=["VtyFk53KwKU","ltIhqUlaqH0","ZBTpjJ2X62g","YMyZUcDafn0","zGBjNHw9cCw","VBA_4bHKZTA"]
ps=Path(__file__).with_name("entries.ps1").resolve()
token=secrets.token_hex(16)
class Replica(BaseHTTPRequestHandler):
    def log_message(self,*args):pass
    def do_GET(self):
        if self.headers.get("Authorization")!="Bearer "+token or urlsplit(self.path).path!="/pedidos":
            return self.send_error(404)
        song=self.server.song
        data=json.dumps(dict(v=song,pedidos=[dict(id=song,ip="127.0.0.1",text="https://www.youtube.com/watch?v="+song)])).encode()
        self.send_response(200)
        self.send_header("Content-Type","application/json")
        self.send_header("Content-Length",str(len(data)))
        self.end_headers()
        self.wfile.write(data)
        print("REPLICA432 GET pedidos",song,flush=True)

def trial(route,song):
    case=out/(route+"-"+song)
    case.mkdir()
    root.mkdir(exist_ok=False)
    with ThreadingHTTPServer(("127.0.0.1",0),Replica) as server:
        server.song=song
        threading.Thread(target=server.serve_forever,daemon=True).start()
        settings=f"copiados=0\nnuvem=http://127.0.0.1:{server.server_port}\nsenha={token}\nnuvemauto={int(route=='pedidos')}\nsincronizacaoletras=0\n"
        (root/"pedidos-whatsapp.txt").write_text(settings,encoding="ascii")
        env=dict(os.environ,LYRAVOXEN_ISOLATED_REQUEST_LAB="1",LYRAVOXEN_YOUTUBE_LAB_DIR=str(case),
                 ENTRY_SCRIPT=str(ps),ENTRY_ROUTE=route,ENTRY_ID=song)
        with subprocess.Popen([str(app)],cwd=app.parent,env=env) as proc:
            try:
                env["ENTRY_PROCESS"]=str(proc.pid)
                code=subprocess.run(["powershell.exe","-NoProfile","-STA","-Command",
                    "& ([scriptblock]::Create([IO.File]::ReadAllText($env:ENTRY_SCRIPT)))"],env=env,timeout=170).returncode
            finally:
                if proc.poll() is None:subprocess.run(["taskkill","/T","/F","/PID",str(proc.pid)],capture_output=True)
                server.shutdown()
    for log in (root/"logs").glob("*.log"):
        for line in log.read_text(encoding="utf-8-sig",errors="replace").splitlines():
            if song in line and any(k in line for k in ("Descoberta musical","Preparação cooperativa","V344 texto","V412 ","V433 ","V389 ")):
                print("ENGINE432",line[:380],flush=True)
    samples=case/"player-samples.jsonl"
    rows=[]
    if samples.exists():
        for line in samples.read_text(encoding="utf-8-sig").splitlines():
            try:row=json.loads(line)
            except ValueError:continue
            if row["videoId"]==song:rows.append(row)
    playing=[r for r in rows if r["kind"]=="time" and r["state"]==1]
    sessions={r.get("session434") for r in rows}
    observed=(code==0 and len(sessions)==1 and None not in sessions and "" not in sessions
              and all(r.get("kind")!="error" for r in rows)
              and any(0<=a["seconds"]<b["seconds"] for a,b in zip(playing,playing[1:])))
    print("ENTRY432",json.dumps(dict(route=route,id=song,uiExit=code,playbackObserved=observed,samples=len(rows),
        errors=[r["error"] for r in rows if r["kind"]=="error"][:4],
        seconds=max([r["seconds"] for r in playing],default=0),playing=len(playing),
        cues=max([r["cueCount"] for r in rows],default=0),projection=sum(bool(r["projectionObserved"]) for r in rows),
        independentTiming=False)),flush=True)
    for attempt in range(10):
        try:
            root.rename(root.with_name("isolated432-"+case.name))
            break
        except PermissionError:time.sleep(1)
    else:raise RuntimeError("profile still active")
    return observed

# Known blocked hosted runner. Do not even spend one trial until the environment changes.
# New profiles cannot inherit a positive control from a previous profile.
print("environment_blocked: hosted Windows profile unqualified, no YouTube request")
