"""All accessible Actions run metadata, no logs or private memory exported."""
import argparse,json,subprocess,pathlib,datetime,hashlib
def gh(*args):return subprocess.run(["gh","api",*args],check=True,capture_output=True,text=True,timeout=480).stdout
def collect(repo):
    url=f"repos/{repo}/actions/runs?per_page=100"
    start=json.loads(gh(url));pages=json.loads(gh("--paginate","--slurp",url));end=json.loads(gh(url))
    rows={}
    for page in pages:
        for r in page["workflow_runs"]:
            rows[r["id"]]={k:r.get(k) for k in ("id","name","head_branch","head_sha","path","status","conclusion","created_at","updated_at","html_url","run_attempt")}
    expected=start["total_count"]
    same=[x["id"] for x in start["workflow_runs"]]==[x["id"] for x in end["workflow_runs"]]
    complete=same and expected==end["total_count"]==len(rows)
    return dict(schema="actions-catalog-v1",repo=repo,total_at_start=expected,total_at_end=end["total_count"],unique_runs=len(rows),pages=len(pages),complete=complete,scope="accessible run metadata, not all jobs/logs/artifact contents",runs=sorted(rows.values(),key=lambda x:x["id"],reverse=True))
if __name__=="__main__":
    p=argparse.ArgumentParser();p.add_argument("repo");p.add_argument("output",type=pathlib.Path);a=p.parse_args()
    r=collect(a.repo);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(r,ensure_ascii=False),encoding="utf8")
    print("JABESMEMORY_RUN_CATALOG "+json.dumps({k:v for k,v in r.items() if k!="runs"}))
    if not r["complete"]:raise SystemExit("incomplete or moving catalog; retain snapshot as partial")
