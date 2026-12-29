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
import verify_model  # noqa: E402
import annotations_to_json as converter  # noqa: E402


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
    def test_csharp_manifest_tools_regressions(self):
        result = subprocess.run([sys.executable, "-B", str(ROOT / "tests" / "validate_authorized_corpus_manifest_tests.py")], cwd=ROOT, capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_verify_model_rejects_manifest_inside_model_cache_before_loading(self):
        model = self.root / "models"
        output = model / "nested" / "environment.json"
        args = ["verify_model.py", "--model-dir", str(model), "--offline",
                "--hash-model-files", "--manifest-output", str(output)]
        with mock.patch.object(sys, "argv", args), redirect_stderr(io.StringIO()) as stderr:
            self.assertEqual(verify_model.main(), 2)
        self.assertIn("outside the model directory", stderr.getvalue())
        self.assertFalse(model.exists())
        self.assertFalse(output.exists())

    def test_verify_model_manifest_destination_allows_external_refresh(self):
        model = self.root / "models"
        model.mkdir()
        output = self.root / "environment.json"
        output.write_text("previous", encoding="utf-8")
        verify_model.validate_manifest_destination(model, output)
        verify_model.validate_manifest_destination(model, None)
        with self.assertRaisesRegex(ValueError, "outside the model directory"):
            verify_model.validate_manifest_destination(model, model)
        with self.assertRaisesRegex(ValueError, "outside the model directory"):
            verify_model.validate_manifest_destination(model, model / ".." / "models" / "environment.json")
        self.assertEqual(output.read_text(encoding="utf-8"), "previous")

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

    def write_manifest(self, **metadata):
        self.manifest.write_text(json.dumps({"schema_version": 1, "cases": self.cases, **metadata}), encoding="utf-8")

    def test_legacy_evaluator_rejects_ambiguous_json_and_large_lcs(self):
        path = self.root / "legacy.json"
        cli = ROOT / "tools" / "whisperx-aligner" / "evaluate_alignment.py"
        row = {"word": "santo", "start": 0.1, "end": 0.5}
        valid = {"reference": [row], "predicted": [row]}
        def run(raw, *extra):
            path.write_text(raw, encoding="utf-8")
            return subprocess.run([sys.executable, "-B", str(cli), str(path), *extra],
                                  capture_output=True, text=True)
        raw = json.dumps(valid)
        result = run(raw)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(json.loads(result.stdout)["counts"]["matched_words"], 1)
        result = run(raw.replace('"word": "santo"', '"word":"gloria", "word":"santo"', 1))
        self.assertEqual(result.returncode, 2, result.stderr)
        self.assertIn("duplicate JSON members", result.stderr)
        result = run(json.dumps({"reference": [row] * 1500, "predicted": [row] * 1500}))
        self.assertEqual(result.returncode, 2, result.stderr)
        self.assertIn("LCS cell limit", result.stderr)
        report = self.root / "legacy-report.json"
        result = run(raw, "--output", str(report))
        self.assertEqual(result.returncode, 0, result.stderr)
        previous = report.read_bytes()
        self.assertEqual(run(raw, "--output", str(report)).returncode, 2)
        self.assertEqual(report.read_bytes(), previous)
        self.assertEqual(run(raw, "--output", str(path)).returncode, 2)
        self.assertEqual(path.read_text(encoding="utf-8"), raw)

    def test_converter_eaf_rejects_ambiguous_tiers_and_values(self):
        path = self.root / "words.eaf"
        valid = (
            '<ANNOTATION_DOCUMENT><TIME_ORDER>'
            '<TIME_SLOT TIME_SLOT_ID="t1" TIME_VALUE="100"/>'
            '<TIME_SLOT TIME_SLOT_ID="t2" TIME_VALUE="500"/>'
            '</TIME_ORDER><TIER TIER_ID="words"><ANNOTATION>'
            '<ALIGNABLE_ANNOTATION ANNOTATION_ID="a1" TIME_SLOT_REF1="t1" TIME_SLOT_REF2="t2">'
            '<ANNOTATION_VALUE>santo</ANNOTATION_VALUE>'
            '</ALIGNABLE_ANNOTATION></ANNOTATION></TIER></ANNOTATION_DOCUMENT>'
        )
        path.write_text(valid, encoding="utf-8")
        self.assertEqual(converter.read_words(path, "reference", "words"),
                         [{"word": "santo", "start": 0.1, "end": 0.5}])
        for raw, reason in (
            (valid.replace("</ANNOTATION_DOCUMENT>", '<TIER TIER_ID="words"/></ANNOTATION_DOCUMENT>'),
             "duplicate TIER_ID"),
            (valid.replace("</ANNOTATION_VALUE>", "</ANNOTATION_VALUE><ANNOTATION_VALUE>gloria</ANNOTATION_VALUE>"),
             "exactly one ANNOTATION_VALUE"),
            (valid.replace("<ANNOTATION_VALUE>santo</ANNOTATION_VALUE>", ""),
             "exactly one ANNOTATION_VALUE"),
        ):
            with self.subTest(reason=reason):
                path.write_text(raw, encoding="utf-8")
                with self.assertRaisesRegex(ValueError, reason):
                    converter.read_words(path, "reference", "words")

    def test_converter_rejects_malformed_csv_quoting(self):
        path = self.root / "malformed-words.csv"
        path.write_text('word,start,end\n"santo"x,0.1,0.5\n', encoding="utf-8")
        with self.assertRaises(csv.Error):
            converter.read_words(path, "reference")
        good = self.root / "good-words.csv"
        write_csv(good)
        out, err = io.StringIO(), io.StringIO()
        with redirect_stdout(out), redirect_stderr(err):
            code = converter.main([str(path), str(good)])
        self.assertEqual(code, 2)
        self.assertEqual(json.loads(err.getvalue())["status"], "invalid_input")

    def test_converter_export_preserves_inputs_and_previous_report(self):
        reference = self.root / "reference-words.csv"
        predicted = self.root / "predicted-words.csv"
        write_csv(reference)
        write_csv(predicted)
        original = {p: p.read_bytes() for p in (reference, predicted)}
        report = self.root / "evaluation-input.json"

        def run(destination):
            out, err = io.StringIO(), io.StringIO()
            with redirect_stdout(out), redirect_stderr(err):
                code = converter.main([str(reference), str(predicted),
                                       "--output", str(destination)])
            return code, json.loads(err.getvalue() if code else out.getvalue())

        for destination in (reference, predicted):
            with self.subTest(destination=destination.name):
                self.assertEqual(run(destination)[0], 2)
                self.assertEqual(destination.read_bytes(), original[destination])
        code, payload = run(report)
        self.assertEqual(code, 0, payload)
        self.assertEqual(json.loads(report.read_text(encoding="utf-8")), payload)
        previous = report.read_bytes()
        self.assertEqual(run(report)[0], 2)
        self.assertEqual(report.read_bytes(), previous)

    def test_converter_rejects_ambiguous_csv_columns_and_rows(self):
        path = self.root / "converter-words.csv"
        for contents, reason in (
            ("word,start,end,start\nsanto,0.1,0.5,0.2\n", "duplicate column"),
            ("word,start,end,layer\nsanto,0.1,0.5\n", "column count"),
            ("word,start,end\nsanto,0.1,0.5,extra\n", "column count"),
        ):
            with self.subTest(reason=reason, contents=contents):
                path.write_text(contents, encoding="utf-8")
                with self.assertRaisesRegex(ValueError, reason):
                    converter.read_words(path, "reference")
        path.write_text("word,start,end,score,layer\nsanto,0.1,0.5,,lead\n",
                        encoding="utf-8")
        self.assertEqual(converter.read_words(path, "reference"),
                         [{"word": "santo", "start": 0.1, "end": 0.5, "layer": "lead"}])

    def test_review_rejects_duplicate_summary_members_before_binding(self):
        args = self.evaluation_inputs()
        path = self.root / "results/batch_summary.json"
        original = path.read_text(encoding="utf-8")
        predicted = converter.read_words(self.root / "reviewed.csv", "predicted")
        for raw in (
            original.replace("{", '{"status":"failed",', 1),
            original.replace('"case_id":', '"case_id":"wrong", "case_id":', 1),
        ):
            self.assertNotEqual(raw, original)
            path.write_text(raw, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "duplicate JSON members"):
                converter.check_review(path, "case-1", 1, args[0], predicted)
        path.write_text(original, encoding="utf-8")
        self.assertEqual(converter.check_review(path, "case-1", 1, args[0], predicted)["split"], "train")

    def test_manifest_rejects_duplicate_json_members_at_any_depth(self):
        raw = self.manifest.read_text(encoding="utf-8")
        for ambiguous in (raw.replace('"schema_version": 1', '"schema_version": 1, "schema_version": 1', 1),
                          raw.replace('"split": "train"', '"split": "holdout", "split": "train"', 1)):
            self.assertNotEqual(ambiguous, raw)
            self.manifest.write_text(ambiguous, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "duplicate JSON members"):
                VALIDATOR.validate_manifest(self.manifest)
        self.manifest.write_text(raw, encoding="utf-8")
        self.assertEqual(VALIDATOR.validate_manifest(self.manifest)["case_count"], 4)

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

    def run_synthetic_batch(self, *, legacy=False, runs=2, on_request=None, fingerprints=None,
                            require_hashes=False, require_songs=False, require_gate6=False):
        model_dir = self.root / "model"
        model_dir.mkdir(exist_ok=True)
        worker_path = self.root / "worker.py"
        if not worker_path.exists():
            worker_path.write_bytes(b"# fixture")
        model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
        environment = self.root / "environment.json"
        environment.write_text(json.dumps({
            "status": "verified_offline", "offline": True, "language": "pt",
            "device": "cpu", "alignment_model": model, "model_directory": str(model_dir),
            **(fingerprints or {})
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
                "--python", sys.executable, "--worker", str(worker_path), "--model-dir", str(model_dir),
                "--environment-manifest", str(environment), "--output-dir", str(self.root / "results"),
                "--runs-per-case", str(runs)]
        if require_hashes:
            args.append("--require-runtime-hashes")
        if require_songs:
            args.append("--require-song-identities")
        if require_gate6:
            args.append("--require-gate6-evidence")
        stdout, stderr = io.StringIO(), io.StringIO()
        with mock.patch.object(batch, "run_worker", worker), redirect_stdout(stdout), redirect_stderr(stderr):
            code = batch.main(args)
        return code, requests, json.loads(stderr.getvalue() if code else stdout.getvalue())

    def synthetic_fingerprints(self):
        model_dir = self.root / "model"
        model_dir.mkdir(exist_ok=True)
        (model_dir / "weights.bin").write_bytes(b"test-weights")
        worker = self.root / "worker.py"
        worker.write_bytes(b"# fixture")
        digest, count, size = verify_model.directory_fingerprint(model_dir)
        return {"model_directory_sha256": digest, "model_file_count": count,
                "model_total_bytes": size, "worker_script_sha256": verify_model.file_sha256(worker)}

    def test_runtime_rejects_declared_fingerprints_before_first_call(self):
        for field, value in (("model_directory_sha256", "0" * 64),
                             ("worker_script_sha256", "f" * 64),
                             ("model_file_count", 2), ("model_total_bytes", 1),
                             ("model_file_count", True), ("model_total_bytes", 12.0)):
            with self.subTest(field=field, value=value):
                hashes = self.synthetic_fingerprints()
                hashes[field] = value
                code, requests, result = self.run_synthetic_batch(fingerprints=hashes)
                self.assertEqual((code, len(requests)), (2, 0))
                self.assertIn(field, result["error"])
                self.assertFalse((self.root / "results").exists())

    def test_runtime_requires_complete_model_metadata_and_optional_strict_mode(self):
        hashes = self.synthetic_fingerprints()
        for field in ("model_total_bytes", "model_file_count", "model_directory_sha256"):
            with self.subTest(missing=field):
                partial = {k: v for k, v in hashes.items() if k != field}
                code, requests, result = self.run_synthetic_batch(fingerprints=partial)
                self.assertEqual((code, len(requests)), (2, 0))
                self.assertIn(field, result["error"])
        for partial in ({}, {"worker_script_sha256": hashes["worker_script_sha256"]},
                        {k: v for k, v in hashes.items() if k != "worker_script_sha256"}):
            code, requests, _ = self.run_synthetic_batch(fingerprints=partial, require_hashes=True)
            self.assertEqual((code, len(requests)), (2, 0))
        code, requests, result = self.run_synthetic_batch(fingerprints=hashes, require_hashes=True)
        self.assertEqual((code, len(requests)), (0, 8))
        self.assertEqual(result["runtime_hash_checks"], {"model": True, "worker": True})

    def test_runtime_detects_same_length_change_during_batch(self):
        for path, replacement, field in ((self.root / "worker.py", b"# altered", "worker_script_sha256"),
                                         (self.root / "model" / "weights.bin", b"TEST-weights", "model_directory_sha256")):
            with self.subTest(field=field):
                hashes = self.synthetic_fingerprints()
                self.assertEqual(path.stat().st_size, len(replacement))

                def change_at_end(count):
                    if count == 8:
                        path.write_bytes(replacement)

                code, requests, result = self.run_synthetic_batch(fingerprints=hashes, on_request=change_at_end)
                self.assertEqual((code, len(requests)), (2, 8))
                self.assertIn(field, result["error"])
                self.assertFalse((self.root / "results" / "batch_summary.json").exists())

    def test_runtime_worker_only_check_stops_before_next_repetition(self):
        hashes = self.synthetic_fingerprints()
        worker_only = {"worker_script_sha256": hashes["worker_script_sha256"]}

        def mutate_worker(count):
            if count == 1:
                (self.root / "worker.py").write_bytes(b"# altered")

        code, requests, result = self.run_synthetic_batch(fingerprints=worker_only, on_request=mutate_worker)
        self.assertEqual((code, len(requests)), (2, 1))
        self.assertIn("worker_script_sha256", result["error"])

    def test_strict_batch_does_not_mix_a_previous_summary_with_partial_outputs(self):
        hashes = self.synthetic_fingerprints()
        previous = self.root / "results" / "batch_summary.json"
        previous.parent.mkdir()
        previous.write_text('{"status": "completed"}', encoding="utf-8")
        code, requests, result = self.run_synthetic_batch(fingerprints=hashes, require_hashes=True)
        self.assertEqual((code, len(requests)), (2, 0))
        self.assertIn("empty output", result["error"])
        self.assertEqual(previous.read_text(encoding="utf-8"), '{"status": "completed"}')
        self.assertEqual(list(previous.parent.iterdir()), [previous])

    def test_case_bound_review_preserves_prediction_and_reference(self):
        second = self.root / "case-2-adjudicated.csv"
        write_csv(second, start_offset=0.18)
        self.cases[1]["annotations"][2]["sha256"] = VALIDATOR.sha256_file(second)
        self.write_manifest()
        code, _, summary = self.run_synthetic_batch()
        self.assertEqual(code, 0, summary)
        root = self.root / "results"
        original = root / "case-1/run_01/predicted_words.csv"
        reviewed = self.root / "reviewed.csv"
        with original.open(encoding="utf-8", newline="") as stream:
            rows = [dict(row, section_id="verse", occurrence_id="v1", layer="lead")
                    for row in csv.DictReader(stream)]

        def check(data, reference="case-1-adjudicated.csv", run="1"):
            with reviewed.open("w", encoding="utf-8", newline="") as stream:
                writer = csv.DictWriter(stream, fieldnames=rows[0].keys())
                writer.writeheader()
                writer.writerows(data)
            out, err = io.StringIO(), io.StringIO()
            with redirect_stdout(out), redirect_stderr(err):
                code = converter.main([str(self.root / reference), str(reviewed),
                                       "--batch-summary", str(root / "batch_summary.json"),
                                       "--case-id", "case-1", "--run", run])
            return code, json.loads(err.getvalue() if code else out.getvalue())

        code, converted = check(rows)
        self.assertEqual(code, 0, converted)
        self.assertEqual(converted["source"]["split"], "train")
        self.assertEqual(converted["source"]["predicted_sha256"], VALIDATOR.sha256_file(original))
        self.assertEqual(check(rows, second.name)[0], 2)
        self.assertEqual(check(rows, run="3")[0], 2)
        self.assertEqual(check(rows[:1])[0], 2)
        self.assertEqual(check(rows[::-1])[0], 2)
        for field, value in (("word", "new"), ("start", "0.02"), ("end", "0.19"),
                             ("score", "0.9"), ("layer", "")):
            with self.subTest(field=field):
                self.assertEqual(check([{**rows[0], field: value}, rows[1]])[0], 2)
        original.write_bytes(original.read_bytes() + b"\n")
        self.assertEqual(check(rows)[0], 2)

    def evaluation_inputs(self):
        code, _, summary = self.run_synthetic_batch()
        self.assertEqual(code, 0, summary)
        reference = self.root / "case-1-adjudicated.csv"
        reviewed = self.root / "reviewed.csv"
        write_csv(reviewed)
        return [reference, "--batch-summary", self.root / "results/batch_summary.json",
                "--reviewed-csv", reviewed, "--case-id", "case-1", "--run", "1"]

    def evaluate_review(self, args, expected=0):
        cli = ROOT / "tools" / "whisperx-aligner" / "evaluate_alignment.py"
        result = subprocess.run([sys.executable, "-B", cli, *args], capture_output=True, text=True)
        self.assertEqual(result.returncode, expected, result.stderr)
        for marker in ("gloria", "santo", "chorus", "lead", "case-1", "reviewed.csv",
                       "adjudicated.csv", self.root.name):
            self.assertNotIn(marker, result.stdout + result.stderr)
        if expected:
            self.assertFalse(result.stdout)
            self.assertEqual(json.loads(result.stderr)["status"], "invalid_input")
            return
        self.assertFalse(result.stderr)
        return json.loads(result.stdout)

    def test_direct_review_reports_aggregate_only_and_preserves_identity_matching(self):
        args = self.evaluation_inputs()
        output = self.root / "aggregate.json"
        report = self.evaluate_review([*args, "--tolerance-ms", "15", "--output", output])
        self.assertEqual(report, json.loads(output.read_text(encoding="utf-8")))
        self.assertEqual(set(report), {"status", "split", "run", "counts", "metrics"})
        self.assertEqual((report["status"], report["split"], report["run"]), ("measured", "train", 1))
        self.assertEqual(report["counts"]["matched_words"], 2)
        self.assertEqual(report["metrics"]["midpoint"]["median_absolute_error_ms"], 20)
        self.assertEqual(report["metrics"]["within_tolerance_words"], 0)
        write_csv(self.root / "reviewed.csv", layer="different-private-layer")
        report = self.evaluate_review(args)
        self.assertEqual(report["status"], "no_matches")
        self.assertEqual(report["counts"]["omitted_reference_words"], 2)
        self.assertIsNone(report["metrics"]["midpoint"]["median_absolute_error_ms"])
        self.assertIsNone(report["metrics"]["midpoint"]["max_absolute_error_ms"])

    def test_review_rejects_inconsistent_case_run_table(self):
        args = self.evaluation_inputs()
        path = self.root / "results/batch_summary.json"
        original = path.read_text(encoding="utf-8")
        predicted = converter.read_words(self.root / "reviewed.csv", "predicted")

        def check(summary):
            path.write_text(json.dumps(summary), encoding="utf-8")
            return converter.check_review(path, "case-1", 1, args[0], predicted)

        summary = json.loads(original)
        summary["results"][0]["split"] = "holdout"
        path.write_text(json.dumps(summary), encoding="utf-8")
        self.evaluate_review(args, 2)
        for field, value in (("split", "dev"), ("run", 1), ("run", True), ("run", 3),
                             ("audio_sha256", "a" * 64), ("lyrics_sha256", "b" * 64),
                             ("adjudicated_sha256", "c" * 64), ("status", "failed")):
            with self.subTest(field=field, value=value), self.assertRaises(ValueError):
                summary = json.loads(original)
                summary["results"][1][field] = value
                check(summary)
        for table in ("results", "repeatability"):
            summary = json.loads(original)
            summary[table].pop()
            with self.subTest(missing=table), self.assertRaises(ValueError):
                check(summary)
        summary = json.loads(original)
        summary["repeatability"][0]["split"] = "dev"
        with self.assertRaises(ValueError):
            check(summary)
        for field, value in (("baseline_run", True), ("comparison_run", 1),
                             ("reference_words", 0), ("comparison_words", 3)):
            with self.subTest(field=field), self.assertRaises(ValueError):
                summary = json.loads(original)
                summary["repeatability"][0]["comparisons"][0][field] = value
                check(summary)
        summary = json.loads(original)
        for result in summary["results"]:
            if result["case_id"] == "case-3":
                result["audio_sha256"] = summary["results"][0]["audio_sha256"]
        with self.assertRaises(ValueError):
            check(summary)
        # Different takes can share lyrics and reference timings. Predictions can vary.
        summary = json.loads(original)
        summary["results"][1]["predicted_sha256"] = "d" * 64
        summary["results"][1]["word_count"] = 3
        summary["repeatability"][0]["comparisons"][0].update(
            comparison_words=3, unmatched_comparison_words=1, stable_word_sequence=False)
        summary["results"].reverse()
        summary["repeatability"].reverse()
        self.assertEqual(check(summary)["split"], "train")

    def test_five_runs_per_case_require_each_comparison_once(self):
        code, _, summary = self.run_synthetic_batch(runs=5)
        self.assertEqual(code, 0, summary)
        comparisons = summary["repeatability"][-1]["comparisons"]
        comparisons.reverse()
        self.assertEqual(len(converter.checked_runs(summary)["case-4"]), 5)
        comparisons[-1] = comparisons[0]
        with self.assertRaises(ValueError):
            converter.checked_runs(summary)

    def test_one_large_error_is_visible_even_with_zero_median_and_p95(self):
        import evaluate_alignment as evaluator

        summary = evaluator.summarize([0.0] * 20 + [1000.0])
        self.assertEqual(summary, {"median_absolute_error_ms": 0, "p95_absolute_error_ms": 0,
                                   "max_absolute_error_ms": 1000})

    def test_midpoint_tolerance_includes_exact_boundary_in_both_reports(self):
        args = self.evaluation_inputs()
        cli = ROOT / "tools" / "whisperx-aligner" / "evaluate_alignment.py"
        private = self.root / "private.json"
        for tolerance, expected in ((20, 2), (19.9999, 0)):
            with self.subTest(tolerance=tolerance):
                direct = self.evaluate_review([*args, "--tolerance-ms", str(tolerance)])
                self.assertEqual(direct["metrics"]["within_tolerance_words"], expected)
                private.write_text(json.dumps({
                    "reference": converter.read_words(args[0], "reference"),
                    "predicted": converter.read_words(self.root / "reviewed.csv", "predicted"),
                    "tolerance_ms": tolerance,
                }), encoding="utf-8")
                result = subprocess.run([sys.executable, "-B", cli, private, "--require-identities"],
                                        capture_output=True, text=True, check=True)
                detailed = json.loads(result.stdout)
                self.assertEqual(direct["metrics"], detailed["metrics"])
                group = detailed["grouping"]["groups"][0]
                self.assertEqual(group["metrics"]["within_tolerance_words"], expected)
                for edge in ("start", "end", "midpoint"):
                    self.assertEqual(group["metrics"][edge]["max_absolute_error_ms"], 20)
                    self.assertEqual(direct["metrics"][edge]["max_absolute_error_ms"], 20)

    def test_direct_review_rejects_edits_and_incomplete_selection_without_leaks(self):
        args = self.evaluation_inputs()
        reviewed = self.root / "reviewed.csv"
        original = self.root / "results/case-1/run_01/predicted_words.csv"
        self.evaluate_review(args[:-2], 2)
        self.evaluate_review([args[0], *args[3:]], 2)
        self.evaluate_review([*args[:-1], "3"], 2)
        self.evaluate_review([*args, "--tolerance-ms", "nan"], 2)
        self.evaluate_review([*args, "--unexpected", str(reviewed)], 2)
        before = original.read_bytes()
        self.evaluate_review([*args, "--output", original], 2)
        self.assertEqual(original.read_bytes(), before)
        original.write_bytes(before + b"\n")
        self.evaluate_review(args, 2)
        original.write_bytes(before)
        write_csv(reviewed, start_offset=0.02)
        output = self.root / "aggregate.json"
        self.evaluate_review([*args, "--output", output], 2)
        self.assertFalse(output.exists())
        write_csv(reviewed, layer="")
        self.evaluate_review(args, 2)
        write_csv(reviewed)
        write_csv(args[0], start_offset=0.18)
        self.evaluate_review(args, 2)
        reviewed.unlink()
        self.evaluate_review(args, 2)

    def test_direct_review_limits_comparison_before_allocating_lcs(self):
        import evaluate_alignment as evaluator

        args = self.evaluation_inputs()
        identity = {"section_id": "chorus", "occurrence_id": "1", "layer": "lead"}
        rows = [dict(word="gloria", start=0, end=0.2, **identity)] * 1500
        payload = {"reference": rows, "predicted": rows}
        with mock.patch.object(sys, "argv", ["evaluate_alignment.py", *map(str, args)]), \
                mock.patch.object(evaluator, "read_review", return_value=(payload, {})), \
                mock.patch.object(evaluator, "lcs_pairs") as lcs, redirect_stderr(io.StringIO()):
            self.assertEqual(evaluator.main(), 2)
            lcs.assert_not_called()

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

    def declare_songs(self):
        for case, song in zip(self.cases, ("private-A", "private-B", "private-C", " PRIVATE-A ")):
            case.update(song_identity=song, arrangement_identity="private-arrangement")
        self.cases[-1]["arrangement_identity"] = "private-alternate"
        self.write_manifest()

    def test_song_partitions_count_songs_not_takes_or_lyrics(self):
        self.declare_songs()
        out = io.StringIO()
        with redirect_stdout(out):
            code = VALIDATOR.main(["--manifest", str(self.manifest), "--require-song-identities"])
        self.assertEqual(code, 0)
        counts = {"train": 1, "dev": 1, "holdout": 1}
        self.assertEqual(json.loads(out.getvalue())["songs_by_split"], counts)
        code, requests, summary = self.run_synthetic_batch(require_songs=True)
        self.assertEqual((code, len(requests)), (0, 8))
        self.assertEqual(summary["songs_by_split"], counts)
        self.assertNotIn("private-", (out.getvalue() + json.dumps([summary, requests])).casefold())

    def test_song_partitions_reject_other_arrangement_across_splits_before_worker(self):
        self.declare_songs()
        self.cases[2]["song_identity"] = "private-Café"
        self.cases[-1]["song_identity"] = " PRIVATE-CAFE\u0301 "
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "song_identity.*splits"):
            VALIDATOR.validate_manifest(self.manifest)
        code, requests, result = self.run_synthetic_batch()
        self.assertEqual((code, requests), (2, []))
        self.assertIn("song_identity", result["error"])
        self.assertNotIn("private-", result["error"].casefold())
        self.assertFalse((self.root / "results").exists())

    def test_song_partitions_reject_partial_or_invalid_declarations(self):
        self.cases[-1]["song_identity"] = None
        self.write_manifest()
        with self.assertRaisesRegex(ValueError, "song_identity"):
            VALIDATOR.validate_manifest(self.manifest)
        for key in ("song_identity", "arrangement_identity"):
            for value in (None, True, "   "):
                self.declare_songs()
                self.cases[-1][key] = value
                self.write_manifest()
                with self.subTest(key=key, value=value), self.assertRaisesRegex(ValueError, key):
                    VALIDATOR.validate_manifest(self.manifest)

    def test_song_partitions_strict_mode_cannot_fall_back_to_missing_identities(self):
        self.assertIsNone(VALIDATOR.validate_manifest(self.manifest).get("songs_by_split"))
        with redirect_stderr(io.StringIO()) as err:
            code = VALIDATOR.main(["--manifest", str(self.manifest), "--require-song-identities"])
        self.assertEqual(code, 2)
        self.assertIn("song_identity", err.getvalue())
        for legacy in (False, True):
            code, requests, result = self.run_synthetic_batch(legacy=legacy, require_songs=True)
            self.assertEqual((code, requests), (2, []))
            self.assertIn("--intake-manifest" if legacy else "song_identity", result["error"])

    def declare_gate6_evidence(self):
        self.declare_songs()
        for case in self.cases:
            case["consent_reference"] = "private-consent-reference"
            for field in ("rights_evidence", "consent_evidence"):
                path = self.root / f"{case['case_id']}-{field}.txt"
                path.write_text("private-fixture-document " + field, encoding="utf-8")
                case[field] = {"path": path.name, "sha256": VALIDATOR.sha256_file(path)}
        self.write_manifest(schema_version=2, language_tag="pt-BR")

    def test_gate6_evidence_mode_rejects_legacy_before_worker(self):
        with self.assertRaisesRegex(ValueError, "schema_version 2"):
            VALIDATOR.validate_manifest(self.manifest, require_gate6_evidence=True)
        for legacy in (False, True):
            code, requests, result = self.run_synthetic_batch(legacy=legacy, require_gate6=True)
            self.assertEqual((code, requests), (2, []))
            self.assertIn("--intake-manifest" if legacy else "schema_version 2", result["error"])
        self.assertFalse((self.root / "results").exists())

    def test_gate6_evidence_mode_checks_private_bindings_without_export(self):
        self.declare_gate6_evidence()
        report = VALIDATOR.validate_manifest(self.manifest, require_gate6_evidence=True)
        self.assertEqual(report["schema_version"], 2)
        self.assertTrue(report["rights_consent_bindings_checked"])
        self.assertEqual(report["songs_by_split"], {"train": 1, "dev": 1, "holdout": 1})
        code, requests, result = self.run_synthetic_batch(require_gate6=True)
        self.assertEqual((code, len(requests)), (0, 8))
        self.assertTrue(result["gate6_evidence_required"])
        for marker in ("private-fixture-document", "private-consent-reference", "-rights_evidence.txt",
                       "-consent_evidence.txt"):
            self.assertNotIn(marker, json.dumps([report, result, requests]))

    def test_gate6_evidence_version_rejects_wrong_language(self):
        self.declare_gate6_evidence()
        for language in (None, "pt", "en-US", "pt-PT"):
            self.write_manifest(schema_version=2, language_tag=language)
            with self.subTest(language=language), self.assertRaisesRegex(ValueError, "language_tag"):
                VALIDATOR.validate_manifest(self.manifest)

    def test_gate6_evidence_rejects_incomplete_or_tampered_evidence_before_worker(self):
        self.declare_gate6_evidence()
        case = self.cases[-1]
        for field in ("consent_reference", "rights_evidence", "consent_evidence"):
            saved = case.pop(field)
            self.write_manifest(schema_version=2, language_tag="pt-BR")
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, field):
                VALIDATOR.validate_manifest(self.manifest)
            case[field] = saved
        evidence = case["consent_evidence"]
        (self.root / evidence["path"]).write_text("changed fixture", encoding="utf-8")
        self.write_manifest(schema_version=2, language_tag="pt-BR")
        code, requests, result = self.run_synthetic_batch(require_gate6=True)
        self.assertEqual((code, requests), (2, []))
        self.assertIn("SHA-256 mismatch", result["error"])
        self.assertFalse((self.root / "results").exists())

    def test_gate6_evidence_rejects_empty_or_missing_document(self):
        self.declare_gate6_evidence()
        descriptor = self.cases[-1]["rights_evidence"]
        path = self.root / descriptor["path"]
        path.write_bytes(b"")
        descriptor["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest(schema_version=2, language_tag="pt-BR")
        with self.assertRaisesRegex(ValueError, "rights_evidence.*empty"):
            VALIDATOR.validate_manifest(self.manifest)
        path.unlink()
        with self.assertRaisesRegex(ValueError, "rights_evidence.*unavailable"):
            VALIDATOR.validate_manifest(self.manifest)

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

    def replace_annotation(self, role, rows):
        descriptor = next(a for a in self.cases[0]["annotations"] if a["role"] == role)
        path = self.root / descriptor["path"]
        with path.open("w", encoding="utf-8", newline="") as stream:
            writer = csv.writer(stream)
            writer.writerow(VALIDATOR.CSV_FIELDS)
            writer.writerows(rows)
        descriptor["sha256"] = VALIDATOR.sha256_file(path)
        self.write_manifest()

    def test_agreement_is_optional_and_compares_only_the_two_originals(self):
        original = VALIDATOR.validate_manifest(self.manifest)
        self.assertNotIn("agreement", original["cases"][0])
        report = VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=10)
        self.assertEqual(report["holdout_case_ids"], ["case-3"])
        for case in report["cases"]:
            agreement = case["agreement"]
            self.assertEqual(agreement["matched_words"], 2)
            self.assertEqual(agreement["both_boundaries_within_tolerance"], 2)
            self.assertEqual(agreement["within_tolerance_fraction"], 1.0)
            for edge in ("start", "end"):
                self.assertEqual(agreement[edge], {"median_absolute_error_ms": 10.0,
                                                  "p95_absolute_error_ms": 10.0,
                                                  "max_absolute_error_ms": 10.0})
        for private in ("private-consent", "person-a", "judge-", "gloria", "chorus-1", "lead", ".csv"):
            self.assertNotIn(private, json.dumps(report))

    def test_agreement_requires_both_boundaries_even_when_midpoints_match(self):
        self.replace_annotation("annotator_a", [
            ("Glória", 0.0, 0.4, "chorus", "1", "lead"),
            ("santo", 0.5, 0.7, "chorus", "1", "lead")])
        self.replace_annotation("annotator_b", [
            ("gloria!", 0.1, 0.3, "chorus", "1", "lead"),
            ("santo", 0.5, 0.7, "chorus", "1", "lead")])
        agreement = VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=50)["cases"][0]["agreement"]
        self.assertEqual(agreement["matched_words"], 2)
        self.assertEqual(agreement["within_tolerance_fraction"], 0.5)
        self.assertEqual(agreement["start"]["median_absolute_error_ms"], 50.0)
        self.assertEqual(agreement["end"]["p95_absolute_error_ms"], 95.0)
        self.assertEqual(agreement["end"]["max_absolute_error_ms"], 100.0)

    def test_agreement_preserves_missing_layers_and_separate_refrains(self):
        self.replace_annotation("annotator_a", [
            ("santo", 0.0, 0.2, "chorus", "1", "lead"),
            ("santo", 0.3, 0.5, "chorus", "2", "lead"),
            ("santo", 0.6, 0.8, "chorus", "3", "lead")])
        self.replace_annotation("annotator_b", [
            ("santo", 0.0, 0.2, "chorus", "1", "choir"),
            ("santo", 0.3, 0.5, "chorus", "2", "lead")])
        agreement = VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=0)["cases"][0]["agreement"]
        self.assertEqual(agreement["matched_words"], 1)
        self.assertAlmostEqual(agreement["coverage_a"], 1/3, places=4)
        self.assertEqual(agreement["coverage_b"], 0.5)
        self.assertEqual(len(agreement["groups"]), 4)
        self.assertEqual(sum(g["matched_words"] for g in agreement["groups"]), 1)
        self.assertEqual(agreement["groups"][1]["both_boundaries_within_tolerance"], 1)

    def test_agreement_no_match_does_not_report_zero_error(self):
        self.replace_annotation("annotator_b", [
            ("gloria", 0, 0.2, "chorus", "unseen", "lead"),
            ("santo", 0.3, 0.5, "chorus", "unseen", "lead")])
        agreement = VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=10)["cases"][0]["agreement"]
        self.assertEqual(agreement["matched_words"], 0)
        self.assertEqual(agreement["coverage_a"], 0)
        self.assertIsNone(agreement["within_tolerance_fraction"])
        self.assertIsNone(agreement["start"]["median_absolute_error_ms"])
        self.assertIsNone(agreement["end"]["max_absolute_error_ms"])

    def test_agreement_cli_binds_results_to_original_csv_hashes_by_role(self):
        self.cases[0]["annotations"].reverse()
        self.write_manifest()
        output = self.root / "report.json"
        with redirect_stdout(io.StringIO()) as stdout:
            code = VALIDATOR.main(["--manifest", str(self.manifest), "--output", str(output),
                                   "--agreement-tolerance-ms", "10"])
        self.assertEqual(code, 0)
        report = json.loads(output.read_text(encoding="utf-8"))
        self.assertEqual(report, json.loads(stdout.getvalue()))
        expected = {entry["role"]: entry["sha256"] for entry in self.cases[0]["annotations"]
                    if entry["role"] != "adjudicated"}
        self.assertEqual(report["cases"][0]["agreement"]["source_sha256"], expected)

    def test_intake_report_never_overwrites_private_inputs_or_previous_report(self):
        report_path = self.root / "previous-report.json"
        report_path.write_bytes(b"previous report")
        assets = [self.manifest, report_path]
        for field in ("vocal_audio", "instrumental_audio", "lyrics"):
            assets.append(self.root / self.cases[0][field]["path"])
        assets.extend(self.root / annotation["path"] for annotation in self.cases[0]["annotations"])
        for output in assets:
            with self.subTest(output=output.name):
                previous = output.read_bytes()
                with redirect_stderr(io.StringIO()), redirect_stdout(io.StringIO()) as stdout:
                    code = VALIDATOR.main(["--manifest", str(self.manifest), "--output", str(output)])
                self.assertEqual(code, 2)
                self.assertEqual(stdout.getvalue(), "")
                self.assertEqual(output.read_bytes(), previous)

    def test_intake_report_creates_new_file_without_replacing_it_on_retry(self):
        output = self.root / "fresh-report.json"
        args = ["--manifest", str(self.manifest), "--output", str(output)]
        with redirect_stdout(io.StringIO()) as stdout:
            self.assertEqual(VALIDATOR.main(args), 0)
        first = output.read_bytes()
        self.assertEqual(json.loads(first), json.loads(stdout.getvalue()))
        with redirect_stderr(io.StringIO()), redirect_stdout(io.StringIO()):
            self.assertEqual(VALIDATOR.main(args), 2)
        self.assertEqual(output.read_bytes(), first)

    def test_agreement_rejects_an_annotator_reused_with_padding(self):
        for alias in ("  PERSON-A-1 ", " judge-1 "):
            with self.subTest(alias=alias):
                self.cases[0]["annotations"][1]["annotator_id"] = alias
                self.write_manifest()
                with self.assertRaisesRegex(ValueError, "must be distinct"):
                    VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=10)

    def test_agreement_flags_ambiguous_repeated_word_for_human_review(self):
        self.replace_annotation("annotator_a", [
            ("luz", 0, 0.2, "verse", "1", "lead"),
            ("luz", 0.3, 0.5, "verse", "1", "lead"),
            ("vem", 0.6, 0.8, "verse", "1", "lead")])
        self.replace_annotation("annotator_b", [
            ("luz", 0.3, 0.5, "verse", "1", "lead"),
            ("vem", 0.6, 0.8, "verse", "1", "lead")])
        cases = VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=10)["cases"]
        self.assertTrue(cases[0]["agreement"]["requires_manual_review"])
        group = cases[0]["agreement"]["groups"][0]
        self.assertTrue(group["ambiguous_repetition"])
        self.assertEqual((group["first_row_a"], group["first_row_b"]), (1, 1))
        self.assertFalse(cases[1]["agreement"]["requires_manual_review"])

    def test_agreement_rejects_excessive_comparison_before_lcs(self):
        for role, offset in (("annotator_a", 0.0), ("annotator_b", 0.01)):
            self.replace_annotation(role, [
                ("santo", offset, 0.2, "chorus", "1", "lead") for _ in range(1500)])
        with mock.patch("evaluate_alignment.lcs_pairs") as lcs:
            with self.assertRaisesRegex(ValueError, "LCS cell limit"):
                VALIDATOR.validate_manifest(self.manifest, agreement_tolerance_ms=10)
            lcs.assert_not_called()

    def test_agreement_cli_rejects_invalid_tolerance_without_output(self):
        output = self.root / "agreement.json"
        for value in ("-1", "nan", "inf"):
            with self.subTest(value=value), redirect_stderr(io.StringIO()) as err:
                code = VALIDATOR.main(["--manifest", str(self.manifest), "--output", str(output),
                                       "--agreement-tolerance-ms", value])
                self.assertEqual(code, 2)
                self.assertIn("tolerance must be finite", err.getvalue())
                self.assertFalse(output.exists())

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
