"""Generated authorized original score/PCM, not real music, for delivered DLL proof."""
import json,base64,sys
from pathlib import Path
from test_v232_structural_causal_bridge import C,O,tone_pcm
from v216_causal_audio_cache import cache
from v232_structural_causal_bridge import sha,grid_digest
path,composition,recording,*ids=sys.argv[1:]
if len(ids)!=4:raise ValueError("four canonical cards")
occ=[(i,c) for i,(_,c) in zip(ids,O)]
def pack(x,recording):
    source=sha(x.tobytes());blob=cache(x,recording,source)
    return dict(blob=base64.b64encode(blob).decode(),digest=sha(blob),source=source)
ref="V235REF0001"
Path(path).write_text(json.dumps(dict(schema="lyravoxen-structural-v233",authorized_local_inputs=True,
    binding=dict(composition=composition,recording=recording,reference=ref,session="source-session",revision="source-revision"),
    grid=grid_digest(C,occ),chords=C.tolist(),occurrences=occ,reference=pack(tone_pcm(0,4),ref),target=pack(tone_pcm(3,8),recording))),encoding="utf8")
