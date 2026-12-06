#!/usr/bin/env python3
"""Run the local WhisperX worker repeatedly for an authorized musical test manifest."""
import argparse
import csv
import hashlib
import json
import re
import subprocess
import sys
from pathlib import Path


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--python", required=True, type=Path)
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--environment-manifest", required=True, type=Path)
    parser.add_argument("--worker", type=Path, default=Path(__file__).with_name("align.py"))
    parser.add_argument("--output-dir", required=True, type=Path)
    parser.add_argument("--runs-per-case", type=int, default=2)
    parser.add_argument("--timeout-seconds", type=int, default=1200)
    args = parser.parse_args()
    try:
        if args.runs_per_case < 1 or args.runs_per_case > 5:
            raise ValueError("runs-per-case must be between 1 and 5")
        if args.timeout_seconds < 30 or args.timeout_seconds > 7200:
            raise ValueError("timeout-seconds must be between 30 and 7200")
        manifest_path = args.manifest.resolve()
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if not isinstance(manifest, dict) or not isinstance(manifest.get("cases"), list) or not manifest["cases"]:
            raise ValueError("manifest must be an object with a non-empty cases array")
        if len(manifest["cases"]) < 3:
            raise ValueError("at least three authorized recordings are required for musical validation")
        if not args.python.is_file() or not args.worker.is_file() or not args.model_dir.is_dir():
            raise ValueError("python executable, worker script and local model directory must exist")
        environment = json.loads(args.environment_manifest.read_text(encoding="utf-8"))
        if not isinstance(environment, dict) or environment.get("status") != "verified_offline" or environment.get("offline") is not True:
            raise ValueError("environment manifest must confirm successful offline model verification")
        expected_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
        if environment.get("alignment_model") != expected_model:
            raise ValueError("environment manifest does not identify the pinned Portuguese alignment model")
        if environment.get("language") != "pt" or environment.get("device") != "cpu":
            raise ValueError("environment manifest must confirm Portuguese CPU alignment")
        verified_model_dir = Path(str(environment.get("model_directory", ""))).resolve()
        if verified_model_dir != args.model_dir.resolve():
            raise ValueError("batch model directory differs from the offline-verified model directory")
        args.output_dir.mkdir(parents=True, exist_ok=True)
        results = []
        seen = set()
        for case in manifest["cases"]:
            if not isinstance(case, dict):
                raise ValueError("each case must be an object")
            case_id = str(case.get("id", "")).strip()
            if not re.fullmatch(r"[A-Za-z0-9_-]{1,64}", case_id) or case_id in seen:
                raise ValueError(f"invalid or duplicate case id: {case_id!r}")
            seen.add(case_id)
            audio = (manifest_path.parent / str(case.get("audio", ""))).resolve()
            lyrics_file = (manifest_path.parent / str(case.get("lyrics_file", ""))).resolve()
            if not audio.is_file() or not lyrics_file.is_file():
                raise ValueError(f"{case_id}: audio and lyrics_file must exist relative to manifest")
            lyrics = lyrics_file.read_text(encoding="utf-8-sig").strip()
            if not lyrics:
                raise ValueError(f"{case_id}: lyrics file is empty")
            audio_sha256 = sha256_file(audio)
            lyrics_sha256 = sha256_file(lyrics_file)
            case_dir = args.output_dir / case_id
            case_dir.mkdir(parents=True, exist_ok=True)
            for run_index in range(1, args.runs_per_case + 1):
                request = {
                    "protocolVersion": 1,
                    "audioPath": str(audio),
                    "lyricsText": lyrics,
                    "languageCode": "pt",
                    "modelDirectory": str(args.model_dir.resolve())
                }
                completed = subprocess.run(
                    [str(args.python), str(args.worker)],
                    input=json.dumps(request, ensure_ascii=False),
                    text=True,
                    capture_output=True,
                    timeout=args.timeout_seconds,
                    check=False
                )
                if completed.returncode != 0:
                    raise RuntimeError(
                        f"{case_id} run {run_index}: worker exit {completed.returncode}: "
                        f"{completed.stderr[-2000:]} {completed.stdout[-1000:]}"
                    )
                response = json.loads(completed.stdout)
                if response.get("status") != "ok" or response.get("protocol_version") != 1:
                    raise RuntimeError(f"{case_id} run {run_index}: worker returned invalid protocol response")
                run_dir = case_dir / f"run_{run_index:02d}"
                run_dir.mkdir(parents=True, exist_ok=True)
                (run_dir / "worker_response.json").write_text(
                    json.dumps(response, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
                )
                with (run_dir / "predicted_words.csv").open("w", encoding="utf-8", newline="") as stream:
                    writer = csv.DictWriter(
                        stream,
                        fieldnames=("word", "start", "end", "section_id", "occurrence_id", "layer")
                    )
                    writer.writeheader()
                    for word in response.get("words", []):
                        writer.writerow({
                            "word": word.get("word", ""),
                            "start": word.get("start", ""),
                            "end": word.get("end", ""),
                            "section_id": "",
                            "occurrence_id": "",
                            "layer": "lead"
                        })
                results.append({
                    "case_id": case_id,
                    "run": run_index,
                    "status": "ok",
                    "word_count": len(response.get("words", [])),
                    "audio_sha256": audio_sha256,
                    "lyrics_sha256": lyrics_sha256,
                    "audio_duration_seconds": response.get("duration_seconds"),
                    "resources": response.get("resources", {})
                })
            if sha256_file(audio) != audio_sha256:
                raise RuntimeError(f"{case_id}: audio file changed while batch runs were executing")
            if sha256_file(lyrics_file) != lyrics_sha256:
                raise RuntimeError(f"{case_id}: lyrics file changed while batch runs were executing")
        summary = {
            "status": "completed",
            "runs_per_case": args.runs_per_case,
            "case_count": len(seen),
            "environment": environment,
            "results": results,
            "note": "Predicted CSV files require manual section_id/occurrence_id annotation before comparison. Outputs may contain protected lyrics/audio-derived content; keep them outside Git."
        }
        (args.output_dir / "batch_summary.json").write_text(
            json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
        )
        print(json.dumps(summary, ensure_ascii=False, indent=2))
        return 0
    except (OSError, ValueError, TypeError, json.JSONDecodeError, subprocess.TimeoutExpired, RuntimeError) as exc:
        print(json.dumps({"status": "failed", "error": str(exc)}, ensure_ascii=False), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
