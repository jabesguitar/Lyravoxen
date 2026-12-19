import unittest,itertools
from v246_adaptive_search import *
def row(t,a,i=1):return dict(trackName=t,artistName=a,trackId=i)
class Proof(unittest.TestCase):
    def test_artist_typo(self):
        x=rank_catalog("Cassiano Com Muito Louvor Playback Legendado",[row("Com Muito Louvor","Cassiane")])
        self.assertEqual(x[0]["artist"],"cassiane");self.assertFalse(x[0]["verified"])
    def test_exact_competitor(self):
        x=rank_catalog("Cassiano Com Muito Louvor",[row("Com Muito Louvor","Cassiane"),row("Com Muito Louvor","Cassiano",2)])
        self.assertEqual(best_hypothesis(x)["artist"],"cassiano")
    def test_ambiguous_fuzzy(self):
        x=rank_catalog("Cassiano Com Muito Louvor",[row("Com Muito Louvor","Cassiane"),row("Com Muito Louvor","Cassiana",2)])
        self.assertIsNone(best_hypothesis(x))
    def test_wrong_title_not_fuzzy(self):
        self.assertEqual(rank_catalog("Cassiane Com Muito Louvor",[row("Outro Louvor","Cassiane")]),[])
    def test_wrong_artist_rejected(self):
        self.assertEqual(rank_catalog("Cassiane Com Muito Louvor",[row("Com Muito Louvor","Outro Cantor")]),[])
    def test_duplicates_no_votes(self):
        x=rank_catalog("Cassiano Com Muito Louvor",[row("Com Muito Louvor","Cassiane",i) for i in range(10,25)])
        self.assertEqual(len(x),1);self.assertEqual(x[0]["score"],.65)
    def test_word_order(self):
        self.assertTrue(rank_catalog("Com Muito Louvor Cassiane - playback legendado",[row("Com Muito Louvor","Cassiane")]))
    def test_explicit_credit(self):
        x=rank_catalog("Cover de teste",[row("Com Muito Louvor","Cassiane")],credits=[dict(title="Com Muito Louvor",artist="Cassiane")])
        self.assertEqual(x[0]["score"],.89)
    def test_channel_not_verified(self):
        x=rank_catalog("Com Muito Louvor",[row("Com Muito Louvor","Cassiane")],channel="Cassiane Oficial")
        self.assertFalse(x[0]["verified"])
    def test_query_plans(self):
        x=plan("Cassiano Com Muito Louvor Playback",[dict(title="Com Muito Louvor",artist="Cassiane")])
        self.assertTrue(any(q["query"]=="cassiane com muito louvor cifra" for q in x));self.assertLessEqual(len(x),32)
        self.assertEqual(len({(q["query"],q["kind"]) for q in x}),len(x))
    def test_matrix(self):
        n=0
        for t,a,decor,reverse,sep in itertools.product(
            ("Com Muito Louvor","Hino de Paz","Canção Original","Voz da Esperança","Santo Senhor"),
            ("Cassiane","Artista Teste","Coral Novo","Cantor Original"),
            ("Playback","Legendado Playback","Playback Legendada","Play Back","Karaoke","Sem Voz","Sem Vocais","Cover","Áudio Oficial","Legenda"),
            (False,True),(" - "," | "," ")):
            title=sep.join((t,a) if reverse else (a,t))+" ("+decor+")"
            x=rank_catalog(title,[row(t,a)])
            self.assertEqual(len(x),1,(title,cleaned(title)));self.assertFalse(x[0]["verified"]);n+=1
        print("V246_VARIANTS",n);self.assertEqual(n,1200)
    def test_adaptive_fallback(self):
        class Fake:
            left=8;calls=0
            def get(self,p,u):
                self.calls+=1;self.left-=1
                if p=="youtube_oembed":return dict(title="Cassiano Com Muito Louvor Playback",author_name="Canal de Teste")
                if p=="hymnary_csv":return "Title,Number\n"
                if p=="apple_search":
                    return {"results":[row("Com Muito Louvor","Cassiane",1)]} if "cassiano" in u else {"results":[]}
                if p=="lrclib":return [dict(id=1,trackName="Com Muito Louvor",artistName="Cassiane",hasPlainLyrics=True)]
                return {}
        a=discover("M0phH2a8iFw",Fake())
        self.assertEqual(a["adaptive_agent"]["preferred_hypothesis"]["artist"],"cassiane")
        self.assertEqual(a["lyrics_candidates"][0]["id"],1);self.assertFalse(a["projection_authority"]);self.assertIsNone(a["plan"])
if __name__=="__main__":unittest.main(verbosity=2)
