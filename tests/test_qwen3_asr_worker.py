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
    def _valid_manifest(self, root):
        model_dir = root / "model"
        model_dir.mkdir()
        files = []
        for name in sorted(worker.REQUIRED_FILES):
            payload = ("fixture:" + name).encode("utf-8")
            target = model_dir / name
            target.write_bytes(payload)
            files.append({"path": name, "sha256": hashlib.sha256(payload).hexdigest()})
        data = {
            "schema_version": 1,
            "engine_id": "qwen3-asr",
            "package": {"name": "qwen-asr", "version": worker.PACKAGE_VERSION},
            "model": {
                "repo": worker.MODEL_REPO,
                "revision": worker.MODEL_REVISION,
                "license_spdx": "Apache-2.0",
                "directory": "model",
                "files": files,
            },
            "runtime": {
                "device": "cpu",
                "dtype": "float32",
                "batch_size": 1,
                "network": "disabled",
            },
        }
        return self._write_manifest(root, data)

    def _write_manifest(self, root, data):
        path = root / "manifest.json"
        path.write_text(json.dumps(data), encoding="utf-8")
        digest = hashlib.sha256(path.read_bytes()).hexdigest()
        return path, digest

    def _assert_manifest_error(self, path, digest, expected_code):
        with self.assertRaises(worker.WorkerError) as error:
            worker.load_manifest(path, digest)
        self.assertEqual(error.exception.code, expected_code)

    def test_valid_manifest_and_exact_model_file_set_are_accepted(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, digest = self._valid_manifest(root)
            manifest, model_dir = worker.load_manifest(path, digest)
            self.assertEqual(manifest["engine_id"], "qwen3-asr")
            self.assertEqual(model_dir, (root / "model").resolve())

    def test_manifest_digest_mismatch_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "manifest.json"
            path.write_text("{}", encoding="utf-8")
            self._assert_manifest_error(path, "0" * 64, "manifest_hash_mismatch")

    def test_invalid_expected_manifest_digest_is_rejected(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            self._assert_manifest_error(path, "not-a-sha256", "expected_manifest_hash_invalid")

    def test_unpinned_revision_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            data = json.loads(path.read_text(encoding="utf-8"))
            data["model"]["revision"] = "main"
            path, digest = self._write_manifest(root, data)
            self._assert_manifest_error(path, digest, "model_revision_mismatch")

    def test_model_file_digest_mismatch_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, digest = self._valid_manifest(root)
            (root / "model" / "config.json").write_bytes(b"tampered")
            self._assert_manifest_error(path, digest, "model_file_hash_mismatch")

    def test_unlisted_extra_model_file_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, digest = self._valid_manifest(root)
            (root / "model" / "unexpected.bin").write_bytes(b"extra")
            self._assert_manifest_error(path, digest, "model_file_set_mismatch")

    def test_required_model_file_missing_from_manifest_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            data = json.loads(path.read_text(encoding="utf-8"))
            data["model"]["files"] = [
                item for item in data["model"]["files"] if item["path"] != "config.json"
            ]
            path, digest = self._write_manifest(root, data)
            self._assert_manifest_error(path, digest, "model_required_file_missing")

    def test_duplicate_model_file_entry_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            data = json.loads(path.read_text(encoding="utf-8"))
            data["model"]["files"].append(dict(data["model"]["files"][0]))
            path, digest = self._write_manifest(root, data)
            self._assert_manifest_error(path, digest, "model_file_manifest_invalid")

    def test_unverified_model_license_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            data = json.loads(path.read_text(encoding="utf-8"))
            data["model"]["license_spdx"] = "UNVERIFIED"
            path, digest = self._write_manifest(root, data)
            self._assert_manifest_error(path, digest, "model_license_unverified")

    def test_runtime_policy_deviation_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            path, _ = self._valid_manifest(root)
            data = json.loads(path.read_text(encoding="utf-8"))
            data["runtime"]["network"] = "enabled"
            path, digest = self._write_manifest(root, data)
            self._assert_manifest_error(path, digest, "runtime_policy_mismatch")

    def test_path_traversal_is_rejected(self):
        with tempfile.TemporaryDirectory() as temp:
            with self.assertRaises(worker.WorkerError) as error:
                worker._safe_path(Path(temp), "../escape.bin", False)
            self.assertEqual(error.exception.code, "manifest_path_invalid")

    def test_bootstrap_requirements_are_not_mistaken_for_a_complete_lock(self):
        root = Path(__file__).parents[1] / "tools" / "qwen3-asr"
        requirements = (root / "requirements-bootstrap.txt").read_text(encoding="utf-8")
        self.assertIn("complete transitive hash lock exists", requirements)
        self.assertNotIn("--hash=sha256:", requirements)
        self.assertFalse((root / "requirements.lock").exists())


if __name__ == "__main__":
    unittest.main()
