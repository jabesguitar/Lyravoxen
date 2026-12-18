"""Conservative offline review of V100 measurements. Never authorizes projection."""
from statistics import median
import json
import math
import sys


def review(data):
    result = dict(automaticProjection=False, independentTiming=False, candidates=[])
    lanes = data["lanes"]
    for key in ("raw", "negative", "isolated"):
        if [v["offset"] for v in lanes[key]] != list(range(0, 61, 12)):
            raise ValueError("incomplete scan")
    if any(v["hits"] for v in lanes["negative"]):
        return dict(result, reason="instrumental false positive")
    tracks = []
    for key in ("rawAnchors", "backingAnchors"):
        entries = data[key]
        offsets = [h["playbackStart"] - h["referenceStart"] for h in entries]
        if (len(entries) >= 6 and all(math.isfinite(v) for v in offsets)
                and max(offsets)-min(offsets) <= .025
                and all(b["referenceStart"]-a["referenceStart"] >= 6
                        for a,b in zip(entries, entries[1:]))):
            tracks.append((median(offsets), entries))
    if not tracks or max(t[0] for t in tracks)-min(t[0] for t in tracks) > .025:
        return dict(result, reason="no coherent shared clock")
    delta, anchors = max(tracks, key=lambda t: len(t[1]))
    result["offsetSeconds"] = delta
    previous = 0
    for line in range(1, 7):
        votes = [(v["offset"], hit) for k in ("raw", "isolated") for v in lanes[k]
                 for hit in v["hits"] if hit["line"] == line]
        if len({offset for offset, hit in votes if hit["minProb"] >= .55}) < 2:
            continue
        if not all(offset <= h["start"] < h["end"] <= offset+30.1
                   and 0 <= h["minProb"] <= 1 for offset,h in votes):
            raise ValueError("invalid event")
        starts = [h["start"] for _,h in votes]
        ends = [h["end"] for _,h in votes]
        if max(starts)-min(starts) > .35 or max(ends)-min(ends) > .35:
            continue
        a,b = median(starts),median(ends)
        if a+delta < previous or not any(
                h["referenceStart"] <= a <= h["referenceStart"]+6 for h in anchors):
            continue
        if not any(h["referenceStart"] <= b <= h["referenceStart"]+6 for h in anchors):
            continue
        result["candidates"].append(dict(line=line, start=a+delta, end=b+delta,
                                         preview=max(0,a+delta-1)))
        previous = b+delta
    return result


if __name__ == "__main__":
    print(json.dumps(review(json.load(sys.stdin)), allow_nan=False))
