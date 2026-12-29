#!/usr/bin/env python3
"""Offline tests for the JaCRC metadata indexer; not acoustic alignment validation."""
import csv
import importlib.util
import tempfile
import unittest
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools" / "whisperx-aligner" / "index_jacrc_public_pairs.py"
SPEC = importlib.util.spec_from_file_location("index_jacrc_public_pairs", SCRIPT)
INDEXER = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(INDEXER)


def write_wav(path, sample):
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as stream:
        stream.setnchannels(1)
        stream.setsampwidth(2)
        stream.setframerate(8000)
        stream.writeframes(int(sample).to_bytes(2, "little", signed=True) * 8000)


def row(filename, source="NACTA", accompaniment="yes", textgrid="1", lyrics="2"):
    return {
        "file name": filename, "source": source, "role type": "dan", "shengqiang": "xipi",
        "banshi": "yuanban", "work": "synthetic test metadata", "artist": "redacted",
        "level": "amateur", "accompaniment": accompaniment, "date": "20170408",
        "recording setting": "studio", "related score": "score-id", "note": "",
        "TextGrid": textgrid, "phrase": "yes", "phrase_ZH": "yes", "syllable": "yes",
        "phoneme": "yes", "lyrics": lyrics,
    }


class JaCRCIndexerTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.metadata = self.root / "JaCRC-recordings-info.csv"

    def tearDown(self):
        self.temp.cleanup()

    def write_metadata(self, rows):
        with self.metadata.open("w", encoding="utf-8", newline="") as stream:
            writer = csv.DictWriter(stream, fieldnames=INDEXER.REQUIRED_FIELDS, delimiter=";")
            writer.writeheader()
            writer.writerows(rows)

    def test_maps_pair_name_and_annotations_from_metadata(self):
        self.write_metadata([row("daxp-Jiao_Zhang_sheng-Hong_niang-nacta.wav")])
        report = INDEXER.build_index(self.metadata)
        pair = report["pairs"][0]
        self.assertEqual(report["status"], "metadata_indexed_audio_not_verified")
        self.assertEqual(
            pair["accompaniment_file"],
            "JaCRC-recordings/JaCRC-accompaniment-recordings/"
            "daxp-Jiao_Zhang_sheng-Hong_niang-nacta-jh.wav"
        )
        self.assertEqual(pair["rights_status"], "CC_BY_4_0_newly_created_recording")
        self.assertTrue(pair["annotations"]["phoneme"])
        self.assertFalse(report["acoustic_alignment_executed"])
        self.assertFalse(pair["gate_6_eligible"])

    def test_ignores_rows_without_accompaniment(self):
        self.write_metadata([
            row("vocal-only.wav", accompaniment=""),
            row("paired.wav", accompaniment="yes"),
        ])
        report = INDEXER.build_index(self.metadata)
        self.assertEqual(report["paired_recording_count"], 1)
        self.assertEqual(report["pairs"][0]["pair_id"], "paired")

    def test_svad_origin_requires_source_license_review(self):
        self.write_metadata([row("svad.wav", source="SVAD")])
        report = INDEXER.build_index(self.metadata)
        self.assertEqual(report["source_license_review_pair_count"], 1)
        self.assertEqual(
            report["pairs"][0]["rights_status"],
            "source_specific_license_review_required"
        )

    def test_excludes_commercial_metadata_without_audio(self):
        self.write_metadata([row("commercial-C", source="commercial")])
        with self.assertRaisesRegex(ValueError, "no accessible rows"):
            INDEXER.build_index(self.metadata)

    def test_metadata_mode_never_claims_audio_or_alignment_validation(self):
        self.write_metadata([row("paired.wav")])
        report = INDEXER.build_index(self.metadata)
        self.assertFalse(report["audio_files_verified"])
        self.assertFalse(report["acoustic_alignment_executed"])
        self.assertIn("not Brazilian Portuguese", report["limitations"][0])

    def test_audio_mode_checks_pcm_and_hashes_for_both_files(self):
        self.write_metadata([row("paired.wav")])
        vocal = self.root / "JaCRC-recordings" / "paired.wav"
        accompaniment = (
            self.root / "JaCRC-recordings" / "JaCRC-accompaniment-recordings" / "paired-jh.wav"
        )
        write_wav(vocal, 100)
        write_wav(accompaniment, 200)
        report = INDEXER.build_index(self.metadata, self.root)
        pair = report["pairs"][0]
        self.assertEqual(report["status"], "audio_files_verified")
        self.assertEqual(len(pair["vocal_audio"]["sha256"]), 64)
        self.assertEqual(len(pair["accompaniment_audio"]["sha256"]), 64)
        self.assertEqual(pair["duration_delta_seconds"], 0.0)
        self.assertTrue(report["audio_files_verified"])
        self.assertFalse(report["acoustic_alignment_executed"])

    def test_audio_mode_rejects_missing_accompaniment(self):
        self.write_metadata([row("paired.wav")])
        write_wav(self.root / "JaCRC-recordings" / "paired.wav", 100)
        with self.assertRaisesRegex(ValueError, "accompaniment: file is missing"):
            INDEXER.build_index(self.metadata, self.root)

    def test_rejects_path_traversal(self):
        self.write_metadata([row("../outside.wav")])
        with self.assertRaisesRegex(ValueError, "unsafe vocal filename"):
            INDEXER.build_index(self.metadata)

    def test_rejects_duplicate_or_incomplete_headers(self):
        self.metadata.write_text(
            "file name;file name\npaired.wav;paired.wav\n", encoding="utf-8"
        )
        with self.assertRaisesRegex(ValueError, "duplicate columns"):
            INDEXER.build_index(self.metadata)


if __name__ == "__main__":
    unittest.main(verbosity=2)
