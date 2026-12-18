"""Somente cromagramas sintéticos. Nenhum ensaio de música ou WPF."""
import unittest
import numpy as np
from align import align


class AlignmentTests(unittest.TestCase):
    def setUp(self):
        self.a = np.eye(12)[[0, 3, 7, 9, 2, 6, 11, 8, 0, 9, 5, 2]]

    def test_identity_and_lead(self):
        match = align(self.a, self.a, 0.5)
        self.assertEqual(match.shift, 0)
        np.testing.assert_allclose(match.project([0, .5, 2.25, 6]), [0, 0, 1.25, 5])

    def test_key_and_tempo(self):
        b = np.roll(self.a.repeat(2, axis=0), -3, axis=1)
        match = align(self.a, b)
        self.assertEqual(match.shift, -3)
        self.assertAlmostEqual(match.similarity, 1)
        np.testing.assert_allclose(match.project([.3, .8], 0), [.6, 1.6], atol=.06)

    def test_long_rubato(self):
        seq = np.tile(self.a, (5, 1))
        a = seq.repeat(10, axis=0)
        b = np.roll(seq.repeat([8]*30 + [13]*30, axis=0), 4, axis=1)
        match = align(a, b)
        self.assertEqual(match.shift, 4)
        self.assertTrue(np.all(np.diff(match.target_s) >= 0))
        np.testing.assert_allclose(match.project([10,30,50]), [7,23,49], atol=.25)

    def test_invalid(self):
        for x in (np.zeros_like(self.a), -self.a, [1], self.a * np.nan):
            with self.assertRaises(ValueError):
                align(self.a, x)
        with self.assertRaises(ValueError):
            align(self.a, self.a).project([2.0])


if __name__ == '__main__':
    unittest.main()
