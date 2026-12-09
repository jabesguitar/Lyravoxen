#!/usr/bin/env python3
"""Offline-only Qwen3-ASR worker. The caller must supply a trusted manifest SHA-256."""
from __future__ import annotations
import argparse, hashlib, importlib.metadata, json, os, re, sys, time
from pathlib import Path

MODEL_REPO = "Qwen/Qwen3-ASR-0.6B"
MODEL_REVISION = "deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2"
PACKAGE_VERSION = "0.0.6"
REQUIRED_FILES = {"config.json", "generation_config.json", "chat_template.json",
                  "preprocessor_config.json", "tokenizer_config.json", "merges.txt",
                  "vocab.json", "model.safetensors"}
SHA256_RE = re.compile(r"^[a-fA-F0-9]{64}$")

class WorkerError(Exception):
    def __init__(self, code: str):
        super().__init__(code)
        self.code = code

def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()

def _safe_path(root: Path, relative: str, want_directory: bool) -> Path:
    rel = Path(relative)
    if rel.is_absolute() or not relative or any(p in ("", ".", "..") for p in relative.replace("\\", "/").split("/")):
        raise WorkerError("manifest_path_invalid")
    current = root.resolve(strict=True)
    for part in rel.parts:
        current = current / part
        if current.is_symlink():
            raise WorkerError("manifest_symlink_forbidden")
    try:
        resolved = current.resolve(strict=True)
        resolved.relative_to(root.resolve(strict=True))
    except (OSError, ValueError):
        raise WorkerError("manifest_path_outside_root")
    if want_directory and not resolved.is_dir():
        raise WorkerError("manifest_directory_invalid")
    if not want_directory and not resolved.is_file():
        raise WorkerError("manifest_file_invalid")
    return resolved

def load_manifest(path: Path, expected_sha256: str) -> tuple[dict, Path]:
    if not SHA256_RE.fullmatch(expected_sha256 or ""):
        raise WorkerError("expected_manifest_hash_invalid")
    if path.is_symlink() or not path.is_file():
        raise WorkerError("manifest_file_invalid")
    manifest_path = path.resolve(strict=True)
    if sha256_file(manifest_path).lower() != expected_sha256.lower():
        raise WorkerError("manifest_hash_mismatch")
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, UnicodeError, json.JSONDecodeError):
        raise WorkerError("manifest_unreadable")
    if manifest.get("schema_version") != 1 or manifest.get("engine_id") != "qwen3-asr":
        raise WorkerError("manifest_schema_or_engine_mismatch")
    package, model = manifest.get("package", {}), manifest.get("model", {})
    if package.get("name") != "qwen-asr" or package.get("version") != PACKAGE_VERSION:
        raise WorkerError("package_pin_mismatch")
    if model.get("repo") != MODEL_REPO or model.get("revision") != MODEL_REVISION:
        raise WorkerError("model_revision_mismatch")
    if model.get("license_spdx") != "Apache-2.0":
        raise WorkerError("model_license_unverified")
    if manifest.get("runtime") != {"device": "cpu", "dtype": "float32", "batch_size": 1, "network": "disabled"}:
        raise WorkerError("runtime_policy_mismatch")

    root = manifest_path.parent
    model_dir = _safe_path(root, model.get("directory", ""), True)
    files = model.get("files")
    if not isinstance(files, list) or not files:
        raise WorkerError("model_file_manifest_missing")
    declared = {}
    for item in files:
        if not isinstance(item, dict):
            raise WorkerError("model_file_manifest_invalid")
        rel, digest = item.get("path"), item.get("sha256")
        if not isinstance(rel, str) or not SHA256_RE.fullmatch(digest or "") or rel in declared:
            raise WorkerError("model_file_manifest_invalid")
        declared[rel] = digest.lower()
    if not REQUIRED_FILES.issubset(set(declared)):
        raise WorkerError("model_required_file_missing")

    actual = set()
    for current_root, dirs, filenames in os.walk(model_dir, followlinks=False):
        base = Path(current_root)
        if any((base / directory).is_symlink() for directory in dirs):
            raise WorkerError("model_symlink_forbidden")
        for filename in filenames:
            file_path = base / filename
            if file_path.is_symlink():
                raise WorkerError("model_symlink_forbidden")
            actual.add(file_path.relative_to(model_dir).as_posix())
    if actual != set(declared):
        raise WorkerError("model_file_set_mismatch")
    for rel, expected in declared.items():
        target = _safe_path(model_dir, rel, False)
        if sha256_file(target).lower() != expected:
            raise WorkerError("model_file_hash_mismatch")
    return manifest, model_dir

def transcribe(manifest_path: Path, expected_manifest_sha256: str, audio_path: Path, language: str) -> dict:
    manifest, model_dir = load_manifest(manifest_path, expected_manifest_sha256)
    if audio_path.is_symlink() or not audio_path.is_file():
        raise WorkerError("audio_file_invalid")
    audio = audio_path.resolve(strict=True)
    audio_hash = sha256_file(audio)
    if language not in ("pt-BR", "Portuguese"):
        raise WorkerError("language_not_supported_by_this_worker")

    os.environ["HF_HUB_OFFLINE"] = "1"
    os.environ["TRANSFORMERS_OFFLINE"] = "1"
    os.environ["HF_DATASETS_OFFLINE"] = "1"
    started = time.perf_counter()
    try:
        import torch
        from qwen_asr import Qwen3ASRModel
        installed = importlib.metadata.version("qwen-asr")
        if installed != PACKAGE_VERSION:
            raise WorkerError("installed_package_version_mismatch")
        model = Qwen3ASRModel.from_pretrained(
            str(model_dir), dtype=torch.float32, device_map="cpu",
            max_inference_batch_size=1, max_new_tokens=256)
        result = model.transcribe(audio=str(audio), language="Portuguese")
        if not result or not isinstance(result[0].text, str) or not result[0].text.strip():
            raise WorkerError("empty_transcription")
        text = result[0].text.strip()
        if len(text) > 100000:
            raise WorkerError("transcription_size_limit")
        return {"schema_version": 1, "status": "succeeded", "engine_id": manifest["engine_id"],
                "package_version": installed, "model_repo": MODEL_REPO, "model_revision": MODEL_REVISION,
                "audio_sha256": audio_hash, "language": getattr(result[0], "language", "Portuguese"),
                "text": text, "elapsed_ms": round((time.perf_counter() - started) * 1000, 3),
                "shadow_only": True}
    except WorkerError:
        raise
    except Exception:
        raise WorkerError("inference_failed")

def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--manifest-sha256", required=True)
    parser.add_argument("--audio", required=True, type=Path)
    parser.add_argument("--language", default="pt-BR")
    args = parser.parse_args()
    try:
        response = transcribe(args.manifest, args.manifest_sha256, args.audio, args.language)
        sys.stdout.write(json.dumps(response, ensure_ascii=False, separators=(",", ":")) + "\\n")
        return 0
    except WorkerError as exc:
        sys.stdout.write(json.dumps({"schema_version": 1, "status": "failed",
            "reason_code": exc.code, "shadow_only": True}, separators=(",", ":")) + "\\n")
        return 2

if __name__ == "__main__":
    raise SystemExit(main())
