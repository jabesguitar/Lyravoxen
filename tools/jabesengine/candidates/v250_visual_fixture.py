"""Original local visual fixtures, no song lyrics or audio."""
from PIL import Image,ImageDraw,ImageFont
import subprocess
from pathlib import Path
font=ImageFont.truetype("C:/Windows/Fonts/arial.ttf",45)
for name,words,moving in [
    ("repeat",["PRIMEIRA FRASE","SEGUNDA FRASE","PRIMEIRA FRASE","TERCEIRA FRASE"],False),
    ("static",["FRASE ESTATICA"]*4,False),
    ("moving",["PRIMEIRA FRASE","SEGUNDA FRASE","PRIMEIRA FRASE","TERCEIRA FRASE"],True)]:
    p=Path("visual250-"+name+".mp4")
    args=["ffmpeg","-nostdin","-v","error","-y","-f","rawvideo","-pix_fmt","rgb24","-s","640x360","-r","4","-i","-","-c:v","libx264","-pix_fmt","yuv420p",str(p)]
    with subprocess.Popen(args,stdin=subprocess.PIPE) as proc:
        for i in range(32):
            image=Image.new("RGB",(640,360),(i%12,i%12,i%12) if moving else (0,0,0))
            draw=ImageDraw.Draw(image);draw.text((320,180),words[i//8],font=font,fill="white",anchor="mm")
            proc.stdin.write(image.tobytes())
        proc.stdin.close()
        if proc.wait(timeout=30):raise RuntimeError("fixture encoding")
