"""V241: corroborate recording metadata with public discography; advisory only."""
import argparse,json,re
from v238_gospel_discovery import Network,query,clean,norm,video_id
from v239_hymnal_discovery import extend
def recordings(title,credit,rows):
    if not title or not credit or not isinstance(rows,dict) or not isinstance(rows.get("results"),list):return []
    found={}
    for r in rows["results"][:50]:
        if not isinstance(r,dict) or r.get("kind")!="song" or clean(r.get("trackName"))!=title or clean(r.get("artistName"))!=credit:continue
        tid=r.get("trackId");aid=r.get("collectionId");ms=r.get("trackTimeMillis")
        if type(tid) is not int or tid<=0 or type(aid) is not int or aid<=0 or type(ms) is not int or not 0<ms<=3600000:continue
        found[tid]=dict(track_id=tid,collection_id=aid,title=str(r["trackName"])[:256],artist=str(r["artistName"])[:256],
            album=str(r.get("collectionName",""))[:256],duration_ms=ms,
            playback=bool(re.search(r"\b(?:playback|instrumental|karaoke|sem voz)\b",norm(r["trackName"]))),
            source="apple_search",url=f"https://music.apple.com/br/album/{aid}?i={tid}",
            recording_verified=False,content_authorized=False)
    return list(found.values())
def pairs(rows):
    out=[]
    for a in rows:
        for z in rows:
            if a["playback"] and not z["playback"] and a["collection_id"]==z["collection_id"] and a["track_id"]!=z["track_id"]:
                out.append(dict(playback_track=a["track_id"],vocal_candidate=z["track_id"],collection_id=a["collection_id"],
                    duration_difference_ms=abs(a["duration_ms"]-z["duration_ms"]),recording_verified=False,
                    projection_authority=False))
    return out
def enrich(value,net):
    a=extend(value,net);a["schema"]="lyravoxen-discovery-v241"
    a["discography_candidates"]=[];a["discography_pairs"]=[];a["hymnal_context"]=None
    q=a.get("query_identity") or {};title=q.get("title");credit=q.get("artist") or q.get("channel")
    if title and credit:
        try:
            rows=net.get("apple_search",query("https://itunes.apple.com/search",term=title+" "+credit,country="BR",media="music",entity="song",limit=50))
            tracks=recordings(title,credit,rows);a["discography_candidates"]=tracks;a["discography_pairs"]=pairs(tracks)
            # Album name is context only: not sufficient to assign hymnal number.
            if any("harpa" in norm(t["album"]).split() for t in tracks):
                a["hymnal_context"]="harpa_album_candidate"
        except Exception as e:a["unresolved_reasons"].append("apple_search:"+type(e).__name__)
    a["requests"]=net.calls
    return a
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);a=p.parse_args()
    print(json.dumps(enrich(a.video,Network(a.db,8)),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
