"""Offline reproducible controls. No song lyrics and no cloud service."""
from pathlib import Path
from tempfile import TemporaryDirectory
import json
import subprocess
import argparse
from local_project import index,find,decode,normalize
from PIL import Image, ImageDraw, ImageFont


def benchmark(font):
    with TemporaryDirectory() as tmp:
        root = Path(tmp)
        titles=["Plena Paz","Chuva de Verao","Acordes e Harmonia","Controle Remoto",
                "Estudio Vocal","Projetor Digital","Musica Instrumental","Pedidos Locais"]
        face=ImageFont.truetype(font,36)
        for i,title in enumerate(titles):
            im=Image.new("RGB",(540,90),"white")
            ImageDraw.Draw(im).text((15,16),title,font=face,fill="black")
            im.save(root/f"scan{i}.png")
        queries=[("projecao rapida","projeçao rápidá","projecao rapdia"),
                 ("histórico musical","musical historico","historico musicla"),
                 ("memória local","local memoria","memroia local"),
                 ("harmonia coral","coral harmonia","harmonia corral"),
                 ("cache seguro","seguro cache","caache seguro"),
                 ("leitura digital","digital leitura","leitura digitla")]
        for i,(body,_,_) in enumerate(queries):
            (root/f"doc{i}.md").write_text(body, encoding="utf8")
        from reportlab.pdfgen.canvas import Canvas
        for j in range(3):
            page=Canvas(str(root/f"paper{j}.pdf"))
            page.drawString(50,600,f"Manual interno numero {100+j}")
            page.save()
        db,status=index(root)
        def score(field,approx):
            return sum(find(db,q[field],approx)[0][:1]==[f"doc{i}.md"]
                       for i,q in enumerate(queries))
        result=dict(pdf=sum(find(db,f"manual {100+j}",False)[0]==[f"paper{j}.pdf"] for j in range(3)),
                    ocr=sum(find(db,q,False)[0][:1]==[f"scan{i}.png"] for i,q in enumerate(titles)),
                    literal=sum(q in t for t,q,_ in queries),
                    fts=score(1,False),typoBefore=score(2,False),typoAfter=score(2,True),
                    negative=sum(bool(find(db,q)[0]) for q in ("orquestra","violino","teclado","alfabeto")),
                    audio=0,status=status)
        for ext in ["mp3","ogg","flac","wav","wma"]:
            src=root/("input."+ext)
            subprocess.run(["ffmpeg","-v","error","-f","lavfi","-i",
                "sine=frequency=440:duration=2","-ac","2",str(src)],check=True)
            meta=decode(src,root/(ext+".wav"))
            result["audio"]+=int(meta["rate"]==16000 and meta["channels"]==1
                                 and abs(meta["frames"]-32000)<1600)
        print(json.dumps(result))


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("font")
    benchmark(parser.parse_args().font)
