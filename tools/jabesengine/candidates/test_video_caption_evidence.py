"""Controlled real encoded-video checks, original test text, no song/lyrics."""
import json,pathlib,subprocess,tempfile,time
from PIL import Image,ImageDraw,ImageFont
from video_caption_evidence import scan,embedded,normalized
FONT="/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
def make(root,name,segments,compressed):
    folder=root/name;folder.mkdir()
    font=ImageFont.truetype(FONT,34)
    i=0
    for seconds,text in segments:
        for k in range(seconds*8):
            im=Image.new("RGB",(640,360),(15,24,38))
            d=ImageDraw.Draw(im)
            d.rectangle((0,0,640,140),fill=(30+k%10,50,70))
            if text:d.multiline_text((320,250),text,font=font,anchor="mm",align="center",fill="white",spacing=8)
            im.save(folder/f"{i:04d}.png");i+=1
    p=root/(name+".mkv")
    cmd=["ffmpeg","-nostdin","-v","error","-y","-framerate","8","-i",str(folder/"%04d.png"),"-c:v","libx264" if compressed else "ffv1"]
    if compressed:cmd+=["-crf","27","-pix_fmt","yuv420p"]
    subprocess.run(cmd+[str(p)],check=True)
    return p
def check():
    started=time.perf_counter();results=[]
    with tempfile.TemporaryDirectory() as tmp:
        root=pathlib.Path(tmp)
        A="Preparação concluída";B="Próxima música";C="Projeção em andamento"
        seg=[(1,""),(2,A),(2,B),(1,""),(2,A),(2,C)]
        truth=[(1,3,A),(3,5,B),(6,8,A),(8,10,C)]
        for name,compressed in [("lossless",False),("compressed",True)]:
            p=make(root,name,seg,compressed)
            r=scan(p,(20,160,600,190))
            actual=r["cards"]
            good=len(actual)==len(truth) and all(normalized(c["text"])==normalized(t[2]) and max(abs(c["start"]-t[0]),abs(c["end"]-t[1]))<=.25 for c,t in zip(actual,truth))
            errors=[max(abs(c["start"]-t[0]),abs(c["end"]-t[1])) for c,t in zip(actual,truth)] if len(actual)==len(truth) else []
            results.append(dict(case=name,passed=good and r["temporalSequence"] and not r["automaticProjection"],cards=len(actual),samples=r["samples"],ocrCalls=r["ocrCalls"],maxError=max(errors) if errors else None))
        p=make(root,"static",[(4,A+"\n"+B)],False);r=scan(p,(20,160,600,190))
        results.append(dict(case="static_multiline",passed=len(r["cards"])==1 and not r["temporalSequence"] and normalized(r["cards"][0]["text"])==normalized(A+" "+B),cards=len(r["cards"]),automaticProjection=r["automaticProjection"]))
        p=make(root,"blank",[(3,"")],False);r=scan(p,(20,160,600,190))
        results.append(dict(case="blank",passed=not r["cards"] and not r["temporalSequence"],cards=len(r["cards"])))
        p=make(root,"embedded_input",[(6,"")],False)
        sub=root/"text.srt";sub.write_text("1\n00:00:01,250 --> 00:00:02,500\n"+A+"\n\n2\n00:00:03,000 --> 00:00:05,500\n"+B+"\n",encoding="utf-8")
        dest=root/"with_sub.mkv"
        subprocess.run(["ffmpeg","-nostdin","-v","error","-i",str(p),"-i",str(sub),"-map","0:v","-map","1:s","-c","copy",str(dest)],check=True)
        r=embedded(dest,1);got=r["cards"]
        results.append(dict(case="embedded_subtitles",passed=len(got)==2 and got[0]["start"]==1.25 and got[0]["end"]==2.5 and got[1]["start"]==3 and got[1]["end"]==5.5 and not r["automaticProjection"],cards=len(got)))
    out=dict(tests=len(results),passed=sum(r["passed"] for r in results),controlledVideos=True,realSongsTested=0,automaticProjection=False,seconds=time.perf_counter()-started,results=results)
    pathlib.Path("v42-video-evidence.json").write_text(json.dumps(out,allow_nan=False))
    print("V42_VIDEO",json.dumps(out,allow_nan=False))
    assert all(x["passed"] for x in results)
if __name__=="__main__":check()
