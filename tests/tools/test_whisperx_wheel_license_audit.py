import hashlib
import sys
import tempfile
import unittest
import zipfile
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools"))
from whisperx_wheel_license_audit import inspect_wheel


class WheelLicenseAuditTests(unittest.TestCase):
    def test_reads_metadata_and_license_file_with_hash(self):
        with tempfile.TemporaryDirectory() as temp:
            wheel = Path(temp) / "demo-1.0-py3-none-any.whl"
            license_bytes = b"MIT License\n"
            with zipfile.ZipFile(wheel, "w") as archive:
                archive.writestr(
                    "demo-1.0.dist-info/METADATA",
                    "Metadata-Version: 2.1\nName: demo\nVersion: 1.0\n"
                    "License: MIT\nLicense-File: LICENSE\n",
                )
                archive.writestr("demo-1.0.dist-info/LICENSE", license_bytes)
            result = inspect_wheel(wheel, hashlib.sha256(wheel.read_bytes()).hexdigest())
            self.assertEqual(result["metadata_license"], "MIT")
            self.assertEqual(result["version"], "1.0")
            self.assertEqual(
                result["license_evidence_files"][0]["sha256"],
                hashlib.sha256(license_bytes).hexdigest(),
            )
            self.assertEqual(result["status"], "EVIDENCE_PRESENT_REQUIRES_HUMAN_REVIEW")

    def test_rejects_wheel_hash_mismatch(self):
        with tempfile.TemporaryDirectory() as temp:
            wheel = Path(temp) / "demo-1.0-py3-none-any.whl"
            with zipfile.ZipFile(wheel, "w") as archive:
                archive.writestr(
                    "demo-1.0.dist-info/METADATA",
                    "Metadata-Version: 2.1\nName: demo\nVersion: 1.0\n",
                )
            with self.assertRaisesRegex(ValueError, "wheel hash mismatch"):
                inspect_wheel(wheel, "0" * 64)


if __name__ == "__main__":
    unittest.main()
