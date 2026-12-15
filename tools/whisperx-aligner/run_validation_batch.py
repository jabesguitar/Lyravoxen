#!/usr/bin/env python3
"""Run the local WhisperX worker repeatedly for an authorized musical test manifest."""
import argparse
import csv
import hashlib
import json
import re
import statistics
import unicodedata
import math
import subprocess
import sys
import threading
import time
from collections import Counter
from pathlib import Path


def normalize_word(value):
    value = unicodedata.normalize("NFKD", str(value).casefold())
    return "".join(char for char in value if not unicodedata.combining(char) and char.isalnum())


def lcs_pairs(left, right):
    return lexical_alignment(left, right)[0]


def lexical_alignment(left, right):
    """Return deterministic index pairs and whether another optimal pairing exists."""
    a = [normalize_word(item.get("word", "")) for item in left]
    b = [normalize_word(item.get("word", "")) for item in right]
    # Equal lexical sequences have a complete ordered pairing. Never match empty keys.
    if a == b:
        return [(i, i) for i, word in enumerate(a) if word], False
    rows, cols = len(a), len(b)
    if not rows or not cols:
        return [], False
    if (rows + 1) * (cols + 1) > 2_000_000:
        raise ValueError("repeatability comparison exceeds the LCS cell limit")

    # Keep only two score rows and one traceback byte per cell.
    match, skip_left, skip_right = 1, 2, 3
    trace = [bytearray(cols) for _ in range(rows)]
    below = [0] * (cols + 1)
    below_multiple = bytearray(cols + 1)
    for i in range(rows - 1, -1, -1):
        current = [0] * (cols + 1)
        multiple = bytearray(cols + 1)
        for j in range(cols - 1, -1, -1):
            down, rightward = below[j], current[j + 1]
            if a[i] and a[i] == b[j]:
                trace[i][j] = match
                current[j] = below[j + 1] + 1
                multiple[j] = (below_multiple[j + 1] or down == current[j]
                               or rightward == current[j])
            elif down == rightward:
                # Both skips may lead to exactly the same index pairs. Their
                # intersection consists of pairings skipping both words.
                trace[i][j] = skip_left
                current[j] = down
                multiple[j] = (below_multiple[j] or multiple[j + 1]
                               or below[j + 1] < down)
            elif down > rightward:
                trace[i][j] = skip_left
                current[j] = down
                multiple[j] = below_multiple[j]
            else:
                trace[i][j] = skip_right
                current[j] = rightward
                multiple[j] = multiple[j + 1]
        below, below_multiple = current, multiple

    pairs, i, j = [], 0, 0
    while i < rows and j < cols:
        if trace[i][j] == match:
            pairs.append((i, j))
            i += 1
            j += 1
        elif trace[i][j] == skip_left:
            i += 1
        else:
            j += 1
    return pairs, bool(below_multiple[0])


def resolve_manifest_file(base_directory, relative_value, label):
    candidate = Path(str(relative_value)).expanduser()
    if candidate.is_absolute():
        raise ValueError(f"{label} must be a relative path inside the manifest directory")
    base = Path(base_directory).resolve()
    resolved = (base / candidate).resolve()
    try:
        resolved.relative_to(base)
    except ValueError as exc:
        raise ValueError(f"{label} escapes the manifest directory") from exc
    return resolved


def register_unique_audio_hash(seen_hashes, digest, case_id):
    previous = seen_hashes.get(digest)
    if previous is not None:
        raise ValueError(f"{case_id}: audio content duplicates case {previous}; use three distinct recordings")
    seen_hashes[digest] = case_id


TIMING_FIELDS = (
    "imports_seconds", "audio_load_seconds", "model_load_seconds",
    "alignment_seconds", "postprocess_seconds", "worker_total_seconds"
)


def validate_timings(timings, prefix="worker"):
    """Validate optional phase timings without treating missing measurements as zero."""
    if timings is None:
        return {}
    if not isinstance(timings, dict):
        raise ValueError(f"{prefix}: timings must be an object")
    validated = {}
    for field in TIMING_FIELDS:
        value = timings.get(field)
        if value is None:
            validated[field] = None
            continue
        try:
            number = float(value)
        except (TypeError, ValueError) as exc:
            raise ValueError(f"{prefix}: timings.{field} must be numeric") from exc
        if not math.isfinite(number) or number < 0:
            raise ValueError(f"{prefix}: timings.{field} must be finite and non-negative")
        validated[field] = round(number, 3)
    return validated


def summarize_timing_values(values):
    """Summarize measured phase durations; unmeasured values remain explicit."""
    measured = [float(value) for value in values if value is not None]
    return {
        "available_count": len(measured),
        "missing_count": len(values) - len(measured),
        "min_seconds": round(min(measured), 3) if measured else None,
        "median_seconds": round(statistics.median(measured), 3) if measured else None,
        "p95_seconds": round(percentile(measured, 0.95), 3) if measured else None,
        "max_seconds": round(max(measured), 3) if measured else None
    }


def summarize_batch_timings(results):
    """Aggregate phase timings globally and per recording, without inventing zeros."""
    overall = {}
    for field in TIMING_FIELDS:
        overall[field] = summarize_timing_values([
            (item.get("timings") or {}).get(field) for item in results
        ])
    case_ids = sorted({item["case_id"] for item in results})
    by_case = {}
    for case_id in case_ids:
        case_results = [item for item in results if item["case_id"] == case_id]
        by_case[case_id] = {
            field: summarize_timing_values([
                (item.get("timings") or {}).get(field) for item in case_results
            ])
            for field in TIMING_FIELDS
        }
    return {"overall": overall, "by_case": by_case}


def validate_worker_response(response, case_id, run_index):
    prefix = f"{case_id} run {run_index}"
    if not isinstance(response, dict):
        raise ValueError(f"{prefix}: worker response must be a JSON object")
    if response.get("status") != "ok" or response.get("protocol_version") != 1:
        raise ValueError(f"{prefix}: worker returned invalid protocol response")
    if response.get("engine") != "whisperx" or response.get("language_code") != "pt":
        raise ValueError(f"{prefix}: worker must identify WhisperX and language pt")
    if response.get("alignment_model") != "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese":
        raise ValueError(f"{prefix}: worker returned an unexpected Portuguese alignment model")
    try:
        duration = float(response.get("duration_seconds"))
    except (TypeError, ValueError, OverflowError) as exc:
        raise ValueError(f"{prefix}: duration_seconds must be numeric") from exc
    if isinstance(response["duration_seconds"], bool) or not math.isfinite(duration) or duration <= 0:
        raise ValueError(f"{prefix}: duration_seconds must be finite and positive")
    words = response.get("words")
    if not isinstance(words, list) or len(words) < 2:
        raise ValueError(f"{prefix}: worker must return at least two aligned words")
    previous_start = -1.0
    for index, item in enumerate(words):
        if not isinstance(item, dict) or not isinstance(item.get("word"), str) or not item["word"].strip():
            raise ValueError(f"{prefix}: words[{index}] must contain a non-empty word")
        try:
            start, end = float(item.get("start")), float(item.get("end"))
        except (TypeError, ValueError, OverflowError) as exc:
            raise ValueError(f"{prefix}: words[{index}] has non-numeric timing") from exc
        if (isinstance(item["start"], bool) or isinstance(item["end"], bool)
                or not math.isfinite(start) or not math.isfinite(end)
                or start < 0 or start >= duration or end <= start or end > duration + 0.05):
            raise ValueError(f"{prefix}: words[{index}] has an invalid interval")
        if start < previous_start:
            raise ValueError(f"{prefix}: worker words are not ordered by start time")
        previous_start = start
        if item.get("score") is not None:
            try:
                score = float(item["score"])
            except (TypeError, ValueError, OverflowError) as exc:
                raise ValueError(f"{prefix}: words[{index}].score must be numeric") from exc
            if isinstance(item["score"], bool) or not math.isfinite(score) or score < 0 or score > 1:
                raise ValueError(f"{prefix}: words[{index}].score must be between zero and one")
    validate_timings(response.get("timings", {}), prefix)
    resources = response.get("resources", {})
    if not isinstance(resources, dict):
        raise ValueError(f"{prefix}: resources must be an object")
    for field in ("cpu_percent", "ram_mb", "elapsed_seconds"):
        value = resources.get(field)
        if value is not None:
            try:
                number = float(value)
            except (TypeError, ValueError) as exc:
                raise ValueError(f"{prefix}: resources.{field} must be numeric") from exc
            if not math.isfinite(number) or number < 0:
                raise ValueError(f"{prefix}: resources.{field} must be finite and non-negative")
    return duration, words


def percentile(values, quantile):
    if not values:
        return None
    ordered = sorted(values)
    position = (len(ordered) - 1) * quantile
    lower, upper = math.floor(position), math.ceil(position)
    return ordered[lower] if lower == upper else ordered[lower] + (ordered[upper] - ordered[lower]) * (position - lower)


def summarize_jitter(values):
    return {
        "median_ms": round(statistics.median(values), 2) if values else None,
        "p95_ms": round(percentile(values, 0.95), 2) if values else None,
        "max_ms": round(max(values), 2) if values else None
    }


def compare_repeated_runs(reference_words, candidate_words):
    pairs, multiple = lexical_alignment(reference_words, candidate_words)
    stable = len(pairs) == len(reference_words) == len(candidate_words)
    ambiguous = False
    if not stable:
        left_counts = Counter(normalize_word(item.get("word", "")) for item in reference_words)
        right_counts = Counter(normalize_word(item.get("word", "")) for item in candidate_words)
        ambiguous = any(word and count > 1 and left_counts[word] != right_counts[word]
                        for word, count in (left_counts | right_counts).items())
    start_jitter, end_jitter, midpoint_jitter = [], [], []
    for left_index, right_index in pairs:
        left, right = reference_words[left_index], candidate_words[right_index]
        start_jitter.append(abs(float(right["start"]) - float(left["start"])) * 1000)
        end_jitter.append(abs(float(right["end"]) - float(left["end"])) * 1000)
        left_mid = (float(left["start"]) + float(left["end"])) / 2
        right_mid = (float(right["start"]) + float(right["end"])) / 2
        midpoint_jitter.append(abs(right_mid - left_mid) * 1000)
    return {
        "reference_words": len(reference_words),
        "comparison_words": len(candidate_words),
        "matched_words": len(pairs),
        "omitted_reference_words": len(reference_words) - len(pairs),
        "unmatched_comparison_words": len(candidate_words) - len(pairs),
        "stable_word_sequence": stable,
        "ambiguous_repetition": ambiguous,
        "ambiguous_pairing": multiple,
        "start_jitter": summarize_jitter(start_jitter),
        "end_jitter": summarize_jitter(end_jitter),
        "midpoint_jitter": summarize_jitter(midpoint_jitter)
    }


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()




def sample_process_tree(root_probe, psutil_module):
    """Return one best-effort aggregate process-tree RSS/CPU-time sample."""
    try:
        processes = [root_probe] + root_probe.children(recursive=True)
        total_rss = 0
        total_cpu = 0.0
        for child in processes:
            try:
                total_rss += child.memory_info().rss
                cpu = child.cpu_times()
                total_cpu += cpu.user + cpu.system
            except (psutil_module.Error, OSError):
                continue
        return {
            "rss_bytes": total_rss,
            "cpu_seconds": total_cpu,
            "sampled_at": time.perf_counter()
        }
    except (psutil_module.Error, OSError):
        return None


def summarize_process_samples(samples, sample_interval_seconds, elapsed_seconds):
    """Summarize independently collected samples; missing samples remain null."""
    if not samples:
        return {
            "peak_ram_mb": None,
            "cpu_percent_sampled": None,
            "peak_metrics_status": "not_measured",
            "sample_count": 0,
            "sampling_interval_seconds": sample_interval_seconds,
            "elapsed_seconds": round(elapsed_seconds, 3)
        }
    peak = max(item["rss_bytes"] for item in samples)
    cpu = None
    if len(samples) >= 2:
        wall = samples[-1]["sampled_at"] - samples[0]["sampled_at"]
        cpu_delta = samples[-1]["cpu_seconds"] - samples[0]["cpu_seconds"]
        if wall > 0 and cpu_delta >= 0 and math.isfinite(cpu_delta):
            cpu = round(cpu_delta / wall * 100.0, 2)
    return {
        "peak_ram_mb": round(peak / (1024 * 1024), 2),
        "cpu_percent_sampled": cpu,
        "peak_metrics_status": "sampled",
        "sample_count": len(samples),
        "sampling_interval_seconds": sample_interval_seconds,
        "elapsed_seconds": round(elapsed_seconds, 3),
        "sampling_note": "Process-tree sampling can miss short-lived peaks between intervals."
    }
def terminate_worker_tree(process, process_group_id=None, grace_seconds=1.0):
    """Terminate a worker and its descendants without waiting indefinitely."""
    if sys.platform == "win32":
        try:
            subprocess.run(
                ["taskkill", "/PID", str(process.pid), "/T", "/F"],
                stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL, timeout=max(0.2, grace_seconds),
                check=False
            )
        except (OSError, subprocess.TimeoutExpired):
            pass
        if process.poll() is None:
            try:
                process.kill()
            except OSError:
                pass
    else:
        import os
        import signal
        target_group = process_group_id if process_group_id is not None else process.pid
        group_exists = True
        try:
            os.killpg(target_group, signal.SIGTERM)
        except ProcessLookupError:
            group_exists = False
        except (PermissionError, OSError):
            pass
        if group_exists:
            try:
                process.wait(timeout=max(0.1, grace_seconds))
            except subprocess.TimeoutExpired:
                pass
            try:
                os.killpg(target_group, signal.SIGKILL)
            except (ProcessLookupError, PermissionError, OSError):
                pass
        if process.poll() is None:
            try:
                process.kill()
            except OSError:
                pass

    try:
        process.wait(timeout=max(0.2, grace_seconds))
    except subprocess.TimeoutExpired:
        try:
            process.kill()
        except OSError:
            pass
        process.wait()


def join_drain_threads(threads, streams, timeout_seconds=1.0):
    """Wait a bounded time for pipe drainers, then close inherited pipe handles."""
    deadline = time.monotonic() + max(0.1, timeout_seconds)
    for thread in threads:
        thread.join(timeout=max(0.0, deadline - time.monotonic()))
    for thread, stream in zip(threads, streams):
        if thread.is_alive():
            try:
                stream.close()
            except (OSError, ValueError):
                pass
            thread.join(timeout=0.25)


def run_worker(command, request, timeout_seconds, sample_interval_seconds=0.1):
    """Run one worker with periodic best-effort process-tree CPU/RSS sampling."""
    try:
        import psutil
    except ImportError:
        psutil = None

    started = time.perf_counter()
    popen_options = {
        "stdin": subprocess.PIPE,
        "stdout": subprocess.PIPE,
        "stderr": subprocess.PIPE,
        "text": True
    }
    process_group_id = None
    if sys.platform == "win32":
        popen_options["creationflags"] = getattr(subprocess, "CREATE_NEW_PROCESS_GROUP", 0)
    else:
        popen_options["start_new_session"] = True
    process = subprocess.Popen(command, **popen_options)
    process_group_id = process.pid if sys.platform != "win32" else None
    stdout_chunks, stderr_chunks = [], []

    def drain(stream, chunks):
        for chunk in iter(lambda: stream.read(4096), ""):
            chunks.append(chunk)

    stdout_thread = threading.Thread(target=drain, args=(process.stdout, stdout_chunks), daemon=True)
    stderr_thread = threading.Thread(target=drain, args=(process.stderr, stderr_chunks), daemon=True)
    stdout_thread.start()
    stderr_thread.start()

    root_probe = None
    peak_rss = None
    cpu_samples = []
    sampling_errors = []
    if psutil is not None:
        try:
            root_probe = psutil.Process(process.pid)
        except (psutil.Error, OSError) as exc:
            sampling_errors.append(str(exc))

    def sample_tree():
        nonlocal peak_rss
        if root_probe is None:
            return
        try:
            candidates = [root_probe] + root_probe.children(recursive=True)
            total_rss = 0
            total_cpu = 0.0
            readable_processes = 0
            for candidate in candidates:
                try:
                    memory = candidate.memory_info()
                    cpu = candidate.cpu_times()
                except (psutil.Error, OSError) as exc:
                    sampling_errors.append(str(exc))
                    continue
                if not isinstance(memory.rss, int) or memory.rss < 0:
                    sampling_errors.append("process RSS sample was invalid")
                    continue
                cpu_seconds = cpu.user + cpu.system
                if not math.isfinite(cpu_seconds) or cpu_seconds < 0:
                    sampling_errors.append("process CPU sample was invalid")
                    continue
                total_rss += memory.rss
                total_cpu += cpu_seconds
                readable_processes += 1
            if readable_processes:
                peak_rss = total_rss if peak_rss is None else max(peak_rss, total_rss)
                cpu_samples.append((time.perf_counter(), total_cpu))
            else:
                sampling_errors.append("no readable processes in process-tree sample")
        except (psutil.Error, OSError) as exc:
            sampling_errors.append(str(exc))

    try:
        payload = json.dumps(request, ensure_ascii=False)
        try:
            process.stdin.write(payload)
            process.stdin.close()
        except (BrokenPipeError, OSError, ValueError) as exc:
            sampling_errors.append("worker stdin closed before request completed: " + str(exc))
            try:
                process.stdin.close()
            except (OSError, ValueError):
                pass

        deadline = started + timeout_seconds
        sample_tree()
        while process.poll() is None:
            sample_tree()
            if time.perf_counter() >= deadline:
                terminate_worker_tree(process, process_group_id, grace_seconds=0.75)
                join_drain_threads(
                    [stdout_thread, stderr_thread],
                    [process.stdout, process.stderr],
                    timeout_seconds=1.0
                )
                raise subprocess.TimeoutExpired(command, timeout_seconds)
            time.sleep(sample_interval_seconds)
        sample_tree()
        join_drain_threads(
            [stdout_thread, stderr_thread],
            [process.stdout, process.stderr],
            timeout_seconds=1.5
        )
    except BaseException:
        terminate_worker_tree(process, process_group_id, grace_seconds=0.75)
        join_drain_threads(
            [stdout_thread, stderr_thread],
            [process.stdout, process.stderr],
            timeout_seconds=1.0
        )
        raise
    finally:
        elapsed = max(0.0, time.perf_counter() - started)

    cpu_percent = None
    if len(cpu_samples) >= 2:
        wall = cpu_samples[-1][0] - cpu_samples[0][0]
        cpu_delta = cpu_samples[-1][1] - cpu_samples[0][1]
        if wall > 0 and math.isfinite(cpu_delta) and cpu_delta >= 0:
            cpu_percent = round(cpu_delta / wall * 100.0, 2)

    return subprocess.CompletedProcess(
        command, process.returncode, "".join(stdout_chunks), "".join(stderr_chunks)
    ), {
        "elapsed_seconds": round(elapsed, 3),
        "peak_ram_mb": round(peak_rss / (1024 * 1024), 2) if peak_rss is not None else None,
        "cpu_percent_sampled": cpu_percent,
        "sampling_interval_seconds": sample_interval_seconds,
        "sampling_method": "periodic_process_tree" if root_probe is not None else "unavailable",
        "sampling_error": "; ".join(sampling_errors) if sampling_errors else None,
        "peak_metrics_status": "measured" if peak_rss is not None else "not_measured",
        "cpu_metrics_status": "measured" if cpu_percent is not None else "not_measured",
        "sampling_error_count": len(sampling_errors),
        "sampling_note": "Periodic process-tree samples; brief peaks between samples may be missed. Inaccessible child processes are excluded and recorded as sampling errors."
    }

def load_intake_cases(manifest_path):
    return load_intake_batch(manifest_path)[0]


def load_intake_batch(manifest_path, *, require_song_identities=False, require_gate6_evidence=False):
    """Adapt the original, fully validated intake snapshot to vocal batch inputs."""
    from validate_corpus_intake import load_validated_intake

    manifest, report = load_validated_intake(manifest_path, require_song_identities=require_song_identities,
                                             require_gate6_evidence=require_gate6_evidence)
    cases = []
    output_ids = set()
    for case in manifest["cases"]:
        case_id = case["case_id"]
        # Each id becomes an output directory, including on case-insensitive Windows.
        if (len(case_id) > 64 or case_id.casefold() in output_ids
                or re.fullmatch(r"CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9]", case_id, re.IGNORECASE)):
            raise ValueError(f"invalid or duplicate batch case id: {case_id!r}")
        output_ids.add(case_id.casefold())
        cases.append({
            "id": case_id,
            "split": case["split"],
            "adjudicated_sha256": next(entry["sha256"] for entry in case["annotations"]
                                       if entry["role"] == "adjudicated"),
            "audio": case["vocal_audio"]["path"],
            "lyrics_file": case["lyrics"]["path"],
            "audio_sha256": case["vocal_audio"]["sha256"],
            "lyrics_sha256": case["lyrics"]["sha256"]
        })
    return cases, report.get("songs_by_split")


def check_worker_hash(environment, worker):
    from verify_model import file_sha256

    if file_sha256(worker) != environment["worker_script_sha256"].lower():
        raise ValueError("worker_script_sha256 differs from the offline manifest")


def check_runtime_hashes(environment, model_dir, worker, required):
    """Match declared fingerprints to local files without importing the ML runtime."""
    model_fields = ("model_directory_sha256", "model_file_count", "model_total_bytes")
    check_model = required or any(field in environment for field in model_fields)
    check_worker = required or "worker_script_sha256" in environment
    for field, enabled in (("worker_script_sha256", check_worker), ("model_directory_sha256", check_model)):
        if enabled:
            digest = environment.get(field)
            if not isinstance(digest, str) or not re.fullmatch(r"[0-9a-fA-F]{64}", digest):
                raise ValueError(f"offline manifest requires a valid {field}")
    if check_worker:
        check_worker_hash(environment, worker)
    if check_model:
        from verify_model import directory_fingerprint

        for field in model_fields[1:]:
            if type(environment.get(field)) is not int or environment[field] <= 0:
                raise ValueError(f"offline manifest requires a positive integer {field}")
        digest, count, size = directory_fingerprint(model_dir)
        if digest != environment["model_directory_sha256"].lower():
            raise ValueError("model_directory_sha256 differs from the offline manifest")
        if count != environment["model_file_count"]:
            raise ValueError("model_file_count differs from the offline manifest")
        if size != environment["model_total_bytes"]:
            raise ValueError("model_total_bytes differs from the offline manifest")
    return {"model": check_model, "worker": check_worker}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument("--manifest", type=Path, help="Legacy id/audio/lyrics_file batch JSON")
    source.add_argument("--intake-manifest", type=Path, help="Private schema 1 or 2 PT-BR intake JSON")
    parser.add_argument("--require-song-identities", action="store_true",
                        help="Require an intake manifest with splits separated by song")
    parser.add_argument("--require-gate6-evidence", action="store_true",
                        help="Require schema 2, pt-BR and hashed rights/consent documents before processing")
    parser.add_argument("--python", required=True, type=Path)
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--environment-manifest", required=True, type=Path)
    parser.add_argument("--require-runtime-hashes", action="store_true",
                        help="Require both model and worker fingerprints in the offline manifest")
    parser.add_argument("--worker", type=Path, default=Path(__file__).with_name("align.py"))
    parser.add_argument("--output-dir", required=True, type=Path)
    parser.add_argument("--runs-per-case", type=int, default=2)
    parser.add_argument("--timeout-seconds", type=int, default=1200)
    args = parser.parse_args(argv)
    try:
        intake = args.intake_manifest is not None
        if args.require_song_identities and not intake:
            raise ValueError("--require-song-identities requires --intake-manifest")
        if args.require_gate6_evidence and not intake:
            raise ValueError("--require-gate6-evidence requires --intake-manifest")
        songs_by_split = None
        minimum_runs = 2 if intake else 1
        if not minimum_runs <= args.runs_per_case <= 5:
            raise ValueError(f"runs-per-case must be between {minimum_runs} and 5")
        if args.timeout_seconds < 30 or args.timeout_seconds > 7200:
            raise ValueError("timeout-seconds must be between 30 and 7200")
        manifest_path = (args.intake_manifest or args.manifest).resolve()
        if intake:
            from validate_corpus_intake import resolve_private_file

            resolve_input = resolve_private_file
            cases, songs_by_split = load_intake_batch(
                manifest_path, require_song_identities=args.require_song_identities,
                require_gate6_evidence=args.require_gate6_evidence)
        else:
            resolve_input = resolve_manifest_file
            manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
            if not isinstance(manifest, dict) or not isinstance(manifest.get("cases"), list) or not manifest["cases"]:
                raise ValueError("manifest must be an object with a non-empty cases array")
            cases = manifest["cases"]
        if len(cases) < 3:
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
        directory = environment.get("model_directory")
        if not isinstance(directory, str) or not directory.strip():
            raise ValueError("offline manifest requires model_directory")
        verified_model_dir = Path(directory).resolve()
        if verified_model_dir != args.model_dir.resolve():
            raise ValueError("batch model directory differs from the offline-verified model directory")
        if args.require_runtime_hashes and args.output_dir.exists() and any(args.output_dir.iterdir()):
            raise ValueError("strict batch requires an empty output directory")
        checks = check_runtime_hashes(environment, verified_model_dir, args.worker, args.require_runtime_hashes)
        if checks["model"] and args.output_dir.resolve().is_relative_to(verified_model_dir):
            raise ValueError("keep batch outputs outside the fingerprinted model directory")
        args.output_dir.mkdir(parents=True, exist_ok=True)
        results = []
        repeatability = []
        seen = set()
        seen_audio_hashes = {}
        for case in cases:
            if not isinstance(case, dict):
                raise ValueError("each case must be an object")
            case_id = str(case.get("id", "")).strip()
            if not re.fullmatch(r"[A-Za-z0-9_-]{1,64}", case_id) or case_id in seen:
                raise ValueError(f"invalid or duplicate case id: {case_id!r}")
            seen.add(case_id)
            audio = resolve_input(manifest_path.parent, case.get("audio", ""), f"{case_id} audio")
            lyrics_file = resolve_input(manifest_path.parent, case.get("lyrics_file", ""), f"{case_id} lyrics_file")
            if not audio.is_file() or not lyrics_file.is_file():
                raise ValueError(f"{case_id}: audio and lyrics_file must exist relative to manifest")
            lyrics_bytes = lyrics_file.read_bytes()
            lyrics_sha256 = hashlib.sha256(lyrics_bytes).hexdigest()
            lyrics = lyrics_bytes.decode("utf-8-sig").strip()
            if not lyrics:
                raise ValueError(f"{case_id}: lyrics file is empty")
            audio_sha256 = sha256_file(audio)
            if intake and (audio_sha256 != case["audio_sha256"] or lyrics_sha256 != case["lyrics_sha256"]):
                raise ValueError(f"{case_id}: audio or lyrics changed since intake")
            register_unique_audio_hash(seen_audio_hashes, audio_sha256, case_id)
            identity = {"case_id": case_id}
            if intake:
                identity["split"] = case["split"]
                identity["adjudicated_sha256"] = case["adjudicated_sha256"]
            case_dir = args.output_dir / case_id
            case_dir.mkdir(parents=True, exist_ok=True)
            case_responses = []
            for run_index in range(1, args.runs_per_case + 1):
                # The worker reopens the WAV on every run. Lyrics stay in memory.
                if intake and run_index > 1 and sha256_file(audio) != audio_sha256:
                    raise RuntimeError(f"{case_id}: audio file changed between repetitions")
                request = {
                    "protocolVersion": 1,
                    "audioPath": str(audio),
                    "lyricsText": lyrics,
                    "languageCode": "pt",
                    "modelDirectory": str(args.model_dir.resolve())
                }
                if checks["worker"]:
                    check_worker_hash(environment, args.worker)
                completed, observed_resources = run_worker(
                    [str(args.python), str(args.worker)],
                    request,
                    args.timeout_seconds,
                )
                if completed.returncode != 0:
                    raise RuntimeError(
                        f"{case_id} run {run_index}: worker exit {completed.returncode}: "
                        f"{completed.stderr[-2000:]} {completed.stdout[-1000:]}"
                    )
                if intake and sha256_file(audio) != audio_sha256:
                    raise RuntimeError(f"{case_id}: audio file changed during run {run_index}")
                response = json.loads(completed.stdout)
                try:
                    validate_worker_response(response, case_id, run_index)
                except ValueError as exc:
                    raise RuntimeError(str(exc)) from exc
                case_responses.append(response)
                run_dir = case_dir / f"run_{run_index:02d}"
                run_dir.mkdir(parents=True, exist_ok=True)
                (run_dir / "worker_response.json").write_text(
                    json.dumps(response, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
                )
                with (run_dir / "predicted_words.csv").open("w", encoding="utf-8", newline="") as stream:
                    writer = csv.DictWriter(
                        stream,
                        fieldnames=("word", "start", "end", "score", "section_id", "occurrence_id", "layer")
                    )
                    writer.writeheader()
                    for word in response.get("words", []):
                        writer.writerow({
                            "word": word.get("word", ""),
                            "start": word.get("start", ""),
                            "end": word.get("end", ""),
                            "score": word.get("score", ""),
                            # Identities are intentionally unassigned until human annotation.
                            "section_id": "",
                            "occurrence_id": "",
                            "layer": ""
                        })
                results.append({
                    **identity,
                    "predicted_sha256": sha256_file(run_dir / "predicted_words.csv"),
                    "run": run_index,
                    "status": "ok",
                    "word_count": len(response.get("words", [])),
                    "audio_sha256": audio_sha256,
                    "lyrics_sha256": lyrics_sha256,
                    "audio_duration_seconds": response.get("duration_seconds"),
                    "timings": validate_timings(response.get("timings", {}), f"{case_id} run {run_index}"),
                    "resources": {
                        "worker_reported": response.get("resources", {}),
                        "runner_observed": observed_resources
                    }
                })
            if not intake and sha256_file(audio) != audio_sha256:
                raise RuntimeError(f"{case_id}: audio file changed while batch runs were executing")
            if sha256_file(lyrics_file) != lyrics_sha256:
                raise RuntimeError(f"{case_id}: lyrics file changed while batch runs were executing")
            comparisons = [
                {
                    "baseline_run": 1,
                    "comparison_run": index + 1,
                    **compare_repeated_runs(case_responses[0].get("words", []), case_responses[index].get("words", []))
                }
                for index in range(1, len(case_responses))
            ]
            repeatability.append({
                **identity,
                "status": "compared" if comparisons else "requires_multiple_runs",
                "comparisons": comparisons
            })
        # Model files can be large. Hash the directory at batch boundaries only.
        if any(checks.values()):
            check_runtime_hashes(environment, verified_model_dir, args.worker, args.require_runtime_hashes)
        summary = {
            "status": "completed",
            "runs_per_case": args.runs_per_case,
            "case_count": len(seen),
            "environment": environment,
            "runtime_hash_checks": checks,
            "results": results,
            "repeatability": repeatability,
            "timing_summary": summarize_batch_timings(results),
            "note": "Predicted CSV files require manual section_id/occurrence_id annotation before comparison. Phase timings separate imports, audio loading, model loading, alignment and post-processing; worker_total_seconds includes worker startup. timing_summary reports min/median/P95/max and missing measurements globally and per case; it is descriptive for this run's hardware/environment, not a cross-machine benchmark. Outputs may contain protected lyrics/audio-derived content; keep them outside Git."
        }
        if songs_by_split is not None:
            summary["songs_by_split"] = songs_by_split
        if args.require_gate6_evidence:
            summary["gate6_evidence_required"] = True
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
