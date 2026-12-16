#!/usr/bin/env python3
"""Offline regressions for the pure-Python acoustic feature benchmark.

These tests use deterministic synthetic PCM signals only. They do not prove
singing alignment accuracy or close milestone 6/9. Optional Basic Pitch and
Sync Toolbox installation checks live in separate diagnostic scripts.
"""
import json
import math
import random
import sys
import tempfile
import unittest
import wave
from pathlib import Path
from unittest import mock

ROOT = Path(__file__).resolve().parents[1]
TOOLS = ROOT / "tools" / "acoustic-benchmark"
sys.path.insert(0, str(TOOLS))

import benchmark_musical_features as bench  # noqa: E402
import generate_fixture  # noqa: E402
import note_events  # noqa: E402
import run_basic_pitch  # noqa: E402
import run_synctoolbox  # noqa: E402

SR = 16000


def write_pcm_wav(path, samples, sample_rate=SR, channels=1, width=2):
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as stream:
        stream.setnchannels(channels)
        stream.setsampwidth(width)
        stream.setframerate(sample_rate)
        if width == 2:
            frames = b"".join(
                int(max(-32768, min(32767, round(value * 32767)))).to_bytes(2, "little", signed=True)
                for value in samples
            )
        else:
            frames = bytes(max(0, min(255, round(value * 127 + 128))) for value in samples)
        stream.writeframes(frames)


def render_sequence(path, notes, durations, shift=0, rich=False, pulses=False, click_gain=0.0):
    total_seconds = sum(durations) + 0.25
    samples = [0.0] * round(total_seconds * SR)
    start = 0.0
    events = []
    for index, (note, duration) in enumerate(zip(notes, durations)):
        end = start + duration
        events.append({"start": start, "end": end, "pitch": note + shift, "velocity": 100})
        first = round(start * SR)
        last = min(len(samples), round(end * SR))
        frequency = 440.0 * 2.0 ** ((note + shift - 69) / 12.0)
        for position in range(first, last):
            elapsed = (position - first) / SR
            remaining = (last - position) / SR
            envelope = min(1.0, elapsed / 0.015) * min(1.0, remaining / 0.04)
            phase = 2.0 * math.pi * frequency * elapsed
            value = 0.24 * math.sin(phase)
            if rich:
                value += 0.09 * math.sin(2.0 * phase) + 0.04 * math.sin(3.0 * phase)
            else:
                value += 0.04 * math.sin(2.0 * phase)
            samples[position] += value * envelope
        if pulses and click_gain:
            click_first = round(start * SR)
            for k in range(min(240, len(samples) - click_first)):
                samples[click_first + k] += click_gain * math.sin(2.0 * math.pi * 900.0 * k / SR) * math.exp(-90.0 * k / SR)
        start = end
    write_pcm_wav(path, samples)
    return events


class AcousticBenchmarkTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.notes = [60, 64, 67, 60, 64, 67, 72, 67, 64, 60]
        self.durations = [0.5] * len(self.notes)
        self.vocal = self.root / "vocal.wav"
        self.instrumental = self.root / "instrumental.wav"
        self.vocal_events = render_sequence(self.vocal, self.notes, self.durations)
        self.inst_events = render_sequence(self.instrumental, self.notes, self.durations, shift=5, rich=True)
        self.vocal_csv = self.root / "vocal-notes.csv"
        self.inst_csv = self.root / "instrumental-notes.csv"
        self.vocal_csv.write_text(note_events.format_basic_pitch_csv(self.vocal_events), encoding="utf-8")
        self.inst_csv.write_text(note_events.format_basic_pitch_csv(self.inst_events), encoding="utf-8")

    def tearDown(self):
        self.temp.cleanup()

    def test_transposed_synthetic_pair_reports_diagnostic_features(self):
        report = bench.benchmark(
            self.vocal, self.instrumental, scope="synthetic",
            rights_evidence="original deterministic synthetic signal",
            vocal_notes_path=self.vocal_csv, instrumental_notes_path=self.inst_csv,
        )
        self.assertFalse(report["automatic_projection"])
        self.assertFalse(report["rights_verified"])
        self.assertTrue(report["diagnostic_only"])
        self.assertTrue(report["human_review_required"])
        self.assertEqual(report["transposition_semitones"], 5)
        self.assertGreater(report["transposition_competing_shift_margin"], 0.0)
        notes = report["metrics"]["notes"]
        self.assertEqual(notes["status"], "measured_from_external_note_events")
        self.assertEqual(notes["matched_notes"], len(self.notes))
        self.assertGreaterEqual(notes["f1"], 0.9)
        self.assertLess(notes["onset_absolute_error_ms"]["p95"], 150)
        melody = report["metrics"]["melody"]
        self.assertGreater(melody["chroma_similarity_mean"], 0.8)
        self.assertGreater(melody["dominant_pitch_class_accuracy"], 0.8)
        harmony = report["metrics"]["harmony"]
        self.assertGreater(harmony["chord_agreement_fraction"], 0.8)
        key = report["metrics"]["key"]
        self.assertEqual(key["vocal"]["key"], "C major")
        self.assertEqual(key["instrumental"]["key"], "F major")
        self.assertTrue(key["agreement_after_transposition"])
        rhythm = report["metrics"]["rhythm"]
        self.assertIsNotNone(rhythm["tempo_bpm_vocal"])
        self.assertIsNotNone(rhythm["tempo_bpm_instrumental"])
        self.assertTrue(rhythm["tempo_agreement_within_5_percent"])
        self.assertGreater(rhythm["onset_envelope_correlation"], 0.5)
        self.assertGreater(rhythm["onset_peak_f1"], 0.8)

    def test_missing_note_events_are_not_fabricated(self):
        report = bench.benchmark(self.vocal, self.instrumental, scope="synthetic",
                                 rights_evidence="synthetic")
        self.assertEqual(report["metrics"]["notes"]["status"], "not_measured_missing_note_events")
        self.assertNotIn("f1", report["metrics"]["notes"])

    def test_fail_closed_validation(self):
        with self.assertRaisesRegex(ValueError, "missing_rights_evidence_reference"):
            bench.benchmark(self.vocal, self.instrumental, scope="synthetic", rights_evidence="   ")
        with self.assertRaisesRegex(ValueError, "invalid_scope"):
            bench.benchmark(self.vocal, self.instrumental, scope="production", rights_evidence="x")
        with self.assertRaisesRegex(ValueError, "identical_audio_paths"):
            bench.benchmark(self.vocal, self.vocal, scope="synthetic", rights_evidence="x")
        with self.assertRaisesRegex(ValueError, "both_note_event_files_required"):
            bench.benchmark(self.vocal, self.instrumental, scope="synthetic", rights_evidence="x",
                            vocal_notes_path=self.vocal_csv)
        silent = self.root / "silent.wav"
        write_pcm_wav(silent, [0.0] * (SR // 2))
        with self.assertRaisesRegex(ValueError, "audio_silent_or_invalid"):
            bench.benchmark(silent, self.instrumental, scope="synthetic", rights_evidence="x")
        truncated = self.root / "truncated.wav"
        truncated.write_bytes(self.vocal.read_bytes()[:-100])
        with self.assertRaisesRegex(ValueError, "audio_wav_truncated"):
            bench.benchmark(truncated, self.instrumental, scope="synthetic", rights_evidence="x")

    def test_cli_preserves_existing_output_and_inputs(self):
        output = self.root / "report.json"
        args = [
            "--vocal", str(self.vocal), "--instrumental", str(self.instrumental),
            "--vocal-notes", str(self.vocal_csv), "--instrumental-notes", str(self.inst_csv),
            "--scope", "synthetic", "--rights-evidence", "synthetic fixture", "--hop-ms", "250",
        ]
        self.assertEqual(bench.main([*args, "--output", str(output)]), 0)
        first = output.read_bytes()
        payload = json.loads(first)
        self.assertEqual(payload["transposition_semitones"], 5)
        self.assertEqual(bench.main([*args, "--output", str(output)]), 2)
        self.assertEqual(output.read_bytes(), first)
        original_vocal = self.vocal.read_bytes()
        self.assertEqual(bench.main([*args, "--output", str(self.vocal)]), 2)
        self.assertEqual(self.vocal.read_bytes(), original_vocal)
        self.assertNotEqual(bench.main([*args, "--hop-ms", "nan", "--output", str(self.root / "bad.json")]), 0)
        self.assertFalse((self.root / "bad.json").exists())

    def test_note_csv_parser_matches_upstream_contract(self):
        header = note_events.HEADER + "\n"
        parsed = note_events.parse_basic_pitch_csv(
            header + "0.25,0.5,60,100\n0.25,0.5,64,100,0,1,-1\n", 1.0)
        self.assertEqual(len(parsed), 2)
        self.assertEqual(parsed[1]["pitch_bend"], [0, 1, -1])
        self.assertEqual(len(note_events.parse_basic_pitch_csv(header + "0,0.1,60,0\n", 1.0)), 1)
        bad_rows = (
            ("0,NaN,60,100", "note_evidence_event_invalid"),
            ("0,1,128,100", "note_evidence_event_invalid"),
            ("0,2,60,100", "note_evidence_event_invalid"),
            ("0,1,60,100,no", "note_evidence_pitch_bend_invalid"),
            ("1,0.5,60,100", "note_evidence_event_invalid"),
        )
        for row, reason in bad_rows:
            with self.subTest(row=row), self.assertRaisesRegex(ValueError, reason):
                note_events.parse_basic_pitch_csv(header + row + "\n", 1.0)
        for raw, reason in (
            ("start,end,pitch,velocity\n0,1,60,100\n", "note_evidence_header_invalid"),
            (header, "note_evidence_empty"),
            (header + "\n \n", "note_evidence_empty"),
        ):
            with self.subTest(reason=reason), self.assertRaisesRegex(ValueError, reason):
                note_events.parse_basic_pitch_csv(raw, 1.0)
        too_many = header + "".join(f"0,0.1,60,100\n" for _ in range(50_001))
        with self.assertRaisesRegex(ValueError, "note_evidence_note_budget_exceeded"):
            note_events.parse_basic_pitch_csv(too_many, 1.0)

    def test_fixture_generator_is_deterministic_and_exclusive(self):
        directory = self.root / "fixture"
        manifest = generate_fixture.generate_directory(directory)
        self.assertEqual(manifest["scope"], "synthetic")
        self.assertFalse(manifest["human_performance"])
        for name in manifest["files"].values():
            self.assertTrue((directory / name).is_file(), name)
        with self.assertRaisesRegex(ValueError, "fixture_output_exists"):
            generate_fixture.generate_directory(directory)
        other = self.root / "fixture2"
        generate_fixture.generate_directory(other)
        for name in manifest["files"].values():
            self.assertEqual((directory / name).read_bytes(), (other / name).read_bytes())

    def test_basic_pitch_wrapper_fails_closed_without_dependency(self):
        directory = self.root / "fixture-bp"
        generate_fixture.generate_directory(directory)
        audio = directory / "synthetic-vocal.wav"
        output = self.root / "bp.csv"
        report = self.root / "bp.json"
        with mock.patch.object(run_basic_pitch.importlib, "import_module",
                               side_effect=ModuleNotFoundError("basic_pitch")):
            result = run_basic_pitch.transcribe(audio, output, report)
        self.assertEqual(result["status"], "dependency_unavailable")
        self.assertFalse(output.exists())
        self.assertFalse(report.exists())
        with mock.patch.object(run_basic_pitch.importlib, "import_module",
                               side_effect=ModuleNotFoundError("basic_pitch")):
            code = run_basic_pitch.main(["--audio", str(audio), "--output-csv", str(output)])
        self.assertEqual(code, 3)
        self.assertFalse(output.exists())
        with self.assertRaisesRegex(ValueError, "audio_file_missing"):
            run_basic_pitch.transcribe(self.root / "missing.wav", output)
        existing = self.root / "exists.csv"
        existing.write_text("keep", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "output_csv_already_exists"):
            run_basic_pitch.transcribe(audio, existing)
        self.assertEqual(existing.read_text(encoding="utf-8"), "keep")

    def test_synctoolbox_wrapper_fails_closed_without_dependency(self):
        directory = self.root / "fixture-st"
        generate_fixture.generate_directory(directory)
        vocal = directory / "synthetic-vocal.wav"
        instrumental = directory / "synthetic-instrumental.wav"
        output = self.root / "alignment.json"
        with mock.patch.object(run_synctoolbox.importlib, "import_module",
                               side_effect=ModuleNotFoundError("synctoolbox")):
            result = run_synctoolbox.align(vocal, instrumental, output)
        self.assertEqual(result["status"], "dependency_unavailable")
        self.assertEqual(result["dependency"], "synctoolbox")
        self.assertFalse(output.exists())
        with self.assertRaisesRegex(ValueError, "vocal_audio_missing"):
            run_synctoolbox.align(self.root / "missing.wav", instrumental, output)
        existing = self.root / "existing-alignment.json"
        existing.write_text("keep", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "output_already_exists"):
            run_synctoolbox.align(vocal, instrumental, existing)
        self.assertEqual(existing.read_text(encoding="utf-8"), "keep")

    def test_license_catalog_declares_primary_tools_and_noncommercial_limits(self):
        catalog = json.loads((TOOLS / "licenses.json").read_text(encoding="utf-8"))
        components = catalog["components"]
        self.assertEqual(components["basic-pitch"]["spdx"], "Apache-2.0")
        self.assertEqual(components["synctoolbox"]["spdx"], "MIT")
        self.assertEqual(components["madmom"]["weights_license"], "CC-BY-NC-SA-4.0")
        self.assertEqual(components["madmom"]["review_status"], "rejected_for_product_redistribution")
        self.assertEqual(components["transcpybe"]["review_status"], "rejected_for_product_redistribution")
        self.assertEqual(components["sheet-sage"]["review_status"], "pending")

    def test_global_dtw_preserves_unmatched_vocal_prefix(self):
        def features(pitches):
            return {"chroma": [[float(j == p) for j in range(12)] for p in pitches],
                    "onset": [0.0] * len(pitches),
                    "frame_times": [0.25 * i for i in range(len(pitches))]}
        result = bench.align_dtw(features([1, 0, 2]), features([0, 2]), 0)
        self.assertEqual(result["x_frames"], [0, 1, 2])
        self.assertEqual(result["y_frames"], [0, 0, 1])
        self.assertEqual(result["x_coverage_fraction"], 1.0)
        self.assertAlmostEqual(result["normalized_cost"], 1.0 / 3.0)
        self.assertEqual(result["y_times"], sorted(result["y_times"]))

    def test_global_dtw_distinguishes_full_path_and_representative_coverage(self):
        def features(pitches):
            return {"chroma": [[float(j == p) for j in range(12)] for p in pitches],
                    "onset": [0.0] * len(pitches),
                    "frame_times": [0.25 * i for i in range(len(pitches))]}
        result = bench.align_dtw(features([0, 2]), features([0, 0, 2, 2]), 0)
        self.assertEqual(result["x_full_path_coverage_fraction"], 1.0)
        self.assertEqual(result["y_full_path_coverage_fraction"], 1.0)
        self.assertEqual(result["y_coverage_fraction"], 0.5)
        self.assertEqual(result["diagonal_steps"], 1)
        self.assertEqual(result["vocal_only_steps"], 0)
        self.assertEqual(result["instrumental_only_steps"], 2)
        self.assertEqual(result["normalized_cost"], 0.0)

    def test_global_dtw_full_coverage_does_not_imply_acoustic_match(self):
        def features(pitch):
            return {"chroma": [[float(j == pitch) for j in range(12)]] * 3,
                    "onset": [0.0] * 3, "frame_times": [0.0, 0.25, 0.5]}
        result = bench.align_dtw(features(0), features(6), 0)
        self.assertEqual(result["x_full_path_coverage_fraction"], 1.0)
        self.assertEqual(result["y_full_path_coverage_fraction"], 1.0)
        self.assertEqual(result["normalized_cost"], 1.0)
        self.assertEqual(result["diagonal_steps"], 2)

    def test_dtw_rejects_empty_input(self):
        empty = {"chroma": [], "onset": [], "frame_times": []}
        one = {"chroma": [[1.0] + [0.0] * 11], "onset": [0.0], "frame_times": [0.0]}
        with self.assertRaisesRegex(ValueError, "alignment_empty"):
            bench.align_dtw(empty, one, 0)

    def test_wav_budget_is_checked_before_readframes(self):
        with mock.patch.object(bench, "MAX_PCM_SAMPLES", 1):
            with mock.patch.object(wave.Wave_read, "readframes",
                                   side_effect=AssertionError("must not read oversized audio")):
                with self.assertRaisesRegex(ValueError, "audio_sample_budget_exceeded"):
                    bench.read_pcm_wav(self.vocal)
        with mock.patch.object(wave.Wave_read, "readframes",
                               side_effect=AssertionError("must not read excessive duration")):
            with self.assertRaisesRegex(ValueError, "audio_duration_outside_budget"):
                bench.read_pcm_wav(self.vocal, max_seconds=1.0)

    def test_note_matching_budget_rejected_before_alignment(self):
        with mock.patch.object(bench, "MAX_NOTE_COMPARISONS", 1):
            with self.assertRaisesRegex(ValueError, "note_matching_budget_exceeded"):
                bench.note_metrics(self.vocal_events, self.inst_events, 5, {})

    def test_note_matching_excludes_disjoint_and_touching_intervals(self):
        alignment = {"x_times": [1.0, 2.0], "y_times": [3.0, 4.0]}
        def note(start, end):
            return {"start": start, "end": end, "pitch": 60, "velocity": 100}
        report = bench.note_metrics(
            [note(0.1, 0.5), note(0.5, 1.0), note(2.0, 2.5), note(3.0, 4.0)],
            [note(3.0, 3.2), note(4.0, 4.2)], 0, alignment)
        self.assertEqual(report["vocal_notes_in_aligned_span"], 0)
        self.assertEqual(report["matched_notes"], 0)
        self.assertEqual(report["recall"], 0.0)

    def test_note_matching_reports_only_observed_endpoint_errors(self):
        alignment = {"x_times": [1.0, 2.0], "y_times": [3.0, 4.0]}
        def note(start, end, pitch):
            return {"start": start, "end": end, "pitch": pitch, "velocity": 100}
        report = bench.note_metrics(
            [note(0.5, 1.5, 60), note(1.5, 2.5, 64)],
            [note(3.0, 3.5, 60), note(3.5, 4.0, 64)], 0, alignment)
        self.assertEqual(report["matched_notes"], 2)
        self.assertEqual(report["onset_error_sample_count"], 1)
        self.assertEqual(report["offset_error_sample_count"], 1)
        self.assertEqual(report["onset_absolute_error_ms"]["max"], 0.0)
        self.assertEqual(report["offset_absolute_error_ms"]["max"], 0.0)

    def test_indexed_note_candidates_equal_exhaustive_oracle(self):
        rng = random.Random(417)
        events = [{"start": rng.randrange(0, 400) / 100,
                   "end": 5.0, "pitch": rng.randrange(0, 128), "velocity": 100}
                  for _ in range(300)]
        # Exact floating boundaries, duplicate times, same pitch class in octaves.
        for time in (0.5, 0.75, 1.0, 1.25, 1.5, math.nextafter(1.25, math.inf),
                     math.nextafter(0.75, -math.inf)):
            for pitch in (0, 12, 60):
                events.append({"start": time, "end": 5.0, "pitch": pitch, "velocity": 100})
        rng.shuffle(events)
        buckets = bench._index_notes_by_pitch_class(events)
        for start in (0.0, 0.25, 0.75, 1.0, 1.25, 2.13, 3.99, 4.5):
            for tolerance in (0.0, 0.1, 0.25, 1.0):
                for pitch_class in range(12):
                    expected = [(i, event, float(event["start"]) - start)
                                for i, event in enumerate(events)
                                if event["pitch"] % 12 == pitch_class
                                and abs(float(event["start"]) - start) <= tolerance]
                    actual = sorted(bench._matching_note_entries(
                        buckets[pitch_class], start, tolerance), key=lambda entry: entry[0])
                    self.assertEqual(actual, expected)

    def test_indexed_matching_preserves_original_tie_break_order(self):
        alignment = {"x_times": [0.0, 2.0], "y_times": [0.0, 2.0]}
        vocal = [{"start": 1.0, "end": 1.5, "pitch": 60, "velocity": 100}]
        inst = [{"start": 1.25, "end": 1.5, "pitch": 72, "velocity": 100},
                {"start": 0.75, "end": 1.0, "pitch": 60, "velocity": 100}]
        report = bench.note_metrics(vocal, inst, 0, alignment)
        self.assertEqual(report["matched_notes"], 1)
        self.assertEqual(report["offset_absolute_error_ms"]["max"], 0.0)

    def test_onset_index_matches_exhaustive_greedy_oracle(self):
        rng = random.Random(4146)
        for _ in range(240):
            a = sorted(rng.choice(range(31)) / 10.0 for _ in range(rng.randrange(15)))
            b = sorted(rng.choice(range(31)) / 10.0 for _ in range(rng.randrange(15)))
            tolerance = rng.choice((0.0, 0.1, 0.15, 0.25, 0.5))
            pairs = sorted((abs(vt-it), vi, ii) for vi, vt in enumerate(a)
                           for ii, it in enumerate(b) if abs(vt-it) <= tolerance)
            used_v, used_i = set(), set()
            for _, vi, ii in pairs:
                if vi not in used_v and ii not in used_i:
                    used_v.add(vi)
                    used_i.add(ii)
            self.assertEqual(bench._match_onset_peaks(a, b, tolerance), len(used_v))

    def test_onset_candidate_budget_fails_closed(self):
        with mock.patch.object(bench, "MAX_ONSET_CANDIDATES", 3):
            with self.assertRaisesRegex(ValueError, "onset_candidate_budget_exceeded"):
                bench._match_onset_peaks([0.0, 0.0], [0.0, 0.0], 0.1)
        self.assertEqual(bench._match_onset_peaks([0.0, 2.0], [1.0, 3.0], 0.25), 0)

    def test_disjoint_rhythm_peaks_report_zero_not_missing(self):
        frames = [[1.0] + [0.0] * 11 for _ in range(8)]
        times = [float(i) for i in range(8)]
        a = {"chroma": frames, "frame_times": times, "frame_seconds": 1.0,
             "onset": [0., 1., 0., 0., 0., 0., 0., 0.]}
        b = {**a, "onset": [0., 0., 0., 0., 0., 1., 0., 0.]}
        alignment = {"x_frames": list(range(8)), "y_frames": list(range(8)),
                     "x_times": times, "y_times": times}
        result = bench.rhythm_metrics(a, b, alignment)
        self.assertEqual(result["onset_peak_matched"], 0)
        self.assertEqual(result["onset_peak_f1"], 0.0)

    def test_key_estimator_transposition_pair(self):
        vocal = bench.extract_features(bench.read_pcm_wav(self.vocal)[0], SR)
        instrumental = bench.extract_features(bench.read_pcm_wav(self.instrumental)[0], SR)
        shift, _, margin, _ = bench.estimate_shift(vocal, instrumental)
        self.assertEqual(shift, 5)
        self.assertGreater(margin, 0.0)
        alignment = bench.align_dtw(vocal, instrumental, shift)
        self.assertLess(alignment["normalized_cost"], 0.35)
        self.assertGreater(alignment["x_coverage_fraction"], 0.5)


if __name__ == "__main__":
    unittest.main(verbosity=2)
