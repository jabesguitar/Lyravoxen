"""Optional visual corroboration for existing acoustic review receipts.
No mutation of the receipt, no new projection permission. A visible lyric
can precede the sung line; visual agreement is diagnostic, not lyric truth.
"""
import hashlib,math,pathlib,subprocess
import numpy as np
from scipy.io import wavfile
from private_pair_batch import digest,local_file
from video_caption_evidence import embedded,scan,normalized,probe
def compare_visual(root,receipt,canonical,video,video_sha256,target,stream=None,roi=None):
    root=pathlib.Path(root).resolve(strict=True)
    if receipt["target_id"]!=target["video_id"] or receipt["target_sha256"]!=target["sha256"] or not receipt["requires_review"] or receipt["automatic_projection"]:
        raise ValueError("receipt binding")
    if (stream is None)==(roi is None):raise ValueError("one explicit visual source required")
    if len(canonical)!=receipt["total"] or [x["line_id"] for x in canonical]!=[x["line_id"] for x in receipt["rows"]]:
        raise ValueError("canonical occurrence inventory")
    if len({x["line_id"] for x in canonical})!=len(canonical) or any(not normalized(x["text"]) for x in canonical):
        raise ValueError("invalid occurrences")
    path=local_file(root,video);audio=local_file(root,target["wav"])
    if digest(path)!=video_sha256 or digest(audio)!=target["sha256"]:raise ValueError("source hash mismatch")
    _,media,mediaDuration=probe(path)
    if len([s for s in media["streams"] if s["codec_type"]=="audio"])!=1:raise ValueError("single audio stream required")
    rate,pcm=wavfile.read(audio)
    if rate!=22050 or pcm.ndim!=1 or pcm.dtype!=np.int16 or not 0<len(pcm)<=rate*300:raise ValueError("bounded PCM")
    # The visual evidence must describe the same media clock and audio, not
    # merely a title or a separately downloaded version.
    audioStream=next(s for s in media["streams"] if s["codec_type"]=="audio")
    if abs(float(audioStream.get("start_time",0)))>.025 or abs(mediaDuration-len(pcm)/rate)>.05:raise ValueError("media clock binding")
    decoded=subprocess.run(["ffmpeg","-nostdin","-v","error","-i",str(path),"-map",f"0:{audioStream['index']}","-vn","-sn","-ac","1","-ar","22050","-f","s16le","-"],capture_output=True,check=True,timeout=60).stdout
    if decoded!=pcm.astype("<i2",copy=False).tobytes():raise ValueError("video audio differs")
    visual=embedded(path,stream) if stream is not None else scan(path,roi)
    if digest(path)!=video_sha256 or digest(audio)!=target["sha256"]:raise ValueError("source changed")
    cards=visual["cards"]
    sequence=len(cards)==len(canonical) and all(normalized(c["text"])==normalized(l["text"]) for c,l in zip(cards,canonical))
    # Do not greedily jump over missing lines or collapse repeated choruses.
    # Ambiguous/incomplete sequences stay review-only with no positional match.
    temporal=sequence and len({normalized(c["text"]) for c in cards})>=2 and all(0<=c["start"]<c["end"]<=mediaDuration+.05 for c in cards) and all(a["end"]<=b["start"] for a,b in zip(cards,cards[1:]))
    rows=[]
    for i,old in enumerate(receipt["rows"]):
        row=dict(line_id=old["line_id"],acousticStatus=old["status"],visualStatus="sequence_unconfirmed")
        if temporal:
            card=cards[i]
            row.update(visualStart=card["start"],visualEnd=card["end"],visualStatus="visual_only")
            if old["status"]=="review":
                err=abs(old["start"]-card["start"])
                row.update(startDifferenceSeconds=err,visualStatus="corroborates" if err<=.25 else "clock_conflict")
        rows.append(row)
    prefix=0
    for row in rows:
        if row["visualStatus"]!="corroborates":break
        prefix+=1
    return dict(method=visual["method"],targetId=target["video_id"],targetSha256=target["sha256"],videoSha256=video_sha256,sequenceConfirmed=bool(temporal),corroborated=sum(r["visualStatus"]=="corroborates" for r in rows),conflicts=sum(r["visualStatus"]=="clock_conflict" for r in rows),corroboratedPrefix=prefix,rows=rows,requiresReview=True,automaticProjection=False)
