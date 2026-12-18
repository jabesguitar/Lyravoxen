"""Auditoria estrutural independente. Uso: python audit121.py [base] [full2.out] [raiz_das_midias]."""
import hashlib
import json
import math
import subprocess
import sys
from pathlib import Path


def check(ok, field):
    if not ok:
        raise ValueError(field)


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def duration(path):
    data = subprocess.check_output(["ffmpeg", "-nostdin", "-v", "error", "-xerror",
        "-protocol_whitelist", "file", "-i", str(path), "-map", "0:a:0",
        "-ac", "1", "-ar", "22050", "-f", "s16le", "-"], timeout=120)
    check(len(data) > 0, "empty PCM")
    return len(data) / 44100


def audit(folder, summary, media):
    pred = json.loads((folder / "prediction.json").read_bytes())
    blind = json.loads((folder / "blind.json").read_bytes())
    proof = folder / "receipt.json"
    receipt = json.loads(proof.read_bytes())
    check(pred.pop("inference_receipt_sha256") == sha(proof), "receipt hash")
    check(pred == receipt["prediction"], "receipt payload")
    check(pred["automaticProjection"] is pred["target_truth_used"] is False, "flags")
    vocal, playback = media / "vocal.mp3", media / "playback.mp3"
    check(sha(vocal) == receipt["reference"], "vocal")
    target = sha(playback)
    check(target == pred["audio_sha256"] == blind["audio_sha256"], "playback")
    check(target[:20] == pred["recording_id"] == blind["recording_id"], "ID")
    check(sha(media / "lyrics.html") == pred["reference_annotation_sha256"], "lyrics")
    ref, dur = duration(vocal), duration(playback)
    check(abs(dur-pred["duration_seconds"]) <= 1/22050, "duration")
    check(summary["automaticProjection"] is False, "full projection")
    # Janela centrada de 4096 amostras, passo 2205, início deslocado de meia janela.
    check(summary["frames"] == math.ceil((round(dur*22050)+2048)/2205), "10 Hz frames")
    check(0 <= summary["similarity"] <= 1 and -6 <= summary["semitones"] <= 5, "summary")
    for k in ("onlineDeltaP95", "offlineDeltaP95"):
        check(0 <= summary[k] <= max(ref, dur)+.101, k)
    for key, actual in (("vocal_sha256", sha(vocal)), ("playback_sha256", target)):
        if key in summary:
            check(summary[key] == actual, key)
    check(len(pred["rows"]) == len(blind["rows"]) > 0, "rows")
    missing = []
    last = 0
    for i, (row, src) in enumerate(zip(pred["rows"], blind["rows"]), 1):
        check(row["line_id"] == src["line_id"] == f"1.{i}", "line ID")
        check(row["text_sha256"] == src["text_sha256"] ==
              hashlib.sha256(src["text"].encode()).hexdigest(), "line hash")
        start, end = row["start"], row["end"]
        if start is None:
            check(end is None and row.get("preview") is None, "partial")
            missing.append(row["line_id"])
            continue
        check(last <= start < end <= dur, "overlap or bounds")
        check(start >= 1 and math.isclose(start-row["preview"], 1, abs_tol=1e-6), "preview")
        last = end
    return dict(track=media.name, vocalSeconds=round(ref, 4), playbackSeconds=round(dur, 4),
                lastEnd=last, candidates=i-len(missing), total=i, missing=missing,
                fullHashesChecked={"vocal_sha256","playback_sha256"} <= summary.keys(),
                acousticAcceptance=False)


def main(base="base", full="full2.out", root="."):
    rows = [json.loads(s) for s in Path(full).read_text().splitlines() if s.strip()]
    tracks = ["1", "36", "3"]
    check([r["track"] for r in rows] == tracks, "track order")
    for i, track in enumerate(tracks):
        print(json.dumps(audit(Path(base)/str(i), rows[i], Path(root)/track)))


if __name__ == "__main__":
    main(*sys.argv[1:])
