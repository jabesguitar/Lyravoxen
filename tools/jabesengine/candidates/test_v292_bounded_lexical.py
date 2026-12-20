import math
from v292_bounded_lexical import select

LINE = 'frase musical nova'
def phrase(t):
    return [('frase', t, t+.35), ('musical', t+.35, t+.7), ('nova', t+.7, t+1)]


def test_inside():
    assert select(phrase(5), LINE, 5, 6) == (5, 6, 1)


def test_repeated_outside_ignored():
    assert select(phrase(2)+phrase(5)+phrase(8), LINE, 5, 6) == (5, 6, 1)


def test_outside_only():
    assert select(phrase(2), LINE, 5, 6) is None


def test_ambiguous_inside():
    assert select(phrase(5)+phrase(7), LINE, 4, 9) is None


def test_cross_boundary():
    assert select(phrase(5), LINE, 5.4, 6) is None


def test_wrong_lyric():
    assert select(phrase(5), 'texto completamente diferente', 5, 6) is None


def test_silence():
    assert select([], LINE, 5, 6) is None


def test_unordered():
    assert select(phrase(5)[::-1], LINE, 5, 6) is None


def test_nonfinite():
    assert select([('frase', math.nan, 6)], LINE, 5, 6) is None


def test_gap():
    assert select([('frase',5,5.2),('musical',8,8.4),('nova',8.4,8.8)],LINE,5,9) is None


def test_tolerance():
    assert select(phrase(4.9), LINE, 5, 6) == (4.9,5.9,1)


def test_oversize():
    assert select(phrase(5)*200, LINE, 5, 6) is None
