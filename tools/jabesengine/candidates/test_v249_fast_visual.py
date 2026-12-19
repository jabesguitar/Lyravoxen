import unittest,tempfile,subprocess,json,time
from pathlib import Path
from video_caption_evidence import scan,normalized
from v249_fast_visual import scan_fast
from v248_visual_supervisor import Binding,visual,coordinate,digest
def signature(r):return [(normalized(c["text"]),c["start"],c["end"]) for c in r["cards"]]
class Proof(unittest.TestCase):
    def test_comparison(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"fixture.mp4";font="/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
            words=["PRIMEIRA FRASE","SEGUNDA FRASE","PRIMEIRA FRASE","TERCEIRA FRASE","QUARTA FRASE","SEGUNDA FRASE"]
            filters=[f"drawtext=fontfile={font}:text='{t}':fontsize=45:fontcolor=white:x=(w-tw)/2:y=(h-th)/2:enable='gte(t,{i*3})*lt(t,{(i+1)*3})'" for i,t in enumerate(words)]
            subprocess.run(["ffmpeg","-nostdin","-v","error","-y","-f","lavfi","-i","color=c=black:s=640x360:r=20:d=18","-vf",",".join(filters),"-c:v","libx264","-pix_fmt","yuv420p",str(p)],check=True,timeout=30)
            roi=(0,90,640,180);st=time.perf_counter();base=scan(p,roi);before=time.perf_counter()-st
            expected=[(normalized(t),i*3,(i+1)*3) for i,t in enumerate(words)]
            self.assertEqual(signature(base),expected)
            results=[]
            for batch,workers in [(8,1),(16,2),(32,4)]:
                st=time.perf_counter();r=scan_fast(p,roi,batch,workers);elapsed=time.perf_counter()-st
                self.assertEqual(signature(r),expected);self.assertEqual(r["samples"],base["samples"])
                results.append(dict(batch=batch,workers=workers,seconds=elapsed,throughput=18/elapsed,processes=r["ocrProcesses"],frames=r["samples"],cards=len(r["cards"])))
            self.assertTrue(all(z["processes"]<base["ocrCalls"] for z in results))
            obs,report=visual(p,Binding("lab","session","revision"),digest(p),roi,True)
            a=coordinate(Binding("lab","session","revision"),[obs],report)
            self.assertFalse(a["projection_authority"]);self.assertEqual(len(report["cards"]),6)
            print("V249_BENCH "+json.dumps(dict(synthetic=True,baseline_seconds=before,baseline_throughput=18/before,baseline_processes=base["ocrCalls"],variants=results,correct_cards=6,source_duration=18)),flush=True)
    def test_budget(self):
        for b,w in [(0,1),(33,1),(8,0),(8,5)]:
            with self.assertRaises(ValueError):scan_fast("unused",(0,0,20,20),b,w)
if __name__=="__main__":unittest.main(verbosity=2)
