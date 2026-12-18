from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
import subprocess
import textgrab118 as adapter


class LocalOCR(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        root = Path(temp.name).resolve()
        self.img = root / "picture 1.png"
        self.img.write_bytes(adapter.MAGIC[".png"] + b"synthetic")
        self.tess = root / ("tesseract.exe" if adapter._windows() else "tesseract")
        self.grab = root / "Text-Grab.exe"
        self.tess.touch()
        self.grab.touch()
        mock = patch("textgrab118.subprocess.run")
        self.run = mock.start()
        self.addCleanup(mock.stop)

    def test_no_opt_in(self):
        with self.assertRaises(PermissionError):
            adapter.read_image(self.img, self.tess)
        with self.assertRaises(PermissionError):
            adapter.read_image(self.img, self.grab, enabled=True, engine="textgrab")
        self.run.assert_not_called()

    def test_local_text(self):
        self.run.return_value.stdout = "Canção\n".encode()
        out = adapter.read_image(self.img, self.tess, enabled=True)
        self.assertEqual(out["text"], "Canção")
        self.assertFalse(out["clipboardRequested"] or out["automaticProjection"])
        args, opts = self.run.call_args
        self.assertEqual(args[0][1:3], ["stdin", "stdout"])
        self.assertFalse(opts["shell"])
        self.assertEqual(opts["input"], self.img.read_bytes())

    @patch("textgrab118._windows", return_value=True)
    def test_explicit_clipboard(self, _):
        out = adapter.read_image(self.img, self.grab, enabled=True, engine="textgrab", allow_clipboard=True)
        self.assertIsNone(out["text"])
        self.assertEqual(out["status"], "submitted_unverified")
        self.assertFalse(out["automaticProjection"])
        self.run.assert_called_once()
        self.assertEqual(self.run.call_args.args[0], [str(self.grab), "--windowless", str(self.img)])

    def test_reject_nonlocal(self):
        for source in ("https://example.invalid/a.png", "//host/share/a.png", r"\\host\a.png", "file:a.png"):
            with self.assertRaises(ValueError):
                adapter.read_image(source, self.tess, enabled=True)
        self.run.assert_not_called()

    def test_not_image(self):
        self.img.write_bytes(b"not an image")
        with self.assertRaises(ValueError):
            adapter.read_image(self.img, self.tess, enabled=True)
        self.run.assert_not_called()

    def test_timeout_does_not_fall_back(self):
        self.run.side_effect = subprocess.TimeoutExpired("tesseract", 45)
        with self.assertRaises(subprocess.TimeoutExpired):
            adapter.read_image(self.img, self.tess, enabled=True)
        self.run.assert_called_once()

    @patch("textgrab118._windows", return_value=True)
    def test_headless_core_explicit_no_clipboard(self, _):
        bridge=self.img.parent/"jabes-textgrab.exe"
        bridge.touch()
        self.run.return_value.stdout="Canção".encode()
        with self.assertRaises(PermissionError):
            adapter.read_image(self.img,bridge,engine="textgrab-core")
        out=adapter.read_image(self.img,bridge,enabled=True,engine="textgrab-core",lang="por")
        self.assertEqual(out["text"],"Canção")
        self.assertFalse(out["clipboardRequested"] or out["automaticProjection"])
        self.assertEqual(self.run.call_args.args[0],[str(bridge),"pt-BR"])
        self.assertEqual(self.run.call_args.kwargs["input"],self.img.read_bytes())
