#!/usr/bin/env python3
"""Fail-closed validator mirroring C# AuthorizedSingingCorpusManifestValidator/Json rules."""
from __future__ import annotations
import argparse, hashlib, json, os, re
from datetime import datetime
from pathlib import Path
from typing import Any

HEX_SHA256 = re.compile(r"^[0-9a-fA-F]{64}$")
SPLITS = {"train", "calibration", "holdout"}
MANIFEST_KEYS = {"schemaVersion", "languageTag", "owner", "createdAtUtc", "recordings"}
RECORDING_KEYS = {"recordingId", "songIdentity", "arrangementIdentity", "relativeVocalAudioPath", "vocalAudioSha256", "relativeInstrumentalAudioPath", "instrumentalAudioSha256", "relativeLyricsPath", "lyricsSha256", "rightsReference", "consentReference", "split", "annotations", "rightsEvidencePath", "rightsEvidenceSha256", "consentEvidencePath", "consentEvidenceSha256"}
ANNOTATION_KEYS = {"annotatorId", "annotationRevision", "relativePath", "sha256", "isAdjudicated"}


def fail(msg: str):
    raise ValueError(msg)


def is_sha256(v: Any) -> bool:
    return isinstance(v, str) and HEX_SHA256.fullmatch(v) is not None


def unique_json_object(pairs):
    out = {}
    for k, v in pairs:
        if k in out:
            fail("manifest contains duplicate JSON members")
        out[k] = v
    return out


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as s:
        for chunk in iter(lambda: s.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def reject_unknown(obj: dict[str, Any], allowed: set[str], label: str):
    extra = sorted(set(obj) - allowed)
    if extra:
        fail(f"{label}_unknown_fields:{','.join(extra)}")


def resolve_manifest_file(root: Path, relative: str, label: str) -> Path:
    if not isinstance(relative, str) or not relative.strip():
        fail(f"{label}: path is required")
    if Path(relative).is_absolute():
        fail(f"{label}: absolute path is not allowed")
    norm = relative.replace("\\", "/")
    segs = norm.split("/")
    if any(s in ("", ".", "..") for s in segs) or any(":" in s for s in segs):
        fail(f"{label}: path traversal/invalid")
    for s in segs:
        if any(ch in '<>:"|?*' for ch in s) or any(ord(ch) < 32 for ch in s):
            fail(f"{label}: invalid chars")
    base = root.resolve(strict=True)
    cur = base
    for s in segs:
        cur = cur / s
        if cur.exists() and cur.is_symlink():
            fail(f"{label}: symlink/reparse rejected")
    full = (base / Path(*segs)).resolve(strict=True)
    try:
        full.relative_to(base)
    except Exception:
        fail(f"{label}: escapes root")
    if not full.is_file():
        fail(f"{label}: missing")
    return full


def validate_manifest(manifest: dict[str, Any], root: Path) -> dict[str, Any]:
    if not isinstance(manifest, dict):
        fail("manifest must be object")
    reject_unknown(manifest, MANIFEST_KEYS, "manifest")
    schema = manifest.get("schemaVersion")
    if type(schema) is not int or schema not in (1, 2):
        fail("schema_version_unsupported")
    if manifest.get("languageTag") != "pt-BR":
        fail("language_must_be_pt_br")
    owner = manifest.get("owner")
    created = manifest.get("createdAtUtc")
    if not isinstance(owner, str) or not owner.strip() or not isinstance(created, str) or not created.strip():
        fail("manifest_owner_or_date_missing")
    try:
        datetime.fromisoformat(created.replace("Z", "+00:00"))
    except Exception:
        fail("manifest_owner_or_date_missing")
    recordings = manifest.get("recordings")
    if not isinstance(recordings, list) or len(recordings) < 3:
        fail("minimum_three_recordings_required")
    if root.is_symlink():
        fail("corpus_root_invalid")
    root = root.resolve(strict=True)
    if not root.is_dir():
        fail("corpus_root_invalid")
    ids = set()
    song_splits = {}
    paths = {}
    hashes = set()
    evidence_paths = {}
    evidence_hashes = set()
    for item in recordings:
        if not isinstance(item, dict):
            fail("recording_entry_null")
        reject_unknown(item, RECORDING_KEYS, "recording")
        rid = item.get("recordingId")
        song = item.get("songIdentity")
        arr = item.get("arrangementIdentity")
        if not isinstance(rid, str) or not rid.strip() or rid in ids or not isinstance(song, str) or not song.strip() or not isinstance(arr, str) or not arr.strip():
            fail("recording_identity_invalid_or_duplicate")
        ids.add(rid)
        split = item.get("split")
        if split not in SPLITS:
            fail("recording_split_invalid")
        prev = song_splits.get(song.casefold())
        if prev is not None and prev != split:
            fail("song_identity_leaks_across_splits")
        song_splits[song.casefold()] = split
        if not isinstance(item.get("rightsReference"), str) or not item["rightsReference"].strip() or not isinstance(item.get("consentReference"), str) or not item["consentReference"].strip():
            fail("rights_or_consent_reference_missing")
        anns = item.get("annotations")
        if not isinstance(anns, list):
            fail("annotations_missing")
        ann_ids = set()
        adjud = 0
        indep = 0
        for ann in anns:
            if not isinstance(ann, dict):
                fail("annotation_identity_or_hash_invalid")
            reject_unknown(ann, ANNOTATION_KEYS, "annotation")
            aid = ann.get("annotatorId")
            rev = ann.get("annotationRevision")
            ash = ann.get("sha256")
            if not isinstance(aid, str) or not aid.strip() or not isinstance(rev, str) or not rev.strip() or not is_sha256(ash):
                fail("annotation_identity_or_hash_invalid")
            # Current C# validator uses OrdinalIgnoreCase.
            if aid.casefold() in ann_ids or type(ann.get("isAdjudicated")) is not bool:
                fail("annotation_identity_or_hash_invalid")
            ann_ids.add(aid.casefold())
            if ann.get("isAdjudicated") is True:
                adjud += 1
            else:
                indep += 1
        if indep < 2 or adjud != 1:
            fail("two_independent_annotations_and_one_adjudication_required")

        def check(rel, expected, label, permission=False):
            if not isinstance(rel, str) or not rel.strip() or not is_sha256(expected):
                fail(f"{label}_path_or_hash_invalid")
            full = resolve_manifest_file(root, rel, label)
            key = str(full).lower() if os.name == "nt" else str(full)
            actual = sha256_file(full).lower()
            if actual != str(expected).lower():
                fail(f"{label}_hash_mismatch")
            if permission:
                if key in paths:
                    fail("corpus_asset_path_reused")
                if full.stat().st_size == 0:
                    fail(f"{label}_asset_empty")
                if actual in hashes:
                    fail(f"{label}_duplicate_content_hash")
                evidence_paths[key] = label
                evidence_hashes.add(actual)
            else:
                if key in evidence_paths or key in paths:
                    fail("corpus_asset_path_reused")
                if actual in evidence_hashes or actual in hashes:
                    fail(f"{label}_duplicate_content_hash")
                paths[key] = label
                hashes.add(actual)
            if label == "lyrics":
                try:
                    text = full.read_text(encoding="utf-8")
                except Exception:
                    fail("lyrics_asset_unreadable")
                if not text.strip():
                    fail("lyrics_asset_empty")

        check(item.get("relativeVocalAudioPath"), item.get("vocalAudioSha256"), "vocal")
        check(item.get("relativeInstrumentalAudioPath"), item.get("instrumentalAudioSha256"), "instrumental")
        check(item.get("relativeLyricsPath"), item.get("lyricsSha256"), "lyrics")
        for ann in anns:
            check(ann.get("relativePath"), ann.get("sha256"), "annotation")
        rights_present = any(isinstance(item.get(k), str) and item[k].strip() for k in ("rightsEvidencePath", "rightsEvidenceSha256", "consentEvidencePath", "consentEvidenceSha256"))
        if schema >= 2:
            for k in ("rightsEvidencePath", "rightsEvidenceSha256", "consentEvidencePath", "consentEvidenceSha256"):
                if k.endswith("Sha256"):
                    if not is_sha256(item.get(k)):
                        fail("rights_consent_evidence_binding_missing")
                else:
                    if not isinstance(item.get(k), str) or not item[k].strip():
                        fail("rights_consent_evidence_binding_missing")
        if rights_present or schema >= 2:
            check(item.get("rightsEvidencePath"), item.get("rightsEvidenceSha256"), "rights_evidence", permission=True)
            check(item.get("consentEvidencePath"), item.get("consentEvidenceSha256"), "consent_evidence", permission=True)
    if len(song_splits) < 3:
        fail("three_distinct_song_identities_required")
    for sp in SPLITS:
        if sp not in song_splits.values():
            fail("partition_missing_" + sp)
    return {"status": "authorized_manifest_validated", "schemaVersion": schema, "recordingCount": len(recordings), "splits": sorted(set(song_splits.values())), "note": "Structural/hash/partition validation only. Not musical accuracy, not trust, not acoustic acceptance."}


def validate_manifest_file(manifest_path: Path, corpus_root: Path):
    manifest = json.loads(Path(manifest_path).read_text(encoding="utf-8"), object_pairs_hook=unique_json_object)
    return validate_manifest(manifest, Path(corpus_root))


def main(argv=None):
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--manifest", required=True)
    p.add_argument("--corpus-root", required=True)
    p.add_argument("--output")
    a = p.parse_args(argv)
    try:
        report = validate_manifest_file(Path(a.manifest), Path(a.corpus_root))
        rendered = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
        if a.output:
            out = Path(a.output)
            out.parent.mkdir(parents=True, exist_ok=True)
            with out.open("x", encoding="utf-8") as stream:
                stream.write(rendered)
        print(rendered, end="")
        return 0
    except Exception as e:
        print(f"AUTHORIZED MANIFEST REJECTED: {e}")
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
