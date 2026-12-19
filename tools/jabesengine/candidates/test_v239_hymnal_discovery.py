import unittest,tempfile,os
from pathlib import Path
from unittest.mock import patch
from v239_hymnal_discovery import *
class Fake:
    def __init__(self,title="Face a Face (Playback)"):self.calls=0;self.title=title
    def get(self,p,u):
        self.calls+=1
        if p=="youtube_oembed":return {"title":self.title,"author_name":"Coral Orlando V.N. - Topic"}
        if p=="hymnary_csv":
            b="HC1999" if "HC1999" in u else "CC1971"
            return "Hymnal ID,Number,Text Title,Tune Title,Author\n"+(f"{b},118,Face a Face,,J.T.L.\n" if b=="HC1999" else f"{b},503,Face A Face,SAVED BY GRACE,Fanny Crosby\n")
        return []
class Test(unittest.TestCase):
    def test_homonyms_abstain(self):
        a=extend("4zIwbXuygkY",Fake());self.assertEqual(a["hymnal_status"],"ambiguous_title");self.assertEqual(len(a["hymnal_candidates"]),2);self.assertIsNone(a["composition_id"]);self.assertFalse(a["projection_authority"])
    def test_number_explicit(self):
        a=extend("4zIwbXuygkY",Fake("Harpa Cristã 118 Face a Face Playback"));self.assertEqual(a["hymnal_preferred"]["hymn_number"],118);self.assertFalse(a["projection_authority"])
    def test_wrong_book(self):
        a,h=parse_csv("Hymnal ID,Number,Title\nCC1971,503,Face a Face\n","HC1999","face a face");self.assertEqual(a,[])
    def test_exact_title(self):
        a,h=parse_csv("Number,Title\n1,Face a Face Outra\n2,Face a Face\n","HC1999","face a face");self.assertEqual([x["hymn_number"] for x in a],[2])
    def test_out_of_bounds(self):
        a,h=parse_csv("Number,Title\n999,Face a Face\n","HC1999","face a face");self.assertEqual(a,[])
    def test_unknown_schema(self):
        a,h=parse_csv("x,y\na,b\n","HC1999","face a face");self.assertFalse(a)
    def test_duplicate_header(self):
        with self.assertRaises(ValueError):parse_csv("Title,Title\na,b\n","HC1999","face a face")
    def test_cache_zero_requests(self):
        with tempfile.TemporaryDirectory() as d:
            c=ResultCache(Path(d)/"db.sqlite");n=Fake();a=run("4zIwbXuygkY",n,c);self.assertGreater(n.calls,0);m=Fake();z=run("4zIwbXuygkY",m,c);self.assertTrue(z["cache_hit"]);self.assertEqual(m.calls,0);self.assertEqual(z["hymnal_candidates"],a["hymnal_candidates"])
    def test_corrupted_cache(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"db.sqlite";c=ResultCache(p);run("4zIwbXuygkY",Fake(),c)
            with sqlite3.connect(p) as db:db.execute("update discovery_v239 set payload='{}'")
            self.assertIsNone(c.get("4zIwbXuygkY"))
    def test_no_automatic_timing(self):
        a=extend("4zIwbXuygkY",Fake());self.assertIsNone(a["plan"]);self.assertTrue(all(not x["content_authorized"] for x in a["hymnal_candidates"]))
if __name__=="__main__":unittest.main(verbosity=2)
