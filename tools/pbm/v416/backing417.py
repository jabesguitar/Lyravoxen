"""Stereo residual retrieval. Only transfer a draft between independently
verified windows. No channel label, filename or time map passed by operator."""
from unknown import catalog, get, sha, identify, features, sf, resample_poly, np, Path, json
def stereo(p):
    x,sr=sf.read(p,always_2d=True,dtype='float32')
    if x.shape[1]!=2 or not 80<len(x)/sr<490:return
    m,s=resample_poly(x.T,16000,sr,axis=1)
    if np.std(m-s)<.005:return
    return (m+s)*.5,(m-s)*.5

def search(x,bank):
    # Search sub-frame shifts against each reference's off-centre energy.
    hits=[identify(x[i:],bank) for i in range(0,640,160)]
    good=[(v['minimum'],v['id'],v['offset']+i*.01) for i,v in enumerate(hits) if v]
    if not good or len({v[1] for v in good})!=1 or np.ptp([v[2] for v in good])>.045:return
    return max(good)

def run():
    bank={}; paths={}
    for k,stem in catalog().items():
        p=get('subsets/es/mp3/'+stem+'.mp3')
        pair=stereo(p)
        if pair is None:continue
        paths[k]=p
        bank[k]=features(pair[1])
    assert len(bank)>=3
    trials=[]
    for i,(k,p) in enumerate(paths.items()):
        mid,side=stereo(p)
        delay=12631+i*237
        sample=np.pad(.7*side+.055*mid,(delay,0))
        # Test target missing from catalogue before adding its reference.
        assert search(sample,{j:f for j,f in bank.items() if j!=k}) is None
        hit=search(sample,bank)
        half=len(sample)//2
        assert search(np.concatenate((sample[:half],sample[half+16000:])),bank) is None
        item=dict(id=k,file=sha(p),target=__import__('hashlib').sha256(sample.tobytes()).hexdigest(),
                  missingRejected=True,editRejected=True,hit=hit,projection_authority=False)
        if hit:
            assert hit[1]==k and abs(hit[2]-delay/16000)<.045
            item['error']=abs(hit[2]-delay/16000)
        print('SIDE417',k,hit,item.get('error'),flush=True)
        trials.append(item)
    Path('side417.json').write_text(json.dumps(trials))
if __name__=='__main__':run()
