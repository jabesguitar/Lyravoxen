"""Create a source-only, hash-inventoried FastSync runtime bundle.
No model weights, audio, credentials or third-party binaries included."""
import argparse,hashlib,json,pathlib,shutil,zipfile
MODULES=("v82_phonetic_runtime.py","v78_fastsync_integrated.py","v78_complement.py","v79_media_resolution.py","v72_fastsync.py","v73_fastsync_stream.py","v75_musical_evidence.py","v61_short_recovery.py","v62_percussion_recovery.py","v59_occurrence_core.py","shared_backing_matcher.py","long_card_match.py","harmony_affine_fallback.py","hybrid_arrangement_engine.py","cover_alignment_engine.py","recording_pair_router.py","fastsync-runtime-base.txt","fastsync-runtime-optional-cover.txt")
root=pathlib.Path(__file__).resolve().parents[3]
def build(output,commit):
    if len(commit)!=40 or any(c not in "0123456789abcdef" for c in commit):raise ValueError("commit SHA")
    paths=["tools/jabesengine/candidates/"+n for n in MODULES]+["tools/whisperx-aligner/align.py"]
    files=[]
    for name in paths:
        data=(root/name).read_bytes()
        files.append(dict(path=name,sha256=hashlib.sha256(data).hexdigest(),size=len(data)))
    manifest=dict(schema="fastsync-runtime-source-v1",commit=commit,entrypoint=paths[0],files=files,baseRequirements="tools/jabesengine/candidates/fastsync-runtime-base.txt",optionalCoverRequirements="tools/jabesengine/candidates/fastsync-runtime-optional-cover.txt",containsModels=False,containsMedia=False,productionApproved=False)
    with zipfile.ZipFile(output,"w",compression=zipfile.ZIP_DEFLATED,compresslevel=9) as z:
        for name in paths:
            info=zipfile.ZipInfo(name,(2020,1,1,0,0,0));info.compress_type=zipfile.ZIP_DEFLATED
            z.writestr(info,(root/name).read_bytes())
        z.writestr("fastsync-bundle-manifest.json",json.dumps(manifest,sort_keys=True,indent=2))
    with zipfile.ZipFile(output) as z:
        for f in files:assert hashlib.sha256(z.read(f["path"])).hexdigest()==f["sha256"]
    print("FASTSYNC_SOURCE_BUNDLE",json.dumps(dict(files=len(files),commit=commit,sha256=hashlib.sha256(output.read_bytes()).hexdigest(),productionApproved=False)),flush=True)
if __name__=="__main__":
    a=argparse.ArgumentParser();a.add_argument("output",type=pathlib.Path);a.add_argument("--commit",required=True);q=a.parse_args();build(q.output,q.commit)
