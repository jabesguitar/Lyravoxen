import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[2]
AUDITOR_PATH = REPO_ROOT / "tools" / "whisperx-runtime-snapshot-audit.py"
SPEC = importlib.util.spec_from_file_location("whisperx_runtime_snapshot_audit", AUDITOR_PATH)
if SPEC is None or SPEC.loader is None:
    raise ImportError(f"cannot load runtime snapshot auditor from {AUDITOR_PATH}")
AUDITOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(AUDITOR)
build_snapshot = AUDITOR.build_snapshot


class RuntimeSnapshotAuditTests(unittest.TestCase):
    def _fixture(self, root):
        names = {
            "torch": "2.8.0+cpu",
            "torchaudio": "2.8.0+cpu",
            "torchvision": "0.23.0+cpu",
            "whisperx": "3.8.6",
        }
        hashes = {name: (str(index) * 64)[:64] for index, name in enumerate(names, 1)}
        freeze = "".join(f"{name}=={version}\n" for name, version in names.items())
        lock = "".join(f"{name}=={version} --hash=sha256:{hashes[name]}\n" for name, version in names.items())
        (root / "pip-freeze.txt").write_text(freeze, encoding="utf-8")
        (root / "requirements-windows-py311-cpu-candidate.lock").write_text(lock, encoding="utf-8")
        (root / "distributions.json").write_text(json.dumps({
            "implementation": "CPython",
            "python": "3.11.9",
            "architecture_bits": 64,
            "platform": "Windows-11",
            "packages": {name: {"version": version} for name, version in names.items()},
        }), encoding="utf-8")
        (root / "wheelhouse-manifest.json").write_text(json.dumps([
            {"name": name, "version": version, "wheel": f"{name}-{version}.whl", "sha256": hashes[name]}
            for name, version in names.items()
        ]), encoding="utf-8")

    def test_builds_deterministic_candidate_snapshot(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            self._fixture(root)
            first = build_snapshot(root)
            second = build_snapshot(root)
            self.assertEqual(first["runtime_snapshot_sha256"], second["runtime_snapshot_sha256"])
            self.assertEqual(first["package_count"], 4)
            self.assertTrue(first["candidate_only"])
            self.assertFalse(first["eligible_for_runner"])

    def test_rejects_missing_wheel_from_manifest(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            self._fixture(root)
            (root / "wheelhouse-manifest.json").write_text("[]", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "package set mismatch"):
                build_snapshot(root)

    def test_rejects_lock_hash_mismatch(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            self._fixture(root)
            lock = root / "requirements-windows-py311-cpu-candidate.lock"
            lock.write_text(lock.read_text().replace("1" * 64, "f" * 64), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "lock/wheel hash mismatch"):
                build_snapshot(root)

    def test_rejects_python_version_outside_311(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            self._fixture(root)
            distributions = root / "distributions.json"
            payload = json.loads(distributions.read_text(encoding="utf-8"))
            payload["python"] = "3.12.1"
            distributions.write_text(json.dumps(payload), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "runtime_python_version_unsupported"):
                build_snapshot(root)

    def test_rejects_non_cpu_torch(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            self._fixture(root)
            freeze = root / "pip-freeze.txt"
            freeze.write_text(freeze.read_text().replace("torch==2.8.0+cpu", "torch==2.8.0"), encoding="utf-8")
            lock = root / "requirements-windows-py311-cpu-candidate.lock"
            lock.write_text(lock.read_text().replace("torch==2.8.0+cpu", "torch==2.8.0"), encoding="utf-8")
            distributions = root / "distributions.json"
            payload = json.loads(distributions.read_text(encoding="utf-8"))
            payload["packages"]["torch"]["version"] = "2.8.0"
            distributions.write_text(json.dumps(payload), encoding="utf-8")
            manifest = root / "wheelhouse-manifest.json"
            rows = json.loads(manifest.read_text(encoding="utf-8"))
            next(row for row in rows if row["name"] == "torch")["version"] = "2.8.0"
            manifest.write_text(json.dumps(rows), encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "CPU-only"):
                build_snapshot(root)


if __name__ == "__main__":
    unittest.main()
