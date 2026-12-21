"""Optional neural candidate ranking, never authority. Only local explicit model paths."""
import hashlib, pathlib, numpy as np
from memory_engine import digest, require
def fingerprint(path):
    h=hashlib.sha256()
    for p in sorted(path.rglob("*")):
        if p.is_file():
            h.update(str(p.relative_to(path)).encode()+b"\0")
            with p.open("rb") as f:
                for block in iter(lambda:f.read(1048576),b""):h.update(block)
    return h.hexdigest()
class Encoder:
    def __init__(self,path):
        from sentence_transformers import SentenceTransformer
        p=pathlib.Path(path).resolve(strict=True);self.revision=fingerprint(p)
        self.model=SentenceTransformer(str(p),device="cpu",local_files_only=True,trust_remote_code=False)
    def rank(self,brain,anchor,task):
        m=brain.load(anchor);rows=m["knowledge"]["facts"]+m["knowledge"].get("documents",[])
        chunks=[]
        for row in rows:
            # bounded word chunks; no unbounded manifest encoded
            text=row.get("title","")+" "+row.get("text",row.get("note","")+" "+row.get("aliases",""))
            words=text.split()
            for pos in range(0,max(1,len(words)),160):
                chunks.append((row["id"]," ".join(words[pos:pos+200])))
        keys=[digest([self.revision,"e5-chunk-v1",k,t]) for k,t in chunks]
        cache={k:np.frombuffer(r[0],dtype="<f4") for k in keys if (r:=brain.db.execute("select vector from embedding where key=?",(k,)).fetchone())}
        todo=[i for i,k in enumerate(keys) if k not in cache]
        for start in range(0,len(todo),32):
            ii=todo[start:start+32];vs=self.model.encode(["passage: "+chunks[i][1] for i in ii],normalize_embeddings=True)
            with brain.db:
                for i,v in zip(ii,vs):
                    a=np.asarray(v,dtype="<f4");require(a.ndim==1 and np.isfinite(a).all(),"invalid embedding")
                    cache[keys[i]]=a;brain.db.execute("insert or ignore into embedding values(?,?)",(keys[i],a.tobytes()))
        if not keys:return []
        q=np.asarray(self.model.encode(["query: "+task],normalize_embeddings=True)[0],dtype="<f4")
        x=np.stack([cache[k] for k in keys]);require(x.shape[1]==len(q) and np.isfinite(x).all() and np.isfinite(q).all(),"invalid cache")
        scores=x@q
        return list(dict.fromkeys(chunks[i][0] for i in np.argsort(-scores,kind="stable")))[:40]
