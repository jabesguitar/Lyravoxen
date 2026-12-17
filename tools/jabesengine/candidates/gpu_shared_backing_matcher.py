"""GPU implementation of the previously qualified shared-backing correlation gate.
Same recording only. No network, audio extraction from services or projection authority.
"""
import numpy as np
import torch

class GpuSharedBackingMatcher:
    rate=4410
    def __init__(self,target,device):
        self.device=torch.device(device)
        t=np.asarray(target,dtype=np.float64)
        self.n=3*self.rate
        if t.ndim!=1 or not self.n<=len(t)<=600*self.rate or not np.isfinite(t).all():
            raise ValueError("invalid target")
        self.length=len(t)
        self.size=1<<(len(t)+self.n-2).bit_length()
        self.t=torch.as_tensor(t,device=self.device,dtype=torch.float64)
        self.spectrum=torch.fft.rfft(self.t,n=self.size)
        p=torch.cat((torch.zeros(1,dtype=torch.float64,device=self.device),torch.cumsum(self.t.square(),dim=0)))
        self.norm=torch.sqrt(torch.clamp(p[self.n:]-p[:-self.n],min=0))
    def match(self,reference,start_seconds):
        a=round(start_seconds*self.rate);n=self.n
        q=np.asarray(reference[a:a+n],dtype=np.float64)
        held=np.asarray(reference[a+n:a+2*n],dtype=np.float64)
        if len(q)!=n or len(held)!=n or not np.isfinite(q).all() or not np.isfinite(held).all():return None
        q=torch.as_tensor(q,device=self.device);held=torch.as_tensor(held,device=self.device)
        qnorm=torch.linalg.vector_norm(q)
        if qnorm.item()<1e-8:return None
        raw=torch.fft.irfft(self.spectrum*torch.fft.rfft(q.flip(0),n=self.size),n=self.size)[n-1:self.length]
        den=self.norm*qnorm
        scores=torch.where(den>1e-8,raw/den,torch.zeros_like(raw))
        index=int(torch.argmax(scores).item());best=float(scores[index].item())
        if index+2*n>self.length:return None
        exclusion=self.rate//2
        rivals=[-1.]
        if index-exclusion>0:rivals.append(float(scores[:index-exclusion].max().item()))
        if index+exclusion<len(scores):rivals.append(float(scores[index+exclusion:].max().item()))
        rival=max(rivals)
        segment=self.t[index+n:index+2*n]
        norm=torch.linalg.vector_norm(held)*torch.linalg.vector_norm(segment)
        verify=float((torch.dot(held,segment)/norm).item()) if norm.item()>1e-8 else 0.
        if best<.32 or best-rival<.08 or verify<.32:return None
        return dict(referenceStart=a/self.rate,referenceEnd=(a+2*n)/self.rate,
            playbackStart=index/self.rate,playbackEnd=(index+2*n)/self.rate,
            discovery=best,margin=best-rival,heldout=verify)
