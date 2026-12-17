"""V85: execute existing phonetic worker on the previously verified sung recording.
Diagnostic only: no independent word timestamps, no production or projection approval.
No audio, weights, lyrics or raw word results are published by this benchmark.
"""
import hashlib,json,math,os,pathlib,statistics,subprocess,sys,time
from v82_phonetic_runtime import resolve
from v78_fastsync_integrated import align_known_text,words
ROOT=pathlib.Path(__file__).resolve().parents[3]
root=pathlib.Path(sys.argv[1]).resolve()
output=pathlib.Path("v85-phonetic.json")
model=root/"models"
worker=ROOT/"tools/whisperx-aligner/align.py"
audio=root/"3-v.mp3"
old=json.loads(pathlib.Path(sys.argv[2]).read_text())
def sha(p):
    with p.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
assert sha(audio)==old["hashes"]["3-v"],"recording identity"
# The first verse begins with these two short lines (Harpa 3).
# Use a bounded initial window; no assumed ground-truth timestamps.
lines=[dict(id="verse1-line1",text="Plena paz e santo gozo"),dict(id="verse1-line2",text="Tenho em ti, ó meu Jesus")]
negative=[dict(id="negative-1",text="O trem chegou cedo"),dict(id="negative-2",text="O jardim estava cheio de pedras")]
clip=root/"first-window.wav"
ffmpeg=pathlib.Path(sys.argv[3]).resolve(strict=True)
subprocess.run([str(ffmpeg),"-nostdin","-v","error","-y","-i",str(audio),"-t","40","-ac","1","-ar","16000",str(clip)],check=True,timeout=45)
config=dict(python=sys.executable,model_directory=str(model),environment_manifest=str(root/"attestation.json"),ffmpeg=str(ffmpeg))
phonetic=resolve(config,worker)
python,model_dir,env=phonetic
report=dict(schema="fastsync-v85-phonetic-diagnostic-v1",recordingSha256=sha(audio),clipSha256=sha(clip),workerSha256=sha(worker),modelAttestation=json.loads((root/"attestation.json").read_text()),windowSeconds=40,independentWordAnnotations=False,automaticProjection=False,productionApproved=False,cases={})
# Do not leak paths from the runner into the diagnostic artifact.
report["modelAttestation"].pop("model_directory",None)
def save():
    output.write_text(json.dumps(report,ensure_ascii=False,allow_nan=False,indent=2),encoding="utf-8")
def probe(label,case):
    expected=[w for line in case for w in words(line["text"])]
    request=dict(protocolVersion=1,audioPath=str(clip),modelDirectory=str(model_dir),lyricsText=" ".join(c["text"] for c in case),languageCode="pt")
    start=time.perf_counter()
    p=subprocess.run([str(python),str(worker)],input=json.dumps(request),text=True,encoding="utf-8",env=env,capture_output=True,timeout=240)
    result=dict(workerExit=p.returncode,elapsedSeconds=time.perf_counter()-start,expectedWords=len(expected))
    report["cases"][label]=result
    if p.returncode!=0:
        result["status"]="worker_error"
        try:result["error"]=str(json.loads(p.stdout).get("error","unknown"))[:500]
        except ValueError:result["error"]="non-json response"
        save();return
    d=json.loads(p.stdout)
    assert d.get("status")=="ok" and d.get("engine")=="whisperx" and d.get("language_code")=="pt"
    actual=d["words"];scores=[float(q["score"]) for q in actual if "score" in q]
    assert all(math.isfinite(s) and 0<=s<=1 for s in scores)
    result.update(status="inference_executed",returnedWords=len(actual),lexicalSequenceMatches=[w for q in actual for w in words(q["word"])]==expected,scoreMedian=statistics.median(scores) if scores else None,aboveThreshold=sum(s>=.55 for s in scores),timings=d.get("timings"),resources=d.get("resources"))
    # Exercise the exact production candidate function with its existing strict gate.
    try:
        cards=align_known_text(clip,{},phonetic,case)
        result["existingCandidateGateAccepted"]=True
        result["candidateIntervals"]=[{"start":q["start"],"end":q["end"]} for q in cards]
    except (ValueError,OSError,subprocess.SubprocessError) as exc:
        result["existingCandidateGateAccepted"]=False
        result["candidateGateReason"]=str(exc)[:200]
    save()
save()
probe("sung_known_text",lines)
probe("same_audio_wrong_text",negative)
report["inferenceExecuted"]=all(q.get("status")=="inference_executed" for q in report["cases"].values())
report["positiveGateAccepted"]=report["cases"]["sung_known_text"].get("existingCandidateGateAccepted",False)
report["negativeGateRejected"]=not report["cases"]["same_audio_wrong_text"].get("existingCandidateGateAccepted",False)
save()
print("V85_PHONETIC",json.dumps({k:report[k] for k in ("inferenceExecuted","positiveGateAccepted","negativeGateRejected","productionApproved")}),flush=True)
# A rejected positive or an accepted negative is a diagnostic failure, not a build approval.
assert report["inferenceExecuted"] and report["positiveGateAccepted"] and report["negativeGateRejected"],"phonetic candidate gates not proven; inspect diagnostic"
