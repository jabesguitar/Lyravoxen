import unittest,os
from unittest.mock import patch
from v238_gospel_discovery import *
class Fake:
    def __init__(self,meta,rows):self.meta=meta;self.rows=rows;self.calls=[]
    def get(self,p,url):
        self.calls.append((p,url))
        if p=="youtube_oembed":return self.meta
        if p=="lrclib":return self.rows.get(urllib.parse.parse_qs(urllib.parse.urlparse(url).query)["track_name"][0],[])
        return {"items":[]}
def row(i,title,artist,**kw):return dict(id=i,trackName=title,artistName=artist,**kw)
class Proof(unittest.TestCase):
    @patch.dict(os.environ,{"YOUTUBE_API_KEY":"","LYRAVOXEN_YOUTUBE_API_KEY":""})
    def test_plural_recovery_not_homonym(self):
        # original fictional fixtures, not replay of real API payload
        f=Fake({"title":"Playback Legendado - Chuva de Verão Cicero Nogueira","author_name":"Cícero Nogueira Oficial"},
            {"chuvas de verao":[row(1,"Chuvas de Verão","Cícero Nogueira",hasPlainLyrics=True),row(2,"Chuva de Verão","Other",hasSyncedLyrics=True)]})
        a=discover("M0phH2a8iFw",f);self.assertEqual([x["id"] for x in a["lyrics_candidates"]],[1]);self.assertIsNone(a["plan"]);self.assertFalse(a["projection_authority"])
    def test_title_only_hymn_not_promoted(self):
        a=discover("4zIwbXuygkY",Fake({"title":"Face a Face (Playback)","author_name":"Coral Orlando V.N. - Topic"},{}))
        self.assertIsNone(a["composition_id"]);self.assertFalse(a["lyrics_candidates"])
    def test_host_spoof(self):
        for v in ("https://youtube.com.evil/watch?v=M0phH2a8iFw","https://youtu.be.evil/M0phH2a8iFw","https://user@youtube.com/watch?v=M0phH2a8iFw"):
            with self.assertRaises(ValueError):video_id(v)
    def test_unknown_artist(self):
        f=Fake({"title":"Playback - Rare Song","author_name":"Generic Channel"},{})
        self.assertIsNone(discover("AbCdEf12345",f)["composition_id"]);self.assertEqual(len(f.calls),1)
    def test_new_recording_not_hardcoded(self):
        f=Fake({"title":"Playback - Canção Rara - Artista Novo","author_name":"Artista Novo Oficial"},{"cancao rara":[row(9,"Canção Rara","Artista Novo",hasPlainLyrics=True)]})
        a=discover("AbCdEf12345",f);self.assertEqual(a["lyrics_candidates"][0]["id"],9)
    def test_no_lyric_payload_or_authority(self):
        c=row_candidate(row(3,"Teste","Cantor",plainLyrics="original lab phrase",syncedLyrics="[00:01]original lab phrase"),["teste"],"cantor")
        self.assertTrue(c["has_plain"]);self.assertTrue(c["has_lrc"]);self.assertNotIn("original lab phrase",json.dumps(c));self.assertFalse(c["content_authorized"]);self.assertFalse(c["projection_authority"])
    def test_network_failure(self):
        class Bad:
            def get(self,*a):raise OSError()
        a=discover("M0phH2a8iFw",Bad());self.assertIsNone(a["composition_id"]);self.assertTrue(a["unresolved_reasons"])
    def test_explicit_hymnal(self):
        self.assertEqual(identity({"title":"Harpa Cristã 118 Face a Face","author_name":"Generic"})[-1],("harpa_crista",118))
    def test_budget_atomic(self):
        import tempfile
        with tempfile.TemporaryDirectory() as d:
            n=Network(Path(d)/"quota.sqlite",0)
            with self.assertRaises(RuntimeError):n.get("lrclib","https://lrclib.net/api/v2/search")
            self.assertEqual(n.calls,0)
if __name__=="__main__":unittest.main(verbosity=2)
