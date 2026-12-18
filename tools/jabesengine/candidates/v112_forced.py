"""Optional PT-BR aligners for a pre-cut clip. No projection or positive recognition."""
import argparse
import hashlib
import sys
import json
import math
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
import wave


def local(name):
    return Path(name).resolve(strict=True)


def intervals(grid,tier):
    # Import TextGrid output independently of the aligner that created it.
    from praatio import textgrid
    tg=textgrid.openTextgrid(str(grid),includeEmptyIntervals=False)
    if tier not in tg.tierNames:
        raise ValueError("select an actual interval tier: "+str(tg.tierNames))
    return [(float(a),float(b),s) for a,b,s in tg.getTier(tier).entries if s.strip()]


def forced(clip,transcript,config):
    wav=local(clip)
    txt=local(transcript)
    text=txt.read_text(encoding="utf-8-sig").strip()
    with wave.open(str(wav)) as src:
        duration=src.getnframes()/src.getframerate()
        if src.getnchannels()!=1 or src.getframerate()!=16000 or src.getsampwidth()!=2:
            raise ValueError("use mono 16 kHz, 16-bit PCM WAV")
    if not .25<=duration<=30 or not text or len(text)>2000:
        raise ValueError("one short clip and its matching transcript required")
    engine=config["provider"]
    env=dict(os.environ,HF_HUB_OFFLINE="1",TRANSFORMERS_OFFLINE="1")
    with TemporaryDirectory() as tmp:
        work=Path(tmp)
        grid=work/"clip.TextGrid"
        if engine=="mfa":
            # Default preserves the historical contract; wider search is opt-in and bounded.
            beam=config.get("beam",10)
            if type(beam) is not int or not 10<=beam<=200:
                raise ValueError("MFA beam must be an integer between 10 and 200")
            command=["mfa","align_one",str(wav),str(txt),str(local(config["dictionary"])),
                     str(local(config["acoustic"])),str(grid)]
            if beam!=10:
                command.extend(["--beam",str(beam)])
            subprocess.run(command,cwd=work,env=env,check=True,timeout=240)
        elif engine=="ufpalign":
            root=local(config["root"])
            # Upstream writes under KALDI_ROOT/egs/UFPAlign/s5 and removes existing data.
            # Require explicit disposable Kaldi root; refuse existing recipe data.
            if config.get("disposable_kaldi") is not True:
                raise ValueError("UFPAlign requires an explicitly disposable Kaldi root")
            kaldi=local(config["kaldi_root"])
            egs=kaldi/"egs"
            recipe=egs/"UFPAlign"/"s5"
            if not egs.is_dir() or any(p.is_symlink() for p in (egs,recipe.parent,recipe)):
                raise ValueError("invalid or linked UFPAlign recipe")
            # Exclusive lock for all invocations of this adapter against this root.
            lock=kaldi/".lyravoxen-ufpalign.lock"
            fd=os.open(lock,os.O_CREAT|os.O_EXCL|os.O_WRONLY,0o600)
            try:
                if (recipe/"data").exists() or (recipe/"data").is_symlink():
                    raise ValueError("UFPAlign recipe data already exists; use a fresh disposable root")
                (work/"clip.wav").write_bytes(wav.read_bytes())
                (work/"clip.txt").write_text(text,encoding="utf-8")
                env["KALDI_ROOT"]=str(kaldi)
                subprocess.run(["bash",str(local(root/"ufpalign.sh")),str(work/"clip.wav"),
                                str(work/"clip.txt"),"mono"],cwd=root,env=env,check=True,timeout=240)
                # Exact current upstream output location, never a stale grid elsewhere.
                out=recipe/"data"/"tg"
                candidate=out/"clip.TextGrid"
                if not candidate.is_file() or any(p.is_symlink() for p in (recipe.parent,recipe,recipe/"data",out,candidate)):
                    raise RuntimeError("UFPAlign did not produce the expected fresh TextGrid")
                grid=work/"clip.TextGrid"
                grid.write_bytes(candidate.read_bytes())
            finally:
                os.close(fd)
                lock.unlink()
        elif engine=="sofa":
            # Explicitly supplied compatible Portuguese singing model and lexicon.
            # Never download or substitute a model from a different language.
            root=local(config["root"])
            checkpoint=local(config["checkpoint"])
            dictionary=local(config["dictionary"])
            if config.get("language")!="pt-BR" or config.get("singing_model") is not True:
                raise ValueError("SOFA requires a verified pt-BR singing model and dictionary")
            for path,key in ((checkpoint,"checkpoint_sha256"),(dictionary,"dictionary_sha256")):
                with path.open("rb") as stream:
                    actual=hashlib.file_digest(stream,"sha256").hexdigest()
                if actual!=config.get(key):
                    raise ValueError("SOFA asset hash mismatch: "+key)
            (work/"clip.wav").write_bytes(wav.read_bytes())
            (work/"clip.lab").write_text(text,encoding="utf-8")
            python=str(local(config.get("python",sys.executable)))
            subprocess.run([python,str(local(root/"infer.py")),"--ckpt",str(checkpoint),
                            "--folder",str(work),"--dictionary",str(dictionary),
                            "--g2p","Dictionary","--out_formats","TextGrid"],
                           cwd=root,env=env,check=True,timeout=240)
            outputs=[f for f in work.rglob("*") if f.suffix.lower()==".textgrid"]
            if len(outputs)!=1:
                raise RuntimeError("SOFA did not produce one TextGrid")
            grid=outputs[0]
        elif engine=="textgrid":
            grid=local(config["grid"])
        elif engine=="qwen3-forced":
            os.environ.update(HF_HUB_OFFLINE="1",TRANSFORMERS_OFFLINE="1")
            import torch
            from qwen_asr import Qwen3ForcedAligner
            model=Qwen3ForcedAligner.from_pretrained(str(local(config["folder"])),
                    dtype=torch.float32,device_map="cpu",local_files_only=True)
            result=model.align(audio=str(wav),text=text,language="Portuguese")[0]
            rows=[(float(w.start_time),float(w.end_time),w.text) for w in result.items]
        else:
            raise ValueError("unknown forced provider")
        if engine!="qwen3-forced":
            tier=config["tier"]
            if engine=="ufpalign":
                tier={"words":"grafemas","phones":"fonemas"}.get(tier,tier)
            rows=intervals(grid,tier)
    if not rows:
        raise ValueError("empty alignment")
    end=0.
    for a,b,token in rows:
        if not math.isfinite(a+b) or not 0<=a<b<=duration+.05 or a<end-.001:
            raise ValueError("invalid or overlapping intervals")
        end=b
    result=dict(provider=engine,unit=config.get("tier","word"),seconds=duration,
                intervals=rows,textSupplied=True,independentRecognition=False,
                automaticProjection=False)
    if engine in ("mfa","ufpalign") and config.get("tier") in ("words","grafemas"):
        # Kaldi epsilon is a nonlexical interval, not a transcript word.
        # Validate the original clock above; retain the gaps and original timestamps.
        reserved={"<eps>"} if engine=="mfa" else {"<eps>","sil"}
        result["nonLexicalIntervals"]=[row for row in rows if row[2].strip() in reserved]
        result["intervals"]=[row for row in rows if row[2].strip() not in reserved]
        if not result["intervals"]:
            raise ValueError(engine+" returned no lexical intervals")
    return result


if __name__=="__main__":
    cli=argparse.ArgumentParser()
    cli.add_argument("wav")
    cli.add_argument("transcript")
    cli.add_argument("config",type=Path)
    args=cli.parse_args()
    cfg=json.loads(args.config.read_text(encoding="utf-8"))
    print(json.dumps(forced(args.wav,args.transcript,cfg),ensure_ascii=False,allow_nan=False))

