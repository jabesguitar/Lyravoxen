#!/usr/bin/env python3
"""Unit tests for the local Basic Pitch runtime worker.

The contract tests run anywhere with only the Python standard library: the
worker module deliberately keeps its request/CSV helpers importable without
basic-pitch installed. The end-to-end smoke test runs real neural inference
and is skipped automatically when the pinned runtime is not installed.
Run: python3 tools/basic-pitch-runtime/test_basic_pitch_runtime.py
"""
from __future__ import annotations

import hashlib
import importlib.util
import json
import os
import subprocess
import sys
import tempfile
import unittest

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import infer_notes  # noqa: E402


def basic_pitch_available() -> bool:
    try:
        import basic_pitch  # noqa: F401
        import onnxruntime  # noqa: F401
        return True
    except ImportError:
        return False


def write_wav(path: str, sample_rate: int = 22050, seconds: float = 1.0) -> None:
    import math
    import struct
    frames = int(sample_rate * seconds)
    half = frames // 2
    samples = []
    for i in range(half):
        samples.append(0.5 * math.sin(2.0 * math.pi * 440.0 * i / sample_rate))
    for i in range(frames - half):
        samples.append(0.5 * math.sin(2.0 * math.pi * 523.25 * i / sample_rate))
    with open(path, "wb") as handle:
        handle.write(b"RIFF")
        data_bytes = len(samples) * 2
        handle.write(struct.pack("<I", 36 + data_bytes))
        handle.write(b"WAVE")
        handle.write(b"fmt ")
        handle.write(struct.pack("<IHHIIHH", 16, 1, 1, sample_rate, sample_rate * 2, 2, 16))
        handle.write(b"data")
        handle.write(struct.pack("<I", data_bytes))
        for value in samples:
            handle.write(struct.pack("<h", int(max(-1.0, min(1.0, value)) * 32767)))


class RequestValidationTests(unittest.TestCase):
    def test_valid_request_parses_defaults(self):
        with tempfile.TemporaryDirectory() as folder:
            path = os.path.join(folder, "a.wav")
            open(path, "wb").write(b"x")
            request = infer_notes.parse_request(
                json.dumps({"protocolVersion": 1, "audioPath": path}).encode())
            self.assertEqual(request["audioPath"], path)
            self.assertEqual(request["onsetThreshold"], 0.5)
            self.assertEqual(request["frameThreshold"], 0.5)
            self.assertEqual(request["minimumNoteLengthMs"], 50)

    def test_invalid_requests_rejected(self):
        cases = [
            (b"", "request_json_invalid"),
            (b"[]", "request_json_invalid"),
            (b"not json", "request_json_invalid"),
            (json.dumps({"protocolVersion": 2, "audioPath": "x"}).encode(),
             "request_protocol_unsupported"),
            (json.dumps({"protocolVersion": 1, "audioPath": ""}).encode(),
             "request_audio_path_invalid"),
            (json.dumps({"protocolVersion": 1, "audioPath": "no/such/file.wav"}).encode(),
             "audio_file_missing"),
            (json.dumps({"protocolVersion": 1, "audioPath": "x", "onsetThreshold": 5}).encode(),
             "request_threshold_invalid"),
            (json.dumps({"protocolVersion": 1, "audioPath": "x", "frameThreshold": "a"}).encode(),
             "request_threshold_invalid"),
            (json.dumps({"protocolVersion": 1, "audioPath": "x", "minimumNoteLengthMs": 0}).encode(),
             "request_note_length_invalid"),
            (json.dumps({"protocolVersion": 1, "audioPath": "x", "minimumNoteLengthMs": True}).encode(),
             "request_note_length_invalid"),
        ]
        for payload, expected in cases:
            with self.assertRaises(ValueError) as ctx:
                infer_notes.parse_request(payload)
            self.assertEqual(str(ctx.exception), expected, payload)

    def test_empty_audio_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            path = os.path.join(folder, "empty.wav")
            open(path, "wb").close()
            with self.assertRaises(ValueError) as ctx:
                infer_notes.parse_request(
                    json.dumps({"protocolVersion": 1, "audioPath": path}).encode())
            self.assertEqual(str(ctx.exception), "audio_size_out_of_bounds")

    def test_duplicate_request_member_rejected(self):
        raw = b'{"protocolVersion":1,"audioPath":"a.wav","protocolVersion":1}'
        with self.assertRaises(ValueError) as ctx:
            infer_notes.parse_request(raw)
        self.assertEqual(str(ctx.exception), "request_duplicate_member")


class NoteCsvContractTests(unittest.TestCase):
    def test_exact_header_and_invariant_formatting(self):
        csv_text = infer_notes.build_note_csv(
            [(0.0123456789, 0.488, 69, 0.654, [1, 1])], 1.0)
        self.assertTrue(csv_text.startswith(infer_notes.CSV_HEADER + "\n"))
        self.assertEqual(csv_text, infer_notes.CSV_HEADER + "\n0.012346,0.488000,69,83,1,1\n")

    def test_zero_velocity_dropped_and_notes_ordered(self):
        csv_text = infer_notes.build_note_csv(
            [(0.5, 1.0, 60, 0.0, []), (0.0, 0.5, 72, 1.0, [])], 1.0)
        lines = csv_text.strip().split("\n")
        self.assertEqual(len(lines), 2)
        self.assertEqual(lines[1], "0.000000,0.500000,72,127")

    def test_velocity_clamped_to_127(self):
        csv_text = infer_notes.build_note_csv([(0.0, 0.5, 60, 2.0, [])], 1.0)
        self.assertIn(",127", csv_text)

    def test_invalid_events_rejected(self):
        cases = [
            ([(0.5, 0.5, 60, 1.0, [])], "note_event_invalid"),
            ([(0.5, 0.4, 60, 1.0, [])], "note_event_invalid"),
            ([(0.0, 1.5, 60, 1.0, [])], "note_event_invalid"),
            ([(-0.1, 0.5, 60, 1.0, [])], "note_event_invalid"),
            ([(0.0, 0.5, 128, 1.0, [])], "note_event_invalid"),
            ([(0.0, 0.5, -1, 1.0, [])], "note_event_invalid"),
            ([(0.0, 0.5, 60, 1.0, "bad")], "note_event_invalid"),
            ([(0.0, 0.5, 60, 1.0, [99999])], "note_event_invalid"),
            ([(0.0, 0.5, 60.5, 1.0, [])], "note_event_invalid"),
            ([(float("nan"), 0.5, 60, 1.0, [])], "note_event_invalid"),
        ]
        for events, expected in cases:
            with self.assertRaises(ValueError) as ctx:
                infer_notes.build_note_csv(events, 1.0)
            self.assertEqual(str(ctx.exception), expected)

    def test_empty_result_rejected(self):
        with self.assertRaises(ValueError) as ctx:
            infer_notes.build_note_csv([(0.0, 0.5, 60, 0.0, [])], 1.0)
        self.assertEqual(str(ctx.exception), "no_notes_detected")


class PinnedModelTests(unittest.TestCase):
    def test_pinned_constants_are_frozen_shape(self):
        self.assertEqual(infer_notes.PINNED_ENGINE_VERSION, "0.4.0")
        self.assertEqual(infer_notes.PINNED_MODEL_RELATIVE_PATH,
                         "saved_models/icassp_2022/nmp.onnx")
        self.assertRegex(infer_notes.PINNED_MODEL_SHA256, r"^[0-9a-f]{64}$")
        self.assertEqual(infer_notes.CSV_HEADER,
                         "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend")

    def test_verify_model_rejects_wrong_hash(self):
        with tempfile.TemporaryDirectory() as folder:
            path = os.path.join(folder, "nmp.onnx")
            open(path, "wb").write(b"not the model")
            with self.assertRaises(ValueError) as ctx:
                infer_notes.verify_model_sha256(path)
            self.assertEqual(str(ctx.exception), "model_sha256_mismatch")

    def test_verify_model_accepts_exact_hash(self):
        with tempfile.TemporaryDirectory() as folder:
            path = os.path.join(folder, "nmp.onnx")
            content = b"fake model bytes"
            open(path, "wb").write(content)
            digest = hashlib.sha256(content).hexdigest()
            self.assertEqual(infer_notes.verify_model_sha256(path, digest), digest)


@unittest.skipUnless(basic_pitch_available(),
                     "pinned basic-pitch runtime not installed; smoke test skipped")
class RealInferenceSmokeTests(unittest.TestCase):
    """Real neural inference on a synthetic A4→C5 tone. Zero cost, local."""

    def test_worker_detects_expected_pitches_end_to_end(self):
        import time
        with tempfile.TemporaryDirectory() as folder:
            audio = os.path.join(folder, "sine.wav")
            write_wav(audio)
            started = time.monotonic()
            completed = subprocess.run(
                [sys.executable, os.path.join(HERE, "infer_notes.py")],
                input=json.dumps({"protocolVersion": 1, "audioPath": audio}).encode(),
                capture_output=True, timeout=300)
            elapsed = time.monotonic() - started
            self.assertEqual(completed.returncode, 0, completed.stderr)
            # Generous guard against gross performance regressions only; not a
            # latency benchmark claim (1 s of audio, CPU ONNX, zero cost).
            self.assertLess(elapsed, 120.0,
                            f"worker took {elapsed:.1f}s for 1 s of audio")
            response = json.loads(completed.stdout.decode())
            self.assertEqual(response["protocolVersion"], 1)
            self.assertEqual(response["engine"], "basic-pitch")
            self.assertEqual(response["engineVersion"], infer_notes.PINNED_ENGINE_VERSION)
            self.assertEqual(response["modelSha256"], infer_notes.PINNED_MODEL_SHA256)
            self.assertEqual(response["audioSha256"],
                             hashlib.sha256(open(audio, "rb").read()).hexdigest())
            self.assertTrue(0.9 <= response["durationSeconds"] <= 1.1)
            lines = response["csv"].strip().split("\n")
            self.assertEqual(lines[0], infer_notes.CSV_HEADER)
            pitches = {int(line.split(",")[2]) for line in lines[1:]}
            self.assertIn(69, pitches, "A4 440 Hz must be detected by real inference")
            self.assertIn(72, pitches, "C5 must be detected by real inference")
            self.assertEqual(response["noteCount"], len(lines) - 1)
            for line in lines[1:]:
                start, end, pitch, velocity, *bends = line.split(",")
                self.assertLess(float(start), float(end))
                self.assertTrue(0 <= int(pitch) <= 127)
                self.assertTrue(1 <= int(velocity) <= 127)
                for bend in bends:
                    self.assertTrue(-8192 <= int(bend) <= 8191)

    def test_worker_rejects_missing_audio(self):
        completed = subprocess.run(
            [sys.executable, os.path.join(HERE, "infer_notes.py")],
            input=json.dumps({"protocolVersion": 1,
                              "audioPath": "/no/such/audio.wav"}).encode(),
            capture_output=True, timeout=60)
        self.assertEqual(completed.returncode, 1)
        self.assertEqual(json.loads(completed.stdout.decode())["error"],
                         "audio_file_missing")


class AuthorizedPairFixtureTests(unittest.TestCase):
    """Integrity guard for the committed authorized-pair evidence fixtures.

    The audio itself is not versioned; these tests pin the derived CSVs
    against the provenance manifest so any silent drift fails here first.
    """

    FIXTURES = os.path.normpath(os.path.join(HERE, os.pardir, os.pardir,
                                             "tests", "fixtures", "basic-pitch"))
    HEADER = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend"

    @classmethod
    def setUpClass(cls):
        manifest_path = os.path.join(cls.FIXTURES, "pair_requiem_manifest.json")
        with open(manifest_path, encoding="utf-8") as handle:
            cls.manifest = json.load(handle)
        self_check = cls.manifest["inference"]
        assert self_check["engineVersion"] == "0.4.0"

    def all_stems(self):
        stems = list(self.manifest["stems"])
        complementary = self.manifest.get("complementaryVoiceMixPair")
        if complementary:
            stems.extend(complementary["stems"])
        return stems

    def test_fixture_csvs_match_manifest_hashes_and_counts(self):
        for stem in self.all_stems():
            path = os.path.join(self.FIXTURES, stem["fixtureCsv"])
            with open(path, "rb") as handle:
                digest = hashlib.sha256(handle.read()).hexdigest()
            self.assertEqual(digest, stem["fixtureCsvSha256"],
                             stem["fixtureCsv"] + " drifted from manifest")
            with open(path, encoding="utf-8") as handle:
                lines = [line for line in handle.read().splitlines() if line.strip()]
            self.assertEqual(lines[0], self.HEADER)
            self.assertEqual(len(lines) - 1, stem["noteCount"],
                             stem["fixtureCsv"] + " note count changed")

    def test_fixture_events_are_within_manifest_durations(self):
        for stem in self.all_stems():
            path = os.path.join(self.FIXTURES, stem["fixtureCsv"])
            with open(path, encoding="utf-8") as handle:
                next(handle)
                for line in handle:
                    parts = line.strip().split(",")
                    if not parts or not parts[0]:
                        continue
                    start, end = float(parts[0]), float(parts[1])
                    pitch, velocity = int(parts[2]), int(parts[3])
                    self.assertLess(start, end)
                    self.assertLessEqual(end, stem["durationSeconds"])
                    self.assertTrue(0 <= pitch <= 127)
                    self.assertTrue(0 <= velocity <= 127)
                    for bend in parts[4:]:
                        self.assertTrue(-8192 <= int(bend) <= 8191)

    def test_manifest_pins_license_and_engine(self):
        source = self.manifest["source"]
        self.assertIn("by/4.0", source["licenseUrl"])
        self.assertNotIn("by-nc", source["licenseUrl"])
        self.assertIn("Attribution", source["licenseName"])
        inference = self.manifest["inference"]
        self.assertEqual(inference["modelSha256"],
                         infer_notes.PINNED_MODEL_SHA256)


if __name__ == "__main__":
    unittest.main(verbosity=2)
