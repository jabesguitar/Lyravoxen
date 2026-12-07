#!/usr/bin/env python3
"""Validate source and published Windows assets used by the Lyravoxen desktop build."""
from pathlib import Path
import json
import argparse
import sys

ROOT = Path(__file__).resolve().parents[1]

SOURCE_FILES = (
    "src/Lyravoxen.Desktop/Assets/Lyravoxen.ico",
    "src/Lyravoxen.Desktop/Assets/Lyravoxen_Icone_App_1024.png",
    "assets/visual-ai/manifest.json",
    "assets/visual-ai/workflows/image-basic.json",
    "assets/visual-ai/workflows/image-edit.json",
    "assets/visual-ai/workflows/video-basic.json",
    "assets/visual-ai/workflows/video-from-image.json",
    "tools/whisperx-aligner/align.py",
    "tools/whisperx-aligner/prepare_whisperx_pt.ps1",
    "tools/whisperx-aligner/verify_model.py",
    "tools/New-AppIcon.ps1",
    "tools/New-Splash.ps1",
)

def require_file(path: Path, label: str) -> bytes:
    if not path.is_file():
        raise AssertionError(f"{label} ausente: {path}")
    data = path.read_bytes()
    if not data:
        raise AssertionError(f"{label} vazio: {path}")
    return data

def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--published", type=Path, help="Diretório produzido por dotnet publish.")
    args = parser.parse_args()

    for relative in SOURCE_FILES:
        require_file(ROOT / relative, "asset de origem")

    icon = (ROOT / "src/Lyravoxen.Desktop/Assets/Lyravoxen.ico").read_bytes()
    if icon[:4] != b"\x00\x00\x01\x00":
        raise AssertionError("Lyravoxen.ico não possui cabeçalho ICO válido.")

    png = (ROOT / "src/Lyravoxen.Desktop/Assets/Lyravoxen_Icone_App_1024.png").read_bytes()
    if png[:8] != b"\x89PNG\r\n\x1a\n":
        raise AssertionError("Lyravoxen_Icone_App_1024.png não possui cabeçalho PNG válido.")

    project = (ROOT / "src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj").read_text(encoding="utf-8")
    for token in (
        "Assets\\Lyravoxen.ico",
        "Assets\\LyravoxenSplash_Compact.png",
        "Assets\\Lyravoxen_Icone_App_1024.png",
        "tools/whisperx-aligner/align.py",
        "tools/whisperx-aligner/prepare_whisperx_pt.ps1",
        "tools/whisperx-aligner/verify_model.py",
    ):
        if token not in project:
            raise AssertionError(f"csproj não declara o asset/worker obrigatório: {token}")

    splash_script = (ROOT / "tools/New-Splash.ps1").read_text(encoding="utf-8")
    if "LyravoxenSplash_Compact.png" not in splash_script:
        raise AssertionError("script de splash não gera o arquivo declarado no csproj.")

    desktop_project = (ROOT / "src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj").read_text(encoding="utf-8")
    for package in ("Whisper.net", "Whisper.net.Runtime", "Whisper.net.Runtime.NoAvx"):
        expected = '<PackageReference Include="' + package + '" Version="1.8.1" />'
        if expected not in desktop_project:
            raise AssertionError(f"runtime Whisper desalinhado ou ausente: {package} 1.8.1")

    whisper_diagnostics = (ROOT / "src/Lyravoxen.Desktop/Services/WhisperDiagnostics.cs").read_text(encoding="utf-8")
    for token in ("RuntimeOptions.LoadedLibrary", "Avx.IsSupported", "Avx2.IsSupported", "Fma.IsSupported", "IsF16CSupported()", "X86Base.CpuId(1, 0).Ecx", "1 << 29", "DescribeRuntime"):
        if token not in whisper_diagnostics:
            raise AssertionError(f"diagnóstico Whisper não informa runtime/ISA exigidos: {token}")
    live_whisper = (ROOT / "src/Lyravoxen.Desktop/Services/LiveAudioTranscriptionService.cs").read_text(encoding="utf-8")
    if "WhisperDiagnostics.DescribeRuntime()" not in live_whisper:
        raise AssertionError("inicialização real do Whisper não registra o runtime selecionado.")

    visual_manifest = json.loads((ROOT / "assets/visual-ai/manifest.json").read_text(encoding="utf-8"))
    if visual_manifest.get("schema") != "lyravoxen.visual-ai-assets":
        raise AssertionError("manifesto visual IA inválido.")
    for relative in SOURCE_FILES:
        if relative.startswith("assets/visual-ai/") and relative.endswith(".json"):
            json.loads((ROOT / relative).read_text(encoding="utf-8"))

    worker = (ROOT / "tools/whisperx-aligner/align.py").read_text(encoding="utf-8")
    for token in ('os.environ["HF_HUB_OFFLINE"] = "1"', 'os.environ["TRANSFORMERS_OFFLINE"] = "1"', 'request.get("protocolVersion")'):
        if token not in worker:
            raise AssertionError(f"worker WhisperX não contém proteção/contrato obrigatório: {token}")

    if args.published:
        output = args.published.resolve()
        published_files = (
            "Assets/Lyravoxen_Icone_App_1024.png",
            "ai/visual-ai/manifest.json",
            "ai/visual-ai/workflows/image-basic.json",
            "ai/visual-ai/workflows/image-edit.json",
            "ai/visual-ai/workflows/video-basic.json",
            "ai/visual-ai/workflows/video-from-image.json",
            "ai/whisperx-aligner/align.py",
            "ai/whisperx-aligner/prepare_whisperx_pt.ps1",
            "ai/whisperx-aligner/verify_model.py",
        )
        for relative in published_files:
            require_file(output / relative, "asset publicado")
        native_whisper = list(output.rglob("whisper.dll"))
        if not native_whisper:
            raise AssertionError("publish Windows não contém a DLL nativa whisper.dll.")

    print("OK: ícone ICO/PNG, splash source, worker WhisperX e referências csproj íntegros.")
    if args.published:
        print("OK: assets visuais e scripts locais de IA presentes no publish Windows.")
    return 0

if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (AssertionError, OSError) as exc:
        print(f"FALHOU: {exc}", file=sys.stderr)
        raise SystemExit(1)
