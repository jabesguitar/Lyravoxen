import tempfile
import unittest
import wave
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch
import v122_structure as adapter


def fake_result(**overrides):
    d = dict(bpm=120, beats=[.1,.6], downbeats=[.1],
             segments=[SimpleNamespace(start=0, end=1, label="intro"),
                       SimpleNamespace(start=1, end=2, label="verse")])
    d.update(overrides)
    return SimpleNamespace(**d)


class ContractTests(unittest.TestCase):
    def test_structure_never_approves_lyrics(self):
        report = adapter.normalized(fake_result(), 2)
        self.assertEqual(len(report["sections"]), 2)
        for flag in ("automaticProjection", "lyricTimingValidated", "recordingIdentityCertified"):
            self.assertIs(report[flag], False)

    def test_adjacent_identical_sections_are_merged(self):
        report = adapter.normalized(fake_result(segments=[
            SimpleNamespace(start=0, end=1.99, label="intro"),
            SimpleNamespace(start=1.99, end=2, label="intro")]), 2)
        self.assertEqual(report["sections"], [{"start": 0., "end": 2., "label": "intro"}])

    def test_invalid_boundaries(self):
        for segments in ([SimpleNamespace(start=0,end=3,label="x")],
                         [SimpleNamespace(start=0,end=1,label="x"),SimpleNamespace(start=.9,end=1.5,label="y")],
                         [SimpleNamespace(start=0,end=float("nan"),label="x")]):
            with self.subTest(segments=segments), self.assertRaises(ValueError):
                adapter.normalized(fake_result(segments=segments), 2)

    def test_beat_order_and_finiteness(self):
        for beats in ([.6,.1],[float("inf")],[2.3],[]):
            with self.subTest(beats=beats), self.assertRaises(ValueError):
                adapter.normalized(fake_result(beats=beats), 2)

    def test_quantization_not_exported_beyond_audio(self):
        report = adapter.normalized(fake_result(segments=[
            SimpleNamespace(start=0,end=2.01,label="intro")]), 2)
        self.assertEqual(report["sections"][0]["end"], 2)

    def test_weights_absent_or_corrupt_do_not_download(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            dest = root / "dest"
            dest.mkdir()
            with self.assertRaises(ValueError):
                adapter.verify_cache(root, dest)
            first = next(iter(adapter.PINS))
            (root/first).write_bytes(b"invalid")
            with self.assertRaises(ValueError):
                adapter.verify_cache(root, dest)
            self.assertEqual(list(dest.iterdir()), [])

    def test_recording_hash_and_matching_stems(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            source = root/"source.wav"
            for name in (*adapter.STEMS,"source"):
                with wave.open(str(root/(name+".wav")), "wb") as f:
                    f.setnchannels(1)
                    f.setsampwidth(2)
                    f.setframerate(16000)
                    f.writeframes(bytes(32000))
            paths, duration, identity = adapter.inspect_inputs(source, root)
            self.assertEqual(set(paths), set(adapter.STEMS))
            self.assertEqual(duration, 1)
            self.assertEqual(identity["source_sha256"],adapter.sha(source))
            (root/"bass.wav").unlink()
            with self.assertRaises(ValueError):
                adapter.inspect_inputs(source, root)

    def test_missing_licence_ack_fails_before_runtime(self):
        with patch.object(adapter, "check_install") as install:
            with self.assertRaisesRegex(ValueError, "noncommercial"):
                adapter.run(None, None, None)
            install.assert_not_called()

    def test_unverified_package_rejected(self):
        fake = SimpleNamespace(read_text=lambda _: '{"url":"https://example.org/other","vcs_info":{"commit_id":"fake"}}')
        with patch.object(adapter.importlib.metadata, "distribution", return_value=fake):
            with self.assertRaisesRegex(ValueError, "origin"):
                adapter.check_install()


if __name__ == "__main__":
    unittest.main()
