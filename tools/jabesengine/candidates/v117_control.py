"""Matched reference/control comparison for the existing local Whisper backend."""
import sys, time, json, subprocess
from pathlib import Path
from v116_nemotron import compare, words
import imageio_ffmpeg
import numpy as np
from faster_whisper import WhisperModel

def run(cli,model,media,lines,offset=0):
    start=time.monotonic()
    texts=[]
    timing=[]
    for name in ("vocal","playback"):
        source=media[name] if isinstance(media,dict) else media/(name+".mp3")
        raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-nostdin",
            "-protocol_whitelist","file","-ss",str(offset),"-i",str(source),"-t","45",
            "-ar","16000","-ac","1","-f","f32le","-"],timeout=45)
        clip=np.frombuffer(raw,dtype="<f4").copy()
        if not clip.size or not np.isfinite(clip).all():
            raise ValueError("invalid PCM")
        segments,_=model.transcribe(clip,language="pt",beam_size=5,temperature=0,
                    word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
        pieces=[w for seg in segments for w in (seg.words or [])]
        texts.append(" ".join(w.word for w in pieces))
        timing.append(int(sum(0<=w.start<w.end<=len(clip)/16000+.05 for w in pieces)))
    return dict(**compare(lines,*texts),intervals=timing,seconds=round(time.monotonic()-start,2))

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
    
    backend=WhisperModel(str(media/"small"),device="cpu",cpu_threads=3,compute_type="int8",local_files_only=True)
    phrase="Hoje pela manhã todos chegaram cedo para ouvir a música e cantar juntos"
    speech=root/"speech.wav"
    subprocess.run(["espeak-ng","-v","pt-br","-s","145","-w",str(speech),phrase],check=True)
    print("V117_SPEECH",json.dumps(run(None,backend,
          {"vocal":speech,"playback":media/"playback.mp3"},[phrase])),flush=True)
    for offset in ([18] if mec else [0,30]):
        print("V117_ASR", "MEC" if mec else "Harpa",offset,
              json.dumps(run(None,backend,media,lines,offset)),flush=True)

