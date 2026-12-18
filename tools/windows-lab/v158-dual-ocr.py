"""Independent OCR comparison on immutable WPF frames, no expected-text hints."""
import argparse, hashlib, io, json, pathlib, subprocess, unicodedata, time
from importlib.metadata import version
from PIL import Image, ImageDraw
import numpy as np
from rapidocr import RapidOCR, LangRec, ModelType, OCRVersion, EngineType
p=argparse.ArgumentParser()
p.add_argument("frames",type=pathlib.Path);p.add_argument("baseline",type=pathlib.Path)
p.add_argument("output",type=pathlib.Path);p.add_argument("artifact")
a=p.parse_args()
def read(f):return json.loads(f.read_text(encoding="utf-8-sig"))
def unique(root,name):
    fs=list(root.rglob(name))
    if len(fs)!=1:raise ValueError("expected one "+name)
    return fs[0]
def norm(s):return " ".join(unicodedata.normalize("NFC",s).casefold().split())
def lines(s):return [norm(x) for x in s.splitlines() if norm(x)]
def bands(im):
    z=np.asarray(im.convert("RGB"))
    active=np.flatnonzero((z.min(axis=2)>200).sum(axis=1)>=4)
    return [g for g in np.split(active,np.where(np.diff(active)>3)[0]+1) if len(g)>0 and g[-1]-g[0]>=2]
def digest(f):return hashlib.sha256(f.read_bytes()).hexdigest()
source=read(unique(a.frames,"projection-evidence.json"))
inventory={x["file"]:x["sha256"].lower() for x in read(unique(a.frames,"frame-hashes.json"))}
old=read(unique(a.baseline,"result.json"))
assert source["actualWpfRendering"] and source["syntheticClock"] and not source["realPlayback"]
assert old["frames"]==17 and old["tesseractPassed"]==17 and old["rapidPassed"]==0
cases=[(x["label"],x["expected"]) for x in source["samples"]]+[(f"lines-{n:02}","\n".join(f"Frase de teste {i}" for i in range(1,n+1))) for n in range(1,11)]
assert len(cases)==17 and len(old["rows"])==17
previous={x["label"]:x for x in old["rows"]}
assert len(previous)==17
for label,expected in cases:
    f=unique(a.frames,label+"-projection.png")
    h=digest(f)
    assert h==inventory[f.name]==previous[label]["sha256"]
    assert lines(expected)==lines(previous[label]["expected"])
    assert previous[label]["tesseractPassed"] and lines(previous[label]["tesseract"])==lines(expected)
# Use explicitly supported v4 Latin, not a newer incompatible default.
# No remote image URLs or service inference. Models may download from the
# package's official distribution on initialization; all recognition is local.
engine=RapidOCR(params={
    "Det.ocr_version":OCRVersion.PPOCRV4,"Det.engine_type":EngineType.ONNXRUNTIME,
    "Rec.ocr_version":OCRVersion.PPOCRV4,"Rec.lang_type":LangRec.LATIN,
    "Rec.model_type":ModelType.MOBILE,"Rec.engine_type":EngineType.ONNXRUNTIME,
    "Global.use_cls":False,
    "EngineConfig.onnxruntime.intra_op_num_threads":2,
    "EngineConfig.onnxruntime.inter_op_num_threads":1
})
def lyric_roi(im):
    # ProjectionWindow.xaml declares 90-DIP lyric margins and a separate
    # bottom-right branding label with 20-DIP margin. Use a conservative
    # 70-DIP inset scaled from the 1280x720 rendered diagnostic window.
    x=round(70*im.width/1280);y=round(70*im.height/720)
    z=np.asarray(im.convert("RGB"))
    bright=z.min(axis=2)>200
    outside=bright.copy();outside[y:im.height-y,x:im.width-x]=False
    if outside.sum()>3:raise ValueError("bright content outside declared lyric region")
    return im.crop((x,y,im.width-x,im.height-y))
def rapid(im):
    t=time.monotonic()
    roi=lyric_roi(im)
    z=np.asarray(roi.convert("RGB"))
    # Preserve antialiasing and accent pixels; invert luminance for the
    # recognizer. The fixed ROI and pixel bands do not depend on the text.
    gray=np.asarray(roi.convert("L"))
    texts=[];scores=[]
    for g in bands(roi):
        lo=max(0,int(g[0])-6);hi=min(roi.height,int(g[-1])+7)
        m=gray[lo:hi,:];xs=np.flatnonzero((m>100).any(axis=0))
        if not len(xs):raise ValueError("unreadable visible line")
        m=m[:,max(0,int(xs[0])-4):min(roi.width,int(xs[-1])+5)]
        image=Image.fromarray(255-m)
        from PIL import ImageOps
        # White background, modest padding; no forced spelling correction.
        image=ImageOps.expand(image,border=5,fill=255)
        if image.height<64:
            f=64/image.height
            image=image.resize((round(image.width*f),64),Image.Resampling.LANCZOS)
        result=engine(np.asarray(image.convert("RGB"))[:,:,::-1].copy(),use_det=False,use_cls=False,use_rec=True)
        if result.txts is None or len(result.txts)!=1 or result.scores is None or len(result.scores)!=1:
            texts.append("[unreadable]");scores.append(0.0)
        else:
            texts.append(str(result.txts[0]));scores.append(float(result.scores[0]))
    return "\n".join(texts),scores,time.monotonic()-t
def tesseract_rows(im):
    z=np.asarray(im.convert("RGB"));mask=(z.max(axis=2)>155)&(z.min(axis=2)>125)
    output=[]
    for g in bands(im):
        lo=max(0,int(g[0])-5);hi=min(im.height,int(g[-1])+6)
        m=mask[lo:hi,:];xs=np.flatnonzero(m.any(axis=0))
        if not len(xs):continue
        m=m[:,max(0,int(xs[0])-4):min(im.width,int(xs[-1])+5)]
        image=Image.fromarray((~m*255).astype("uint8"))
        from PIL import ImageOps
        image=ImageOps.expand(image,border=12,fill=255)
        if image.height<80:
            factor=80/image.height
            image=image.resize((round(image.width*factor),80),Image.Resampling.LANCZOS)
        buf=io.BytesIO();image.save(buf,format="PNG")
        r=subprocess.run(["tesseract","stdin","stdout","-l","por","--psm","7"],input=buf.getvalue(),capture_output=True,timeout=25,check=True)
        output.append(r.stdout.decode("utf-8").strip())
    return "\n".join(output)
rows=[];negatives=[]
for label,expected in cases:
    f=unique(a.frames,label+"-projection.png")
    with Image.open(f) as src:
        im=src.convert("RGB")
        got,scores,elapsed=rapid(im)
        # Keep passing Tesseract baseline immutable; use a changed algorithm
        # only on its failed frames, not repetitive full baseline OCR.
        base=previous[label]
        tess=base["tesseract"]
        row=dict(label=label,sha256=digest(f),expected=expected,rapid=got,rapidScores=scores,rapidSeconds=elapsed,rapidPassed=lines(got)==lines(expected),tesseract=tess,tesseractPassed=lines(tess)==lines(expected),tesseractMethod="frozen-v157")
        rows.append(row)
        if not row["rapidPassed"] or not row["tesseractPassed"]:print("V158_DISAGREEMENT "+json.dumps(row,ensure_ascii=False),flush=True)
        if label=="lines-03":
            wrong=expected.replace("3","8")
            negatives.append(dict(kind="wrong_reference",rapid=lines(got)!=lines(wrong),tesseract=lines(tess)!=lines(wrong)))
            gs=bands(im)
            if len(gs)==3:
                changed=im.copy();ImageDraw.Draw(changed).rectangle((0,int(gs[0][0])-1,im.width-1,int(gs[0][-1])+1),fill=(0,0,0))
                alt,_,_=rapid(changed);alt_t=tesseract_rows(changed)
                negatives.append(dict(kind="erased_line",rapid=lines(alt)==lines("\n".join(expected.splitlines()[1:])),tesseract=lines(alt_t)==lines("\n".join(expected.splitlines()[1:]))))
                # Insert a duplicate visible line in the free central space; the
                # auditor must detect an extra line rather than collapse repeats.
                first=im.crop((0,int(gs[0][0])-2,im.width,int(gs[0][-1])+3))
                dest=int(gs[0][0])-first.height-15
                if dest>round(70*im.height/720):
                    added=im.copy();added.paste(first,(0,dest));rr,_,_=rapid(added);tt=tesseract_rows(added)
                    extra=expected.splitlines()[0]+"\n"+expected
                    negatives.append(dict(kind="extra_repeated_line",rapid=lines(rr)==lines(extra),tesseract=lines(tt)==lines(extra)))
                else:negatives.append(dict(kind="extra_repeated_line",rapid=False,tesseract=False))
            else:
                negatives.extend([dict(kind="erased_line",rapid=False,tesseract=False),dict(kind="extra_repeated_line",rapid=False,tesseract=False)])
assert len(rows)==17 and len(negatives)==3
result=dict(artifact=a.artifact,rapidVersion=version("rapidocr"),onnxVersion=version("onnxruntime"),frames=17,rapidPassed=sum(r["rapidPassed"] for r in rows),tesseractPassed=sum(r["tesseractPassed"] for r in rows),negatives=negatives,verified=all(r["rapidPassed"] and r["tesseractPassed"] for r in rows) and all(n["rapid"] and n["tesseract"] for n in negatives),source="archived actual WPF render",roiMethod="layout-based-inset",recognitionOnly=True,syntheticClock=True,liveAppAudio=False,rows=rows)
a.output.parent.mkdir(parents=True,exist_ok=True)
a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False))
print("V158_OCR "+json.dumps({k:v for k,v in result.items() if k!="rows"}))
raise SystemExit(0 if result["verified"] else 1)
