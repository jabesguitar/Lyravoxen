"""V347B: ordered local edit distance, sensitive to repeated verse occurrences.
Review-only; requires externally observed text. Never uses catalogue popularity.
"""
from variant_observation import tokens
def local_edit(obs,ref):
    # Unit edit distance between obs and any contiguous interval of ref.
    # Free prefix/suffix of ref, but skipped/repeated occurrences inside cost edits.
    prev=[0]*(len(ref)+1)
    for i,x in enumerate(obs,1):
        row=[i]+[0]*len(ref)
        for j,y in enumerate(ref,1):
            row[j]=min(prev[j]+1,row[j-1]+1,prev[j-1]+(x!=y))
        prev=row
    return min(prev)
def classify(variants,observation):
    obs=tokens(observation)
    if not 48<=len(obs)<=1200 or not 2<=len(variants)<=12:return dict(winner=None,state="insufficient_observation")
    refs=[tokens(s) for s in variants]
    if any(not 12<=len(s)<=12000 for s in refs):return dict(winner=None,state="unavailable")
    scores=[1-local_edit(obs,s)/len(obs) for s in refs]
    order=sorted(range(len(scores)),key=lambda j:-scores[j]);j,k=order[:2]
    # Require substantial ordered disagreement, not punctuation or a single word.
    if scores[j]<.95 or scores[j]-scores[k]<.08:return dict(winner=None,state="ambiguous",scores=scores)
    return dict(winner=j,state="candidate_review",scores=scores,projection_authority=False)
