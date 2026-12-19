"""V242 advisory evidence router. It is not a detector or a synchronization engine.
The observation producer must qualify evidence; missing evidence is never absence.
No playback, media extraction, catalogue writes or projection authority.
"""
from dataclasses import dataclass
from enum import Enum
import math
class Route(str,Enum):
    REUSE="reuse_existing_approved_gate"
    REVIEW_IDENTITY="review_lyric_or_recording_identity"
    VISUAL="visual_sequence_review"
    PHONETIC="phonetic_reference_and_alignment"
    PROBE="qualify_missing_signals"
    MELODY="melody_reference_alignment"
    INSTRUMENTAL="instrumental_structural_research"
@dataclass(frozen=True)
class Binding:
    recording:str
    session:str
    revision:str
    def __post_init__(self):
        if any(not isinstance(x,str) or not x.strip() or len(x)>256 for x in (self.recording,self.session,self.revision)):
            raise ValueError("binding")
STATES={
    "profile":{"approved_exact","unavailable","conflict"},
    "lyrics":{"verified","partial","wrong","absent"},
    "visual":{"dynamic","static","absent"},
    "voice":{"lead","backing","absent"},
    "melody":{"recognizable","absent"},
}
NEGATIVE={("visual","absent"),("visual","static"),("voice","absent"),("melody","absent")}
@dataclass(frozen=True)
class Evidence:
    binding:Binding
    kind:str
    state:str
    source:str
    qualified:bool=False
    full_scan:bool=False
    coverage:float=0.0
def decision(binding,observations):
    if not isinstance(binding,Binding):raise ValueError("binding")
    if len(observations)>32:raise ValueError("inventory")
    accepted={};reasons=[]
    for o in observations:
        if not isinstance(o,Evidence) or o.binding!=binding:
            reasons.append("stale_or_invalid_evidence");continue
        if o.kind not in STATES or o.state not in STATES[o.kind] or not isinstance(o.source,str) or not o.source.strip() or len(o.source)>256 or o.qualified is not True:
            reasons.append("unqualified_observation");continue
        if type(o.coverage) not in (int,float) or not math.isfinite(o.coverage) or not 0<=o.coverage<=1:
            reasons.append("invalid_coverage");continue
        if (o.kind,o.state) in NEGATIVE and (o.full_scan is not True or o.coverage!=1):
            reasons.append("absence_not_proven");continue
        accepted.setdefault(o.kind,set()).add(o.state)
    def get(k):
        s=accepted.get(k,set())
        return next(iter(s)) if len(s)==1 else "unknown"
    p,l,v,a,m=(get(k) for k in ("profile","lyrics","visual","voice","melody"))
    conflict=any(len(s)>1 for s in accepted.values()) or p=="conflict" or l=="wrong"
    need_lyrics=l!="verified"
    missing=[k for k in ("visual","voice") if get(k)=="unknown"]
    if conflict:
        route=Route.REVIEW_IDENTITY;agents=("compatibility","identity")
    elif p=="approved_exact" and l=="verified":
        route=Route.REUSE;agents=("compatibility",)
    elif v=="dynamic":
        route=Route.VISUAL;agents=("supervision_visual","compatibility","temporal_validation")
    elif a in ("lead","backing"):
        route=Route.PHONETIC;agents=("phonetic","compatibility","temporal_validation")
    elif missing:
        route=Route.PROBE;agents=tuple(("supervision_visual" if x=="visual" else "voice_detection") for x in missing)+("compatibility",)
    elif m=="recognizable":
        route=Route.MELODY;agents=("melody","harmony","compatibility","temporal_validation")
    else:
        route=Route.INSTRUMENTAL;agents=("melody","harmony","rhythm_structure","reference_discovery","compatibility","temporal_validation")
    # A known lyric eliminates text search, not time validation. Visual/phonetic
    # routes can supply new textual evidence and do not require a ready reference.
    text_action="reuse_verified_text" if not need_lyrics else "resolve_text_from_qualified_evidence"
    if route in (Route.MELODY,Route.INSTRUMENTAL) and need_lyrics:text_action="discover_and_verify_text"
    return dict(schema="lyravoxen-evidence-route-v242",recording=binding.recording,session=binding.session,revision=binding.revision,
        route=route.value,agents=list(agents),text_action=text_action,
        signals=dict(profile=p,lyrics=l,visual=v,voice=a,melody=m),
        heavy_instrumental=route==Route.INSTRUMENTAL,requires_temporal_validation=route!=Route.REUSE,
        diagnostics=sorted(set(reasons)),projection_authority=False)
