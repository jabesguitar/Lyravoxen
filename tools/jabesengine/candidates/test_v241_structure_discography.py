import unittest,tempfile,hashlib
from pathlib import Path
from v241_discovery_enrichment import recordings,pairs
from v241_sheetsage_lab import read_lab,evidence
def row(i,album,title,artist="Coral Orlando V.N."):
    return dict(kind="song",trackId=i,collectionId=album,trackName=title,artistName=artist,trackTimeMillis=150000,collectionName="Harpa de Ouro")
class Test(unittest.TestCase):
    def test_pair(self):
        t=recordings("face a face","coral orlando v n",{"results":[row(1,2,"Face a Face (Playback)"),row(2,2,"Face a Face"),row(3,9,"Face a Face")]})
        self.assertEqual(len(t),3);self.assertEqual(len(pairs(t)),1);self.assertFalse(pairs(t)[0]["recording_verified"])
    def test_other_artist(self):
        self.assertFalse(recordings("face a face","coral orlando v n",{"results":[row(1,2,"Face a Face","Elaine de Jesus")]}))
    def test_no_preview_export(self):
        r=row(1,2,"Face a Face");r["previewUrl"]="secret";self.assertNotIn("previewUrl",recordings("face a face","coral orlando v n",{"results":[r]})[0])
    def test_lab_chords(self):
        a=read_lab(b"0 2 C:maj\n2 4 F#:min\n4 5 N\n",5)
        self.assertEqual(a[0]["pitch_classes"],[0,4,7]);self.assertEqual(a[1]["pitch_classes"],[1,6,9]);self.assertIsNone(a[2]["pitch_classes"])
    def test_invalid_intervals(self):
        for raw in (b"0 4 C:maj\n3 5 D:min",b"nan 4 C:maj",b"0 6 C:maj"):
            with self.assertRaises(ValueError):read_lab(raw,5)
    def test_unknown_quality_not_guessed(self):
        self.assertIsNone(read_lab(b"0 2 C:maj/3",2)[0]["pitch_classes"])
    def test_hash_and_authority(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"chord.lab";p.write_bytes(b"0 2 C:maj");h=hashlib.sha256(p.read_bytes()).hexdigest()
            a=evidence(p,h,"target","a"*64,2,True);self.assertFalse(a["lyrics_aligned"]);self.assertFalse(a["projection_authority"]);self.assertIsNone(a["plan"])
            with self.assertRaises(ValueError):evidence(p,h,"target","a"*64,2,False)
            p.write_bytes(b"0 2 D:maj")
            with self.assertRaises(ValueError):evidence(p,h,"target","a"*64,2,True)
if __name__=="__main__":unittest.main(verbosity=2)
