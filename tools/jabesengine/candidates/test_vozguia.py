import unittest
from types import SimpleNamespace
from tempfile import TemporaryDirectory
from pathlib import Path
import numpy as np
from scipy.io.wavfile import write
from vozguia_local import analyse
from v105_follow import score, consensus,previews
from v108_lrc import shortlist


class Stub:
    def __init__(self,negative=False,confidence=.9):
        self.calls=0
        self.negative=negative
        self.confidence=confidence

    def transcribe(self,clip,**kwargs):
        sec=(self.calls//2)*12
        control=self.calls%2==0
        self.calls+=1
        words=[]
        if sec<=18 and (not control or self.negative):
            for i,w in enumerate("verde azul amarelo branco".split()):
                a=18-sec+i
                words.append(SimpleNamespace(word=w,start=a,end=a+.6,probability=self.confidence))
        return [SimpleNamespace(words=words)],None


class TestReview(unittest.TestCase):
    def test_partial(self):
        line=["verde","azul","amarelo","branco"]
        words=[(w,i,i+.6) for i,w in enumerate(line)]
        a,b=score([line],words),score([line],words[1:])
        self.assertEqual(len(b),1)
        self.assertEqual(previews(consensus([b,b]),[]),[])
        self.assertEqual(consensus([a,a,b])[0]["exactVotes"],2)
        self.assertEqual(score([line],words+words),[])

    def test_lrc(self):
        r=dict(instrumental=False,artistName="Exemplo",trackName="Musica",duration=80,
               id=1,syncedLyrics="sample")
        self.assertTrue(shortlist([r],"Música","Exemplo",81)["unique"])
        for rows in ([r,r],[dict(r,instrumental=True)],[dict(r,duration=90)]):
            self.assertFalse(shortlist(rows,"Musica","Exemplo",80)["unique"])

    def test_pipeline(self):
        rng=np.random.default_rng(110)
        audio=rng.normal(0,.1,22050*60).astype("f")
        with TemporaryDirectory() as tmp:
            d=Path(tmp)
            ref=d/"references"
            ref.mkdir()
            write(ref/"right.wav",22050,audio)
            write(ref/"wrong.wav",22050,audio[::-1])
            write(d/"target.wav",22050,np.r_[np.zeros(11025,dtype="f"),audio])
            (ref/"right.txt").write_text("verde azul amarelo branco")
            from unittest.mock import patch
            with patch("v116_nemotron.run",return_value={"margin":99,"projection":False}) as check:
                review=list(analyse(d/"target.wav",ref,"ffmpeg",Stub,nemotron=("cli","weights")))
                self.assertEqual(check.call_args.args[2],{"vocal":ref/"right.wav","playback":d/"target.wav"})
                self.assertAlmostEqual(check.call_args.kwargs["playback_delta"],.5,places=2)
                self.assertEqual(review[-1]["stage"],"nemotron_review")
                self.assertFalse(review[-1]["automaticProjection"])
                self.assertNotIn("preview",review[-1])
            for stub,ok in [(Stub(),True),(Stub(True),False),(Stub(False,.1),False)]:
                events=list(analyse(d/"target.wav",ref,"ffmpeg",lambda:stub))
                self.assertEqual(events[0]["winner"],"right.wav")
                self.assertTrue(all(not e["automaticProjection"] for e in events))
                cues=events[-1]["preview"]
                self.assertEqual(bool(cues),ok)
                if ok:
                    self.assertAlmostEqual(cues[0]["preview"],17.5,places=3)
