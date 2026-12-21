"""Restore only omitted hidden sklearn DLL files from the identical qualified wheel.
Existing bytes are never overwritten. Every restored byte must match installed RECORD.
No product code edits. Refuse unknown missing files rather than installing a new version.
"""
import argparse,base64,csv,hashlib,json,pathlib,zipfile
def sha(b):return "sha256="+base64.urlsafe_b64encode(hashlib.sha256(b).digest()).decode().rstrip("=")
def main():
    a=argparse.ArgumentParser();a.add_argument("site");a.add_argument("wheel");o=a.parse_args()
    root=pathlib.Path(o.site).resolve(strict=True);wheel=pathlib.Path(o.wheel).resolve(strict=True)
    rec=root/"scikit_learn-1.9.1.dist-info"/"RECORD"
    rows=list(csv.reader(rec.read_text(encoding="utf-8").splitlines()))
    wanted=[(n,h,int(s)) for n,h,s in rows if n.startswith("sklearn/.libs/") and n.lower().endswith(".dll") and h.startswith("sha256=")]
    if not wanted or not any(n.endswith("/vcomp140.dll") for n,_,_ in wanted):raise ValueError("qualified RECORD missing DLL inventory")
    restored=[];present=[]
    with zipfile.ZipFile(wheel) as z:
        for n,h,size in wanted:
            p=(root/n).resolve();assert p.is_relative_to(root)
            data=z.read(n)
            if len(data)!=size or sha(data)!=h:raise ValueError("wheel bytes differ from installed RECORD")
            if p.exists():
                if sha(p.read_bytes())!=h:raise ValueError("existing DLL differs")
                present.append(n);continue
            p.parent.mkdir(parents=True,exist_ok=True)
            with p.open("xb") as f:f.write(data)
            if sha(p.read_bytes())!=h:raise ValueError("restored DLL mismatch")
            restored.append(n)
    print("V357_RUNTIME_REPAIR "+json.dumps(dict(restored=restored,present=present,verified=len(wanted),wheel_sha256=hashlib.file_digest(wheel.open("rb"),"sha256").hexdigest(),scope="diagnostic only")))
if __name__=="__main__":main()
