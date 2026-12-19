import json,base64,sys
from pathlib import Path
from test_v232_structural_causal_bridge import B,C,O,G,tone_pcm
from v216_causal_audio_cache import cache
from v232_structural_causal_bridge import sha
def pack(x,recording):
    source=sha(x.tobytes());blob=cache(x,recording,source)
    return dict(blob=base64.b64encode(blob).decode(),digest=sha(blob),source=source)
x,y=tone_pcm(0,4),tone_pcm(3,8)
p=Path(sys.argv[1])
p.write_text(json.dumps(dict(schema="lyravoxen-structural-v233",authorized_local_inputs=True,binding=B.__dict__,grid=G,chords=C.tolist(),occurrences=O,
                           reference=pack(x,B.reference),target=pack(y,B.recording))),encoding="utf8")
