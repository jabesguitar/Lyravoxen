"""Read previously rendered WPF projection pixels; never infer from UI text alone."""
import argparse, hashlib, json, pathlib, re, subprocess, unicodedata
from PIL import Image
import numpy as np
p=argparse.ArgumentParser();p.add_argument("root",type=pathlib.Path);p.add_argument("out",type=pathlib.Path);p.add_argument("--role",choices=["ocr","geometry"],required=True);a=p.parse_args()
def unique(name):
    files=list(a.root.rglob(name))
    if len(files)!=1:raise ValueError("expected exactly one "+name)
    return files[0]
report=unique("projection-evidence.json")
hashes=json.loads(unique("frame-hashes.json").read_text(encoding="utf-8-sig"))
inventory={x["file"]:x["sha256"].lower() for x in hashes}
source=json.loads(report.read_text(encoding="utf-8-sig"))
assert source["actualWpfRendering"] and source["syntheticClock"] and not source["realPlayback"]
assert len(source["samples"])==7 and len(source["glyphChecks"])==10
def norm(s):
    return " ".join(unicodedata.normalize("NFC",s).casefold().split())
def exact_lines(s):
    return [norm(line) for line in s.splitlines() if norm(line)]
def read_pixels(im):
    z=np.asarray(im.convert("RGB"))
    bright=(z.min(axis=2)>200)
    active=np.flatnonzero(bright.sum(axis=1)>=4)
    groups=np.split(active,np.where(np.diff(active)>3)[0]+1)
    return [g for g in groups if len(g)>0 and g[-1]-g[0]>=2]
def ocr(im):
    # White glyphs on black in the projection window; normalize polarity and
    # preserve line boundaries. Do not inject expected text into recognition.
    z=np.asarray(im.convert("RGB"))
    mask=(z.max(axis=2)>155)&(z.min(axis=2)>125)
    img=Image.fromarray((~mask*255).astype("uint8"))
    import io
    buf=io.BytesIO();img.save(buf,format="PNG")
    r=subprocess.run(["tesseract","stdin","stdout","-l","por","--psm","6"],input=buf.getvalue(),capture_output=True,timeout=25,check=True)
    return r.stdout.decode("utf-8").strip()
rows=[]; negatives=[]
cases=[(x["label"],x["expected"]) for x in source["samples"]]+[(f"lines-{n:02}", "\n".join(f"Frase de teste {i}" for i in range(1,n+1))) for n in range(1,11)]
for label,expected in cases:
    name=label+"-projection.png";f=unique(name)
    actual=hashlib.sha256(f.read_bytes()).hexdigest()
    if inventory.get(name)!=actual:raise ValueError("frame digest mismatch "+name)
    with Image.open(f) as image:
        im=image.convert("RGB")
        if a.role=="ocr":
            got=ocr(im)
            ok=exact_lines(got)==exact_lines(expected)
            rows.append(dict(label=label,sha256=actual,expected=expected,observed=got,passed=ok))
            if label=="lines-03":
                negatives.append(dict(kind="wrong_reference",passed=exact_lines(got)!=exact_lines(expected.replace("3","8"))))
                from PIL import ImageDraw
                g=read_pixels(im)
                if len(g)==3:
                    altered=im.copy();ImageDraw.Draw(altered).rectangle((0,int(g[0][0])-1,im.width-1,int(g[0][-1])+1),fill=(0,0,0))
                    negatives.append(dict(kind="erased_line",passed=exact_lines(ocr(altered))!=exact_lines(expected)))
                else:negatives.append(dict(kind="erased_line",passed=False,reason="cannot isolate band"))
        else:
            groups=read_pixels(im);n=len(exact_lines(expected))
            rows.append(dict(label=label,sha256=actual,expectedLines=n,observedBands=len(groups),passed=len(groups)==n))
            if label=="lines-03":
                from PIL import ImageDraw
                if len(groups)==3:
                    altered=im.copy();ImageDraw.Draw(altered).rectangle((0,int(groups[0][0])-1,im.width-1,int(groups[0][-1])+1),fill=(0,0,0))
                    negatives.append(dict(kind="erased_line",passed=len(read_pixels(altered))==2))
                else:negatives.append(dict(kind="erased_line",passed=False))
a.out.parent.mkdir(parents=True,exist_ok=True)
result=dict(role=a.role,frames=len(rows),passed=sum(x["passed"] for x in rows),negatives=negatives,verified=len(rows)==17 and all(x["passed"] for x in rows+negatives),sourceRun=49957663773,actualWpfRender=True,syntheticClock=True,realAudio=False,rows=rows)
a.out.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding="utf-8")
print("V156_VISUAL "+json.dumps({k:v for k,v in result.items() if k!="rows"}))
raise SystemExit(0 if result["verified"] else 1)
