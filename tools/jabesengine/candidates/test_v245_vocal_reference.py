import unittest,itertools,json
from v245_vocal_reference import *
T="M0phH2a8iFw";V="VCYKcIphGb4";X="4zIwbXuygkY"
H=[dict(title="com muito louvor",artist="cassiane",source="title_channel")]
def item(v,t,ch="Cassiane",duration="PT4M"):
    return dict(id=v,snippet=dict(title=t,channelTitle=ch),contentDetails=dict(duration=duration))
class Proof(unittest.TestCase):
    def test_suffix_matrix(self):
        n=0
        for title,artist,decor,order,sep in itertools.product(
            ("Com Muito Louvor","Canção de Teste","Hino de Paz","Voz da Esperança","Santo Senhor"),
            ("Cassiane","Artista Exemplo","Coral Teste","Cantor Original"),
            ("Playback","Legendado Playback","Instrumental","Karaoke","Sem Voz","Cover","Áudio Oficial","Playback Legendada"),
            (0,1),(" - "," | "," ")):
            s=sep.join((artist,title) if order==0 else (title,artist))+" ("+decor+")"
            expect=norm(artist+" "+title) if order==0 else norm(title+" "+artist)
            self.assertEqual(tidy(s),expect);n+=1
        print("V245_TITLE_MATRIX",n)
        self.assertEqual(n,960)
    def test_duration_is_soft(self):
        near=rank_video(item(V,"Cassiane - Com Muito Louvor",duration="PT4M3S"),T,H,"",240)
        far=rank_video(item(X,"Cassiane - Com Muito Louvor",duration="PT4M40S"),T,H,"",240)
        self.assertGreater(near["score"],far["score"]);self.assertFalse(near["recording_verified"]);self.assertIsNotNone(far)
    def test_playback_excluded(self):
        self.assertIsNone(rank_video(item(V,"Cassiane Com Muito Louvor Playback"),T,H,"",240))
    def test_wrong_artist(self):
        self.assertIsNone(rank_video(item(V,"Com Muito Louvor","Outro Artista"),T,H,"",240))
    def test_substring_artist(self):
        self.assertIsNone(rank_video(item(V,"Com Muito Louvor Cassianex","Outro Artista"),T,H,"",240))
    def test_wrong_title_same_duration(self):
        self.assertIsNone(rank_video(item(V,"Cassiane - Outra Música"),T,H,"",240))
    def test_target_rejected(self):
        self.assertIsNone(rank_video(item(T,"Cassiane - Com Muito Louvor"),T,H,"",240))
    def test_link_weak(self):
        c=rank_video(item(V,"Outra Música","Outro Artista"),T,H,"",240,True)
        self.assertLess(c["score"],.5);self.assertFalse(c["projection_authority"])
    def test_unknown_duration(self):
        c=rank_video(item(V,"Cassiane Com Muito Louvor",duration=None),T,H,"",None);self.assertIsNone(c["target_difference_seconds"])
    def test_query_variants(self):
        q=queries({"metadata":{"title":"Cassiane Com Muito Louvor Playback Legendado"}},H)
        self.assertEqual(q[:3],["cassiane com muito louvor","cassiane com muito louvor cantado","cassiane com muito louvor legendado"])
    def test_discography_pair(self):
        r=[dict(track_id=1,collection_id=9,playback=True,duration_ms=240000),dict(track_id=2,collection_id=9,playback=False,duration_ms=244000),dict(track_id=3,collection_id=8,playback=False,duration_ms=240000)]
        self.assertEqual(len(pairs(r)),1);self.assertEqual(pairs(r)[0]["duration_difference_ms"],4000)
    def test_full_api_path(self):
        class Fake:
            left=8;calls=0
            def get(self,p,u):
                self.calls+=1;self.left-=1
                if p=="youtube_videos":
                    if "id="+T+"&" in u:return {"items":[item(T,"Cassiane Com Muito Louvor Playback","Cassiane","PT4M")]}
                    return {"items":[item(V,"Cassiane Com Muito Louvor","Cassiane","PT4M3S"),item(X,"Cassiane Com Muito Louvor Playback")]}
                if p=="youtube_oembed":return {"title":"Cassiane Com Muito Louvor Playback","author_name":"Cassiane"}
                if p=="youtube_search":return {"items":[{"id":{"videoId":V}},{"id":{"videoId":X}}]}
                if p=="lrclib":return []
                if p=="hymnary_csv":return "Title,Number\n"
                return {"results":[]}
        a=discover(T,Fake(),"fixture-key");self.assertEqual([x["video_id"] for x in a["vocal_ref_candidates"]],[V]);self.assertFalse(a["projection_authority"]);self.assertIsNone(a["plan"])
if __name__=="__main__":unittest.main(verbosity=2)
