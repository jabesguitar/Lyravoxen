"""Optional second family. No prompt. Frame positions never directly exported as lyric cues."""
from v278 import SR,np,Path,json
def posterior(x,root,filename='model_q4.onnx'):
    import onnxruntime as ort
    o=ort.SessionOptions();o.intra_op_num_threads=4
    session=ort.InferenceSession(str(root/filename),sess_options=o,providers=['CPUExecutionProvider'])
    frames=[]
    for i in range(0,len(x),15*SR):
        a=max(0,i-SR);b=min(len(x),i+16*SR)
        z=x[a:b]
        if len(z)<400:continue
        feed={'input_values':((z-z.mean())/max(z.std(),1.e-6))[None]}
        if len(session.get_inputs())>1:feed['attention_mask']=np.ones((1,len(z)),np.int64)
        y=session.run(None,feed)[0][0]
        frames.append(y[(i-a)//320:(i-a)//320+750])
    return np.concatenate(frames)
def greedy(y,root):
    import itertools
    voc={v:k for k,v in json.loads((root/'vocab.json').read_text()).items()}
    s=[]
    for k,g in itertools.groupby(enumerate(y.argmax(1)),key=lambda t:t[1]):
        a=list(g)
        if k>=4:s.append((voc[k],a[0][0]*.02))
    return s

def refine(chars,line,start,end):
    """Local token alignment with insertions/deletions. Require real boundary matches."""
    from v278 import clean
    text=clean(line)
    observed=[(clean(k),t) for k,t in chars if k!='|' and start-1.4<=t<=end+1.15 and clean(k)]
    n,m=len(text),len(observed)
    if n<5 or m<4:return start,end
    prior=[(0.,()) for _ in range(m+1)]
    for i,c in enumerate(text):
        curr=[(-1.35*(i+1),())]
        for j,(letter,t) in enumerate(observed,1):
            delta=abs(t-(start+(end-start)*i/n))
            s,path=prior[j-1]
            choose=(s+(2.3 if c==letter else -1.)-.48*delta,path+((i,t),) if c==letter else path)
            curr.append(max(choose,(prior[j][0]-1.35,prior[j][1]),(curr[-1][0]-.95,curr[-1][1])))
        prior=curr
    _,pairs=max(prior)
    if len(pairs)<.45*n:return start,end
    i,t=pairs[0];k,u=pairs[-1]
    a=t-.06 if i==0 and abs(t-start)<1.35 else start
    b=u+.12 if k==n-1 and abs(u-end)<.95 else end
    return (a,b) if 0<=a<b else (start,end)
