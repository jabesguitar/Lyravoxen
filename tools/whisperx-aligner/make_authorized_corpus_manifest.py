#!/usr/bin/env python3
"""Build private AuthorizedSingingCorpusManifest JSON (C# shape). Fail-closed, local-only."""
from __future__ import annotations
import argparse, json, wave
from datetime import datetime, timezone
from pathlib import Path
from typing import Any
import validate_authorized_corpus_manifest as v

SPLITS = {"train", "calibration", "holdout"}


def req(cid: str, obj: dict[str, Any], field: str) -> str:
    val = obj.get(field)
    if not isinstance(val, str) or not val.strip():
        v.fail(f"{cid}: {field} is required")
    return val.strip()


def wav_ok(path: Path, label: str) -> None:
    try:
        with wave.open(str(path), "rb") as a:
            if a.getnframes() <= 0 or a.getframerate() <= 0 or a.getnchannels() <= 0 or a.getsampwidth() not in (1, 2, 3, 4) or a.getcomptype() != "NONE":
                v.fail(f"{label}: invalid PCM WAV")
    except Exception as ex:
        v.fail(f"{label}: unreadable PCM WAV ({ex.__class__.__name__})")


def asset(root: Path, rel: str, label: str, *, wav: bool = False) -> dict[str, str]:
    p = v.resolve_manifest_file(root, rel, label)
    if wav:
        wav_ok(p, label)
    return {"path": Path(rel).as_posix(), "sha256": v.sha256_file(p)}


def load_cases(path: Path) -> list[dict[str, Any]]:
    data = json.loads(path.read_text(encoding="utf-8"), object_pairs_hook=v.unique_json_object)
    if not isinstance(data, list) or not data:
        v.fail("cases must be a non-empty JSON array")
    return data


def build_manifest(root: Path, cases: list[dict[str, Any]], *, owner: str, language_tag: str = "pt-BR", schema_version: int = 2) -> dict[str, Any]:
    root = root.resolve(strict=True)
    if not owner.strip():
        v.fail("owner is required")
    if language_tag != "pt-BR":
        v.fail("languageTag must be pt-BR")
    if schema_version not in (1, 2):
        v.fail("schemaVersion must be 1 or 2")
    seen: set[str] = set()
    recordings = []
    for case in cases:
        if not isinstance(case, dict):
            v.fail("case entry must be an object")
        rid = req("case", case, "recording_id")
        if rid in seen:
            v.fail(f"{rid}: duplicate recording_id")
        seen.add(rid)
        split = req(rid, case, "split")
        if split not in SPLITS:
            v.fail(f"{rid}: split must be train, calibration or holdout")
        vocal = asset(root, req(rid, case, "vocal_audio_path"), f"{rid} vocal_audio", wav=True)
        inst = asset(root, req(rid, case, "instrumental_audio_path"), f"{rid} instrumental_audio", wav=True)
        lyrics = asset(root, req(rid, case, "lyrics_path"), f"{rid} lyrics")
        anns = case.get("annotations")
        if not isinstance(anns, list) or len(anns) != 3:
            v.fail(f"{rid}: exactly 3 annotations required")
        out_anns = []
        for ann in anns:
            if not isinstance(ann, dict):
                v.fail(f"{rid}: annotation must be object")
            ap = req(rid, ann, "path")
            role = ann.get("annotator_id", "annotation")
            out_anns.append({
                "annotatorId": req(rid, ann, "annotator_id"),
                "annotationRevision": req(rid, ann, "annotation_revision"),
                "relativePath": Path(ap).as_posix(),
                "sha256": v.sha256_file(v.resolve_manifest_file(root, ap, f"{rid} annotation {role}")),
                "isAdjudicated": bool(ann.get("is_adjudicated")),
            })
        rec: dict[str, Any] = {
            "recordingId": rid,
            "songIdentity": req(rid, case, "song_identity"),
            "arrangementIdentity": req(rid, case, "arrangement_identity"),
            "relativeVocalAudioPath": vocal["path"],
            "vocalAudioSha256": vocal["sha256"],
            "relativeInstrumentalAudioPath": inst["path"],
            "instrumentalAudioSha256": inst["sha256"],
            "relativeLyricsPath": lyrics["path"],
            "lyricsSha256": lyrics["sha256"],
            "rightsReference": req(rid, case, "rights_reference"),
            "consentReference": req(rid, case, "consent_reference"),
            "split": split,
            "annotations": out_anns,
        }
        if schema_version >= 2:
            rights_ev = asset(root, req(rid, case, "rights_evidence_path"), f"{rid} rights_evidence")
            consent_ev = asset(root, req(rid, case, "consent_evidence_path"), f"{rid} consent_evidence")
            rec.update({
                "rightsEvidencePath": rights_ev["path"],
                "rightsEvidenceSha256": rights_ev["sha256"],
                "consentEvidencePath": consent_ev["path"],
                "consentEvidenceSha256": consent_ev["sha256"],
            })
        recordings.append(rec)
    return {
        "schemaVersion": schema_version,
        "languageTag": language_tag,
        "owner": owner.strip(),
        "createdAtUtc": datetime.now(timezone.utc).replace(microsecond=0).isoformat().replace("+00:00", "Z"),
        "recordings": recordings,
    }


def main(argv=None):
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--corpus-root", required=True)
    p.add_argument("--cases", required=True)
    p.add_argument("--owner", required=True)
    p.add_argument("--language-tag", default="pt-BR")
    p.add_argument("--schema-version", type=int, default=2, choices=[1, 2])
    p.add_argument("--output", required=True)
    p.add_argument("--force", action="store_true")
    p.add_argument("--dry-run", action="store_true")
    a = p.parse_args(argv)
    out = Path(a.output)
    if out.exists() and not a.force:
        v.fail("output exists (use --force)")
    manifest = build_manifest(Path(a.corpus_root), load_cases(Path(a.cases)), owner=a.owner, language_tag=a.language_tag, schema_version=a.schema_version)
    rendered = json.dumps(manifest, ensure_ascii=False, indent=2) + "\n"
    tmp = out.with_suffix(out.suffix + ".tmp")
    tmp.parent.mkdir(parents=True, exist_ok=True)
    tmp.write_text(rendered, encoding="utf-8")
    try:
        report = v.validate_manifest_file(tmp, Path(a.corpus_root))
        if a.dry_run:
            tmp.unlink(missing_ok=True)
        else:
            tmp.replace(out)
    except Exception:
        if tmp.exists():
            tmp.unlink()
        raise
    print(json.dumps({"status": "ok", "schemaVersion": report["schemaVersion"], "recordingCount": report["recordingCount"], "splits": report["splits"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
