"""V219 causal replay bridge: authorized local pair only, no target truth or projection.
Emit one bounded event per 250ms frame, using the V217 16-frame context.
"""
import argparse,hashlib,json,pathlib,sys
from v211_tonal_shadow_worker import pcm
from private_pair_batch import digest,local_file
from v216_causal_audio_cache import cache,open_cache,extract,HOP
from v217_context_clock import ContextClock

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("manifest");parser.add_argument("generation")
    args=parser.parse_args()
    path=pathlib.Path(args.manifest).resolve(strict=True)
    if path.stat().st_size>2_000_000 or len(args.generation)!=32:raise ValueError("input")
    d=json.loads(path.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:raise ValueError("scope")
    p=d["pairs"][0];a,b=p["reference"],p["target"]
    if a["video_id"]==b["video_id"] or a["sha256"]==b["sha256"]:raise ValueError("identity")
    if digest(local_file(path.parent,a["annotations"]))!=a["annotations_sha256"]:raise ValueError("annotation")
    x,y=pcm(path.parent,a),pcm(path.parent,b)
    blob=cache(x,a["video_id"],a["sha256"])
    sha=hashlib.sha256(blob).hexdigest()
    ref=open_cache(blob,sha,a["video_id"],a["sha256"])
    clock=ContextClock(ref,args.generation,b["video_id"],16)
    total=int(len(y)/(22050*HOP))
    binding=dict(schema="lyravoxen-causal-replay-v219",generation=args.generation,pair=p["pair_id"],
        reference=a["video_id"],target=b["video_id"],targetSha256=b["sha256"],
        annotationSha256=a["annotations_sha256"],cacheSha256=sha,referenceDuration=len(x)/22050,
        targetDuration=len(y)/22050,total=total,projectionAuthority=False)
    def emit(**kw):print(json.dumps(dict(binding,**kw),allow_nan=False,separators=(",",":")),flush=True)
    emit(kind="start",sequence=0)
    proposed=0
    for i,v in enumerate(extract(y)):
        t=i*HOP
        result=clock.step(args.generation,b["video_id"],t,"playing",v)
        estimate=result.get("referenceSeconds")
        proposed+=estimate is not None
        emit(kind="frame",sequence=i+1,targetSeconds=t,referenceSeconds=estimate,reason=result["reason"])
    emit(kind="finish",sequence=total+1,proposed=proposed)
if __name__=="__main__":main()
