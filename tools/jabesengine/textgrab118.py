"""Opt-in OCR for one local image, never a projection or screen monitor.

Source https://github.com/TheJoeFin/Text-Grab#command-line-interface
Text-Grab.exe --windowless copies its result. The README does not specify
OCR on stdout. For machine-readable results use the local Tesseract engine,
also supported by Text Grab, or the explicit headless textgrab-core bridge. No implicit clipboard access, downloads or
automatic fallback. Only use trusted locally installed applications.
Text Grab may have its own user-configured integrations and clipboard sync.
"""
import argparse
import json
import os
from pathlib import Path
import subprocess

LIMIT = 20 * 1024 * 1024
MAGIC = {".png": bytes.fromhex("89504e470d0a1a0a"), ".jpg": b"\xff\xd8\xff",
         ".jpeg": b"\xff\xd8\xff", ".bmp": b"BM"}


def _windows():
    return os.name == "nt"


def _local(value):
    raw = os.fspath(value)
    if not raw or raw.startswith(("//", "\\")) or "://" in raw:
        raise ValueError("local files only")
    p = Path(raw)
    if ":" in raw[len(p.drive):]:
        raise ValueError("no streams or URLs")
    p = p.absolute()
    if os.name == "nt":
        import ctypes
        if not p.drive or len(p.drive) != 2 or ctypes.windll.kernel32.GetDriveTypeW(p.anchor) not in (2, 3, 6):
            raise ValueError("use a local drive")
    for folder in [*reversed(p.parents), p]:
        info = folder.lstat()
        if folder.is_symlink() or getattr(info, "st_file_attributes", 0) & 0x400:
            raise ValueError("no symbolic links or reparse points")
    if not p.is_file():
        raise ValueError("regular file required")
    return p


def read_image(image, binary, *, enabled=False, engine="tesseract",
               allow_clipboard=False, lang="por"):
    """Return OCR text, or submission status with text=None in explicit clipboard mode."""
    if enabled is not True:
        raise PermissionError("explicit OCR opt-in required")
    if engine == "textgrab":
        if allow_clipboard is not True:
            raise PermissionError("Text Grab overwrites the clipboard")
        if not _windows():
            raise OSError("Text Grab requires Windows")
        names = {"text-grab.exe"}
    elif engine == "textgrab-core":
        if not _windows():
            raise OSError("Text Grab Core requires Windows")
        if lang not in ("por", "eng"):
            raise ValueError("choose one installed language")
        names = {"jabes-textgrab.exe"}
    elif engine == "tesseract":
        if lang not in ("por", "eng", "por+eng"):
            raise ValueError("choose an installed Portuguese or English language")
        names = {"tesseract.exe"} if _windows() else {"tesseract"}
    else:
        raise ValueError("unknown engine")
    if not Path(binary).is_absolute() or Path(binary).name.lower() not in names:
        raise ValueError("provide the trusted absolute OCR executable path")
    tool = _local(binary)
    src = _local(image)
    magic = MAGIC.get(src.suffix.lower())
    if not magic or not 0 < src.stat().st_size <= LIMIT:
        raise ValueError("PNG, JPEG or BMP up to 20 MiB required")
    with src.open("rb") as stream:
        data = stream.read(LIMIT + 1)
    if len(data) > LIMIT or not data.startswith(magic):
        raise ValueError("image signature mismatch or size exceeded")
    result = dict(engine=engine, automaticProjection=False, text=None,
                  clipboardRequested=engine == "textgrab")
    opts = dict(shell=False, check=True, timeout=45, stderr=subprocess.DEVNULL)
    if engine == "textgrab":
        subprocess.run([str(tool), "--windowless", str(src)], stdin=subprocess.DEVNULL,
                       stdout=subprocess.DEVNULL, **opts)
        # No clipboard read: an unrelated app could have copied sensitive content.
        result["status"] = "submitted_unverified"
    elif engine == "textgrab-core":
        output = subprocess.run([str(tool), {"por":"pt-BR","eng":"en-US"}[lang]],
                                input=data, stdout=subprocess.PIPE, **opts)
        if len(output.stdout)>1024*1024:
            raise ValueError("OCR output exceeds limit")
        result["text"] = output.stdout.decode("utf-8").strip()
        result["status"] = "review" if result["text"] else "empty"
    else:
        output = subprocess.run([str(tool), "stdin", "stdout", "-l", lang, "--psm", "6"],
                                input=data, stdout=subprocess.PIPE, **opts)
        result["text"] = output.stdout.decode("utf-8").strip()
        result["status"] = "review" if result["text"] else "empty"
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("image")
    parser.add_argument("binary")
    parser.add_argument("--enable-ocr", action="store_true", required=True)
    parser.add_argument("--engine", choices=("textgrab", "textgrab-core", "tesseract"), default="tesseract")
    parser.add_argument("--allow-clipboard", action="store_true", help="Allow Text Grab to replace clipboard content")
    parser.add_argument("--lang", default="por")
    args = parser.parse_args()
    print(json.dumps(read_image(args.image, args.binary, enabled=args.enable_ocr,
                     engine=args.engine, allow_clipboard=args.allow_clipboard, lang=args.lang)))
