"""Passive runtime discovery for projects. Does not start apps, open a browser or install."""
from pathlib import Path
import argparse
import importlib.util
import json
import os
import shutil


# V122: exact operator-selected synchronization toolset. Detection is not execution.
def sync14_detected(detected):
    probes = (
        ("WhisperX", "VozGuia", ("python:whisperx",)),
        ("Wav2Vec2 pt-BR", "VozGuia", ("python:transformers",)),
        ("HT-Demucs", "VozGuia", ("demucs", "python:demucs")),
        ("Montreal Forced Aligner", "VozGuia", ("mfa",)),
        ("UFPAlign", "VozGuia", ("UFPALIGN_ROOT",)),
        ("CTC Segmentation", "VozGuia", ("python:ctc_segmentation",)),
        ("Basic Pitch", "FastSync", ("python:basic_pitch",)),
        ("CREPE", "FastSync", ("python:torchcrepe", "python:crepe")),
        ("Matchmaker", "FastSync", ("python:matchmaker",)),
        ("Online Time Warping (OLTW)", "FastSync", ("python:matchmaker",)),
        ("stable-ts", "VozGuia", ("python:stable_whisper",)),
        ("SOFA", "VozGuia", ("SOFA_ROOT",)),
        ("Essentia", "FastSync", ("python:essentia",)),
        ("All-In-One Music Structure Analyzer", "FastSync", ("python:allin1", "python:allin1_infer")),
    )
    return [dict(name=name, route=route, runtimeSignal=any(detected.get(key, False) for key in keys),
                 executionVerified=False, automaticProjection=False) for name, route, keys in probes]


def inventory(project=None):
    result = {}
    for binary in ("espeak-ng","mfa","ffmpeg","tesseract","open-webui","ollama","llama-cli",
                   "whisper-cli","pdftotext","locally-uncensored","lms","demucs"):
        result[binary]=bool(shutil.which(binary))
    for module in ("transformers","torch","phonemizer","qwen_asr","open_webui","faster_whisper",
                   "onnxruntime","demucs","whisperx","stable_whisper","praatio","librosa",
                   "essentia","rapidocr","sherpa_onnx","paddleocr","basic_pitch",
                   "ctc_segmentation","torchcrepe","crepe","matchmaker","allin1","allin1_infer"):
        result["python:"+module]=importlib.util.find_spec(module) is not None
    if project is not None:
        root=Path(project).resolve(strict=True)
        for name in ("magnitude-test","magnitude-core","magnitude-mcp","@huggingface/transformers",
                     "tesseract.js","onnxruntime-web"):
            path=root/"node_modules"/name/"package.json"
            result["npm:"+name]=path.is_file() and json.loads(path.read_text(encoding="utf8")).get("name")==name
    for name in ("LOCALLY_UNCENSORED_EXE","UFPALIGN_ROOT","VOZGUIA_PTBR_CONFIG"):
        value=os.environ.get(name)
        result[name]=bool(value) and (Path(value,"ufpalign.sh") if name=="UFPALIGN_ROOT" else Path(value)).is_file()
    # A configured SOFA checkout is only a script-presence signal, not a model check.
    root = os.environ.get("SOFA_ROOT")
    result["SOFA_ROOT"] = bool(root) and (Path(root) / "infer.py").is_file()
    return dict(detected=result, sync14=sync14_detected(result), executionVerified=False,automaticNetwork=False)


def webui_models(port=8080):
    """Read model identifiers from a user-selected local Open WebUI only, without proxy or redirect."""
    import http.client
    if not 1<=port<=65535:
        raise ValueError("invalid port")
    token=os.environ.get("OPEN_WEBUI_API_KEY")
    if not token:
        raise ValueError("local Open WebUI token not configured")
    conn=http.client.HTTPConnection("127.0.0.1",port,timeout=4)
    try:
        conn.request("GET","/api/models",headers={"Authorization":"Bearer "+token})
        response=conn.getresponse()
        if response.status!=200:
            raise RuntimeError("local service returned "+str(response.status))
        rows=json.loads(response.read(2_000_000))["data"]
        return dict(modelIDs=[r["id"] for r in rows],inference=False,localInferenceVerified=False)
    finally:
        conn.close()


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("--project",type=Path)
    parser.add_argument("--local-webui-port",type=int)
    parser.add_argument("--web-api",action="store_true",help="Include passive, optional Web API lab inventory")
    opts=parser.parse_args()
    result=inventory(opts.project)
    if opts.local_webui_port is not None:
        result["webui"]=webui_models(opts.local_webui_port)
    if opts.web_api:
        from web_api_lab import passive_status
        result["webApi"] = passive_status()
    print(json.dumps(result))

