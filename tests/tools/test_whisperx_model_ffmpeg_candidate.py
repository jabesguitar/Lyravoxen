import hashlib
import json
import sys
import tempfile
import unittest
from pathlib import Path
from types import SimpleNamespace

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "tools" / "whisperx-aligner"))
from audit_model_ffmpeg_candidate import build_candidate, find_immutable_model_revision, model_directory_fingerprint


class ModelFfmpegCandidateTests(unittest.TestCase):
    def _fixture(self, root, with_revision=True):
        model = root / "WhisperXModels"
        if with_revision:
            snapshot = model / "models--jonatasgrosman--wav2vec2-large-xlsr-53-portuguese" / "snapshots" / ("a" * 40)
        else:
            snapshot = model
        snapshot.mkdir(parents=True)
        (snapshot / "config.json").write_text('{"model_type":"wav2vec2"}', encoding="utf-8")
        fingerprint = model_directory_fingerprint(model)
        worker = root / "align.py"
        worker.write_text("print('worker')", encoding="utf-8")
        manifest = root / "manifest.json"
        manifest.write_text(json.dumps({
            "status": "verified_offline",
            "offline": True,
            "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            "model_directory": str(model.resolve()),
            "model_directory_sha256": fingerprint["sha256"],
            "model_file_count": fingerprint["file_count"],
            "model_total_bytes": fingerprint["total_bytes"],
            "worker_script_sha256": hashlib.sha256(worker.read_bytes()).hexdigest(),
        }), encoding="utf-8")
        ffmpeg = root / "ffmpeg.exe"
        ffmpeg.write_bytes(b"fake-ffmpeg-binary")
        runner = lambda *args, **kwargs: SimpleNamespace(returncode=0, stdout="ffmpeg version 7.1 test build\n", stderr="")
        return manifest, model, ffmpeg, worker, runner

    def test_collects_model_revision_and_ffmpeg_hash_as_candidate_only(self):
        with tempfile.TemporaryDirectory() as temp:
            manifest, model, ffmpeg, worker, runner = self._fixture(Path(temp))
            result = build_candidate(manifest, model, ffmpeg, worker, runner=runner)
            self.assertEqual(result["model_revision"], "a" * 40)
            self.assertEqual(result["ffmpeg"]["version_line"], "ffmpeg version 7.1 test build")
            self.assertEqual(result["ffmpeg"]["sha256"], hashlib.sha256(ffmpeg.read_bytes()).hexdigest())
            self.assertTrue(result["candidate_only"])
            self.assertFalse(result["eligible_for_runner"])

    def test_missing_immutable_revision_is_not_invented(self):
        with tempfile.TemporaryDirectory() as temp:
            _, model, _, _, _ = self._fixture(Path(temp), with_revision=False)
            revision, status = find_immutable_model_revision(model)
            self.assertIsNone(revision)
            self.assertEqual(status, "model_revision_missing_or_ambiguous")

    def test_rejects_model_manifest_hash_mismatch(self):
        with tempfile.TemporaryDirectory() as temp:
            manifest, model, ffmpeg, worker, runner = self._fixture(Path(temp))
            data = json.loads(manifest.read_text())
            data["model_directory_sha256"] = "0" * 64
            manifest.write_text(json.dumps(data))
            with self.assertRaisesRegex(ValueError, "model_directory_hash_mismatch"):
                build_candidate(manifest, model, ffmpeg, worker, runner=runner)

    def test_rejects_unverified_or_online_manifest(self):
        with tempfile.TemporaryDirectory() as temp:
            manifest, model, ffmpeg, worker, runner = self._fixture(Path(temp))
            data = json.loads(manifest.read_text())
            data["offline"] = False
            manifest.write_text(json.dumps(data))
            with self.assertRaisesRegex(ValueError, "offline_model_manifest_not_verified"):
                build_candidate(manifest, model, ffmpeg, worker, runner=runner)


if __name__ == "__main__":
    unittest.main()
