#!/usr/bin/env python3
"""Offline-only Qwen3-ASR worker. The caller must supply a trusted manifest SHA-256."""
from __future__ import annotations
import argparse, hashlib, importlib.metadata, json, math, os, re, sys, time, wave
from pathlib import Path

MODEL_REPO = "Qwen/Qwen3-ASR-0.6B"
MODEL_REVISION = "deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2"
PACKAGE_VERSION = "0.0.6"
REQUIRED_FILES = {"config.json", "generation_config.json", "chat_template.json",
                  "preprocessor_config.json", "tokenizer_config.json", "merges.txt",
                  "vocab.json", "model.safetensors"}
ALIGNER_REPO = "Qwen/Qwen3-ForcedAligner-0.6B"
ALIGNER_REVISION = "c7cbfc2048c462b0d63a45797104fc9db3ad62b7"
# Exact runtime file set verified on the pinned upstream tree; no README or .gitattributes.
ALIGNER_REQUIRED_FILES = {"config.json", "generation_config.json", "chat_template.json",
                          "preprocessor_config.json", "tokenizer_config.json",
                          "merges.txt", "vocab.json", "model.safetensors"}
MAX_TIMESTAMP_AUDIO_SECONDS = 180.0  # qwen-asr 0.0.6 forced-aligner chunk limit
MAX_ALIGNED_WORDS = 20000
MAX_WORD_TEXT = 200
ALIGNMENT_STATUS_CANDIDATE = "EXPERIMENTAL_CANDIDATE_NEEDS_HUMAN_REVIEW"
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
    model_dir = _verify_model_dir(root, model, REQUIRED_FILES)
    return manifest, model_dir

def _verify_model_dir(root: Path, model: dict, required: set) -> Path:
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
    if not required.issubset(set(declared)):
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
    return model_dir

def load_manifest_with_aligner(path: Path, expected_sha256: str) -> tuple[dict, Path, Path | None]:
    """Like load_manifest, plus the verified optional forced-aligner directory (None if absent)."""
    manifest, model_dir = load_manifest(path, expected_sha256)
    if "forced_aligner" not in manifest:
        return manifest, model_dir, None
    aligner = manifest["forced_aligner"]
    if not isinstance(aligner, dict) or set(aligner) != {"repo", "revision", "license_spdx", "directory", "files"}:
        raise WorkerError("forced_aligner_manifest_invalid")
    if aligner.get("repo") != ALIGNER_REPO or aligner.get("revision") != ALIGNER_REVISION:
        raise WorkerError("forced_aligner_revision_mismatch")
    if aligner.get("license_spdx") != "Apache-2.0":
        raise WorkerError("forced_aligner_license_unverified")
    directory = aligner.get("directory")
    asr_directory = manifest["model"].get("directory")
    if not isinstance(directory, str) or "/" in directory or "\\" in directory or directory == asr_directory:
        raise WorkerError("forced_aligner_directory_invalid")
    aligner_dir = _verify_model_dir(path.resolve(strict=True).parent, aligner, ALIGNER_REQUIRED_FILES)
    if {entry["path"] for entry in aligner["files"]} != ALIGNER_REQUIRED_FILES:
        raise WorkerError("forced_aligner_file_set_mismatch")
    if aligner_dir == model_dir or aligner_dir.parent != model_dir.parent:
        raise WorkerError("forced_aligner_directory_invalid")
    return manifest, model_dir, aligner_dir

def _audio_duration_seconds(audio: Path) -> float | None:
    try:
        with wave.open(str(audio), "rb") as stream:
            return stream.getnframes() / float(stream.getframerate())
    except (wave.Error, EOFError, OSError, ZeroDivisionError):
        return None

def validate_timestamps(items, duration: float) -> list[dict]:
    """Strictly validate aligner output. Never repairs: any violation raises WorkerError."""
    from itertools import islice
    try:
        items = list(islice(iter(getattr(items, "items", items)), MAX_ALIGNED_WORDS + 1))
    except TypeError:
        raise WorkerError("timestamps_invalid")
    if not items:
        raise WorkerError("timestamps_empty")
    if len(items) > MAX_ALIGNED_WORDS:
        raise WorkerError("timestamps_size_limit")
    words, previous_start, previous_end = [], 0.0, 0.0
    for item in items:
        text = getattr(item, "text", None)
        start = getattr(item, "start_time", None)
        end = getattr(item, "end_time", None)
        if not isinstance(text, str) or not text.strip() or len(text) > MAX_WORD_TEXT:
            raise WorkerError("timestamps_invalid")
        for value in (start, end):
            if isinstance(value, bool) or not isinstance(value, (int, float)) or not math.isfinite(value):
                raise WorkerError("timestamps_invalid")
        if start < 0 or end <= start:
            raise WorkerError("timestamps_invalid")
        if start < previous_start or start < previous_end:
            raise WorkerError("timestamps_nonmonotonic")
        if end > duration:
            raise WorkerError("timestamps_out_of_audio")
        previous_start, previous_end = float(start), float(end)
        words.append({"text": text, "start_seconds": float(start), "end_seconds": float(end)})
    return words

def _alignment_block(status: str, reason: str | None = None, words: list | None = None) -> dict:
    block = {"status": status, "shadow_only": True, "accepted": False, "singing_validated": False,
             "speech_only_model": True}
    if reason:
        block["reason_code"] = reason
    if words is not None:
        block["words"] = words
    return block

def transcribe(manifest_path: Path, expected_manifest_sha256: str, audio_path: Path, language: str,
               timestamps: bool = False) -> dict:
    manifest, model_dir, aligner_dir = load_manifest_with_aligner(manifest_path, expected_manifest_sha256)
    if audio_path.is_symlink() or not audio_path.is_file():
        raise WorkerError("audio_file_invalid")
    audio = audio_path.resolve(strict=True)
    audio_hash = sha256_file(audio)
    if language not in ("pt-BR", "Portuguese"):
        raise WorkerError("language_not_supported_by_this_worker")

    use_aligner = False
    if not timestamps:
        alignment = _alignment_block("not_requested")
    elif aligner_dir is None:
        alignment = _alignment_block("not_available", "forced_aligner_absent")
    else:
        duration = _audio_duration_seconds(audio)
        if duration is None or not math.isfinite(duration) or duration <= 0:
            alignment = _alignment_block("not_available", "audio_duration_unavailable")
        elif duration > MAX_TIMESTAMP_AUDIO_SECONDS:
            alignment = _alignment_block("not_available", "audio_exceeds_180s_timestamp_chunk_limit")
        else:
            use_aligner, alignment = True, None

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
        kwargs = {}
        if use_aligner:
            kwargs["forced_aligner"] = str(aligner_dir)
            kwargs["forced_aligner_kwargs"] = {"dtype": torch.float32, "device_map": "cpu"}
        model = Qwen3ASRModel.from_pretrained(
            str(model_dir), dtype=torch.float32, device_map="cpu",
            max_inference_batch_size=1, max_new_tokens=256, **kwargs)
        if use_aligner:
            result = model.transcribe(audio=str(audio), language="Portuguese", return_time_stamps=True)
        else:
            result = model.transcribe(audio=str(audio), language="Portuguese")
        if not result or len(result) != 1 or not isinstance(result[0].text, str) or not result[0].text.strip():
            raise WorkerError("empty_transcription")
        text = result[0].text.strip()
        if len(text) > 100000:
            raise WorkerError("transcription_size_limit")
        if use_aligner:
            stamps = getattr(result[0], "time_stamps", None)
            if stamps is None:
                alignment = _alignment_block("not_available", "timestamps_not_returned")
            else:
                try:
                    words = validate_timestamps(stamps, duration)
                    alignment = _alignment_block(ALIGNMENT_STATUS_CANDIDATE, None, words)
                except WorkerError as exc:
                    alignment = _alignment_block("rejected", exc.code)
        return {"schema_version": 1, "status": "succeeded", "engine_id": manifest["engine_id"],
                "package_version": installed, "model_repo": MODEL_REPO, "model_revision": MODEL_REVISION,
                "audio_sha256": audio_hash, "language": getattr(result[0], "language", "Portuguese"),
                "text": text, "elapsed_ms": round((time.perf_counter() - started) * 1000, 3),
                "shadow_only": True, "alignment": alignment}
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
    parser.add_argument("--timestamps", action="store_true",
                        help="experimental, speech-only forced-aligner word timestamps (shadow-only)")
    args = parser.parse_args()
    try:
        response = transcribe(args.manifest, args.manifest_sha256, args.audio, args.language, args.timestamps)
        sys.stdout.write(json.dumps(response, ensure_ascii=False, separators=(",", ":")) + "\n")
        return 0
    except WorkerError as exc:
        sys.stdout.write(json.dumps({"schema_version": 1, "status": "failed",
            "reason_code": exc.code, "shadow_only": True}, separators=(",", ":")) + "\n")
        return 2

if __name__ == "__main__":
    raise SystemExit(main())
