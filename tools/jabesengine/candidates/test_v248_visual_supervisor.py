import json,tempfile,subprocess,unittest,os
from pathlib import Path
from v248_visual_supervisor import *
B=Binding("fixture-original-video","session","revision")
def e(kind,state,b=B):return Evidence(b,kind,state,"qualified lab fixture",True,True,1.)
class Test(unittest.TestCase):
    def test_parallel_positive_signals(self):
        a=coordinate(B,[e("visual","dynamic"),e("voice","backing"),e("melody","recognizable")])
        self.assertTrue({"supervision_visual","phonetic","melody","harmony","compatibility"}.issubset(a["agents"]));self.assertFalse(a["projection_authority"])
    def test_approved_preserved(self):
        a=coordinate(B,[e("profile","approved_exact"),e("lyrics","verified")])
        self.assertEqual(a["agents"],["compatibility"]);self.assertEqual(a["text_action"],"reuse_verified_text")
    def test_unknown_not_absence(self):
        a=coordinate(B,[e("visual","dynamic")]);self.assertEqual(a["signals"]["voice"],"unknown");self.assertIn("voice_detection",a["agents"])
    def test_wrong_binding(self):
        a=coordinate(B,[e("voice","backing",Binding("other","session","revision"))])
        self.assertEqual(a["signals"]["voice"],"unknown")
        with self.assertRaises(ValueError):coordinate(B,discovery={"playback_id":"other","projection_authority":False,"plan":None})
    def test_conflict_review(self):
        a=coordinate(B,[e("lyrics","wrong"),e("visual","dynamic")]);self.assertEqual(a["primary_route"],Route.REVIEW_IDENTITY)
    def test_actual_ocr(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"fixture.mp4"
            # Original test phrases, not song lyrics. Repeated card retained.
            font="/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
            words=["PRIMEIRA FRASE","SEGUNDA FRASE","PRIMEIRA FRASE","TERCEIRA FRASE"]
            filters=[]
            for i,t in enumerate(words):
                filters.append(f"drawtext=fontfile={font}:text='{t}':fontsize=45:fontcolor=white:x=(w-tw)/2:y=(h-th)/2:enable='gte(t,{i*2})*lt(t,{(i+1)*2})'")
            subprocess.run(["ffmpeg","-nostdin","-v","error","-y","-f","lavfi","-i","color=c=black:s=640x360:r=20:d=8","-vf",",".join(filters),"-c:v","libx264","-pix_fmt","yuv420p",str(p)],check=True,timeout=30)
            sha=digest(p)
            with self.assertRaises(ValueError):visual(p,B,"0"*64,(0,90,640,180),True)
            with self.assertRaises(ValueError):visual(p,B,sha,(0,90,640,180),False)
            obs,report=visual(p,B,sha,(0,90,640,180),True)
            self.assertIsNotNone(obs)
            a=coordinate(B,[obs],report)
            self.assertEqual([normalized(c["text"]) for c in report["cards"]],[normalized(t) for t in words])
            self.assertTrue(all(abs(c["start"]-2*i)<=.25 for i,c in enumerate(report["cards"])))
            self.assertEqual(a["primary_route"],Route.VISUAL);self.assertEqual(a["signals"]["voice"],"unknown")
            self.assertFalse(a["projection_authority"]);self.assertFalse(report["lyrics_verified"])
            print("V248_VISUAL "+json.dumps(dict(cards=len(report["cards"]),samples=report["samples"],ocr_calls=report["ocr_calls"],elapsed_seconds=report["elapsed_seconds"],scan_realtime_factor=report["scan_realtime_factor"],starts=[c["start"] for c in report["cards"]],authority=False,synthetic=True)),flush=True)
if __name__=="__main__":unittest.main(verbosity=2)
