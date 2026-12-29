"""Bounded public JaCRC vocal/live jinghu diagnostic. Chinese, not PT-BR.
No ground truth, no accuracy claim, no gate 6, no audio upload.
"""
import argparse
import hashlib
import io
import json
import math
from pathlib import Path
import re
import sys
import time
import urllib.request
import zipfile

from basic_pitch_human_smoke import MODEL, UPSTREAM, verify, require, read_note_rows

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools" / "whisperx-aligner"))
from index_jacrc_public_pairs import build_index

BASE = "https://zenodo.org/records/6536490/files/"
METADATA = BASE + "JaCRC-recordings-info.csv?download=1"
AUDIO = BASE + "JaCRC-recordings.zip?download=1"
MAX_MEMBER = 24 * 1024 * 1024
MAX_TRANSFER = 64 * 1024 * 1024


def bounded_get(url, cap):
    with urllib.request.urlopen(url, timeout=45) as response:
        data = response.read(cap + 1)
    require(len(data) <= cap, "download budget exceeded")
    return data


class RangeFile(io.RawIOBase):
    def __init__(self, url):
        self.url, self.position, self.size = url, 0, None
        self.transferred, self.requests, self.etag = 0, 0, None
        self.read_range(0, 1)

    def readable(self):
        return True

    def seekable(self):
        return True

    def tell(self):
        return self.position

    def seek(self, offset, whence=0):
        require(whence in (0, 1, 2), "invalid whence")
        pos = offset if whence == 0 else self.position + offset if whence == 1 else self.size + offset
        require(pos >= 0, "invalid ZIP seek")
        self.position = pos
        return pos

    def read_range(self, start, count):
        require(0 < count <= MAX_MEMBER and self.transferred + count <= MAX_TRANSFER
                and self.requests < 128, "range budget exceeded")
        headers = {"Range": f"bytes={start}-{start+count-1}", "Accept-Encoding": "identity"}
        if self.etag and not self.etag.startswith("W/"):
            headers["If-Match"] = self.etag
        with urllib.request.urlopen(urllib.request.Request(self.url, headers=headers), timeout=45) as response:
            require(response.status == 206, "HTTP Range unavailable; full download refused")
            match = re.fullmatch(r"bytes (\d+)-(\d+)/(\d+)", response.headers.get("Content-Range", ""))
            require(match is not None, "missing Content-Range")
            lo, hi, size = map(int, match.groups())
            require(lo == start and hi == start+count-1 and hi < size, "incorrect Content-Range")
            require(0 < size <= 12 * 1024**3 and (self.size is None or self.size == size), "ZIP size changed")
            tag = response.headers.get("ETag")
            require(self.etag is None or tag == self.etag, "ZIP ETag changed")
            self.etag, self.size = tag, size
            data = response.read(count + 1)
            require(len(data) == count, "short or excess range")
        self.transferred += count
        self.requests += 1
        return data

    def read(self, count=-1):
        remaining = max(0, self.size - self.position)
        count = remaining if count is None or count < 0 else min(count, remaining)
        if not count:
            return b""
        data = self.read_range(self.position, count)
        self.position += len(data)
        return data


def select_pair(index, archive, exclude_pair=None):
    names = archive.namelist()
    require(len(names) == len(set(names)), "duplicate archive names")
    candidates = []
    for pair in index["pairs"]:
        if pair["pair_id"] == exclude_pair or pair["rights_status"] != "CC_BY_4_0_newly_created_recording":
            continue
        found = []
        for field in ("vocal_file", "accompaniment_file"):
            expected = pair[field]
            matches = [n for n in names if n == expected or n.endswith("/" + expected)]
            if len(matches) != 1:
                break
            item = archive.getinfo(matches[0])
            if not (0 < item.file_size <= MAX_MEMBER and 0 < item.compress_size <= MAX_MEMBER):
                break
            found.append(item)
        if len(found) == 2:
            candidates.append((sum(x.file_size for x in found), pair["pair_id"], pair, found))
    require(bool(candidates), "no bounded CC BY pair in archive")
    _, _, pair, members = min(candidates, key=lambda row: row[:2])
    return pair, members


def self_test():
    import tempfile
    from unittest.mock import patch
    from email.message import Message
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp) / "test.zip"
        a = {"pair_id":"a","rights_status":"CC_BY_4_0_newly_created_recording","vocal_file":"root/a.wav","accompaniment_file":"root/a-jh.wav"}
        b = dict(a, pair_id="b", vocal_file="root/b.wav", accompaniment_file="root/b-jh.wav", rights_status="source_specific_license_review_required")
        c = dict(a, pair_id="c", vocal_file="root/c.wav", accompaniment_file="root/c-jh.wav")
        with zipfile.ZipFile(path,"w") as z:
            for pair in (a,b,c):
                z.writestr(pair["vocal_file"],b"abc")
                z.writestr(pair["accompaniment_file"],b"def")
        raw = path.read_bytes()
        class Response(io.BytesIO):
            status = 206
        def fake(request, timeout):
            lo, hi = map(int, request.get_header("Range")[6:].split("-"))
            result = Response(raw[lo:hi+1])
            result.headers = Message()
            result.headers["Content-Range"] = f"bytes {lo}-{hi}/{len(raw)}"
            result.headers["ETag"] = '"fixture"'
            return result
        with patch("urllib.request.urlopen", fake):
            remote = RangeFile("https://example.invalid/test.zip")
            with zipfile.ZipFile(remote) as z:
                pair, members = select_pair({"pairs":[b,a]},z)
                require(pair["pair_id"]=="a" and z.read(members[0])==b"abc", "pair/range test failed")
                second, second_members = select_pair({"pairs":[c,b,a]},z,exclude_pair="a")
                require(second["pair_id"]=="c" and second_members[0].filename=="root/c.wav", "excluded pair reused or license ignored")
                first, _ = select_pair({"pairs":[c,a,b]},z)
                require(first["pair_id"]=="a", "size/id ordering changed")
                try:
                    select_pair({"pairs":[a,b]},z,exclude_pair="a")
                except RuntimeError:
                    pass
                else:
                    raise AssertionError("unreviewed license accepted")
    print("PASS: bounded ZIP reader and licensed pair selection")


def main(folder, exclude_pair=None):
    folder.mkdir(parents=True,exist_ok=False)
    report = {"scope":"jacrc_human_vocal_live_jinghu_diagnostic","status":"failed",
        "source":"https://zenodo.org/records/6536490","attribution":"JaCRC authors, credits at source",
        "license":"CC BY 4.0 newly created recording subset","language":"Chinese Jingju, not PT-BR",
        "gate_6_eligible":False,"accuracy_measured":False,"automatic_projection":False,"recordings":[],
        "selection_policy":"minimum_combined_uncompressed_bytes_then_pair_id",
        "excluded_pair_id":exclude_pair}
    try:
        metadata = folder / "metadata.csv"
        metadata.write_bytes(bounded_get(METADATA,2*1024*1024))
        report["metadata_sha256"] = hashlib.sha256(metadata.read_bytes()).hexdigest()
        remote = RangeFile(AUDIO)
        with zipfile.ZipFile(remote) as archive:
            pair,members = select_pair(build_index(metadata),archive,exclude_pair)
            report["pair_id"],report["recording_source"] = pair["pair_id"],pair["source"]
            for role,member in zip(("vocal","instrumental"),members):
                data = archive.read(member)
                require(len(data)==member.file_size,"ZIP member size mismatch")
                (folder/(role+".wav")).write_bytes(data)
                report["recordings"].append({"role":role,"member":member.filename,"zip_crc32":f"{member.CRC:08x}","audio_sha256":hashlib.sha256(data).hexdigest()})
        report["zip_bytes_transferred"],report["range_requests"],report["zip_etag"] = remote.transferred,remote.requests,remote.etag
        require(report["recordings"][0]["audio_sha256"]!=report["recordings"][1]["audio_sha256"],"identical source bytes")
        import basic_pitch
        import importlib.metadata
        import numpy as np
        import soundfile
        from basic_pitch.inference import Model,predict,save_note_events
        require(importlib.metadata.version("basic-pitch")=="0.4.0","version mismatch")
        model_path=Path(basic_pitch.__file__).parent/"saved_models/icassp_2022/nmp.onnx"
        report["model_sha256"]=verify(model_path.read_bytes(),*MODEL)
        report["upstream_commit"]=UPSTREAM
        report["onnxruntime"]=importlib.metadata.version("onnxruntime")
        model=Model(model_path)
        require(model.model_type==Model.MODEL_TYPES.ONNX and model.model.get_providers()==["CPUExecutionProvider"],"not CPU ONNX")
        for item in report["recordings"]:
            role=item["role"]
            audio=folder/(role+".wav")
            info=soundfile.info(str(audio))
            duration=info.frames/info.samplerate
            require(5<=duration<=120,"pair duration outside budget")
            item["duration_seconds"]=duration
            start=time.perf_counter()
            outputs,_,events=predict(audio,model)
            item["inference_ms"]=(time.perf_counter()-start)*1000
            require(bool(outputs) and all(np.isfinite(v).all() for v in outputs.values()),"nonfinite neural output")
            csv_path=folder/(role+".csv")
            save_note_events(events,csv_path)
            with csv_path.open(newline="",encoding="utf-8") as handle:
                rows=read_note_rows(handle)
            require(bool(rows),"no transcribed notes")
            item["notes"]=len(rows)
            item["csv_sha256"]=hashlib.sha256(csv_path.read_bytes()).hexdigest()
        duration=report["recordings"][0]["duration_seconds"]
        report["reference_start"]=math.floor(duration*.25*4)/4
        report["reference_end"]=min(report["reference_start"]+10,math.floor(duration*4)/4)
        report["status"]="inference_completed"
    except Exception as exc:
        report["error"]=f"{type(exc).__name__}: {exc}"
        raise
    finally:
        (folder/"pair-inference.json").write_text(json.dumps(report,indent=2,allow_nan=False)+"\n",encoding="utf-8")


if __name__=="__main__":
    if sys.argv[1:]==["--self-test"]:
        self_test()
    else:
        parser = argparse.ArgumentParser(description=__doc__)
        parser.add_argument("folder", type=Path)
        parser.add_argument("--exclude-pair", help="Previously measured pair ID; never select it again in this run")
        args = parser.parse_args()
        main(args.folder, args.exclude_pair)
