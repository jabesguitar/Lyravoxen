#!/usr/bin/env python3
"""Create source-linked handoff from tracked public project documentation, no local secrets."""
import argparse, hashlib, json, os, subprocess, zipfile
from pathlib import Path, PurePosixPath

def git(*args):
    return subprocess.check_output(["git", *args])

def make_bundle(output):
    sha=git("rev-parse","HEAD").decode().strip()
    entries=[]
    for item in git("ls-tree","-r","-z",sha).split(b"\0"):
        if not item: continue
        info,path=item.split(b"\t",1)
        mode,kind,oid=info.decode().split()
        name=path.decode("utf-8")
        entries.append({"path":name,"mode":mode,"type":kind,"blob":oid})
    required={"AGENTS.md","MEMORIA_CONTINUA.md","RETOMADA_ATUAL.md","docs/LYRAVOXEN_CURRENT_STATE.md","docs/CONTINUIDADE_INTEGRADA_V9.md","docs/PROTOCOLO_PRESERVACAO_CONHECIMENTO_V10.md","docs/PROTOCOLO_ANTI_REDUNDANCIA_V11.md"}
    selected=[]
    total=0
    with zipfile.ZipFile(output,"w",compression=zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for e in entries:
            name=e["path"]; p=PurePosixPath(name)
            if e["type"]!="blob" or e["mode"] not in ("100644","100755") or p.is_absolute() or ".." in p.parts: continue
            if not (name in required or (name.startswith("docs/") and p.suffix.lower()==".md") or
                (name.startswith((".agents/",".github/")) and p.suffix.lower() in (".md",".yml",".yaml")) or
                (name.startswith("tests/js/") and "gospel" in p.name and p.suffix==".json") or
                name.startswith("tools/windows-lab/") or name=="tests/js/operator_youtube_watch.mjs" or name=="tests/fixtures/youtube_rotation_v9.json"):
                continue
            data=git("cat-file","blob",e["blob"])
            total+=len(data)
            if total>64*1024*1024: raise ValueError("continuity docs exceed bounded archive size")
            z.writestr("repository/"+name,data)
            selected.append({"path":name,"sha256":hashlib.sha256(data).hexdigest(),"bytes":len(data)})
        if not required.issubset({x["path"] for x in selected}):raise ValueError("mandatory continuity record missing")
        z.writestr("manifest.json",json.dumps({"schema":1,"source_sha":sha,"run_id":os.environ.get("GITHUB_RUN_ID"),
            "run_number":os.environ.get("GITHUB_RUN_NUMBER"),"tracked_inventory":entries,"included_documents":selected,
            "note":"Historical docs preserve earlier decisions; V9 ledger supersedes conflicting test-source instructions. No untracked files or media included."},ensure_ascii=False,indent=2))
    print(f"CONTINUITY_BUNDLE {sha} {len(selected)} documents {len(entries)} tracked paths")

if __name__=="__main__":
    p=argparse.ArgumentParser();p.add_argument("--output",required=True);a=p.parse_args()
    make_bundle(Path(a.output))
