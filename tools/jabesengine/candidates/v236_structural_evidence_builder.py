"""V236 build the V235 input from authorized local/cached recordings, no WAV requirement.
No network, YouTube extraction, target lyric timestamps or projection authority.
The explicit musical score/card association and recording provenance remain inputs.
"""
import base64,hashlib,json,math,sys
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import resample_poly
from v79_media_resolution import resolve_asset, path_in, sha as file_sha
from v216_causal_audio_cache import SR,cache,open_cache
from v232_structural_causal_bridge import Binding,grid_digest,sha,Cache,prepare

def unique(pairs):
    result={}
    for k,v in pairs:
        if k in result:raise ValueError("duplicate JSON member")
        result[k]=v
    return result

def audio(root,entry,recording):
    if entry.get("id")!=recording or not isinstance(entry.get("provenance"),str) or not entry["provenance"].strip():
        raise ValueError("recording provenance")
    resolved=resolve_asset(root,entry,set(),False)
    path=path_in(root,resolved["path"])
    expected=entry["sha256"]
    with sf.SoundFile(path) as stream:
        sr=stream.samplerate
        if not 8000<=sr<=96000 or not 1<=stream.channels<=2 or not 8*sr<=len(stream)<=330*sr:
            raise ValueError("audio bounds")
        blocks=[]
        for data in stream.blocks(blocksize=65536,dtype="float32",always_2d=True):
            if not np.isfinite(data).all():raise ValueError("nonfinite audio")
            blocks.append(data.mean(axis=1,dtype=np.float32))
        x=np.concatenate(blocks)
    if sr!=SR:
        d=math.gcd(sr,SR);x=resample_poly(x,SR//d,sr//d)
    if len(x)>330*SR or file_sha(path)!=expected:raise ValueError("changed or oversized audio")
    blob=cache(x,recording,expected);digest=sha(blob)
    open_cache(blob,digest,recording,expected)
    return dict(blob=base64.b64encode(blob).decode("ascii"),digest=digest,source=expected)

def build(plan_path,expected_digest=None):
    path=Path(plan_path).resolve(strict=True);root=path.parent
    if path.stat().st_size>2_000_000:raise ValueError("plan limit")
    raw=path.read_bytes()
    if len(raw)>2_000_000 or (expected_digest is not None and sha(raw)!=expected_digest):
        raise ValueError("plan digest")
    plan=json.loads(raw.decode("utf-8-sig"),object_pairs_hook=unique)
    if plan["schema"]!="lyravoxen-structural-plan-v236" or plan["authorized_local_inputs"] is not True:raise ValueError("scope")
    b=Binding(**plan["binding"])
    c,o=plan["chords"],plan["occurrences"]
    if not isinstance(plan.get("score_provenance"),str) or not plan["score_provenance"].strip() or grid_digest(c,o)!=plan["grid"]:raise ValueError("score identity")
    if plan["reference"]["sha256"]==plan["target"]["sha256"]:raise ValueError("same asset")
    a=audio(root,plan["reference"],b.reference);z=audio(root,plan["target"],b.recording)
    def unwrap(q):return Cache(base64.b64decode(q["blob"],validate=True),q["digest"],q["source"])
    # Verify a real preparation before emitting a package; no fabricated timings.
    p=prepare(b,c,o,plan["grid"],unwrap(a),unwrap(z))
    m=dict(schema="lyravoxen-structural-v233",authorized_local_inputs=True,binding=b.__dict__,
           chords=c,occurrences=o,grid=plan["grid"],reference=a,target=z,
           provenance=dict(score=plan["score_provenance"],reference=plan["reference"]["provenance"],target=plan["target"]["provenance"]))
    return m,dict(proposed=sum(t is not None for _,t in p.lines),total=len(p.lines),anchors=len(p.anchors),duration=p.target_duration,projectionAuthority=False)

def main():
    if len(sys.argv) not in (3,4):raise ValueError("plan and output")
    manifest,report=build(sys.argv[1],sys.argv[3] if len(sys.argv)==4 else None)
    with Path(sys.argv[2]).open("x",encoding="utf-8") as f:json.dump(manifest,f,separators=(",",":"),allow_nan=False)
    print("V236_RESULT "+json.dumps(report,allow_nan=False))
if __name__=="__main__":main()
