"""Local PT-BR phone evidence. Never changes lyric text or authorizes cues."""
from functools import lru_cache
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import unicodedata

import numpy as np

APT = "caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese"
REVISION = "847d58e5199a5cbfd6f3946ee3dcf9cf99574ea6"
WEIGHTS = "53759bbf4e61a2c7dfa676822a7e0c8c94248122da355ef6eeebe59a80ab7f0a"
CTC_MODELS = {
    "apt-br": APT,
    "espeak-multi": "facebook/wav2vec2-lv-60-espeak-cv-ft",
    "coraa": "Edresson/wav2vec2-large-xlsr-coraa-portuguese",
    "coraa-cv8": "lgris/wav2vec2-large-xlsr-coraa-portuguese-cv8",
    "xls-r-1b": "jonatasgrosman/wav2vec2-xls-r-1b-portuguese",
}


def prepare_apt(destination):
    """Explicit provisioning only. No inference, remote code or pickle."""
    from huggingface_hub import snapshot_download
    root = Path(destination)
    if root.exists() and (not root.is_dir() or any(root.iterdir())):
        raise ValueError("choose an empty model directory")
    snapshot_download(repo_id=APT, revision=REVISION, local_dir=str(root),
                      token=False, allow_patterns=["model.safetensors","config.json",
                      "vocab.json","preprocessor_config.json","README.md"])
    check_weights(root, WEIGHTS)


def check_weights(root, expected):
    path = root / "model.safetensors"
    if not re.fullmatch("[0-9a-f]{64}",expected) or path.is_symlink():
        raise ValueError("missing digest or unsafe model path")
    with path.open("rb") as stream:
        if hashlib.file_digest(stream,"sha256").hexdigest()!=expected:
            raise ValueError("unverified CTC weights")


def clean(s):
    return unicodedata.normalize("NFC", s.casefold())


def words(text):
    return re.findall(r"[a-záàâãéêíóôõúüç]+",clean(text))


class Pronunciation:
    """Accept reviewed IPA lexicons. Do not mix SAMPA, BRAPA, IPA or MFA labels silently."""
    def __init__(self, labels, language_backend="auto", dictionary=None, apt=True):
        self.apt = apt
        self.phones = {clean(x):i for x,i in labels.items()
                       if x and not x.startswith("<") and x not in ("|"," ")}
        self.lexicon = {}
        self.unsupported=set()
        self.empty=0
        if dictionary:
            for row in Path(dictionary).read_text(encoding="utf-8-sig").splitlines():
                if not row.strip() or row.startswith("#"):
                    continue
                word, sep, ipa = row.partition("\t")
                if not sep or not ipa.strip() or clean(word) in self.lexicon:
                    raise ValueError("expected unique word TAB reviewed IPA")
                self.lexicon[clean(word)] = ipa
        self.backend = language_backend
        if self.backend=="auto":
            self.backend="espeak-ng" if shutil.which("espeak-ng") else "phonemizer"
        if self.backend not in {"espeak-ng","phonemizer","dictionary"}:
            raise ValueError("unknown G2P provider")
        self.symbols=sorted(self.phones,key=len,reverse=True)

    def convert(self, ipa):
        # Explicit approximate dialect folding. Preserve open vowels and nasalization.
        text=clean(ipa).strip()
        if not text:
            self.empty+=1
            return None
        for char in ("ˈ","ˌ","ː","_"," ","\n","\t","\u0361","\u200d","\u200c"):
            text=text.replace(char,"")
        if self.apt:
            for a,b in (("ɐ̃","ã"),("ɐ","a"),("ɪ","i"),("ʊ","u"),("ɾ","r"),
                        ("ʁ","χ"),("x","χ"),("h","χ"),("g","ɡ"),("ɹ","r"),("ʀ","χ"),("ɣ","χ"),("ɦ","χ"),
                        ("ɜ","ɛ"),("ɫ","w"),("i̯","j"),("u̯","w")):
                text=text.replace(a,b)
        result=[]
        while text:
            sym=next((v for v in self.symbols if text.startswith(v)),None)
            if sym is None:
                self.unsupported.add("U+%04X" % ord(text[0]))
                return None
            result.append(self.phones[sym])
            text=text[len(sym):]
        return tuple(result) or None

    @lru_cache(maxsize=8192)
    def word(self,word):
        ipa=self.lexicon.get(word)
        if ipa is None:
            if self.backend=="dictionary":
                return None
            if self.backend=="espeak-ng":
                ipa=subprocess.run(["espeak-ng","-q","-v","pt-br","--ipa","--stdin"],
                    input=word+"\n",encoding="utf-8",capture_output=True,check=True,timeout=5).stdout
            else:
                from phonemizer import phonemize
                ipa=phonemize(word,language="pt-br",backend="espeak",strip=True,
                              with_stress=False,language_switch="remove-flags")
        return self.convert(ipa)

    def line(self,text):
        if re.search(r"\d",text):
            return None
        parts=[self.word(w) for w in words(text)]
        if not parts or not all(parts):
            return None
        return tuple(p for part in parts for p in part)


class OfflineCTC:
    """One resident CPU model. Read CTC indices directly, including multigraphs."""
    def __init__(self,kind,folder,sha256=""):
        self.kind=kind
        self.phone_mode=kind in ("apt-br","espeak-multi")
        if kind not in CTC_MODELS:
            raise ValueError("unknown CTC family")
        root=Path(folder).expanduser().resolve(strict=True)
        check_weights(root,WEIGHTS if kind=="apt-br" else sha256)
        from transformers import Wav2Vec2FeatureExtractor, Wav2Vec2ForCTC
        self.feature=Wav2Vec2FeatureExtractor.from_pretrained(str(root),local_files_only=True)
        self.model=Wav2Vec2ForCTC.from_pretrained(str(root),local_files_only=True,
                                                   use_safetensors=True).cpu().eval()
        self.labels=json.loads((root/"vocab.json").read_text(encoding="utf-8"))
        self.blank=self.model.config.pad_token_id
        if self.feature.sampling_rate!=16000 or self.blank is None:
            raise ValueError("requires 16 kHz CTC with an explicit blank")
        if set(self.labels.values())!=set(range(self.model.config.vocab_size)):
            raise ValueError("incompatible CTC vocabulary")
        if kind=="apt-br" and (self.labels.get("tʃ")!=23 or self.labels.get("ɛ")!=34):
            raise ValueError("APT needs the IPA vocabulary")
        self.skip={i for x,i in self.labels.items() if x.startswith("<") or x in ("|"," ")}
        self.stride=int(np.prod(self.model.config.conv_stride))

    def spell(self,line):
        wanted=[]
        for token in words(line):
            for letter in token:
                i=self.labels.get(letter,self.labels.get(letter.upper()))
                if i is None:
                    return None
                wanted.append(i)
        return tuple(wanted) or None

    def hear(self,samples,seconds):
        import torch
        if samples.ndim!=1 or not 1600<=len(samples)<=480000 or not np.isfinite(samples).all():
            raise ValueError("invalid mono window")
        if np.max(np.abs(samples))<1e-6:
            return []
        data=self.feature(samples,sampling_rate=16000,return_tensors="pt")
        with torch.inference_mode():
            logits=self.model(**data).logits[0].float()
            if not torch.isfinite(logits).all():
                raise ValueError("non-finite logits")
            prob,ids=logits.softmax(-1).max(-1)
        events=[]
        last=None
        step=self.stride/16000
        for frame,(i,p) in enumerate(zip(ids.tolist(),prob.tolist())):
            if i!=self.blank and i not in self.skip:
                if i==last:
                    events[-1][2]=seconds+(frame+1)*step
                    events[-1][3]=max(events[-1][3],p)
                else:
                    events.append([i,seconds+frame*step,seconds+(frame+1)*step,p])
            last=i
        return events


def match(seq,events,negative=False):
    """Semi-global edit distance. Entire query, free leading/trailing audio."""
    if not seq or len(seq)<6 or len(seq)>144 or len(events)<4:
        return None
    n=len(events)
    prev=list(range(0,n+1))
    scores=[0]*(n+1)
    for i,phone in enumerate(seq,1):
        row=[i]
        starts=[0]
        for j,(heard,*_) in enumerate(events,1):
            cost,start=min((scores[j-1]+int(phone!=heard),prev[j-1]),
                           (scores[j]+1,prev[j]),(row[j-1]+1,starts[j-1]))
            row.append(cost)
            starts.append(start)
        scores,prev=row,starts
    options=[(scores[j],prev[j],j) for j in range(1,n+1) if prev[j]<j]
    if not options:
        return None
    errors,a,b=min(options)
    similarity=1-errors/len(seq)
    if similarity<.70:
        return None
    if negative:
        return {"similarity":similarity}
    if any(cost<=errors+1 and (end<=a or start>=b) for cost,start,end in options):
        return None
    span=events[a:b]
    if not .3<=span[-1][2]-span[0][1]<=18 or any(y[1]-x[2]>1.5 for x,y in zip(span,span[1:])):
        return None
    return dict(start=span[0][1],end=span[-1][2],similarity=similarity,
                medianPeak=float(np.median([e[3] for e in span])),edits=errors)


class Evidence:
    def __init__(self,config,lines):
        config=Path(config).resolve(strict=True)
        cfg=json.loads(config.read_text(encoding="utf-8"))
        for field in ("folder","dictionary"):
            if cfg.get(field):
                cfg[field]=str((config.parent/Path(cfg[field]).expanduser()).resolve(strict=True))
        phone_mode=cfg["kind"] in ("apt-br","espeak-multi")
        if phone_mode:
            labels=json.loads((Path(cfg["folder"])/"vocab.json").read_text(encoding="utf-8"))
            self.g2p=Pronunciation(labels,cfg.get("g2p","auto"),
                                   cfg.get("dictionary"),cfg["kind"]=="apt-br")
            self.seq=[self.g2p.line(line) for line in lines]
        else:
            self.ctc=OfflineCTC(cfg["kind"],cfg["folder"],cfg.get("sha256",""))
            self.seq=[self.ctc.spell(line) for line in lines]
        self.usable={i:s for i,s in enumerate(self.seq,1) if s and 6<=len(s)<=144 and self.seq.count(s)==1}
        if not self.usable:
            info=(sorted(self.g2p.unsupported),self.g2p.empty) if phone_mode else "orthography"
            raise ValueError(f"no unique pronunciations; unknown codepoints and empty count: {info}")
        if phone_mode:
            self.ctc=OfflineCTC(cfg["kind"],cfg["folder"],cfg.get("sha256",""))
        self.blocked=set()
        self.votes={i:[] for i in self.usable}
        self.conflicts=set()

    def inspect(self,voice,negative,start,negative_start):
        control=self.ctc.hear(negative,negative_start)
        heard=self.ctc.hear(voice,start)
        proposals={}
        for line,seq in self.usable.items():
            if match(seq,control,negative=True):
                self.blocked.add(line)
            if line in self.blocked:
                continue
            hit=match(seq,heard)
            if hit:
                proposals[line]=hit
        for line,h in proposals.items():
            if h["medianPeak"]<.55 or h["similarity"]<.80:
                continue
            if any(other!=line and abs(h["start"]-r["start"])<.5
                   and r["similarity"]>=h["similarity"]-.08 for other,r in proposals.items()):
                self.conflicts.add(line)
                continue
            self.votes[line].append(h)
        rows=[]
        for line,v in self.votes.items():
            if line in self.blocked or line in self.conflicts or len(v)<2:
                continue
            a,b=[[hit[key] for hit in v] for key in ("start","end")]
            if max(a)-min(a)<=.35 and max(b)-min(b)<=.35:
                rows.append(dict(line=line,start=float(np.median(a)),end=float(np.median(b)),
                                 votes=len(v),minSimilarity=min(h["similarity"] for h in v)))
        return dict(engine=self.ctc.kind,unit="phone" if self.ctc.phone_mode else "letter",
                    usable=len(self.usable),total=len(self.seq),negative=sorted(self.blocked),
                    ambiguous=sorted(self.conflicts),review=rows,automaticProjection=False)


if __name__=="__main__":
    import argparse
    parser=argparse.ArgumentParser(description="Explicitly download the pinned APT model, without inference")
    parser.add_argument("--prepare-apt",type=Path,required=True)
    prepare_apt(parser.parse_args().prepare_apt)
