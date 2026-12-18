"""FastSync lab. Generate a bounded GitHub workflow only on explicit request."""
import argparse
import datetime as dt
import hashlib
import json
import pathlib
import random
import tempfile
import time
from unittest.mock import patch

UTC = dt.timezone.utc
STEP = dt.timedelta(minutes=10)
BLOCK = 24  # four hours per runner, with ten minutes between blocks
COUNT = 320


def plan(start, end):
    a, b = map(dt.datetime.fromisoformat, (start, end))
    if a.utcoffset() is None or b.utcoffset() is None:
        raise ValueError("Use an explicit UTC offset")
    a, b = a.astimezone(UTC), b.astimezone(UTC)
    if not dt.timedelta(0) < b - a <= dt.timedelta(days=1):
        raise ValueError("Window must be positive and at most 24 hours")
    return [a + i * STEP for i in range(144) if a + i * STEP < b], b


def batch(seed):
    import numpy as np
    from v73_fastsync_stream import ReceiptGate
    from v79_media_resolution import resolve_asset
    from v98_verified_backing import VerifiedBackingMatcher as SharedBackingMatcher

    rng, nr = random.Random(seed), np.random.default_rng(seed)
    slot = seed
    cases = []

    def check(name, fn):
        try:
            if not fn():
                raise AssertionError("expectation not met")
            cases.append(dict(case=name, status="passed"))
        except Exception as exc:
            cases.append(dict(case=name, status="failed", error=str(exc)[:180]))

    def guard_case(i):
        generation=f"g-{slot}-{i}-{rng.getrandbits(64):016x}"
        digest=hashlib.sha256(generation.encode()).hexdigest()
        gate=ReceiptGate(generation,digest)
        event=dict(schema="fastsync-review-v73",stage="identifying",generation=generation,targetSha256=digest,sequence=1,automaticProjection=False)
        variant=i%8
        bad=dict(event)
        if variant==0:bad["generation"]="stale"
        elif variant==1:bad["targetSha256"]="0"*64
        elif variant==2:bad["automaticProjection"]=True
        elif variant==3:bad.pop("automaticProjection")
        elif variant==4:bad["sequence"]=2
        elif variant==5:bad["sequence"]=0
        elif variant==6:bad["automaticProjection"]=None
        else:bad["generation"]=None
        return not gate.accept(bad) and gate.sequence==0 and gate.accept(event) and not gate.accept(event) and gate.accept(dict(event,sequence=2))
    def cache_case(i):
        with tempfile.TemporaryDirectory() as tmp:
            root=pathlib.Path(tmp).resolve();cache=root/"media-cache";cache.mkdir()
            data=rng.randbytes(128+i);d=hashlib.sha256(data).hexdigest()
            p=cache/(d+".media");p.write_bytes(data)
            entry=dict(id="r",authorized=True,sha256=d)
            variant=i%4
            if variant==1:p.write_bytes(rng.randbytes(32))
            elif variant==2:p.unlink()
            elif variant==3:entry["authorized"]=False
            with patch("v79_media_resolution.urllib.request.build_opener",side_effect=AssertionError("network attempted")):
                try:
                    e=resolve_asset(root,entry,set(),False)
                    return variant==0 and root/e["path"]==p
                except ValueError:return variant!=0
    def anchor_case(i):
        rate=4410
        ref=nr.normal(0,.15,rate*9)
        shift=int(nr.integers(rate//2,rate*2))
        if i%2==0:
            target=np.r_[np.zeros(shift),ref,np.zeros(rate)]
            hit=SharedBackingMatcher(target).match(ref,.5)
            return hit is not None and abs(hit["playbackStart"]-hit["referenceStart"]-shift/rate)<=1/rate+.00001
        target=nr.normal(0,.15,len(ref)+shift+rate)
        return SharedBackingMatcher(target).match(ref,.5) is None
    for i in range(256):check("receipt-guard-"+str(i),lambda i=i:guard_case(i))
    for i in range(32):check("offline-cache-"+str(i),lambda i=i:cache_case(i))
    for i in range(16):check("acoustic-fixture-"+str(i),lambda i=i:anchor_case(i))

    def disturbed(i):
        rate = 4410
        ref = nr.normal(0, .15, rate * 9)
        offset = int(nr.integers(rate // 2, rate * 2))
        signal = np.r_[np.zeros(offset), ref]
        variant = i % 4
        if variant == 0:
            target = .4 * signal + nr.normal(0, .06, len(signal))
        elif variant == 1:
            target = signal.copy()
            target[offset + 4 * rate:] = 0  # corrupt verification window
        elif variant == 2:
            target = np.r_[signal, signal]  # ambiguous chorus
        else:
            target = np.zeros_like(signal)
        hit = SharedBackingMatcher(target).match(ref, .5)
        if variant:
            return hit is None
        return hit is not None and abs(hit["playbackStart"] - .5 - offset/rate) <= 1/rate

    for i in range(16):
        check(("noise", "broken", "duplicate", "silence")[i % 4] + str(i),
              lambda i=i: disturbed(i))
    return cases


def now():
    return dt.datetime.now(UTC)


def execute(times, end, block, clock=now, sleep=time.sleep, work=batch):
    if not 0 <= block * BLOCK < len(times):
        raise ValueError("Unknown block")
    reports = pathlib.Path("fastsync-results")
    reports.mkdir(exist_ok=True)
    failed = 0
    for i in range(block * BLOCK, min(len(times), (block + 1) * BLOCK)):
        due = times[i]
        stop = min(due + STEP, end)
        while (delay := (due - clock()).total_seconds()) > 0:
            sleep(min(delay, 30))
        started = clock()
        seed = int(due.timestamp() * 1000000)
        report = dict(controlledOnly=True, productionApproved=False,
                      due=due.isoformat(), started=started.isoformat(), seed=seed,
                      slot=i+1, cases=[], status="missed")
        if started < stop:
            try:
                cases = report["cases"] = work(seed)
                good = (len(cases) == COUNT == len({c["case"] for c in cases})
                        and all(c["status"] == "passed" for c in cases))
                report["status"] = "passed" if good and clock() < stop else "failed"
            except Exception as exc:
                report.update(status="error", detail=str(exc)[:300])
        report["finished"] = clock().isoformat()
        failed += int(report["status"] != "passed")
        (reports / f"slot-{i+1:03}.json").write_text(json.dumps(report, allow_nan=False))
        print(i+1, report["status"], len(report["cases"]), flush=True)
    return failed


def workflow(times, end):
    # One push per authorized window, with no recurring timer.
    print("""name: FastSync bounded lab
on:
  push:
    branches: [lab/kaggle-bootstrap-v1]
    paths: ['.github/workflows/fastsync-request.yml']
permissions:
  contents: read
concurrency:
  group: fastsync-bounded-window
  cancel-in-progress: false
jobs:""")
    for i in range((len(times) + BLOCK - 1) // BLOCK):
        print(f"  batch{i}:")
        if i:
            print(f"    needs: batch{i-1}")
            print("    if: ${{ !cancelled() }}")
        print(f"""    runs-on: ubuntu-24.04
    timeout-minutes: 285
    env:
      OPENBLAS_NUM_THREADS: "1"
    steps:
      - uses: actions/checkout@v7.0.1
        with:
          persist-credentials: false
      - uses: actions/setup-python@v7.1.0
        with:
          python-version: '3.11'
      - run: python -m pip install numpy==2.2.6 scipy==1.15.3
      - run: python tools/jabesengine/candidates/v98_window.py run {times[0].isoformat()} {end.isoformat()} --block {i}
      - uses: actions/upload-artifact@v7.0.2
        if: always()
        with:
          name: fastsync-block-{i}
          path: fastsync-results/*.json
          if-no-files-found: error""")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("action", choices=["generate", "run"])
    parser.add_argument("start")
    parser.add_argument("end")
    parser.add_argument("--block", type=int, default=0)
    args = parser.parse_args()
    times, end = plan(args.start, args.end)
    if args.action == "generate":
        workflow(times, end)
    else:
        raise SystemExit(int(bool(execute(times, end, args.block))))

