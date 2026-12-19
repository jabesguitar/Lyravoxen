import json,sys
from v257_phonetic_vocab import CompatiblePronunciation
from v112_ptbr import Pronunciation
# Inventory from public model vocab, fixed token ordering.
labels={x:i for i,x in enumerate("<pad> <s> </s> <unk> | a b d dʒ e f i j j̃ k l m n o p r s t tʃ u v w w̃ z ã õ ĩ ũ ɔ ɛ ɡ ɲ ʃ ʎ ʒ χ ẽ".split())}
lines=("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")
old=Pronunciation(labels,"espeak-ng",apt=True);new=CompatiblePronunciation(labels,"espeak-ng",apt=True)
before=[old.line(x) for x in lines];after=[new.line(x) for x in lines]
print("V257_G2P "+json.dumps(dict(before=sum(bool(x) for x in before),after=sum(bool(x) for x in after),old_unknown=sorted(old.unsupported),new_unknown=sorted(new.unsupported),lengths=[len(x or ()) for x in after])),flush=True)
assert all(after)
assert new.convert("q") is None
assert new.convert("ʊ̃")== (labels["ũ"],)
assert new.convert("dʒ")== (labels["dʒ"],)
