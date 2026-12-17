"""Reuse a separately prepared, attested local phonetic environment.
Never install dependencies, download models or silently change the stable app runtime."""
import hashlib,json,os,pathlib,sys,subprocess,re
MODEL="jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
def sha(p):
    with p.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
def directory_fingerprint(directory):
    digest=hashlib.sha256();count=0;size=0
    for p in sorted(item for item in directory.rglob("*") if item.is_file()):
        digest.update(p.relative_to(directory).as_posix().encode("utf-8"));digest.update(b"\0")
        with p.open("rb") as stream:
            for chunk in iter(lambda:stream.read(1024*1024),b""):
                digest.update(chunk);size+=len(chunk)
        count+=1
    return digest.hexdigest(),count,size
def resolve(config,script):
    if not isinstance(config,dict):raise ValueError("verified phonetic runtime required")
    py=pathlib.Path(config["python"]).resolve(strict=True)
    model=pathlib.Path(config["model_directory"]).resolve(strict=True)
    att=pathlib.Path(config["environment_manifest"]).resolve(strict=True)
    ffmpeg=pathlib.Path(config["ffmpeg"]).resolve(strict=True)
    if not py.is_file() or not model.is_dir() or not ffmpeg.is_file() or not att.is_file() or att.stat().st_size>65536:raise ValueError("phonetic runtime files")
    d=json.loads(att.read_text(encoding="utf-8-sig"))
    if d.get("status")!="verified_offline" or d.get("offline") is not True or d.get("language")!="pt" or d.get("device")!="cpu" or d.get("alignment_model")!=MODEL or pathlib.Path(d["model_directory"]).resolve()!=model:raise ValueError("offline model attestation")
    if d.get("worker_script_sha256")!=sha(script):raise ValueError("phonetic worker mismatch")
    h,count,size=directory_fingerprint(model)
    if h!=d.get("model_directory_sha256") or count!=d.get("model_file_count") or size!=d.get("model_total_bytes") or count<1:raise ValueError("phonetic model hash mismatch")
    env=dict(os.environ,HF_HUB_OFFLINE="1",TRANSFORMERS_OFFLINE="1",HF_HUB_DISABLE_TELEMETRY="1",PATH=str(ffmpeg.parent)+os.pathsep+os.environ.get("PATH",""),PYTHONIOENCODING="utf-8")
    return py,model,env
