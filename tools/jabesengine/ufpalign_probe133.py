"""Real UFPAlign adapter control on the pinned upstream speech fixture."""
import json,pathlib
from jabes_adapter import forced
root=pathlib.Path("/opt/UFPAlign")
config={"provider":"ufpalign","root":str(root),"kaldi_root":"/opt/kaldi","disposable_kaldi":True,"tier":"words"}
result=forced(root/"demo/jabes-fixture.wav",root/"demo/coxinha.txt",config)
assert [x[2].strip().casefold() for x in result["intervals"]]=="eu quero uma coxinha de frango".split(),result
assert result["textSupplied"] and not result["automaticProjection"] and not result["independentRecognition"]
print("V133_UFPALIGN_ADAPTER_REAL",json.dumps(result,ensure_ascii=False))
