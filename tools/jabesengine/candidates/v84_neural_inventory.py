"""Record observed full hashes and strict load of official TorchAudio checkpoints.
Research/setup qualification only. No redistribution or automatic approval."""
import hashlib,json,pathlib,sys,torch,torchaudio
from torchaudio.models import hdemucs_high
root=pathlib.Path(sys.argv[1])
models={"demucs_plus":"hdemucs_high_trained.pt","demucs_musdb":"hdemucs_high_musdbhq_only.pt"}
assert torch.__version__.split("+")[0]=="2.6.0" and torchaudio.__version__.split("+")[0]=="2.6.0" and torch.version.cuda is None
torch.set_num_threads(2)
rows=[]
for name,file in models.items():
    path=root/file
    size=path.stat().st_size
    assert 1_000_000<size<500_000_000
    with path.open("rb") as f:digest=hashlib.file_digest(f,"sha256").hexdigest()
    state=torch.load(path,map_location="cpu",weights_only=True)
    model=hdemucs_high(sources=["drums","bass","other","vocals"]).eval()
    model.load_state_dict(state,strict=True)
    count=sum(p.numel() for p in model.parameters())
    row=dict(id=name,filename=file,source="https://download.pytorch.org/torchaudio/models/"+file,observedSha256=digest,sizeBytes=size,strictLoad=True,parameters=count,licenseStatus="checkpoint_terms_not_independently_confirmed",productionApproved=False)
    rows.append(row);print("V84_MODEL",json.dumps(row),flush=True)
    del state,model
out=dict(schema="fastsync-neural-inventory-v1",torch=torch.__version__,torchaudio=torchaudio.__version__,device="cpu",models=rows,includesWeights=False,productionApproved=False)
pathlib.Path("v84-neural-inventory.json").write_text(json.dumps(out,indent=2),encoding="utf-8")
