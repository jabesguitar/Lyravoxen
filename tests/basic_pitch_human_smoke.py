"""Research-only, real human singing inference on two licensed upstream test recordings.
Not an instrumental pair, not a holdout, not evidence of lyric timing or gate 6.
No product runtime, user data, model redistribution, or automatic projection.
"""
import csv
import hashlib
import importlib.metadata
import json
import math
from pathlib import Path
import sys
import time
import urllib.request

UPSTREAM = "9991303bba609a3b93089d13ec80d1d495083596"
URL = f"https://raw.githubusercontent.com/spotify/basic-pitch/{UPSTREAM}/"
FIXTURES = (
    ("vocadito_10", 802472, "147817eb5808e3705b2ed50ad85e50e68f3010b8"),
    ("vocadito_14", 1075892, "ee55d8849f931784556f66db933fd4eadd69e754"),
)
MODEL = (230444, "c30e5f9438e798604b7177aa26be1fe64482f767")


def require(ok, message):
    if not ok:
        raise RuntimeError(message)


def verify(data, size, blob):
    require(len(data) == size, "upstream size mismatch")
    git_sha = hashlib.sha1(f"blob {size}\0".encode("ascii") + data).hexdigest()
    require(git_sha == blob, "upstream git blob mismatch")
    return hashlib.sha256(data).hexdigest()


def read_note_rows(handle):
    reader = csv.reader(handle)
    require(next(reader, None) == ["start_time_s", "end_time_s", "pitch_midi", "velocity", "pitch_bend"], "unexpected CSV header")
    # Basic Pitch 0.4.0 opens its CSV with default newline translation.
    # On Windows this produces CR CR LF, seen by csv.reader as blank rows.
    # Preserve bytes and timestamps; skip only physically blank records.
    rows = []
    for row in reader:
        if not row:
            continue
        require(len(row) >= 4, "malformed note row")
        rows.append(row)
        require(len(rows) <= 50000, "note budget exceeded")
    return rows


def self_test():
    import io
    header = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend"
    for newline in ("\n", "\r\n", "\r\r\n"):
        fixture = newline.join((header, "0.1,0.5,60,100", "0.5,1.0,64,90", ""))
        rows = read_note_rows(io.StringIO(fixture, newline=""))
        require(rows == [["0.1", "0.5", "60", "100"], ["0.5", "1.0", "64", "90"]],
                "CSV newline regression")
    for malformed in (header + "\n,,,\n,\n", header + "\n60,90\n", "bad_header\n"):
        try:
            read_note_rows(io.StringIO(malformed, newline=""))
        except RuntimeError:
            continue
        raise AssertionError("malformed CSV accepted")
    print("PASS: LF, CRLF, Windows CRCRLF and malformed note rows")


def main(folder):
    folder.mkdir(parents=True, exist_ok=False)
    report = {
        "schema": 1,
        "scope": "human_solo_vocal_runtime_diagnostic",
        "dataset": "vocadito: A dataset of solo vocals with f0, note, and lyric annotations",
        "attribution": "vocadito dataset contributors (full credits at dataset_url); audio from Spotify Basic Pitch test fixtures.",
        "dataset_url": "https://zenodo.org/records/5578807",
        "dataset_license": "CC BY 4.0",
        "license_url": "https://creativecommons.org/licenses/by/4.0/",
        "upstream_notice": URL + "NOTICE",
        "upstream_commit": UPSTREAM,
        "independent_vocal_instrumental_pairs": 0,
        "gate_6_eligible": False,
        "automatic_projection": False,
        "accuracy_measured": False,
        "recordings": [],
        "status": "failed",
    }
    try:
        import basic_pitch
        import numpy as np
        import soundfile
        from basic_pitch.inference import Model, predict, save_note_events

        require(importlib.metadata.version("basic-pitch") == "0.4.0", "version mismatch")
        model_path = Path(basic_pitch.__file__).parent / "saved_models/icassp_2022/nmp.onnx"
        report["model_sha256"] = verify(model_path.read_bytes(), *MODEL)
        report["versions"] = {
            p.metadata["Name"]: p.version for p in importlib.metadata.distributions()
            if p.metadata["Name"]
        }
        started = time.perf_counter()
        model = Model(model_path)
        require(model.model_type == Model.MODEL_TYPES.ONNX, "expected ONNX backend")
        require(model.model.get_providers() == ["CPUExecutionProvider"], "expected CPU only")
        report["model_load_ms"] = (time.perf_counter() - started) * 1000
        for name, size, blob in FIXTURES:
            item = {"id": name, "status": "failed"}
            report["recordings"].append(item)
            path = folder / (name + ".wav")
            with urllib.request.urlopen(URL + "tests/resources/" + name + ".wav", timeout=30) as response:
                data = response.read(size + 1)
            item["audio_sha256"] = verify(data, size, blob)
            path.write_bytes(data)
            info = soundfile.info(str(path))
            duration = info.frames / info.samplerate
            require(0 < duration <= 60, "fixture duration outside budget")
            item["duration_seconds"] = duration
            started = time.perf_counter()
            outputs, _, events = predict(path, model)
            item["inference_ms"] = (time.perf_counter() - started) * 1000
            item["real_time_factor"] = item["inference_ms"] / (1000 * duration)
            require(bool(outputs) and all(np.isfinite(v).all() for v in outputs.values()), "nonfinite model output")
            csv_path = folder / (name + ".csv")
            save_note_events(events, csv_path)
            item["csv_sha256"] = hashlib.sha256(csv_path.read_bytes()).hexdigest()
            with csv_path.open(newline="", encoding="utf-8") as handle:
                rows = read_note_rows(handle)
            item["notes"] = len(rows)
            require(0 < len(rows) <= 50000, "no notes or note budget exceeded")
            # Preserve raw output; do not clip/pad timestamps to make the adapter pass.
            for row in rows:
                start, end = map(float, row[:2])
                pitch, velocity = map(int, row[2:4])
                require(math.isfinite(start) and math.isfinite(end) and 0 <= start < end,
                        "invalid model timestamps")
                require(0 <= pitch <= 127 and 0 <= velocity <= 127, "invalid MIDI")
            item["status"] = "inferred"
        report["status"] = "inference_completed"
    except Exception as exc:
        report["error"] = f"{type(exc).__name__}: {exc}"
        raise
    finally:
        (folder / "inference-report.json").write_text(json.dumps(report, indent=2, allow_nan=False) + "\n", encoding="utf-8")


if __name__ == "__main__":
    if sys.argv[1:] == ["--self-test"]:
        self_test()
    else:
        main(Path(sys.argv[1]))
