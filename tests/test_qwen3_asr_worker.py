import hashlib
import importlib.util
import json
import tempfile
import unittest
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

if __name__ == "__main__":
    unittest.main()
