import hashlib
import importlib.util
import tempfile
import unittest
import zipfile
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[2]
AUDITOR_PATH = REPO_ROOT / "tools" / "whisperx-wheel-license-audit.py"
SPEC = importlib.util.spec_from_file_location("whisperx_wheel_license_audit", AUDITOR_PATH)
if SPEC is None or SPEC.loader is None:
    raise ImportError(f"cannot load wheel license auditor from {AUDITOR_PATH}")
AUDITOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(AUDITOR)
inspect_wheel = AUDITOR.inspect_wheel


class WheelLicenseAuditTests(unittest.TestCase):
    def _wheel(self, temp, metadata, license_text=None):
        wheel = Path(temp) / "demo-1.0-py3-none-any.whl"
        with zipfile.ZipFile(wheel, "w") as archive:
            archive.writestr("demo-1.0.dist-info/METADATA", metadata)
            if license_text is not None:
                archive.writestr("demo-1.0.dist-info/LICENSE", license_text)
        return wheel

    def test_reads_metadata_and_license_file_with_hash(self):
        with tempfile.TemporaryDirectory() as temp:
            license_bytes = b"MIT License\n"
            wheel = self._wheel(
                temp,
                "Metadata-Version: 2.1\nName: demo\nVersion: 1.0\n"
                "License: MIT\nLicense-File: LICENSE\n",
                license_bytes,
            )
            result = inspect_wheel(wheel, hashlib.sha256(wheel.read_bytes()).hexdigest())
            self.assertEqual(result["metadata_license"], "MIT")
            self.assertEqual(result["version"], "1.0")
            self.assertEqual(
                result["license_evidence_files"][0]["sha256"],
                hashlib.sha256(license_bytes).hexdigest(),
            )
            self.assertEqual(result["status"], "EVIDENCE_PRESENT_REQUIRES_HUMAN_REVIEW")

    def test_unknown_metadata_stays_unresolved_even_with_license_file(self):
        with tempfile.TemporaryDirectory() as temp:
            wheel = self._wheel(
                temp,
                "Metadata-Version: 2.1\nName: demo\nVersion: 1.0\nLicense: UNKNOWN\n",
                b"License text\n",
            )
            result = inspect_wheel(wheel, hashlib.sha256(wheel.read_bytes()).hexdigest())
            self.assertEqual(result["status"], "REVIEW_REQUIRED_UNKNOWN_LICENSE_METADATA")


    def test_license_file_without_metadata_is_evidence_not_approved(self):
        with tempfile.TemporaryDirectory() as temp:
            wheel = self._wheel(
                temp,
                "Metadata-Version: 2.1\\nName: demo\\nVersion: 1.0\\n",
                b"MIT License\\nPermission is hereby granted.",
            )
            result = inspect_wheel(wheel, hashlib.sha256(wheel.read_bytes()).hexdigest())
            self.assertEqual(result["status"], "EVIDENCE_LICENSE_FILE_ONLY_REQUIRES_HUMAN_REVIEW")
            self.assertIn("MIT License", result["license_evidence_files"][0]["text_excerpt"])
            self.assertFalse(result["license_evidence_files"][0]["text_truncated"])

    def test_rejects_wheel_hash_mismatch(self):
        with tempfile.TemporaryDirectory() as temp:
            wheel = self._wheel(
                temp,
                "Metadata-Version: 2.1\nName: demo\nVersion: 1.0\n",
            )
            with self.assertRaisesRegex(ValueError, "wheel hash mismatch"):
                inspect_wheel(wheel, "0" * 64)


if __name__ == "__main__":
    unittest.main()
