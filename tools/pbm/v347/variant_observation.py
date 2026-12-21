"""V347: discriminate lyric variants by *observed ordered words*, never by
catalogue votes or duration alone. Review-only. No acquisition of platform media.
Caller must provide independently obtained, recording-bound observations.
"""
import re,unicodedata
def tokens(s):
    return re.findall(r"[^\W_]+",unicodedata.normalize("NFC",s).casefold(),re.UNICODE)
def windows(seq,n):
    return {tuple(seq[i:i+n]) for i in range(max(0,len(seq)-n+1))}
def classify(variants,observation):
    if not 2<=len(variants)<=12 or len(observation)>20000:return dict(state="unavailable",winner=None)
    seqs=[tokens(s) for s in variants]
    obs=tokens(observation)
    if len(obs)<24 or any(not 12<=len(s)<=12000 for s in seqs):return dict(state="insufficient_observation",winner=None)
    # Exact contiguous matches survive line wrapping, but preserve accents and word order.
    index=[windows(s,12) for s in seqs]
    hits=[0]*len(seqs);exclusive=[[] for _ in seqs]
    for i in range(len(obs)-11):
        w=tuple(obs[i:i+12]);owners=[j for j,z in enumerate(index) if w in z]
        for j in owners:hits[j]+=1
        if len(owners)==1:exclusive[owners[0]].append(i)
    total=len(obs)-11
    # Two independent nonoverlapping distinctive windows and 80% coverage.
    # No claim for sparse, shared, mixed, or contradictory observations.
    eligible=[j for j,x in enumerate(exclusive) if len(x)>=2 and x[-1]-x[0]>=12 and hits[j]/total>=.8]
    if len(eligible)!=1:return dict(state="ambiguous",winner=None,coverage=[round(x/total,3) for x in hits])
    j=eligible[0]
    rivals=[k for k in range(len(seqs)) if k!=j]
    if any(exclusive[k] for k in rivals) or any(hits[k]/total>.65 for k in rivals):
        return dict(state="ambiguous",winner=None,coverage=[round(x/total,3) for x in hits])
    return dict(state="candidate_review",winner=j,coverage=[round(x/total,3) for x in hits],projection_authority=False)
