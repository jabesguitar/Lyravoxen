"""V233 bounded JSON worker for a .NET review-only adapter, no media access."""
import sys,json,hashlib,base64
from pathlib import Path
from v232_structural_causal_bridge import Binding,Cache,prepare,grid_digest

def main():
    path=Path(sys.argv[1])
    if path.stat().st_size>5_000_000:raise ValueError("manifest size")
    raw=path.read_bytes()
    digest=hashlib.sha256(raw).hexdigest()
    if digest!=sys.argv[2]:raise ValueError("manifest changed")
    m=json.loads(raw)
    if m["schema"]!="lyravoxen-structural-v233" or m["authorized_local_inputs"] is not True:raise ValueError("scope")
    b=Binding(**m["binding"])
    def load(c):return Cache(base64.b64decode(c["blob"],validate=True),c["digest"],c["source"])
    p=prepare(b,m["chords"],m["occurrences"],m["grid"],load(m["reference"]),load(m["target"]))
    result=dict(schema="lyravoxen-structural-result-v233",manifest=digest,binding=b.__dict__,
                grid=p.grid,reference_sha=p.reference_sha,target_sha=p.target_sha,
                duration=p.target_duration,receipt=p.receipt,
                lines=[dict(id=i,start=t) for i,t in p.lines],projectionAuthority=False,requiresReview=True)
    print(json.dumps(result,separators=(",",":"),allow_nan=False),flush=True)
if __name__=="__main__":main()
