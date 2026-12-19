"""V246 bounded search agent: discover spelling hypotheses from actual catalogue
records, not invented artist lists. Advisory metadata only, no temporal authority.
"""
import argparse,json,os,re
from collections import Counter
from v238_gospel_discovery import Network,query,norm,row_candidate,video_id
from v245_vocal_reference import discover as previous,tidy,hypotheses,queries,PLAY
# Markers must be whole tokens. Do not remove arbitrary title words.
EXTRA=re.compile(r"\b(?:play\s+back|legend[ao]s?|sem\s+voca(?:l|is)|versao\s+instrumental|p\s+b|karaoke|karaoke\s+version)\b")
def cleaned(raw):
    return " ".join(EXTRA.sub(" ",tidy(raw)).split())
def near_word(a,b):
    if a==b:return True
    if min(len(a),len(b))<4 or abs(len(a)-len(b))>1:return False
    # One substitution, insertion/deletion or adjacent transposition.
    if len(a)==len(b):
        ix=[i for i,(x,y) in enumerate(zip(a,b)) if x!=y]
        return len(ix)==1 or len(ix)==2 and ix[1]==ix[0]+1 and a[ix[0]]==b[ix[1]] and a[ix[1]]==b[ix[0]]
    if len(a)>len(b):a,b=b,a
    return any(b[:i]+b[i+1:]==a for i in range(len(b)))
def artist_fit(observed,canonical):
    a=observed.split();b=canonical.split()
    if not a or len(a)!=len(b):return 0
    if a==b:return 2
    if sum(x!=y for x,y in zip(a,b))==1 and all(near_word(x,y) for x,y in zip(a,b)):return 1
    return 0
def remainder(raw,title):
    x=raw.split();y=title.split()
    if not y:return []
    return [" ".join(x[:i]+x[i+len(y):]) for i in range(len(x)-len(y)+1) if x[i:i+len(y)]==y]
def rank_catalog(raw,records,channel="",credits=()):
    raw=cleaned(raw);channel=cleaned(channel);out={}
    if not isinstance(records,list):return []
    for z in records[:80]:
        if not isinstance(z,dict):continue
        t=cleaned(z.get("trackName"));a=cleaned(z.get("artistName"))
        if not t or not a or t==a or len(t)>160 or len(a)>120:continue
        evidence=[]
        fit=max((artist_fit(x,a) for x in remainder(raw,t)),default=0)
        if fit:evidence.append("exact_title_artist" if fit==2 else "exact_title_near_artist")
        if raw==t and channel==a:evidence.append("title_channel_candidate")
        if any(cleaned(c.get("title"))==t and cleaned(c.get("artist"))==a for c in credits if isinstance(c,dict)):evidence.append("explicit_credit_candidate")
        # Canonical spelling is sourced, not hallucinated. A fuzzy match never
        # becomes a confirmed identity; competing exact matches take priority.
        if not evidence:continue
        score=max([.86 if fit==2 else .65 if fit==1 else 0.,.78 if "title_channel_candidate" in evidence else 0.,.89 if "explicit_credit_candidate" in evidence else 0.])
        key=(t,a);row=dict(title=t,artist=a,score=score,evidence=evidence,
            source="catalogue_metadata",catalogue_track_ids=[],verified=False,recording_verified=False)
        if key not in out:out[key]=row
        if type(z.get("trackId")) is int and z["trackId"]>0 and z["trackId"] not in out[key]["catalogue_track_ids"]:out[key]["catalogue_track_ids"].append(z["trackId"])
    return sorted(out.values(),key=lambda x:(-x["score"],x["title"],x["artist"]))[:12]
def plan(raw,hs=(),catalogue=()):
    raw=cleaned(raw);out=[];seen=set()
    def add(q,kind,why):
        q=" ".join(q.split())
        if not q or len(q)>220 or (q,kind) in seen:return
        seen.add((q,kind));out.append(dict(query=q,kind=kind,reason=why))
    add(raw,"vocal","remove playback markers")
    add(raw+" cantado" if raw else "","vocal","seek sung recording")
    add(raw+" legendado" if raw else "","visual","seek visible lyric")
    # Bound the hypothesis inventory. Word order permutations of the exact same
    # token multiset are not independent evidence or separate catalogue requests.
    for c in list(catalogue)[:4]+list(hs)[:4]:
        t=cleaned(c.get("title"));a=cleaned(c.get("artist"))
        if not t or not a:continue
        base=a+" "+t
        for suffix,kind in (("","vocal"),(" original","vocal"),(" cantado","vocal"),(" legendado","visual"),(" letra","lyrics"),(" cifra","score"),(" partitura","score"),(" midi","score")):
            add(base+suffix,kind,"catalogue or metadata hypothesis")
    return out[:32]
def best_hypothesis(rows):
    if not rows:return None
    if len(rows)>1 and rows[0]["score"]-rows[1]["score"]<.12:return None
    return rows[0]
def discover(value,net,key=None):
    a=previous(value,net,key);a["schema"]="lyravoxen-discovery-v246"
    raw=a.get("metadata",{}).get("title","");channel=a.get("metadata",{}).get("author_name","")
    hs=hypotheses(a);ctx=a.get("context",{});rows=[];extra=[]
    # Use broad catalogue only when current exact/paired search did not give
    # any useful vocal candidate. One request, no unbounded fuzzy expansion.
    if raw and not a.get("discography_candidates") and not a.get("vocal_ref_candidates") and getattr(net,"left",8)>0:
        try:
            data=net.get("apple_search",query("https://itunes.apple.com/search",term=cleaned(raw),country="BR",media="music",entity="song",limit=50))
            rows=rank_catalog(raw,data.get("results",[]),channel,ctx.get("credit_hypotheses",[]))
            extra.append("broad_catalogue")
        except Exception as e:a["unresolved_reasons"].append("broad_catalogue:"+type(e).__name__)
    best=best_hypothesis(rows)
    if best and not a.get("lyrics_candidates") and getattr(net,"left",8)>0:
        try:
            data=net.get("lrclib",query("https://lrclib.net/api/v2/search",track_name=best["title"],artist_name=best["artist"]))
            if isinstance(data,list):
                a["lyrics_candidates"].extend(c for z in data[:20] if (c:=row_candidate(z,[best["title"]],best["artist"])))
            extra.append("canonical_catalogue_lyrics")
        except Exception as e:a["unresolved_reasons"].append("canonical_catalogue:"+type(e).__name__)
    a["adaptive_agent"]=dict(hypotheses=rows,preferred_hypothesis=best,planned_queries=plan(raw,hs,rows),
        executed_extra_strategies=extra,identity_verified=False,
        next_action="compare_candidate_recordings" if best or a.get("discography_candidates") or a.get("vocal_ref_candidates") else "seek_additional_independent_credit")
    a["requests"]=net.calls;a["projection_authority"]=False;a["plan"]=None
    return a
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);a=p.parse_args()
    print(json.dumps(discover(a.video,Network(a.db,8),os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
