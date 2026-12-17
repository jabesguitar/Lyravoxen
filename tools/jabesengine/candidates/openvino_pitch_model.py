"""Optional OpenVINO Basic Pitch backend, isolated from production.
Uses pinned model and original Basic Pitch note decoding; no network or projection.
"""
import numpy as np
import openvino as ov
from basic_pitch.inference import Model
from infer_notes import verify_model_sha256

class OpenVinoPitchModel(Model):
    def __init__(self, model_path):
        self.model_sha256=verify_model_sha256(str(model_path))
        self.core=ov.Core()
        self.compiled=self.core.compile_model(self.core.read_model(str(model_path)),"CPU",
              {"INFERENCE_NUM_THREADS":2,"INFERENCE_PRECISION_HINT":"f32"})
        outputs={"note":"StatefulPartitionedCall:1","onset":"StatefulPartitionedCall:2","contour":"StatefulPartitionedCall:0"}
        self.ports={key:next(p for p in self.compiled.outputs if name in p.get_names()) for key,name in outputs.items()}
    def predict(self,x):
        if x.dtype!=np.float32 or not np.isfinite(x).all():
            raise ValueError("invalid audio window")
        result=self.compiled([x])
        out={key:np.array(result[port],copy=True) for key,port in self.ports.items()}
        if not all(np.isfinite(v).all() for v in out.values()):
            raise ValueError("nonfinite model output")
        return out
