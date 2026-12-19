import unittest,urllib.parse
from v244_youtube_context import *
V="M0phH2a8iFw"
class Fake:
    def __init__(self,title="Cover de teste",description="",comments=None,rows=None,wrong=False):self.title=title;self.description=description;self.comments=comments or [];self.rows=rows or [];self.wrong=wrong;self.calls=0;self.providers=[]
    def get(self,p,u):
        self.calls+=1;self.providers.append(p)
        if p=="youtube_videos":return {"items":[{"id":"4zIwbXuygkY" if self.wrong else V,"snippet":{"title":self.title,"channelTitle":"Canal Independente","description":self.description},"contentDetails":{"duration":"PT4M"}}]}
        if p=="youtube_oembed":return {"title":self.title,"author_name":"Canal Independente"}
        if p=="youtube_comments":return {"items":self.comments}
        if p=="hymnary_csv":return "Title,Number\n"
        if p=="lrclib":return self.rows
        return {}
class Test(unittest.TestCase):
    def test_description_before_catalog(self):
        f=Fake(description="Música: Com Muito Louvor\nArtista: Cassiane\nCompositor: Exemplo",rows=[dict(id=123,trackName="Com Muito Louvor",artistName="Cassiane",hasPlainLyrics=True)])
        a=enrich(V,f,"fixture-key");self.assertEqual(f.providers[0],"youtube_videos");self.assertNotIn("youtube_oembed",f.providers);self.assertEqual(a["lyrics_candidates"][0]["id"],123);self.assertFalse(a["projection_authority"])
    def test_cover_title_hypothesis(self):
        a=enrich(V,Fake(title="Cassiane - Com Muito Louvor (Cover)"));self.assertFalse(a["context"]["credit_hypotheses"][0]["verified"])
    def test_comments_only_clues(self):
        f=Fake(comments=[{"snippet":{"videoId":V,"topLevelComment":{"snippet":{"textOriginal":"Música: Exemplo\nArtista: Cantor"}}}}])
        a=enrich(V,f,"fixture-key");self.assertEqual(len(a["context"]["comment_hypotheses"]),1);self.assertIsNone(a["composition_id"]);self.assertFalse(a["projection_authority"])
    def test_other_video_comment_rejected(self):
        f=Fake(comments=[{"snippet":{"videoId":"4zIwbXuygkY","topLevelComment":{"snippet":{"textOriginal":"Música: Exemplo\nArtista: Cantor"}}}}])
        self.assertFalse(enrich(V,f,"fixture-key")["context"]["comment_hypotheses"])
    def test_wrong_metadata_falls_back(self):
        f=Fake(wrong=True);a=enrich(V,f,"fixture-key");self.assertIn("youtube_oembed",f.providers);self.assertFalse(a["context"]["api_metadata"])
    def test_conflicting_credits(self):
        f=Fake(description="Música: A\nMúsica: B\nArtista: Cantor");self.assertFalse(enrich(V,f,"fixture-key")["context"]["credit_hypotheses"])
    def test_validated_links(self):
        a=links("https://youtu.be/safY_Kko1tY https://youtu.be.evil/safY_Kko1tY https://youtu.be/"+V,V);self.assertEqual(a,["safY_Kko1tY"])
    def test_no_key(self):
        f=Fake();a=enrich(V,f);self.assertNotIn("youtube_comments",f.providers);self.assertFalse(a["projection_authority"]);self.assertIsNone(a["plan"])
if __name__=="__main__":unittest.main(verbosity=2)
