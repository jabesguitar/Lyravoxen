"""Original synthetic FLAC and score association for V237 delivered DLL proof."""
import json,sys
from pathlib import Path
import soundfile as sf
from test_v232_structural_causal_bridge import C,O,tone_pcm
from v232_structural_causal_bridge import grid_digest
from v79_media_resolution import sha
path,composition,recording,*ids=sys.argv[1:]
p=Path(path);root=p.parent
if len(ids)!=4:raise ValueError("four canonical cards")
occ=[(i,c) for i,(_,c) in zip(ids,O)]
def pack(x,recording,name):
    f=root/name;sf.write(f,x,22050,format="FLAC")
    return dict(id=recording,path=name,sha256=sha(f),authorized=True,provenance="original laboratory generated audio")
ref="V237REF0001"
p.write_text(json.dumps(dict(schema="lyravoxen-structural-plan-v236",authorized_local_inputs=True,
    binding=dict(composition=composition,recording=recording,reference=ref,session="source-session",revision="source-revision"),
    grid=grid_digest(C,occ),chords=C.tolist(),occurrences=occ,score_provenance="original laboratory score",
    reference=pack(tone_pcm(0,4),ref,"reference.flac"),target=pack(tone_pcm(3,8),recording,"target.flac"))),encoding="utf8")
