"""Integration with actual FFmpeg/Tesseract on a controlled clip. Acoustic tokens are mocked."""
import sys
import subprocess
import tempfile
from pathlib import Path
import numpy as np
from scipy.io.wavfile import write
from test_vozguia import Stub
from vozguia_local import analyse
from v111_caption import compare_captions
from textgrab118 import read_image
from capability_router import route
import shutil

def verify(lang):
    for label in ("Text Grab","Text-Grab","TextGrab"):
        plan=route(label)["local_plan"]
        assert any(row["entry"]=="textgrab118.py" and "Text-Grab" in row["optional_adapters"]
                   and not row["automatic_install"] for row in plan)
    twice={"frames":5,"calls":2,"visible":[{"line":1},{"line":1}]}
    assert not compare_captions(twice,[{"line":1}])["offsets"]
    with tempfile.TemporaryDirectory() as tmp:
        d=Path(tmp)
        ref=d/"tracks"
        ref.mkdir()
        signal=np.random.default_rng(110).normal(0,.1,22050*60).astype("f")
        write(ref/"right.wav",22050,signal)
        write(ref/"wrong.wav",22050,signal[::-1])
        write(d/"target.wav",22050,np.r_[np.zeros(11025,dtype="f"),signal])
        line="VERDE AZUL AMARELO BRANCO"
        (ref/"right.txt").write_text(line)
        draw="drawtext=fontfile=/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf:"+\
             f"text='{line}':fontcolor=white:fontsize=30:x=(w-tw)/2:y=280:enable='between(t,17.5,21)'"
        video=d/"test.mkv"
        subprocess.run(["ffmpeg","-nostdin","-v","error","-f","lavfi","-i",
          "color=black:s=640x360:r=10:d=60","-i",str(d/"target.wav"),"-vf",draw,
          "-c:v","ffv1","-c:a","pcm_f32le",str(video)],check=True)
        image=d/"shot.png"
        subprocess.run(["ffmpeg","-v","error","-ss","19","-i",str(video),"-frames:v","1",
                        "-vf","crop=640:120:0:240",str(image)],check=True)
        capture=read_image(image,str(Path(shutil.which("tesseract")).resolve()),enabled=True,lang=lang)
        assert capture["text"]==line and not capture["clipboardRequested"],capture
        events=list(analyse(video,ref,"ffmpeg",Stub,caption_lang=lang))
        report=events[-1]
        print("V118_CAPTIONS",lang,report)
        assert report["stage"]=="caption_review"
        assert not any(x["automaticProjection"] for x in events)
        rows=report["evidence"]["offsets"]
        assert len(rows)==1 and abs(rows[0]["secondsAfterPreview"])<=.5
        assert report["evidence"]["ocrCalls"]<10

if __name__=="__main__":
    verify(sys.argv[1] if len(sys.argv)>1 else "por")
