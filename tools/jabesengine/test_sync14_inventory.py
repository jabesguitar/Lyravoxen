import unittest
from runtime_inventory import sync14_detected


class SyncInventoryTests(unittest.TestCase):
    def test_exact_scope_and_holds(self):
        rows = sync14_detected({})
        self.assertEqual(len(rows), 14)
        self.assertEqual(len({row["name"] for row in rows}), 14)
        self.assertEqual(set(row["route"] for row in rows), {"VozGuia", "FastSync"})
        self.assertTrue(all(not row["executionVerified"] and not row["automaticProjection"] for row in rows))

    def test_runtime_detection_is_not_qualification(self):
        rows = {r["name"]: r for r in sync14_detected(
            {"python:allin1_infer": True, "python:matchmaker": True, "SOFA_ROOT": False})}
        self.assertTrue(rows["All-In-One Music Structure Analyzer"]["runtimeSignal"])
        self.assertTrue(rows["Matchmaker"]["runtimeSignal"])
        self.assertTrue(rows["Online Time Warping (OLTW)"]["runtimeSignal"])
        self.assertFalse(rows["SOFA"]["runtimeSignal"])
        self.assertFalse(any(r["executionVerified"] for r in rows.values()))


if __name__ == "__main__":
    unittest.main()
