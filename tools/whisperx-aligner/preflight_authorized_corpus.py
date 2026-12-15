#!/usr/bin/env python3
"""Local preflight for C# authorized-corpus cases. No network. No trust/acceptance claims."""
from __future__ import annotations
import argparse, csv, json, math, wave
from pathlib import Path
import validate_authorized_corpus_manifest as v
import make_authorized_corpus_manifest as generator

CSV_FIELDS = ("word", "start", "end", "section_id", "occurrence_id", "layer")


def check_wav(path: Path, label: str, errs: list[str]):
    try:
        with wave.open(str(path), "rb") as a:
            if a.getnframes() <= 0 or a.getframerate() <= 0 or a.getnchannels() <= 0 or a.getsampwidth() not in (1, 2, 3, 4) or a.getcomptype() != "NONE":
                errs.append(f"{label}:invalid_pcm_wav")
    except Exception:
        errs.append(f"{label}:unreadable_wav")


def check_csv(path: Path, label: str, errs: list[str]):
    try:
        with path.open("r", encoding="utf-8-sig", newline="") as s:
            r = csv.DictReader(s, strict=True)
            if tuple(r.fieldnames or ()) != CSV_FIELDS:
                errs.append(f"{label}:csv_header_mismatch")
                return
            n = 0
            prev = -1.0
            for row in r:
                n += 1
                if None in row or any(value is None for value in row.values()):
                    errs.append(f"{label}:invalid_column_count")
                    break
                if not row.get("word", " ").strip():
                    errs.append(f"{label}:empty_word")
                    break
                try:
                    st = float(row["start"]); en = float(row["end"])
                    if not (math.isfinite(st) and math.isfinite(en) and st >= 0 and en > st):
                        errs.append(f"{label}:bad_interval")
                        break
                except Exception:
                    errs.append(f"{label}:bad_timestamps")
                    break
                if st < prev:
                    errs.append(f"{label}:non_monotonic_start")
                    break
                prev = st
            if n < 2:
                errs.append(f"{label}:too_few_rows")
    except Exception:
        errs.append(f"{label}:unreadable_csv")


def preflight(cases_path: Path, root: Path):
    if root.is_symlink():
        v.fail("corpus_root_invalid")
    root = root.resolve(strict=True)
    cases = json.loads(cases_path.read_text(encoding="utf-8"), object_pairs_hook=v.unique_json_object)
    if not isinstance(cases, list) or not cases:
        v.fail("cases must be a non-empty JSON array")
    errs = []
    seen_hashes = set()
    splits = set()
    songs = set()
    for case in cases:
        cid = str(case.get("recording_id", "<missing>"))
        split = case.get("split")
        if split in v.SPLITS:
            splits.add(split)
        else:
            errs.append(f"{cid}:invalid_split")
        song = case.get("song_identity")
        if isinstance(song, str) and song.strip():
            songs.add(song.casefold())
        else:
            errs.append(f"{cid}:song_identity_missing")
        for field, kind in [("vocal_audio_path", "wav"), ("instrumental_audio_path", "wav"), ("lyrics_path", "txt"), ("rights_evidence_path", "bin"), ("consent_evidence_path", "bin")]:
            rel = case.get(field)
            if not isinstance(rel, str) or not rel.strip():
                errs.append(f"{cid}:{field}_missing")
                continue
            try:
                path = v.resolve_manifest_file(root, rel, f"{cid} {field}")
            except Exception:
                errs.append(f"{cid}:{field}_path_invalid")
                continue
            digest = v.sha256_file(path).lower()
            if kind == "wav":
                if digest in seen_hashes:
                    errs.append(f"{cid}:{field}_duplicate_hash")
                seen_hashes.add(digest)
                check_wav(path, f"{cid}:{field}", errs)
            if kind == "txt":
                try:
                    text = path.read_text(encoding="utf-8")
                    if not text.strip():
                        errs.append(f"{cid}:lyrics_empty")
                except Exception:
                    errs.append(f"{cid}:lyrics_not_utf8")
            if kind == "bin" and path.stat().st_size == 0:
                errs.append(f"{cid}:{field}_empty")
        anns = case.get("annotations")
        if not isinstance(anns, list) or len(anns) != 3:
            errs.append(f"{cid}:annotations_must_have_3_items")
            continue
        flags = [a["is_adjudicated"] for a in anns if isinstance(a, dict) and type(a.get("is_adjudicated")) is bool]
        if flags.count(True) != 1 or flags.count(False) != 2:
            errs.append(f"{cid}:annotation_roles_invalid")
        # Current C# validator uses case-insensitive identities.
        ids = [a['annotator_id'].casefold() for a in anns if isinstance(a, dict) and isinstance(a.get('annotator_id'), str)]
        if len(set(ids)) != 3 or any(not str(i).strip() for i in ids):
            errs.append(f"{cid}:annotator_ids_not_distinct")
        for ann in anns:
            if not isinstance(ann, dict):
                continue
            rel = ann.get("path")
            if not isinstance(rel, str) or not rel.strip():
                errs.append(f"{cid}:annotation_path_missing")
                continue
            try:
                ap = v.resolve_manifest_file(root, rel, f"{cid} annotation")
            except Exception:
                errs.append(f"{cid}:annotation_path_invalid")
                continue
            check_csv(ap, f"{cid}:annotation:{ann.get('annotator_id','?')}", errs)
    for needed in ("train", "calibration", "holdout"):
        if needed not in splits:
            errs.append(f"split_missing:{needed}")
    if len(songs) < 3:
        errs.append("songs_lt_3")
    if not errs:
        try:
            manifest = generator.build_manifest(root, cases, owner="preflight-only")
            v.validate_manifest(manifest, root)
        except (ValueError, OSError, TypeError) as exc:
            errs.append(str(exc))
    return {
        "status": "preflight_ok" if not errs else "preflight_failed",
        "caseCount": len(cases),
        "splitsPresent": sorted(splits),
        "songCount": len(songs),
        "errorCount": len(errs),
        "errors": errs[:200],
        "note": "Preflight only; not musical accuracy, trust, or 6/9 acceptance.",
    }


def main(argv=None):
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--cases", required=True)
    p.add_argument("--corpus-root", required=True)
    p.add_argument("--output")
    a = p.parse_args(argv)
    report = preflight(Path(a.cases), Path(a.corpus_root))
    rendered = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
    if a.output:
        out = Path(a.output)
        out.parent.mkdir(parents=True, exist_ok=True)
        with out.open("x", encoding="utf-8") as stream:
            stream.write(rendered)
    print(rendered, end="")
    return 0 if report["status"] == "preflight_ok" else 2


if __name__ == "__main__":
    raise SystemExit(main())
