"""Offline lab checks. Run from the candidates directory."""
import contextlib
import datetime as dt
import io
import json
import os
import pathlib
import tempfile
import unittest
import v98_window as window


class WindowTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.addCleanup(os.chdir, os.getcwd())
        os.chdir(tmp.name)
        self.start = dt.datetime.fromisoformat("2026-12-17T19:00:00-03:00")
        self.clock = self.start

    def advance(self, seconds):
        self.clock += dt.timedelta(seconds=seconds)

    def schedule(self, minutes):
        return window.plan(self.start.isoformat(),
                           (self.start + dt.timedelta(minutes=minutes)).isoformat())

    def test_scale(self):
        for minutes, slots in [(120,12), (480,48), (485,49), (1440,144)]:
            times, end = self.schedule(minutes)
            self.assertEqual(len(times), slots)
            with contextlib.redirect_stdout(io.StringIO()) as out:
                window.workflow(times, end)
            self.assertEqual(out.getvalue().count("runs-on:"), (slots+23)//24)
            self.assertTrue(times[-1] < end)

    def test_invalid(self):
        for m in (0,-1,1441):
            with self.assertRaises(ValueError):
                self.schedule(m)
        with self.assertRaises(ValueError):
            window.plan("2026-12-17T19:00", "2026-12-17T21:00")

    def test_eight_hours_virtual_clock(self):
        times, end = self.schedule(480)
        for block in (0,1):
            self.assertEqual(window.execute(times,end,block,lambda:self.clock,self.advance),0)
        rows = [json.loads(p.read_text()) for p in pathlib.Path("fastsync-results").glob("*.json")]
        self.assertEqual(len({r["seed"] for r in rows}),48)
        self.assertEqual(sum(len(r["cases"]) for r in rows),15360)
        self.assertTrue(all(dt.datetime.fromisoformat(r["started"]) ==
                            dt.datetime.fromisoformat(r["due"]) for r in rows))

    def test_expired_and_incomplete(self):
        times, end = self.schedule(20)
        self.advance(600)
        calls = []
        def incomplete(seed):
            calls.append(seed)
            return []
        self.assertEqual(window.execute(times,end,0,lambda:self.clock,self.advance,incomplete),2)
        self.assertEqual(len(calls),1)


if __name__ == "__main__":
    unittest.main()
