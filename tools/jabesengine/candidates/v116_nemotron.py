"""Independent ASR evidence for VozGuia, never a projection clock."""
import hashlib, json, subprocess, sys, tempfile, time, re, unicodedata
from pathlib import Path
from difflib import SequenceMatcher

SHA = "3fc991d3badad7277c11030a7519832cddaf2057aafed6d4b25147e953a070b1"

def words(text):
    return re.findall("[a-z]+", unicodedata.normalize("NFKD",text.lower()).encode("ascii","ignore").decode())

def score(lines, transcript):
    expected = words(" ".join(lines))
    if not expected:
        raise ValueError("empty reference")
    tokens = words(transcript)
    def matches(seq):
        return sum(b.size for b in SequenceMatcher(None,seq,tokens,autojunk=False).get_matching_blocks())
    return dict(expected=len(expected), heard=len(tokens), ordered=matches(expected),
                reversed_order=matches(expected[::-1]))

def compare(lines, vocal, playback):
    v,p = [score(lines,t) for t in (vocal,playback)]
    return dict(vocal=v, playback=p, margin=v["ordered"]-max(p["ordered"],v["reversed_order"]),
                projection=False)

def run(cli,model,media,lines,offset=0,playback_delta=0):
    import imageio_ffmpeg
    with Path(model).open("rb") as stream:
        if hashlib.file_digest(stream,"sha256").hexdigest()!=SHA:
            raise ValueError("unverified GGUF")
    texts=[]
    start=time.monotonic()
    with tempfile.TemporaryDirectory() as tmp:
        for name in ["vocal","playback"]:
            wav=Path(tmp)/(name+".wav")
            out=wav.with_suffix(".txt")
            source=media[name] if isinstance(media,dict) else Path(media)/(name+".mp3")
            seek=max(0,offset+(playback_delta if name=="playback" else 0))
            subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-nostdin","-protocol_whitelist","file","-ss",str(seek),
                "-i",str(Path(source).resolve(strict=True)),"-t","45","-ar","16000","-ac","1",str(wav)],
                check=True,timeout=45)
            subprocess.run([str(cli),"transcribe",str(wav),"--model",str(Path(model).resolve()),
                            "--stream","--language","pt-BR","--output",str(out)],
                           stdout=subprocess.DEVNULL,check=True,timeout=150)
            texts.append(out.read_text(encoding="utf-8"))
    return dict(**compare(lines,*texts),seconds=round(time.monotonic()-start,2))

if __name__=="__main__":
    from bs4 import BeautifulSoup
    root=Path(sys.argv[1])
    media=root/"v48"
    mec=(media/"mec").exists()
    if mec:
        lines=["Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante",
               "E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante"]
        offsets=(18,21,24)
    else:
        soup=BeautifulSoup((media/"lyrics.html").read_bytes(),"html.parser")
        for tag in soup(["script","style","noscript"]):
            tag.decompose()
        for br in soup.find_all("br"):
            br.replace_with("\n")
        options=set()
        def extract(text):
            rows=[s.strip() for s in text.splitlines() if words(s)]
            for i,row in enumerate(rows):
                stanza=rows[i:i+6]
                if words(row)[:2]==["plena","paz"] and [len(words(s)) for s in stanza]==[5,6,9,4,3,5]:
                    options.add(tuple(stanza))
        for tag in soup(["p","div","pre"]):
            extract(tag.get_text("",strip=False))
        if not options:
            extract("\n".join(tag.get_text("",strip=False) for tag in soup.find_all("p")))
        assert len(options)==1,"ambiguous stanza"
        lines=list(options.pop())
        offsets=(0,4,8)
    
    phrase="Hoje pela manhã todos chegaram cedo para ouvir a música e cantar juntos"
    speech=root/"speech.wav"
    subprocess.run(["espeak-ng","-v","pt-br","-s","145","-w",str(speech),phrase],check=True)
    print("V116_SPEECH",json.dumps(run(sys.argv[2],sys.argv[3],
          {"vocal":speech,"playback":media/"playback.mp3"},[phrase])),flush=True)
    for offset in ([18] if mec else [0,30]):
        print("V116_ASR", "MEC" if mec else "Harpa",offset,
              json.dumps(run(sys.argv[2],sys.argv[3],media,lines,offset)),flush=True)
