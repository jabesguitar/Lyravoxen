#!/usr/bin/env python3
"""Unit tests for the private authorized corpus intake validator."""
import csv
import hashlib
import io
import json
import subprocess
import sys
import tempfile
import unittest
import wave
from contextlib import redirect_stderr, redirect_stdout
from pathlib import Path
from unittest import mock

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools" / "whisperx-aligner"))
import run_validation_batch as batch  # noqa: E402
import validate_corpus_intake as VALIDATOR  # noqa: E402


def write_wav(path, sample_value):
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as stream:
        stream.setnchannels(1)
        stream.setsampwidth(2)
        stream.setframerate(8000)
        stream.writeframes((int(sample_value).to_bytes(2, "little", signed=True)) * 8000)


def write_csv(path, words=("gloria", "santo"), layer="lead", start_offset=0.0):
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="") as stream:
        writer = csv.DictWriter(stream, fieldnames=VALIDATOR.CSV_FIELDS)
        writer.writeheader()
        for index, word in enumerate(words):
            writer.writerow({
                "word": word, "start": index * 0.3 + start_offset, "end": index * 0.3 + start_offset + 0.2,
                "section_id": "chorus", "occurrence_id": "chorus-1", "layer": layer
            })


class CorpusIntakeTests(unittest.TestCase):
    def test_wav_duration_requires_all_declared_pcm_frames(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "audio.wav"
            write_wav(path, 1)
            data = path.read_bytes()
            self.assertEqual(VALIDATOR.wav_duration(path, "vocal"), 1.0)
            for missing in (1, 8000):
                with self.subTest(missing=missing):
                    path.write_bytes(data[:-missing])
                    with self.assertRaisesRegex(ValueError, "truncated PCM"):
                        VALIDATOR.wav_duration(path, "vocal")

    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.cases = []
        for index, split in enumerate(("train", "dev", "holdout", "train"), start=1):
            case_id = f"case-{index}"
            vocal = self.root / f"{case_id}-vocal.wav"
            instrumental = self.root / f"{case_id}-instrumental.wav"
            lyrics = self.root / f"{case_id}-lyrics.txt"
            write_wav(vocal, 100 + index)
            write_wav(instrumental, 200 + index)
            lyrics.write_text("gloria\nsanto\n", encoding="utf-8")
            annotations = []
            for role, annotator, offset in (("annotator_a", f"person-a-{index}", 0.0),
                                             ("annotator_b", f"person-b-{index}", 0.01),
                                             ("adjudicated", f"judge-{index}", 0.02)):
                annotation = self.root / f"{case_id}-{role}.csv"
                write_csv(annotation, start_offset=offset)
                annotations.append({
                    "role": role, "annotator_id": annotator, "path": annotation.name,
                    "sha256": VALIDATOR.sha256_file(annotation)
                })
            self.cases.append({
                "case_id": case_id, "recording_id": f"recording-{index}", "split": split,
                "vocal_audio": {"path": vocal.name, "sha256": VALIDATOR.sha256_file(vocal)},
                "instrumental_audio": {"path": instrumental.name, "sha256": VALIDATOR.sha256_file(instrumental)},
                "lyrics": {"path": lyrics.name, "sha256": VALIDATOR.sha256_file(lyrics)},
                "rights": {"permission_reference": f"private-consent-{index}", "scope": "evaluation",
                           "expires_on": "2027-12-31"},
                "annotations": annotations
            })
        self.manifest = self.root / "manifest.json"
        self.write_manifest()

    def tearDown(self):
        self.temp.cleanup()

    def write_manifest(self):
        self.manifest.write_text(json.dumps({"schema_version": 1, "cases": self.cases}), encoding="utf-8")

    def test_occurrence_identity_matches_converter_whitespace_rules(self):
        descriptor = self.cases[0]["annotations"][0]
        path = self.root / descriptor["path"]

        def replace_rows(second_section, occurrence):
            path.write_text(
                "word,start,end,section_id,occurrence_id,layer\n"
                "santo,0,0.6,chorus,c1,lead\n"
                f"santo,0.3,0.8,{second_section},{occurrence},choir\n", encoding="utf-8")
            descriptor["sha256"] = VALIDATOR.sha256_file(path)
            self.write_manifest()

        replace_rows("verse", " c1 ")
        with self.assertRaisesRegex(ValueError, "multiple sections"):
            VALIDATOR.validate_manifest(self.manifest)
        replace_rows(" chorus ", "c1")
        self.assertEqual(VALIDATOR.validate_manifest(self.manifest)["case_count"], 4)

    def run_synthetic_batch(self, *, legacy=False, runs=2, on_request=None):
        model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
        environment = self.root / "environment.json"
        environment.write_text(json.dumps({
            "status": "verified_offline", "offline": True, "language": "pt",
            "device": "cpu", "alignment_model": model, "model_directory": str(self.root)
        }), encoding="utf-8")
        response = json.dumps({
            "protocol_version": 1, "status": "ok", "engine": "whisperx",
            "language_code": "pt", "alignment_model": model, "duration_seconds": 1,
            "words": [{"word": "gloria", "start": 0, "end": 0.2},
                      {"word": "santo", "start": 0.3, "end": 0.5}]
        })
        requests = []

        def worker(command, request, timeout):
            requests.append(request)
            if on_request:
                on_request(len(requests))
            return subprocess.CompletedProcess(command, 0, stdout=response), {}

        args = ["--manifest" if legacy else "--intake-manifest", str(self.manifest),
                "--python", sys.executable, "--worker", __file__, "--model-dir", str(self.root),
                "--environment-manifest", str(environment), "--output-dir", str(self.root / "results"),
                "--runs-per-case", str(runs)]
        stdout, stderr = io.StringIO(), io.StringIO()
        with mock.patch.object(batch, "run_worker", worker), redirect_stdout(stdout), redirect_stderr(stderr):
            code = batch.main(args)
        return code, requests, json.loads(stderr.getvalue() if code else stdout.getvalue())

    def test_intake_batch_maps_only_vocal_and_lyrics_and_preserves_splits(self):
        code, requests, summary = self.run_synthetic_batch()
        self.assertEqual(code, 0, summary)
        self.assertEqual(len(requests), 8)
        self.assertEqual(summary["case_count"], 4)
        self.assertEqual([row["split"] for row in summary["repeatability"]],
                         [case["split"] for case in self.cases])
        for index, case in enumerate(self.cases):
            for run in (0, 1):
                request = requests[2 * index + run]
                self.assertEqual(Path(request["audioPath"]), (self.root / case["vocal_audio"]["path"]).resolve())
                self.assertEqual(request["lyricsText"], "gloria\nsanto")
                row = summary["results"][2 * index + run]
                self.assertEqual(row["case_id"], case["case_id"])
                self.assertEqual(row["split"], case["split"])
                self.assertEqual(row["audio_sha256"], case["vocal_audio"]["sha256"])
                self.assertEqual(row["lyrics_sha256"], case["lyrics"]["sha256"])
        for marker in ("private-consent-", "person-a-", "judge-", "adjudicated.csv"):
            self.assertNotIn(marker, json.dumps([summary, requests]))
        self.assertNotIn("gloria", json.dumps(summary))

    def test_intake_batch_checks_last_case_before_first_worker(self):
        self.cases[-1]["instrumental_audio"]["sha256"] = "0" * 64
        self.write_manifest()
        code, requests, result = self.run_synthetic_batch()
        self.assertEqual((code, requests), (2, []))
        self.assertIn("SHA-256 mismatch", result["error"])
        self.assertFalse((self.root / "results").exists())

    def test_intake_batch_rejects_unusable_ids_before_running(self):
        for invalid in ("x" * 65, self.cases[0]["case_id"].upper(), "CoM1"):
            with self.subTest(case_id=invalid):
                self.cases[-1]["case_id"] = invalid
                self.write_manifest()
                code, requests, result = self.run_synthetic_batch()
                self.assertEqual((code, requests), (2, []))
                self.assertIn("case id", result["error"])

    def test_intake_batch_detects_late_change_before_using_next_case(self):
        for field in ("lyrics", "vocal_audio"):
            with self.subTest(field=field):
                path = self.root / self.cases[1][field]["path"]
                original = path.read_bytes()

                def mutate(count):
                    if count == 2:
                        path.write_bytes(original + b" ")

                try:
                    code, requests, result = self.run_synthetic_batch(on_request=mutate)
                    self.assertEqual((code, len(requests)), (2, 2))
                    self.assertIn("changed since intake", result["error"])
                finally:
                    path.write_bytes(original)

    def test_intake_stops_before_export_or_repetition_when_worker_input_changes(self):
        path = self.root / self.cases[0]["vocal_audio"]["path"]

        def mutate(count):
            if count == 1:
                write_wav(path, 999)

        code, requests, result = self.run_synthetic_batch(on_request=mutate)
        self.assertEqual((code, len(requests)), (2, 1))
        self.assertIn("audio file changed", result["error"])
        self.assertFalse(list((self.root / "results").rglob("predicted_words.csv")))

    def test_intake_batch_requires_repetitions_but_legacy_allows_one(self):
        code, requests, result = self.run_synthetic_batch(runs=1)
        self.assertEqual((code, requests), (2, []))
        self.assertIn("runs-per-case", result["error"])
        legacy = [{"id": case["case_id"], "audio": case["vocal_audio"]["path"],
                   "lyrics_file": case["lyrics"]["path"]} for case in self.cases]
        self.manifest.write_text(json.dumps({"cases": legacy}), encoding="utf-8")
        code, requests, result = self.run_synthetic_batch(legacy=True, runs=1)
        self.assertEqual((code, len(requests)), (0, 4))
        self.assertNotIn("split", result["results"][0])

    def test_accepts_multiple_cases_with_repeated_train_split_and_distinct_holdout(self):
        report = VALIDATOR.validate_manifest(self.manifest)
        self.assertEqual(report["status"], "intake_validated")
        self.assertEqual(report["case_count"], 4)
        self.assertEqual(report["holdout_case_ids"], ["case-3"])

    def test_rejects_audio_hash_mismatch(self):
        self.cases[0]["vocal_audio"]["sha256"] = "0" * 64
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "SHA-256 mismatch"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_missing_holdout_split(self):
        self.cases[2]["split"] = "train"
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "train, dev and holdout splits must all be present"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_same_pcm_with_different_wav_metadata_in_holdout(self):
        source = self.root / self.cases[0]["vocal_audio"]["path"]
        asset = self.cases[2]["vocal_audio"]
        target = self.root / asset["path"]
        data = source.read_bytes()
        chunk = b"JUNK" + (4).to_bytes(4, "little") + b"test"
        size = len(data) + len(chunk) - 8
        target.write_bytes(data[:4] + size.to_bytes(4, "little") + data[8:12] + chunk + data[12:])
        asset["sha256"] = VALIDATOR.sha256_file(target)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "duplicate audio content"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_truncation_in_second_pcm_block(self):
        path = self.root / "large.wav"
        with wave.open(str(path), "wb") as stream:
            stream.setparams((2, 2, 48000, 0, "NONE", ""))
            stream.writeframes(bytes(1048580))
        self.assertEqual(VALIDATOR.wav_duration(path, "vocal"), 262145 / 48000)
        path.write_bytes(path.read_bytes()[:-1])
        with self.assertRaisesRegex(ValueError, "truncated PCM"):
            VALIDATOR.wav_duration(path, "vocal")

    def test_rejects_duplicate_audio_content(self):
        first = self.root / self.cases[0]["vocal_audio"]["path"]
        second = self.root / self.cases[1]["vocal_audio"]["path"]
        second.write_bytes(first.read_bytes())
        self.cases[1]["vocal_audio"]["sha256"] = VALIDATOR.sha256_file(second)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "duplicate audio content"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_path_traversal(self):
        self.cases[0]["vocal_audio"]["path"] = "../outside.wav"
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "normalized relative path"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_same_person_as_two_annotators(self):
        self.cases[0]["annotations"][1]["annotator_id"] = self.cases[0]["annotations"][0]["annotator_id"]
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "must be distinct"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_missing_layer_or_occurrence_identity(self):
        annotation = self.root / self.cases[0]["annotations"][0]["path"]
        write_csv(annotation, layer="")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(annotation)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "missing lexical/identity fields"):
            VALIDATOR.validate_manifest(self.manifest)


    def test_rejects_duplicate_recording_identity(self):
        self.cases[1]["recording_id"] = self.cases[0]["recording_id"]
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "recording_id is missing or duplicated"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_identical_annotation_bytes_for_different_annotators(self):
        first = self.root / self.cases[0]["annotations"][0]["path"]
        second = self.root / self.cases[0]["annotations"][1]["path"]
        second.write_bytes(first.read_bytes())
        self.cases[0]["annotations"][1]["sha256"] = VALIDATOR.sha256_file(second)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "annotation content must be independent"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_expired_permission_reference(self):
        self.cases[0]["rights"]["expires_on"] = "2020-01-01"
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "permission reference is expired"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_invalid_permission_expiry_date(self):
        self.cases[0]["rights"]["expires_on"] = "not-a-date"
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "ISO date"):
            VALIDATOR.validate_manifest(self.manifest)


    def test_rejects_duplicate_csv_header(self):
        path = self.root / self.cases[0]["annotations"][0]["path"]
        path.write_text(
            "word,start,end,section_id,occurrence_id,occurrence_id\n"
            "gloria,0.0,0.2,chorus,chorus-1,lead\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "header must exactly match"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_extra_csv_header_column(self):
        path = self.root / self.cases[0]["annotations"][0]["path"]
        path.write_text(
            "word,start,end,section_id,occurrence_id,layer,extra\n"
            "gloria,0.0,0.2,chorus,chorus-1,lead,x\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "header must exactly match"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_extra_csv_row_value(self):
        path = self.root / self.cases[0]["annotations"][0]["path"]
        path.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            "gloria,0.0,0.2,chorus,chorus-1,lead,unexpected\n"
            "santo,0.3,0.5,chorus,chorus-1,lead\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "invalid column count"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_short_csv_row(self):
        path = self.root / self.cases[0]["annotations"][0]["path"]
        path.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            "gloria,0.0,0.2,chorus,chorus-1\n"
            "santo,0.3,0.5,chorus,chorus-1,lead\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "invalid column count"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_malformed_csv_quoting(self):
        path = self.root / self.cases[0]["annotations"][0]["path"]
        path.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            '"gloria,0.0,0.2,chorus,chorus-1,lead\n'
            "santo,0.3,0.5,chorus,chorus-1,lead\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "CSV is unreadable"):
            VALIDATOR.validate_manifest(self.manifest)

    def test_rejects_non_monotonic_or_out_of_duration_word_intervals(self):
        annotation = self.root / self.cases[0]["annotations"][0]["path"]
        annotation.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            "gloria,0.5,0.7,chorus,chorus-1,lead\n"
            "santo,0.2,0.4,chorus,chorus-1,lead\n", encoding="utf-8")
        self.cases[0]["annotations"][0]["sha256"] = VALIDATOR.sha256_file(annotation)
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "not monotonic"):
            VALIDATOR.validate_manifest(self.manifest)


if __name__ == "__main__":
    unittest.main(verbosity=2)
