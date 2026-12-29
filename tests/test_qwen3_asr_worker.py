import hashlib
import importlib.util
import json
import math
import sys
import tempfile
import types
import unittest
import wave
from unittest import mock
from pathlib import Path

SPEC = importlib.util.spec_from_file_location(
    "qwen_worker", Path(__file__).parents[1] / "tools" / "qwen3-asr" / "worker.py"
)
worker = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(worker)

class QwenWorkerManifestTests(unittest.TestCase):
    def test_manifest_digest_mismatch_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "manifest.json"
            path.write_text("{}", encoding="utf-8")
            with self.assertRaises(worker.WorkerError) as error:
                worker.load_manifest(path, "0" * 64)
            self.assertEqual(error.exception.code, "manifest_hash_mismatch")

    def test_unpinned_revision_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            (root / "model").mkdir()
            data = {
                "schema_version": 1, "engine_id": "qwen3-asr",
                "package": {"name": "qwen-asr", "version": worker.PACKAGE_VERSION},
                "model": {"repo": worker.MODEL_REPO, "revision": "main",
                          "license_spdx": "Apache-2.0", "directory": "model", "files": []},
                "runtime": {"device": "cpu", "dtype": "float32", "batch_size": 1, "network": "disabled"},
            }
            path = root / "manifest.json"
            path.write_text(json.dumps(data), encoding="utf-8")
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            with self.assertRaises(worker.WorkerError) as error:
                worker.load_manifest(path, digest)
            self.assertEqual(error.exception.code, "model_revision_mismatch")

    def test_bootstrap_requirements_are_not_mistaken_for_a_complete_lock(self):
        root = Path(__file__).parents[1] / "tools" / "qwen3-asr"
        requirements = (root / "requirements-bootstrap.txt").read_text(encoding="utf-8")
        self.assertIn("complete transitive hash lock exists", requirements)
        self.assertNotIn("--hash=sha256:", requirements)
        self.assertFalse((root / "requirements.lock").exists())

    def test_path_traversal_is_rejected(self):
        with tempfile.TemporaryDirectory() as temp:
            with self.assertRaises(worker.WorkerError) as error:
                worker._safe_path(Path(temp), "../escape.bin", False)
            self.assertEqual(error.exception.code, "manifest_path_invalid")



RUNTIME = {"device": "cpu", "dtype": "float32", "batch_size": 1, "network": "disabled"}

def _files(directory, names):
    directory.mkdir()
    out = []
    for name in sorted(names):
        (directory / name).write_bytes(name.encode())
        out.append({"path": name, "sha256": hashlib.sha256(name.encode()).hexdigest()})
    return out

def _build(root, aligner="default", mutate=None):
    manifest = {"schema_version": 1, "engine_id": "qwen3-asr",
                "package": {"name": "qwen-asr", "version": worker.PACKAGE_VERSION},
                "model": {"repo": worker.MODEL_REPO, "revision": worker.MODEL_REVISION,
                          "license_spdx": "Apache-2.0", "directory": "model",
                          "files": _files(root / "model", worker.REQUIRED_FILES)},
                "runtime": dict(RUNTIME)}
    if aligner == "default":
        manifest["forced_aligner"] = {"repo": worker.ALIGNER_REPO, "revision": worker.ALIGNER_REVISION,
                                      "license_spdx": "Apache-2.0", "directory": "aligner",
                                      "files": _files(root / "aligner", worker.ALIGNER_REQUIRED_FILES)}
    if mutate:
        mutate(manifest)
    path = root / "manifest.json"
    path.write_text(json.dumps(manifest), encoding="utf-8")
    return path, hashlib.sha256(path.read_bytes()).hexdigest()

def _wav(path, seconds=2):
    with wave.open(str(path), "wb") as stream:
        stream.setnchannels(1); stream.setsampwidth(2); stream.setframerate(8000)
        stream.writeframes(b"\0\0" * int(8000 * seconds))
    return path

def _stamp(text, start, end):
    return types.SimpleNamespace(text=text, start_time=start, end_time=end)

class FakeModel:
    calls = []
    stamps = []
    @classmethod
    def from_pretrained(cls, path, **kwargs):
        cls.calls.append(("load", path, kwargs))
        return cls()
    def transcribe(self, **kwargs):
        FakeModel.calls.append(("transcribe", kwargs))
        return [types.SimpleNamespace(text="ola mundo", language="Portuguese", time_stamps=FakeModel.stamps)]

class QwenForcedAlignerTests(unittest.TestCase):
    def run_worker(self, root, timestamps, stamps=None, aligner="default", seconds=2, mutate=None):
        FakeModel.calls, FakeModel.stamps = [], stamps or []
        path, digest = _build(root, aligner, mutate)
        audio = _wav(root / "a.wav", seconds)
        qwen = types.SimpleNamespace(Qwen3ASRModel=FakeModel)
        torch = types.SimpleNamespace(float32="f32")
        with mock.patch.dict(sys.modules, {"qwen_asr": qwen, "torch": torch}), \
             mock.patch.object(worker.importlib.metadata, "version", return_value=worker.PACKAGE_VERSION):
            return worker.transcribe(path, digest, audio, "pt-BR", timestamps)

    def test_default_is_not_requested_and_no_timestamp_call(self):
        with tempfile.TemporaryDirectory() as t:
            r = self.run_worker(Path(t), False)
            self.assertEqual(r["alignment"]["status"], "not_requested")
            self.assertNotIn("return_time_stamps", FakeModel.calls[-1][1])
            self.assertNotIn("forced_aligner", FakeModel.calls[0][2])

    def test_timestamps_without_aligner_not_available(self):
        with tempfile.TemporaryDirectory() as t:
            r = self.run_worker(Path(t), True, aligner=None)
            self.assertEqual(r["alignment"]["status"], "not_available")
            self.assertEqual(r["alignment"]["reason_code"], "forced_aligner_absent")
            self.assertEqual(r["text"], "ola mundo")

    def test_valid_timestamps_are_experimental_shadow_only(self):
        with tempfile.TemporaryDirectory() as t:
            root = Path(t)
            r = self.run_worker(root, True, [_stamp("ola", 0.0, 0.5), _stamp("mundo", 0.5, 1.0)])
            a = r["alignment"]
            self.assertEqual(a["status"], "EXPERIMENTAL_CANDIDATE_NEEDS_HUMAN_REVIEW")
            self.assertTrue(a["shadow_only"]); self.assertFalse(a["accepted"])
            self.assertFalse(a["singing_validated"])
            self.assertEqual(a["words"][1], {"text": "mundo", "start_seconds": 0.5, "end_seconds": 1.0})
            self.assertEqual(FakeModel.calls[0][1], str(root / "model"))
            self.assertEqual(FakeModel.calls[0][2]["forced_aligner"], str(root / "aligner"))
            self.assertIs(FakeModel.calls[1][1]["return_time_stamps"], True)

    def test_invalid_timestamps_rejected_not_corrected(self):
        cases = [[_stamp("a", math.nan, 1)], [_stamp("a", math.inf, math.inf)], [_stamp("a", -0.1, 1)],
                 [_stamp("a", 1, 0.5)], [_stamp("a", 0.5, 0.5)], [_stamp("a", 0, 1), _stamp("b", 0.5, 1.2)],
                 [_stamp("a", 0, 5)], [_stamp("", 0, 1)]]
        for stamps in cases:
            with self.subTest(stamps=stamps), tempfile.TemporaryDirectory() as t:
                a = self.run_worker(Path(t), True, stamps)["alignment"]
                self.assertEqual(a["status"], "rejected")
                self.assertNotIn("words", a)
                self.assertFalse(a["accepted"])

    def test_long_audio_exceeds_chunk_limit_and_skips_timestamps(self):
        with tempfile.TemporaryDirectory() as t:
            r = self.run_worker(Path(t), True, [_stamp("a", 0, 1)], seconds=181)
            self.assertEqual(r["alignment"]["reason_code"], "audio_exceeds_180s_timestamp_chunk_limit")
            self.assertNotIn("return_time_stamps", FakeModel.calls[-1][1])

    def test_word_count_is_capped(self):
        with self.assertRaises(worker.WorkerError) as e:
            worker.validate_timestamps([_stamp("a", 0, 0)] * (worker.MAX_ALIGNED_WORDS + 1), 10)
        self.assertEqual(e.exception.code, "timestamps_size_limit")

    def test_aligner_identity_mismatch_fails_closed(self):
        def bad(field, value):
            return lambda m: m["forced_aligner"].__setitem__(field, value)
        cases = [("repo", "Qwen/other", "forced_aligner_revision_mismatch"),
                 ("revision", "main", "forced_aligner_revision_mismatch"),
                 ("license_spdx", "MIT", "forced_aligner_license_unverified"),
                 ("directory", "model", "forced_aligner_directory_invalid"),
                 ("directory", "../aligner", "forced_aligner_directory_invalid")]
        for field, value, code in cases:
            with self.subTest(field=field, value=value), tempfile.TemporaryDirectory() as t:
                path, digest = _build(Path(t), mutate=bad(field, value))
                with self.assertRaises(worker.WorkerError) as e:
                    worker.load_manifest_with_aligner(path, digest)
                self.assertEqual(e.exception.code, code)

    def test_aligner_file_set_hash_and_missing_fail_closed(self):
        def run(change, code):
            with tempfile.TemporaryDirectory() as t:
                root = Path(t)
                path, digest = _build(root)
                change(root, json.loads(path.read_text()))
                path_digest = hashlib.sha256(path.read_bytes()).hexdigest()
                with self.assertRaises(worker.WorkerError) as e:
                    worker.load_manifest_with_aligner(path, path_digest)
                self.assertEqual(e.exception.code, code)
        def extra(root, m): (root / "aligner" / "extra.bin").write_bytes(b"x")
        def hash_change(root, m): (root / "aligner" / "config.json").write_bytes(b"tampered")
        def missing(root, m):
            m["forced_aligner"]["files"] = [f for f in m["forced_aligner"]["files"] if f["path"] != "model.safetensors"]
            (root / "manifest.json").write_text(json.dumps(m))
        run(extra, "model_file_set_mismatch")
        run(hash_change, "model_file_hash_mismatch")
        run(missing, "model_required_file_missing")

    def test_wrapped_timestamp_items(self):
        wrapped = types.SimpleNamespace(items=[_stamp("ola", 0.0, 0.5)])
        with tempfile.TemporaryDirectory() as t:
            a = self.run_worker(Path(t), True, wrapped)["alignment"]
            self.assertEqual(a["status"], worker.ALIGNMENT_STATUS_CANDIDATE)
            self.assertEqual(len(a["words"]), 1)

    def test_empty_timestamp_list_is_rejected(self):
        with tempfile.TemporaryDirectory() as t:
            a = self.run_worker(Path(t), True, [])["alignment"]
            self.assertEqual(a["status"], "rejected")
            self.assertEqual(a["reason_code"], "timestamps_empty")

    def test_exact_eight_required_files(self):
        self.assertEqual(len(worker.ALIGNER_REQUIRED_FILES), 8)
        for missing in worker.ALIGNER_REQUIRED_FILES:
            with self.subTest(missing=missing), tempfile.TemporaryDirectory() as t:
                root = Path(t)
                path, _ = _build(root)
                m = json.loads(path.read_text())
                (root / "aligner" / missing).unlink()
                m["forced_aligner"]["files"] = [entry for entry in m["forced_aligner"]["files"] if entry["path"] != missing]
                path.write_text(json.dumps(m))
                with self.assertRaises(worker.WorkerError) as e:
                    worker.load_manifest_with_aligner(path, hashlib.sha256(path.read_bytes()).hexdigest())
                self.assertEqual(e.exception.code, "model_required_file_missing")

    def test_declared_extra_file_fails_closed(self):
        with tempfile.TemporaryDirectory() as t:
            root = Path(t)
            path, _ = _build(root)
            m = json.loads(path.read_text())
            (root / "aligner" / "unexpected.bin").write_bytes(b"x")
            m["forced_aligner"]["files"].append({"path": "unexpected.bin", "sha256": hashlib.sha256(b"x").hexdigest()})
            path.write_text(json.dumps(m))
            with self.assertRaises(worker.WorkerError) as e:
                worker.load_manifest_with_aligner(path, hashlib.sha256(path.read_bytes()).hexdigest())
            self.assertEqual(e.exception.code, "forced_aligner_file_set_mismatch")

    def test_null_optional_manifest_fails_closed(self):
        with tempfile.TemporaryDirectory() as t:
            path, digest = _build(Path(t), mutate=lambda m: m.update(forced_aligner=None))
            with self.assertRaises(worker.WorkerError) as e:
                worker.load_manifest_with_aligner(path, digest)
            self.assertEqual(e.exception.code, "forced_aligner_manifest_invalid")

    def test_aligner_symlink_fails_closed(self):
        with tempfile.TemporaryDirectory() as t:
            root = Path(t)
            path, digest = _build(root)
            target = root / "outside.bin"; target.write_bytes(b"config.json")
            (root / "aligner" / "config.json").unlink()
            try:
                (root / "aligner" / "config.json").symlink_to(target)
            except OSError:
                self.skipTest("symlinks unavailable")
            with self.assertRaises(worker.WorkerError) as e:
                worker.load_manifest_with_aligner(path, digest)
            self.assertEqual(e.exception.code, "model_symlink_forbidden")

if __name__ == "__main__":
    unittest.main()
