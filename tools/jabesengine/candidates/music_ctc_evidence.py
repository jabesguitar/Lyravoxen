"""Music CTC diagnostic. No forced lyric insertion, no automatic projection.
Inference on bounded overlapping windows, preserving frame positions.
"""
import re,unicodedata,math
import numpy as np
def norm_word(s):
    return "".join(c for c in unicodedata.normalize("NFKD",s.casefold()) if c.isascii() and c.isalnum())
def words_from_frames(ids,confidence,vocab,blank=0,rate=50):
    if len(ids)!=len(confidence) or not np.isfinite(confidence).all():raise ValueError("frames")
    words=[];chars=[];scores=[];start=None;end=None;last=None
    def flush():
        nonlocal chars,scores,start,end
        word=norm_word("".join(chars))
        if word and scores:words.append(dict(word=word,start=start/rate,end=end/rate,confidence=float(np.mean(scores))))
        chars=[];scores=[];start=None;end=None
    for i,(token,prob) in enumerate(zip(ids,confidence)):
        token=int(token)
        if token==blank:
            last=token;continue
        if token==last:continue
        last=token
        ch=vocab.get(token,"")
        if ch=="|" or ch.isspace():flush();continue
        if not ch or ch.startswith("<"):flush();continue
        if start is None:start=i
        end=i+1;chars.append(ch);scores.append(float(prob))
    flush()
    return words
def exact_occurrences(words,lines):
    hits=[]
    for line in lines:
        n=len(line);found=[]
        for j in range(len(words)-n+1):
            z=words[j:j+n]
            if [v["word"] for v in z]==list(line) and min(v["confidence"] for v in z)>=.55 and z[-1]["end"]-z[0]["start"]<=18:
                found.append(dict(start=z[0]["start"],end=z[-1]["end"]))
        hits.append(found)
    prefix=[];last=-1
    for options in hits:
        valid=[x for x in options if x["start"]>=last]
        if len(valid)!=1:break
        prefix.append(valid[0]);last=valid[0]["end"]
    return dict(linesWithExactMatch=sum(bool(x) for x in hits),uniqueOrderedPrefix=len(prefix),matchCounts=[len(x) for x in hits],prefix=prefix,words=len(words))
def self_test():
    vocab={1:"a",2:"b",3:"|"}
    ids=np.array([1,1,0,1,3,2,2,0,3,1,0,1,3,2])
    w=words_from_frames(ids,np.ones(len(ids)),vocab)
    assert [x["word"] for x in w]==["aa","b","aa","b"]
    assert exact_occurrences(w,[["aa","b"]])["uniqueOrderedPrefix"]==0
    assert exact_occurrences(w,[["aa","b","aa","b"]])["uniqueOrderedPrefix"]==1
    assert exact_occurrences(w,[["b","b"]])["linesWithExactMatch"]==0
    assert words_from_frames(np.zeros(9),np.ones(9),vocab)==[]
    print("V49_CTC_UNIT 5/5")
if __name__=="__main__":self_test()
