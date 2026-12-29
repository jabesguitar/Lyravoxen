#!/usr/bin/env python3
"""Static integration contract for T4 backing-vocal layer identity."""
from pathlib import Path
root = Path(__file__).resolve().parents[1]
parser = (root / "src/Lyravoxen.Desktop/Services/TurboLyricsAlignmentParser.cs").read_text(encoding="utf-8")
local = (root / "src/Lyravoxen.Desktop/Services/TurboLyricsLocalService.cs").read_text(encoding="utf-8")
builder = (root / "src/Lyravoxen.Desktop/Services/VocalReferenceSegmentBuilder.cs").read_text(encoding="utf-8")
studio = (root / "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs").read_text(encoding="utf-8")
help_text = (root / "src/Lyravoxen.Desktop/MainWindow.Help.cs").read_text(encoding="utf-8")
workflow = (root / ".github/workflows/windows-build.yml").read_text(encoding="utf-8")

def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)

require("string? expectedLayer = null" in parser and "words[index].Layer = layer;" in parser,
        "the CTC parser must apply the explicitly selected layer to each word cue")
require('string Layer = "lead"' in parser and "words[index].Layer)).ToArray()" in parser,
        "the preview occurrence model must retain layer identity")
require("string? expectedLayer = null" in local and "audioSha256Before, expectedLayer" in local,
        "the selected layer must flow through the local CTC service")
require("mixed_vocal_layers_require_separate_alignment" in builder and '"-layer-" + layer' in builder,
        "segment identity must isolate layers and refuse mixed-layer sessions")
require('Content = "Backing vocal", Tag = "backing"' in studio and "expectedLayer);" in studio and "cue.Layer" in studio,
        "the Studio UI must select and pass backing-vocal layer identity into anchors")
require("Camada vocal (principal/backing/ad-lib)" in help_text,
        "the new layer control must be documented")
require("python tests/backing_vocal_layer_contract_tests.py" in workflow,
        "the contract test must run in CI")
print("backing_vocal_layer_contract_tests: PASS")
