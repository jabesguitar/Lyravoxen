"""JABESENGINE local project tools. No network, installs or paid fallback."""
import argparse
import difflib
import json
from pathlib import Path
import re
import sqlite3
import subprocess
import unicodedata
import wave


def run(args):
    return subprocess.run(args, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                          timeout=60, check=True).stdout.decode("utf-8", "replace")


def normalize(text):
    text = unicodedata.normalize("NFKD", text.casefold())
    return " ".join(re.findall(r"[^\W_]+", "".join(c for c in text
                    if not unicodedata.combining(c))))


def extract(path):
    ext = path.suffix.lower()
    if ext in (".txt", ".md"):
        return "text", path.read_text(encoding="utf-8-sig")
    if ext == ".pdf":
        return "pdftotext", run(["pdftotext", "-f", "1", "-l", "50", str(path), "-"])
    if ext in (".png", ".jpg", ".jpeg", ".tif", ".tiff", ".bmp"):
        langs = run(["tesseract", "--list-langs"]).splitlines()
        lang = "por" if "por" in langs else "eng"
        return "tesseract-"+lang, run(["tesseract", str(path), "stdout", "-l", lang, "--psm", "6"])
    return None, ""


def decode(path, output):
    # Only local single-media formats. No playlist/network inputs.
    if path.suffix.lower() not in (".mp3",".ogg",".wav",".flac",".wma",".m4a"):
        raise ValueError("unsupported audio")
    run(["ffmpeg","-nostdin","-v","error","-n","-protocol_whitelist","file",
         "-format_whitelist","mp3,ogg,wav,flac,asf,mov,mp4,m4a,3gp,3g2,mj2",
         "-i",str(path.resolve()),"-t","600","-vn","-ac","1","-ar","16000",
         "-c:a","pcm_s16le",str(output)])
    with wave.open(str(output)) as wav:
        return dict(rate=wav.getframerate(),frames=wav.getnframes(),channels=wav.getnchannels())


def index(folder):
    db = sqlite3.connect(":memory:")
    db.execute("CREATE VIRTUAL TABLE docs USING fts5(path UNINDEXED, body)")
    statuses = {}
    for p in sorted(folder.rglob("*")):
        if not p.is_file() or p.is_symlink() or folder not in p.resolve().parents:
            continue
        name = str(p.relative_to(folder))
        if p.stat().st_size > 20_000_000:
            statuses[name]="skipped:size"
            continue
        try:
            method, text = extract(p.resolve())
            if method:
                statuses[name] = method if text.strip() else "empty:"+method
                db.execute("INSERT INTO docs VALUES (?,?)",(name,normalize(text)))
        except (OSError, UnicodeError, subprocess.SubprocessError) as exc:
            statuses[name]="unavailable:"+type(exc).__name__
    return db, statuses


def find(db, query, approximate=True):
    tokens = normalize(query).split()
    if not tokens:
        return [], {}
    def lookup(parts):
        return [r[0] for r in db.execute(
            "SELECT path FROM docs WHERE docs MATCH ? ORDER BY rank, path LIMIT 10",
            (" AND ".join('"'+s+'"' for s in parts),))]
    hits = lookup(tokens)
    if hits or not approximate:
        return hits, {}
    db.execute("CREATE VIRTUAL TABLE IF NOT EXISTS vocab USING fts5vocab(docs,'row')")
    vocab = [r[0] for r in db.execute("SELECT term FROM vocab ORDER BY cnt DESC LIMIT 20000")]
    changes = {}
    for t in tokens:
        if t not in vocab and len(t)>=5:
            match = difflib.get_close_matches(t,vocab,n=2,cutoff=.80)
            if len(match)==2:
                # Resolve a spelling tie only with other exact terms from the query.
                context=[s for s in tokens if s!=t and s in vocab]
                if context:
                    match=[s for s in match if lookup(context+[s])]
            if len(match)==1:
                changes[t]=match[0]
    return lookup([changes.get(t,t) for t in tokens]), changes


def pair_report(singing, playback):
    # Local measurements only. Discard converted samples on return.
    import tempfile
    import numpy as np
    from scipy.signal import resample_poly
    from candidates.v102_vozguia import align, subtract
    from candidates.shared_backing_matcher import SharedBackingMatcher

    def read(src, target):
        decode(src,target)
        with wave.open(str(target)) as wav:
            return np.frombuffer(wav.readframes(16000*100),dtype="<i2").astype("f")/32768

    with tempfile.TemporaryDirectory() as work:
        voice = read(singing,Path(work)/"ref.wav")
        backing = read(playback,Path(work)/"play.wav")
    ref = resample_poly(voice,441,1600)
    matcher = SharedBackingMatcher(resample_poly(backing,441,1600))
    anchors = [hit for sec in range(1,94,6) if (hit:=matcher.match(ref,sec))]
    report = dict(anchors=len(anchors),automaticProjection=False,verifiedLyrics=False)
    try:
        aligned,report["clock"] = align(voice,backing,anchors,16000)
        _,report["intro"] = subtract(voice,aligned,16000)
    except ValueError as err:
        report["rejected"]=str(err)
    return report

if __name__ == "__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("source",type=Path)
    parser.add_argument("query_or_new_wav")
    parser.add_argument("--pair",action="store_true",help="measure local singing and playback")
    args=parser.parse_args()
    path=args.source.resolve(strict=True)
    if args.pair:
        result=pair_report(path,Path(args.query_or_new_wav).resolve(strict=True))
    elif path.is_dir():
        db, status=index(path)
        hits, changes=find(db,args.query_or_new_wav)
        result=dict(files=status,matches=hits,suggestions=changes)
    else:
        out=Path(args.query_or_new_wav)
        if out.suffix.lower()!=".wav" or out.exists():
            parser.error("provide a new WAV path")
        result=decode(path,out.resolve())
    print(json.dumps(result,ensure_ascii=False))
