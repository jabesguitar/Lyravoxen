"""V248: qualified local visual observations + flexible evidence routing.
No YouTube capture, no source download, no catalogue write or lyric-onset claim.
Positive OCR observations supplement (never replace) phonetic/harmonic evidence.
"""
import hashlib,math,re,time
from pathlib import Path
from v242_evidence_router import Binding,Evidence,decision,Route
from video_caption_evidence import normalized
from v249_fast_visual import scan_fast
def digest(path):
    h=hashlib.sha256()
    with path.open("rb") as f:
        for block in iter(lambda:f.read(1024*1024),b""):h.update(block)
    return h.hexdigest()
def visual(path,binding,expected_sha,roi,authorized_local):
    if not isinstance(binding,Binding) or authorized_local is not True or not re.fullmatch(r"[0-9a-f]{64}",str(expected_sha)):raise ValueError("source authorization/binding")
    p=Path(path).resolve(strict=True)
    if not p.is_file() or p.stat().st_size>250_000_000 or digest(p)!=expected_sha:raise ValueError("source integrity")
    start=time.perf_counter();raw=scan_fast(p,roi)
    if digest(p)!=expected_sha:raise ValueError("source changed")
    cards=raw["cards"];duration=raw["sourceDuration"]
    if not math.isfinite(duration) or not 0<duration<=300 or len(cards)>1200:raise ValueError("visual inventory")
    checked=[];end=0
    for c in cards:
        a,b=c["start"],c["end"];text=c["text"]
        if not all(math.isfinite(x) for x in (a,b,c["minConfidence"])) or not end<=a<b<=duration+.001 or c["stableSamples"]<2 or c["minConfidence"]<70 or not isinstance(text,str) or len(text)>4096:raise ValueError("visual interval")
        checked.append(dict(start=a,end=b,text=text,confidence=c["minConfidence"],timing_kind="visible_card_not_vocal_onset"));end=b
    dynamic=len({normalized(c["text"]) for c in checked})>=2
    # Positive observation only. A crop or OCR failure cannot prove absence.
    observed=Evidence(binding,"visual","dynamic","local_ocr:"+expected_sha,True,False,0.) if dynamic else None
    elapsed=time.perf_counter()-start
    return observed,dict(method="local_video_ocr",source_sha256=expected_sha,duration=duration,cards=checked,
        dynamic_candidate=dynamic,samples=raw["samples"],ocr_calls=raw["ocrCalls"],ocr_processes=raw["ocrProcesses"],elapsed_seconds=elapsed,
        scan_realtime_factor=duration/max(elapsed,.000001),projection_authority=False,lyrics_verified=False)
def coordinate(binding,observations=(),visual_report=None,discovery=None):
    if not isinstance(binding,Binding) or len(observations)>32:raise ValueError("binding")
    if discovery is not None:
        if discovery.get("playback_id")!=binding.recording or discovery.get("projection_authority") is not False or discovery.get("plan") is not None:raise ValueError("discovery scope")
    route=decision(binding,list(observations));agents=list(route["agents"]);signals=route["signals"]
    def add(*names):
        for name in names:
            if name not in agents:agents.append(name)
    # Evidence is opportunistic, not exclusive. Keep the approved profile path
    # cheap and defer ambiguous conflicts for review. Never infer missing voice.
    if route["route"] not in (Route.REUSE,Route.REVIEW_IDENTITY):
        if signals["visual"]=="dynamic":add("supervision_visual","temporal_validation")
        if signals["voice"] in ("lead","backing"):add("phonetic","temporal_validation")
        if signals["melody"]=="recognizable":add("melody","harmony")
        if route["text_action"]!="reuse_verified_text":add("reference_discovery")
        if signals["voice"]=="unknown":add("voice_detection")
        if signals["visual"]=="unknown":add("supervision_visual")
        add("compatibility")
    if visual_report is not None and visual_report.get("projection_authority") is not False:raise ValueError("visual scope")
    return dict(schema="lyravoxen-supervisor-v248",binding=dict(recording=binding.recording,session=binding.session,revision=binding.revision),
        primary_route=route["route"],agents=agents,signals=signals,text_action=route["text_action"],
        visual_candidate=visual_report,discovery_available=discovery is not None,
        requires_temporal_validation=route["requires_temporal_validation"],projection_authority=False,plan=None)
