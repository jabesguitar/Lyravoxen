"""Alinhamento offline de duas faixas completas por cromagramas (tempo, 12)."""
from dataclasses import dataclass
import numpy as np


@dataclass(frozen=True)
class Alignment:
    shift: int  # Semitons da referência ao alvo, no intervalo [-6, 5].
    similarity: float  # Cosseno médio no caminho. Não é uma probabilidade.
    target_s: np.ndarray  # Tempo correspondente a cada quadro e ao fim da referência.
    hop_s: float

    def project(self, starts_s, lead_s=1.0):
        """Interpola inícios de frases em segundos e antecipa no relógio do alvo."""
        times = np.asarray(starts_s, dtype=float)
        if not np.isfinite(lead_s) or lead_s < 0:
            raise ValueError("Antecipação inválida")
        end = (len(self.target_s) - 1) * self.hop_s
        if (times.ndim != 1 or not np.isfinite(times).all() or
                np.any(times < 0) or np.any(times > end + 1e-8)):
            raise ValueError("Tempos fora da referência")
        mapped = np.interp(times / self.hop_s, np.arange(len(self.target_s)), self.target_s)
        return np.maximum(0.0, mapped - lead_s)


def _unit(x):
    x = np.asarray(x, dtype=float)
    if (x.ndim != 2 or x.shape[1] != 12 or len(x) < 2 or
            not np.isfinite(x).all() or np.any(x < 0) or not x.any()):
        raise ValueError("Esperado cromagrama não negativo (N >= 2, 12) com sinal")
    norm = np.linalg.norm(x, axis=1, keepdims=True)
    return x / np.where(norm == 0, 1.0, norm)


def _reduce(x, step):
    return _unit(np.add.reduceat(x, np.arange(0, len(x), step), axis=0))


def _dtw(a, b, centers, radius):
    # A banda reduz a memória. Passos horizontais/verticais têm custo adicional.
    n, m = len(a), len(b)
    left = np.maximum(centers - radius, 0)
    right = np.minimum(centers + radius + 1, m)
    direction = np.empty((n, min(2 * radius + 1, m)), dtype=np.uint8)
    prev = np.full(m + 1, np.inf)
    prev[0] = 0.0
    penalty = 0.12
    for i, (lo, hi) in enumerate(zip(left, right)):
        cost = 1.0 - np.minimum(1.0, b[lo:hi] @ a[i])
        diag = prev[lo:hi]
        up = prev[lo+1:hi+1] + penalty
        start = np.minimum(diag, up) + cost
        # Resolve todas as extensões horizontais da linha por mínimo acumulado.
        prefix = np.cumsum(cost + penalty)
        base = start - prefix
        best = np.minimum.accumulate(base)
        direction[i, :hi-lo] = np.where(base > best + 1e-10, 2, up < diag)
        prev[lo+1:hi+1] = best + prefix
        prev[lo] = np.inf
    if not np.isfinite(prev[m]):
        raise ValueError("Sem caminho na banda de alinhamento")
    total = prev[m]
    i, j = n-1, m-1
    path = []
    while i >= 0 and j >= 0:
        path.append((i, j))
        step = direction[i, j-left[i]]
        i -= int(step != 2)
        j -= int(step != 1)
    return total, np.asarray(path[::-1]).T


def _midpoints(path):
    rows, cols = path
    first = np.r_[0, np.flatnonzero(np.diff(rows)) + 1]
    last = np.r_[first[1:] - 1, len(rows)-1]
    return (cols[first] + cols[last]) / 2


def align(reference, target, hop_s=0.1):
    """Estima transposição global e refina o caminho DTW em resolução integral.

    As faixas devem cobrir a mesma execução estrutural e ter o mesmo passo
    temporal. Repetições adicionais e modulações exigem validação externa.
    """
    if not np.isfinite(hop_s) or hop_s <= 0:
        raise ValueError("Passo temporal inválido")
    a, b = _unit(reference), _unit(target)
    n, m = len(a), len(b)
    sa, sb = (n+319)//320, (m+319)//320
    x, y = _reduce(a, sa), _reduce(b, sb)
    centers = np.rint(np.linspace(0, len(y)-1, len(x))).astype(int)
    best = np.inf
    for shift in (0, 1, -1, 2, -2, 3, -3, 4, -4, 5, -5, -6):
        score, path = _dtw(np.roll(x, shift, axis=1), y, centers, len(y))
        if score < best:
            best, winner, coarse = score, shift, path
    shifted = np.roll(a, winner, axis=1)
    if max(sa, sb) > 1:
        curve = np.interp((np.arange(n)+0.5)/sa - 0.5, np.arange(len(x)), _midpoints(coarse))
        centers = np.clip(np.rint((curve + 0.5)*sb - 0.5), 0, m-1).astype(int)
        centers[0], centers[-1] = 0, m-1
        radius = max(4*sb, int(np.diff(centers).max())//2 + 1)
        _, path = _dtw(shifted, b, centers, radius)
    else:
        path = coarse
    rows, cols = path
    sim = np.mean(np.sum(shifted[rows] * b[cols], axis=1))
    return Alignment(winner, float(np.clip(sim, 0, 1)), np.r_[_midpoints(path), m] * hop_s, hop_s)
