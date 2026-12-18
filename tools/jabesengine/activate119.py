"""On-demand, local checks for the actual components. No package downloads or projection."""
from pathlib import Path
import sys, subprocess, json, tempfile, wave
from runtime_inventory import inventory
from economy116 import compact,restore

ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/"candidates"))

def tokens(log, encoding):
    with tempfile.TemporaryDirectory() as tmp:
        vault=Path(tmp)/"audit"
        preview,stats=compact(log,vault)
        raw=log.read_bytes()
        if not raw or restore(vault,stats["sha256"])!=raw:
            raise ValueError("missing or unrecoverable log")
        before=len(encoding.encode_ordinary(raw.decode("utf8","replace")))
        after=len(encoding.encode_ordinary(preview.decode()))
        # Prefer the original if a short log or missing critical entries make a preview unhelpful.
        full=after>=before or stats["omitted_errors"] or stats["omitted_results"]
        selected=before if full else after
        return dict(original=before,preview=after,selected=selected,reduction=round(100*(1-selected/before),2),
                    omitted_errors=stats["omitted_errors"],omitted_results=stats["omitted_results"])

def speech(model):
    import numpy as np
    from phonemizer import phonemize
    from faster_whisper import WhisperModel
    from faster_whisper.vad import get_speech_timestamps
    from v116_nemotron import compare
    from v112_forced import forced
    phrase="Hoje pela manhã todos chegaram cedo para ouvir a música e cantar juntos"
    ipa=phonemize(phrase,language="pt-br",backend="espeak",strip=True,with_stress=False)
    if not ipa.strip():
        raise ValueError("empty phones")
    with tempfile.TemporaryDirectory() as tmp:
        root=Path(tmp)
        audio=root/"speech.wav"
        subprocess.run(["espeak-ng","-v","pt-br","-s","145","-w",str(root/"in.wav"),phrase],check=True)
        subprocess.run(["ffmpeg","-v","error","-i",str(root/"in.wav"),"-ac","1","-ar","16000",str(audio)],check=True)
        with wave.open(str(audio)) as f:
            samples=np.frombuffer(f.readframes(f.getnframes()),dtype="<i2").astype("f")/32768
        # Controlled import only. These are known fixture boundaries.
        txt=root/"speech.txt"
        txt.write_text(phrase)
        grid=root/"times.TextGrid"
        grid.write_text('File type = "ooTextFile"\nObject class = "TextGrid"\n\n0\n1\n<exists>\n1\n"IntervalTier"\n"words"\n0\n1\n1\n0\n1\n"teste"\n')
        report=forced(audio,txt,{"provider":"textgrid","grid":grid,"tier":"words"})
        if len(report["intervals"])!=1 or report["automaticProjection"]:
            raise ValueError("TextGrid guard")
        zero=np.zeros_like(samples)
        speech_regions=get_speech_timestamps(samples)
        if not speech_regions or get_speech_timestamps(zero):
            raise ValueError("VAD control")
        engine=WhisperModel(str(model.resolve(strict=True)),device="cpu",compute_type="int8",
                            cpu_threads=3,local_files_only=True)
        def decode(clip):
            segments,_=engine.transcribe(clip,language="pt",temperature=0,beam_size=5,
                                         condition_on_previous_text=False,vad_filter=True)
            return " ".join(s.text for s in segments)
        result=compare([phrase],decode(samples),decode(zero))
        print("V119_SPEECH",json.dumps(dict(**result,vad_regions=len(speech_regions),
              ipa_length=len(ipa),textgrid_import=True)),flush=True)
        if result["margin"]<=0 or result["playback"]["heard"]:
            raise ValueError("speech control failed")

def controls(lang):
    checks=[["capability_router.py"],["-m","unittest","test_textgrab118","test_local_project",
            "test_vozguia","test_v116","test_ingest116","test_economy116"],
            ["candidates/test_v107_chroma.py"],["candidates/test_v102_pairs.py"],["verify118.py",lang]]
    import os
    env=dict(os.environ,OPENBLAS_NUM_THREADS="1",PYTHONPATH=os.pathsep.join([str(ROOT),str(ROOT/"candidates")]))
    errors=[]
    for args in checks:
        try:
            subprocess.run([sys.executable,*args],cwd=ROOT,env=env,check=True,timeout=120)
        except subprocess.SubprocessError:
            errors.append(args[0])
    print("V119_CONTROLS",json.dumps(dict(groups=len(checks),failed=errors,automaticProjection=False)))
    if errors:
        raise SystemExit(1)

if __name__=="__main__":
    import argparse
    cli=argparse.ArgumentParser()
    cli.add_argument("mode",choices=["local","speech","tokens"])
    cli.add_argument("--model",type=Path)
    cli.add_argument("--logs",nargs="+",type=Path)
    cli.add_argument("--lang",choices=["por","eng"],default="por")
    args=cli.parse_args()
    if args.mode=="local":
        print("V119_DETECTED",json.dumps([k for k,v in inventory(ROOT)["detected"].items() if v]))
        controls(args.lang)
    elif args.mode=="speech":
        if not args.model:
            cli.error("--model required")
        speech(args.model)
    else:
        if not args.logs:
            cli.error("--logs required")
        import tiktoken
        enc=tiktoken.get_encoding("o200k_base")
        for log in args.logs:
            print("V119_TOKENS",json.dumps(tokens(log,enc)))
