"""Synthetic generated musical PCM plus deterministic feature controls, no field claim."""
import unittest, hashlib,json, numpy as np
from v232_structural_causal_bridge import *
from v216_causal_audio_cache import cache,extract,SCHEMA,SR
B=Binding("original-lab","playback","vocal-or-score-render","session","rev")
# Non-repeating progression with separate line occurrences. No lyric timing input.
notes=[(0,4,7),(2,5,9),(4,7,11),(5,9,0),(7,11,2),(9,0,4),(11,2,5),(1,4,8),
       (3,7,10),(6,9,1),(8,0,3),(10,2,5),(0,3,7),(2,6,9),(5,8,0),(7,10,2)]
C=np.array([[int(p in n) for p in range(12)] for n in notes],float)
D=[4,5,4,6,4,5,4,6,5,4,5,4,6,5,4,6]
O=[("verse-1",0),("chorus-1",4),("verse-2",8),("chorus-2",12)]
G=grid_digest(C,O)
def fake(recording,frames,label):
    n=np.linalg.norm(frames,axis=1,keepdims=True)
    f=np.divide(frames,n,out=np.zeros_like(frames),where=n>0)
    source=sha(label.encode())
    blob=canonical(dict(schema=SCHEMA,recording=recording,source_sha256=source,hop=HOP,origin="frame_start",annotation_sha256=None,frames=f.tolist()))
    return Cache(blob,sha(blob),source)
def pair():
    ref=np.concatenate([np.zeros((4,12)),np.repeat(C,D,axis=0),np.zeros((4,12))])
    tgt=np.concatenate([np.zeros((8,12)),np.repeat(np.roll(C,3,axis=1),D,axis=0),np.zeros((8,12))])
    return fake(B.reference,ref,"ref"),fake(B.recording,tgt,"target"),tgt
def tone_pcm(shift,intro):
    parts=[np.zeros(round(intro*HOP*SR))]
    cursor=intro
    for chord,d in zip(notes,D):
        n=round((cursor+d)*HOP*SR)-round(cursor*HOP*SR);cursor+=d
        t=np.arange(n)/SR
        x=sum(np.sin(2*np.pi*440*2**((60+p+shift-69)/12)*t) for p in chord)/4
        parts.append(x)
    parts.append(np.zeros(round(8*HOP*SR)))
    return np.concatenate(parts)
class Tests(unittest.TestCase):
    def prep(self):
        a,b,t=pair();return prepare(B,C,O,G,a,b),a,b,t
    def test_join_no_prior(self):
        p,_,_,_=self.prep()
        self.assertEqual(p.lines,tuple((name,(8+sum(D[:i]))*HOP) for name,i in O))
        self.assertEqual(p.anchors[0],(1.,2.))
        self.assertGreaterEqual(len(p.anchors),12)
    def test_combined_replay(self):
        p,_,b,t=self.prep(); live=LiveReview(p,p.receipt)
        n=np.linalg.norm(t,axis=1,keepdims=True);t=np.divide(t,n,out=np.zeros_like(t),where=n>0)
        out=[live.step(B,b.source,i,i*HOP+.5,"playing",v.tolist()) for i,v in enumerate(t)]
        accepted=[z for z in out if z["offset"] is not None]
        print("V232_REPLAY",json.dumps(dict(frames=len(out),accepted=len(accepted),
            offsets=[round(z["offset"],3) for z in accepted],localDrafts=sum(len(z["lines"]) for z in accepted))))
        self.assertGreaterEqual(len(accepted),5)
        self.assertTrue(all(abs(z["offset"]-.5)<=.25 for z in accepted))
        self.assertTrue(all(not z["projectionAuthority"] for z in out))
        self.assertTrue(any(z["lines"] for z in accepted))
    def test_grid_tamper(self):
        a,b,_=pair()
        with self.assertRaises(ValueError):prepare(B,C,O,"0"*64,a,b)
    def test_cache_tamper(self):
        a,b,_=pair()
        with self.assertRaises(ValueError):prepare(B,C,O,G,Cache(a.blob+b" ",a.digest,a.source),b)
    def test_wrong_recording(self):
        a,b,_=pair()
        with self.assertRaises(ValueError):prepare(B,C,O,G,b,a)
    def test_receipt(self):
        p,_,_,_=self.prep()
        with self.assertRaises(ValueError):LiveReview(p,"0"*64)
    def test_wrong_source(self):
        p,_,b,t=self.prep();z=LiveReview(p,p.receipt)
        self.assertEqual(z.step(B,"0"*64,0,0,"playing",t[0].tolist())["reason"],"identity")
        self.assertEqual(z.step(B,b.source,0,p.target_duration,"playing",t[0].tolist())["reason"],"clock_bounds")
    def test_duplicate_no_bridge(self):
        a,b,t=pair()
        p=prepare(B,C,O,G,a,fake(B.recording,np.concatenate([t,t]),"duplicated"))
        self.assertFalse(p.anchors)
        self.assertEqual(LiveReview(p,p.receipt).step(B,p.target_sha,0,0,"playing",t[0].tolist())["reason"],"no_common_anchors")
    def test_generated_pcm_pilot(self):
        x,y=tone_pcm(0,4),tone_pcm(3,8)
        def wrap(pcm,id):
            source=sha(pcm.tobytes());blob=cache(pcm,id,source);return Cache(blob,sha(blob),source)
        a,b=wrap(x,B.reference),wrap(y,B.recording)
        p=prepare(B,C,O,G,a,b)
        truth=[(8+sum(D[:i]))*HOP for _,i in O]
        correct=sum(t is not None and abs(t-g)<=.25 for (_,t),g in zip(p.lines,truth))
        errors=sum(t is not None and abs(t-g)>.25 for (_,t),g in zip(p.lines,truth))
        live=LiveReview(p,p.receipt)
        result=[live.step(B,b.source,i,i*HOP,"playing",v) for i,v in enumerate(extract(y))]
        accepted=[z for z in result if z["offset"] is not None]
        print("V232_PCM",json.dumps(dict(lines=len(O),correct=correct,errors=errors,abstain=len(O)-correct-errors,
            anchors=len(p.anchors),frames=len(result),accepted=len(accepted),offsets=[round(z["offset"],3) for z in accepted])))
        self.assertEqual(errors,0)
        self.assertTrue(all(not z["projectionAuthority"] for z in result))
if __name__=="__main__":unittest.main(verbosity=2)
