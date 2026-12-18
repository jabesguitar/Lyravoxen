"""FastSync VozGuia: local, offline review without authority to project."""
import json
import math
import re
import subprocess
import time
import unicodedata
from collections import defaultdict
from statistics import median

import numpy as np
from v72_fastsync import FastSync


def tokens(s):
    return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())


def decode(file, ffmpeg):
    start=time.perf_counter()
    raw=subprocess.check_output([ffmpeg,"-nostdin","-v","error","-protocol_whitelist","file",
        "-i",str(file),"-t","300","-map","0:a:0","-vn","-ac","1","-ar","22050",
        "-f","f32le","-"],timeout=90)
    pcm=np.frombuffer(raw,dtype="<f4").copy()
    elapsed=time.perf_counter()-start
    return pcm,dict(seconds=elapsed,mediaSeconds=len(pcm)/22050,speed=len(pcm)/22050/elapsed)


def choose(video, catalogue, ffmpeg):
    start=time.perf_counter()
    target,stats=decode(video,ffmpeg)
    refs={name:decode(file,ffmpeg)[0] for name,file in catalogue.items()}
    engine=FastSync(refs)
    picked=engine.select(target)
    elapsed=time.perf_counter()-start
    if not picked.get("candidate") or picked.get("route")!="shared_full_track":
        raise ValueError("no unique shared backing")
    hits=picked["anchors"]
    return dict(video=stats,catalogue=len(refs),winner=picked["winner"],
                anchors=hits,searchAndRead=elapsed,probeCounts=picked["probeCounts"],
                combinedX=stats["mediaSeconds"]/elapsed,automaticProjection=False)


def local_hit(line, words):
    # Smith-Waterman on independent ASR tokens. Never fill in a missing word.
    n,m=len(line),len(words)
    if n<3 or m<3:
        return None
    dp=[[0]*(m+1) for _ in range(n+1)]
    for i in range(1,n+1):
        for j in range(1,m+1):
            dp[i][j]=max(0,dp[i-1][j-1]+(3 if line[i-1]==words[j-1][0] else -2),
                         dp[i-1][j]-2,dp[i][j-1]-2)
    best=max(map(max,dp))
    ends=[(i,j) for i in range(1,n+1) for j in range(1,m+1) if dp[i][j]==best]
    if best<9 or len(ends)!=1:
        return None
    i,j=ends[0]
    pairs=[]
    while i*j and dp[i][j]:
        same=line[i-1]==words[j-1][0]
        if dp[i][j]==dp[i-1][j-1]+(3 if same else -2):
            if same:
                pairs.append((i-1,j-1))
            i-=1
            j-=1
        elif dp[i][j]==dp[i-1][j]-2:
            i-=1
        else:
            j-=1
    if len(pairs)<max(3,math.ceil(.7*n)) or len({line[k] for k,_ in pairs if len(line[k])>=3})<2:
        return None
    a,b=pairs[-1][1],pairs[0][1]
    if not 0<words[b][2]-words[a][1]<=18 or b-a+1>n+2:
        return None
    return dict(start=words[a][1],end=words[b][2],matched=len(pairs),total=n,
                first=pairs[-1][0]==0,last=pairs[0][0]==n-1,
                exact=len(pairs)==n==b-a+1)


def score(lines,rows):
    words=[(t,a,b) for word,a,b in rows for t in tokens(word)]
    return [dict(line=i,**h) for i,line in enumerate(lines,1) if (h:=local_hit(line,words))]


def consensus(views):
    votes=defaultdict(list)
    for view in views:
        counts=defaultdict(int)
        for h in view:
            counts[h["line"]]+=1
        for h in view:
            # One view contributes at most one unambiguous, finite vote per line.
            if counts[h["line"]]!=1:continue
            if not math.isfinite(h["start"]) or not math.isfinite(h["end"]) or not 0<=h["start"]<h["end"]:continue
            votes[h["line"]].append(h)
    result=[]
    for line,hits in sorted(votes.items()):
        # Do not let a truncated view overrule two agreeing complete views.
        exact=[h for h in hits if h["exact"]]
        if len(exact)>=2:
            hits=exact
        if len(hits)<2:
            continue
        starts=[h["start"] for h in hits]
        ends=[h["end"] for h in hits]
        if max(starts)-min(starts)>.35 or max(ends)-min(ends)>.35:
            continue
        result.append(dict(line=line,votes=len(hits),start=median(starts),end=median(ends),
            exactVotes=sum(h["exact"] for h in hits),fullEdges=all(h["first"] and h["last"] for h in hits)))
    return result


def previews(lines,hits):
    result=[]
    for line in lines:
        if line["exactVotes"]<2 or not line["fullEdges"]:
            continue
        start=line["start"]
        support=[h for h in hits if h["referenceStart"]<=start<=h["referenceEnd"]]
        if not support:
            continue
        delta=median(h["playbackStart"]-h["referenceStart"] for h in support)
        when=start+delta
        if when<0 or (result and when<=result[-1]["start"]):
            continue
        result.append(dict(line=line["line"],start=when,preview=max(0,when-1),automaticProjection=False))
    return result
