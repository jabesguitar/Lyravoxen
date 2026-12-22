import ctypes as c
import espeakng_loader as es
import wave,os
from pathlib import Path
lib=c.CDLL(str(es.get_library_path()))
path=Path(es.get_data_path())
if path.name=='espeak-ng-data':path=path.parent
sr=lib.espeak_Initialize(2,0,os.fsencode(path),0)
assert sr>0
chunks=[]
@c.CFUNCTYPE(c.c_int,c.c_void_p,c.c_int,c.c_void_p)
def store(ptr,n,events):
    if ptr and n>0:chunks.append(c.string_at(ptr,n*2))
    return 0
lib.espeak_SetSynthCallback(store)
assert lib.espeak_SetVoiceByName(b'pt-br')==0
lib.espeak_SetParameter(1,135,0)
data="Bom dia meus amigos. Hoje começa a viagem. Outra estrada nos espera. Vamos abrir a janela da casa e olhar a cidade.".encode()
assert lib.espeak_Synth(data,c.c_size_t(len(data)+1),0,1,0,1,None,None)==0
lib.espeak_Synchronize()
with wave.open('pt.wav','wb') as w:
    w.setparams((1,2,sr,0,'NONE','none'));w.writeframes(b''.join(chunks))
assert sum(map(len,chunks))>sr*10
