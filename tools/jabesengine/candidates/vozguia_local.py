"""VozGuia offline file entry point. Emits JSON review events, no production cues."""
import argparse
import os
import json
from pathlib import Path
import time
import numpy as np
from scipy.signal import resample_poly
from v105_follow import decode, choose, tokens, score, consensus, previews
from v102_vozguia import align, subtract
from v107_chroma import chroma, rank
from v98_verified_backing import VerifiedBackingMatcher
from shared_backing_matcher import prepare


def scan(model, clip, offset, lines):
    segments,_=model.transcribe(clip,language="pt",temperature=0,beam_size=5,
              word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
    words=[(w.word if w.probability>=.55 else "uncertainwordtoken",offset+w.start,offset+w.end) for s in segments for w in s.words or []
           if 0<=w.start<w.end<=len(clip)/16000+.05]
    return score(lines,words)


def analyse(video,folder,ffmpeg,model_factory,phonetics=None,nemotron=None,caption_lang=None):
    start=time.perf_counter()
    files={p.name:p for p in sorted(folder.iterdir()) if p.is_file() and not p.is_symlink()
           and p.suffix.lower() in (".mp3",".wav",".flac",".wma",".ogg",".m4a")}
    if not 2<=len(files)<=12:
        raise ValueError("provide 2 to 12 local reference tracks")
    try:
        selection=choose(video,files,ffmpeg)
    except ValueError as err:
        if str(err)!="no unique shared backing":
            raise
        # Review-only fallback. A cover or key change cannot authorize time transfer.
        target=chroma(decode(video,ffmpeg)[0])
        catalog={k:chroma(decode(v,ffmpeg)[0]) for k,v in files.items()}
        yield dict(stage="harmonic_review",match=rank(target,catalog),automaticProjection=False)
        return
    yield dict(stage="reference",**selection)
    source=files[selection["winner"]]
    lyric_file=source.with_suffix(".txt")
    if lyric_file.is_symlink() or not lyric_file.is_file():
        raise ValueError("missing local verified lyric file")
    original=[line.strip() for line in lyric_file.read_text(encoding="utf-8-sig").splitlines()
              if line.strip()]
    lines=[tokens(line) for line in original]
    if not lines or len(lines)>500:
        raise ValueError("invalid lyrics")
    voice=decode(source,ffmpeg)[0]
    backing=decode(video,ffmpeg)[0]
    ref=prepare(voice,22050)
    matcher=VerifiedBackingMatcher(prepare(backing,22050))
    clock=np.median([h["playbackStart"]-h["referenceStart"] for h in selection["anchors"]])
    vocal,negative=[resample_poly(x,320,441).astype("f") for x in (voice,backing)]
    # An isolated track can be almost silent for duplicates. Keep raw in that case.
    method="raw"
    try:
        shifted,_=align(vocal,negative,selection["anchors"],16000)
        residual,_=subtract(vocal,shifted,16000)
        ratio=np.linalg.norm(residual)/max(np.linalg.norm(vocal),1e-8)
        if .03<ratio<.95:
            vocal=residual/max(1.,float(np.max(abs(residual))))
            method="intro_subtraction"
    except ValueError:
        pass
    yield dict(stage="preprocessing",method=method,automaticProjection=False)
    evidence=None
    if phonetics is not None:
        from v112_ptbr import Evidence
        evidence=Evidence(phonetics,original)
        yield dict(stage="phonetic_setup",engine=evidence.ctc.kind,usable=len(evidence.usable),
                   total=len(original),automaticProjection=False)
    model=model_factory()
    cues=[]
    views=[]
    blocked=set()
    for sec in range(0,int(len(vocal)/16000)-5,12):
        other=max(0,round((sec+clock)*16000))
        control=negative[other:other+480000]
        clip=vocal[sec*16000:sec*16000+480000]
        if len(control)<len(clip)-1600:
            break
        blocked.update(h["line"] for h in scan(model,control,other/16000,lines))
        views.append(scan(model,clip,sec,lines))
        analysis=None
        if evidence is not None:
            analysis=evidence.inspect(clip,control,sec,other/16000)
            blocked.update(analysis["negative"])
            blocked.update(analysis["ambiguous"])
        confirmed=[h for h in consensus(views) if h["line"] not in blocked
                   and lines.count(lines[h["line"]-1])==1]
        if analysis is not None:
            # No approximate transcript can unlock a cue. Disagreement remains visible.
            joint=[]
            for record in analysis["review"]:
                line=record["line"]
                exact=next((a for a in confirmed if a["line"]==line and a["exactVotes"]>=2),None)
                record["agreesWithExactText"]=bool(exact and abs(exact["start"]-record["start"])<=.35
                                                     and abs(exact["end"]-record["end"])<=.35)
                if record["agreesWithExactText"]:
                    joint.append(exact)
            confirmed=joint
        near=[]
        for row in confirmed:
            for delta in (1,3,5):
                hit=matcher.match(ref,max(0,row["start"]-delta))
                if hit and abs(hit["playbackStart"]-hit["referenceStart"]-clock)<.025:
                    near.append(hit)
        cues=previews(confirmed,near)
        for cue in cues:
            cue["tokens"]=lines[cue["line"]-1]
            cue["text"]=original[cue["line"]-1]
        yield dict(stage="replace_review",through=sec+len(clip)/16000,preview=cues,
                   phoneticEvidence=analysis,blocked=sorted(blocked),elapsed=time.perf_counter()-start,
                   automaticProjection=False)

    if caption_lang:
        from v111_caption import read, compare_captions
        import subprocess
        try:
            screen=read(video,original,lang=caption_lang,limit=300)
            yield dict(stage="caption_review",evidence=compare_captions(screen,cues),
                       automaticProjection=False)
        except (OSError,subprocess.SubprocessError) as err:
            yield dict(stage="caption_unavailable",reason=type(err).__name__,automaticProjection=False)
    if nemotron is not None:
        # Optional cross-check after the progressive path, never writes cues.
        from v116_nemotron import run
        report=run(*nemotron, {"vocal":source,"playback":video},original[:6],
                   playback_delta=float(clock))
        yield dict(stage="nemotron_review",evidence=report,automaticProjection=False)


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("video",type=Path)
    parser.add_argument("references",type=Path)
    parser.add_argument("model",type=Path)
    parser.add_argument("--phonetics",type=Path,help="local PT-BR model configuration")
    parser.add_argument("--nemotron",nargs=2,type=Path,metavar=("CLI","GGUF"))
    parser.add_argument("--captions",choices=["por","eng"],help="Review embedded captions after acoustic analysis")
    args=parser.parse_args()
    pair=[p.resolve(strict=True) for p in args.nemotron] if args.nemotron else None
    def load():
        from faster_whisper import WhisperModel
        return WhisperModel(str(args.model.resolve(strict=True)),device="cpu",
                            compute_type="int8",local_files_only=True)
    configured=os.getenv("VOZGUIA_PTBR_CONFIG")
    profile=args.phonetics or (Path(configured) if configured else Path(__file__).with_name("vozguia.ptbr.local.json"))
    if args.phonetics is not None or configured or profile.exists():
        profile=profile.resolve(strict=True)
    else:
        profile=None
    for event in analyse(args.video.resolve(strict=True),args.references.resolve(strict=True),"ffmpeg",load,profile,pair,args.captions):
        print(json.dumps(event,allow_nan=False),flush=True)

