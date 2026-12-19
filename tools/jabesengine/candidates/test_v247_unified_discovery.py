import tempfile,unittest,sqlite3,copy
from pathlib import Path
from unittest.mock import patch
from v247_unified_discovery import *
V="M0phH2a8iFw"
def result():
    return dict(schema="lyravoxen-discovery-v246",playback_id=V,composition_id=None,plan=None,projection_authority=False,
        lyrics_candidates=[dict(id=1,title="Original Test",artist="Fixture",content_authorized=False,recording_verified=False)],
        hymnal_candidates=[],vocal_ref_candidates=[],discography_candidates=[],discography_pairs=[],
        adaptive_agent=dict(identity_verified=False,planned_queries=[]),requests=4)
class Test(unittest.TestCase):
    def test_cache_and_mode(self):
        with tempfile.TemporaryDirectory() as d:
            c=Cache(Path(d)/"cache.sqlite")
            with patch("v247_unified_discovery.discover",side_effect=lambda *x:result()) as f:
                a=run(V,None,c);b=run(V,None,c);z=run(V,None,c,"fixture-key")
                self.assertEqual(f.call_count,2);self.assertFalse(a["cache_hit"]);self.assertTrue(b["cache_hit"]);self.assertEqual(b["requests"],0);self.assertFalse(z["cache_hit"])
                self.assertEqual(z["observation_status"]["voice"],"unknown")
    def test_authority_and_identity(self):
        for field,val in [("projection_authority",True),("composition_id","made-up"),("playback_id","other"),("plan",{})]:
            a=result();a["schema"]=SCHEMA;a[field]=val
            with self.assertRaises(ValueError):validate(a,V)
    def test_nested_authority(self):
        a=result();a["schema"]=SCHEMA;a["lyrics_candidates"][0]["content_authorized"]=True
        with self.assertRaises(ValueError):validate(a,V)
    def test_cache_tamper(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"cache.sqlite";c=Cache(p);a=result();a["schema"]=SCHEMA;c.put(V,"public",a)
            with sqlite3.connect(p) as db:db.execute("update discovery_v247 set payload='{}'")
            self.assertIsNone(c.get(V,"public"))
    def test_budget(self):
        a=result();a["schema"]=SCHEMA;a["requests"]=9
        with self.assertRaises(ValueError):validate(a,V)
if __name__=="__main__":unittest.main(verbosity=2)
