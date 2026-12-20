"""Diagnose the real reference discovery path, without logging keys or protected text."""
import json,os,time
from pathlib import Path
from v238_gospel_discovery import Network
from v247_unified_discovery import run,Cache
key=os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")
Path("evidence").mkdir(exist_ok=True)
report=dict(keyConfigured=bool(key),cases=[],projectionAuthority=False,recordingVerified=False)
if key:
    for v in ("M0phH2a8iFw","4zIwbXuygkY","WCfYHVDS-Sk"):
        t=time.perf_counter()
        # Same existing engine, fresh per-video cache and existing 8-call cap.
        db=Path("evidence").parent/("v289-"+v+".sqlite")
        net=Network(db,8)
        a=run(v,net,Cache(db),key)
        row=dict(id=v,requests=a["requests"],apiMetadata=a.get("context",{}).get("api_metadata",False),
            searchAttempts=len(a.get("vocal_search_attempted",[])),vocalCandidates=len(a["vocal_ref_candidates"]),
            candidateIds=[x["video_id"] for x in a["vocal_ref_candidates"]],
            lyricsCandidates=len(a["lyrics_candidates"]),discographyPairs=len(a["discography_pairs"]),
            unresolvedReasons=a.get("unresolved_reasons",[]),seconds=time.perf_counter()-t)
        assert not a["projection_authority"] and all(not x["recording_verified"] for x in a["vocal_ref_candidates"])
        report["cases"].append(row)
        print("V289_REFERENCE "+json.dumps(row),flush=True)
else:
    report["blocker"]="existing_youtube_api_secret_not_available_to_runner"
Path("evidence/v289-reference.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V289_DIAG "+json.dumps(report),flush=True)
