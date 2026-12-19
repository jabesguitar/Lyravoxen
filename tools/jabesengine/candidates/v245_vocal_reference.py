"""V245: bounded vocal reference discovery, title aliases and duration ranking.
Metadata only. Candidate identity and timing must be independently verified.
"""
import argparse,json,os,re,math
from v238_gospel_discovery import Network,query,norm,clean,variants,video_id,ID
from v244_youtube_context import enrich as context
from v241_discovery_enrichment import recordings,pairs
PLAY=re.compile(r"\b(playback|instrumental|karaoke|sem voz|sem vocal|backing track|minus one|acompanhamento)\b")
DECOR=re.compile(r"\b(playbacks?|legendad[oa]s?|instrumental|karaoke|sem voz|sem vocal|backing track|minus one|acompanhamento|clipe oficial|video oficial|audio oficial|official video|official audio|cover|lyrics|letra|ao vivo|oficial|topic)\b")
def tidy(value):
    return " ".join(DECOR.sub(" ",norm(str(value or "")[:512])).split())
def has_words(text,phrase):
    return bool(phrase and (" "+phrase+" ") in (" "+text+" "))
def seconds(iso):
    m=re.fullmatch(r"PT(?:(\d{1,3})H)?(?:(\d{1,4})M)?(?:(\d{1,5})S)?",str(iso or ""))
    if not m or not any(m.groups()):return None
    n=sum(int(x or 0)*k for x,k in zip(m.groups(),(3600,60,1)))
    return n if 0<n<=3600 else None
def hypotheses(result):
    q=result.get("query_identity") or {};ctx=result.get("context") or {};out=[]
    def add(t,a,source):
        t,a=tidy(t),tidy(a)
        if t and a and t!=a and len(t)<=160 and len(a)<=120 and (t,a) not in [(x["title"],x["artist"]) for x in out]:
            out.append(dict(title=t,artist=a,source=source))
    # Explicit credits are more useful than uploader name or ambiguous dash order.
    for hint in ctx.get("credit_hypotheses",[]):
        if hint.get("source")=="description_credit":add(hint.get("title"),hint.get("artist"),"description_credit")
    add(q.get("title"),q.get("artist"),"title_channel")
    for hint in ctx.get("credit_hypotheses",[]):
        add(hint.get("title"),hint.get("artist"),hint.get("source","title"))
    # Topic or label/channel can be a candidate performer, not proof of original.
    add(q.get("title"),q.get("channel"),"channel_hypothesis")
    for hint in ctx.get("comment_hypotheses",[]):
        add(hint.get("title"),hint.get("artist"),"comment_hypothesis")
    return out[:4]
def queries(result,hs):
    raw=tidy(result.get("metadata",{}).get("title"))
    q=[]
    def add(s):
        if s and len(s)<=220 and s not in q:q.append(s)
    if hs:
        h=hs[0];base=h["artist"]+" "+h["title"]
        add(base);add(base+" cantado");add(base+" legendado")
        for title in variants(h["title"]):
            if title!=h["title"]:add(h["artist"]+" "+title)
        for h in hs[1:]:add(h["artist"]+" "+h["title"])
    add(raw)
    return q[:8]
def rank_video(item,target,hs,raw_query,duration,linked=False):
    if not isinstance(item,dict):return None
    v=item.get("id");s=item.get("snippet") or {};raw=s.get("title")
    if not isinstance(v,str) or not ID.fullmatch(v) or v==target or not isinstance(raw,str) or PLAY.search(norm(raw)):return None
    t=tidy(raw);ch=tidy(s.get("channelTitle"));n=seconds((item.get("contentDetails") or {}).get("duration"))
    delta=abs(n-duration) if n is not None and duration is not None else None
    best=None
    for h in hs:
        matched=any(has_words(t,x) for x in variants(h["title"]))
        credited=has_words(t,h["artist"]) or ch==h["artist"]
        if not matched or not credited:continue
        score=.62+(.08 if has_words(t,h["artist"]) else .04)
        if ch==h["artist"]:score+=.06
        if h["source"]=="description_credit":score+=.03
        if best is None or score>best[0]:best=(score,h["source"])
    if best is None:
        # No verified artist: retain explicit link/raw title as weak clue only.
        if not (linked or (raw_query and tidy(raw_query)==t)):return None
        best=(.30,"linked_or_raw_title_only")
    score,reason=best
    if delta is not None:
        score+=.12 if delta<=5 else .07 if delta<=15 else .02 if delta<=30 else -.06
    if linked:score+=.04
    return dict(video_id=v,title=raw[:256],channel=str(s.get("channelTitle",""))[:256],
        duration_seconds=n,target_difference_seconds=delta,duration_band="within_5s" if delta is not None and delta<=5 else "other_or_unknown",
        score=round(min(.95,max(0,score)),3),evidence=reason,source="youtube_data_api",
        url="https://youtu.be/"+v,content_authorized=False,recording_verified=False,projection_authority=False)
def discover(value,net,key=None):
    v=video_id(value);a=context(v,net,key);hs=hypotheses(a);qs=queries(a,hs)
    a["schema"]="lyravoxen-discovery-v245";a["search_queries"]=qs
    a["vocal_search_attempted"]=[];a["discography_candidates"]=[];a["discography_pairs"]=[]
    dur=seconds(a.get("context",{}).get("duration_iso"))
    a["target_duration_seconds"]=dur
    a["target_is_playback_hint"]=bool(PLAY.search(norm(a.get("metadata",{}).get("title"))))
    errors=a["unresolved_reasons"];ids=[]
    def remember(x):
        if isinstance(x,str) and ID.fullmatch(x) and x!=v and x not in ids:ids.append(x)
    for c in a.get("vocal_ref_candidates",[]):remember(c.get("video_id"))
    linked=a.get("context",{}).get("linked_video_candidates",[])
    for x in linked:remember(x)
    if key:
        # Reserve one batch details call; never query indefinitely.
        for q in qs[:2]:
            if getattr(net,"left",8)<2:break
            try:
                a["vocal_search_attempted"].append(q)
                data=net.get("youtube_search",query("https://www.googleapis.com/youtube/v3/search",part="snippet",type="video",maxResults=10,q=q,relevanceLanguage="pt",regionCode="BR",key=key))
                for row in data.get("items",[])[:10]:
                    if isinstance(row,dict):remember((row.get("id") or {}).get("videoId"))
            except Exception as e:errors.append("vocal_search:"+type(e).__name__);break
        ranked=[]
        if ids and getattr(net,"left",8)>0:
            try:
                data=net.get("youtube_videos",query("https://www.googleapis.com/youtube/v3/videos",part="snippet,contentDetails",id=",".join(ids[:24]),key=key))
                for row in data.get("items",[])[:24]:
                    if not isinstance(row,dict) or row.get("id") not in ids:continue
                    c=rank_video(row,v,hs,qs[0] if qs else "",dur,row.get("id") in linked)
                    if c:ranked.append(c)
            except Exception as e:errors.append("vocal_details:"+type(e).__name__)
        a["vocal_ref_candidates"]=sorted(ranked,key=lambda x:(-x["score"],x["video_id"]))
    else:errors.append("vocal_search_requires_optional_youtube_key")
    # Independent catalogue fallback works without Google credentials. Do not treat
    # catalogue durations as the YouTube clock; retain explicitly paired track IDs.
    if hs and getattr(net,"left",8)>0:
        h=hs[0]
        try:
            data=net.get("apple_search",query("https://itunes.apple.com/search",term=h["title"]+" "+h["artist"],country="BR",media="music",entity="song",limit=50))
            seen={}
            for title in variants(h["title"]):
                for c in recordings(title,h["artist"],data):seen[c["track_id"]]=c
            a["discography_candidates"]=list(seen.values());a["discography_pairs"]=pairs(a["discography_candidates"])
            for p in a["discography_pairs"]:
                p["duration_band"]="within_5s" if p["duration_difference_ms"]<=5000 else "other"
            a["discography_pairs"].sort(key=lambda p:p["duration_difference_ms"])
        except Exception as e:errors.append("discography:"+type(e).__name__)
    a["requests"]=net.calls;a["projection_authority"]=False;a["plan"]=None
    return a
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);a=p.parse_args()
    print(json.dumps(discover(a.video,Network(a.db,8),os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
