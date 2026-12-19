"""Local authorized visual review. Never downloads YouTube or grants timing authority."""
import argparse,json,math
from v248_visual_supervisor import Binding,visual,coordinate
from video_caption_evidence import probe
def main():
    p=argparse.ArgumentParser()
    for k in ("source","sha","recording","session","revision"):p.add_argument("--"+k,required=True)
    p.add_argument("--duration",required=True,type=float)
    a=p.parse_args();path,meta,duration=probe(a.source)
    if not math.isfinite(a.duration) or abs(a.duration-duration)>.25:raise ValueError("duration mismatch")
    v=next(z for z in meta["streams"] if z["codec_type"]=="video")
    width,height=v["width"],v["height"]
    if height>width:raise ValueError("portrait requires review")
    b=Binding(a.recording,a.session,a.revision)
    obs,report=visual(path,b,a.sha,(0,0,width,height),True)
    result=coordinate(b,[obs] if obs else [],report);result["source_sha256"]=a.sha
    print(json.dumps(result,ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
