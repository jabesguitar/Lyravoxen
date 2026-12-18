from tempfile import TemporaryDirectory
from pathlib import Path
import subprocess
from v111_caption import read


def test_video():
    lines=["CANTO DO MAR","TEMPO DE PAZ","LUZ DO DIA","VOZ E SOM"]
    text=",".join("drawtext=fontfile=/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf:"
                  f"text='{t}':fontcolor=white:fontsize=36:x=(w-tw)/2:y=280:"
                  f"enable='gte(t,{i*2})*lt(t,{i*2+2})'" for i,t in enumerate(lines))
    with TemporaryDirectory() as folder:
        video=Path(folder)/"fixture.mkv"
        subprocess.run(["ffmpeg","-nostdin","-v","error","-f","lavfi","-i",
                        "color=black:s=640x360:r=10:d=8","-vf",text,"-c:v","ffv1",str(video)],check=True)
        report=read(video,lines,"eng")
        print(report)
        assert [e["firstVisible"] for e in report["visible"]]==[0,2,4,6]
        assert [e["line"] for e in report["visible"]]==[1,2,3,4]
        assert not read(video,["OUTRO TEXTO"],"eng")["visible"]


if __name__=="__main__":
    test_video()
