"""Experimental FastSync guard against truncated acoustic anchors."""
import numpy as np
from shared_backing_matcher import SharedBackingMatcher


class VerifiedBackingMatcher(SharedBackingMatcher):
    def match(self, reference, start_seconds):
        hit = super().match(reference, start_seconds)
        if hit is None:
            return None
        # Require supporting audio in at least two separate verification seconds.
        a = round(self.rate * hit["referenceStart"]) + self.n
        b = round(self.rate * hit["playbackStart"]) + self.n
        support = 0
        for offset in range(0, self.n, self.rate):
            x = np.asarray(reference[a+offset:a+offset+self.rate], dtype=float)
            y = self.target[b+offset:b+offset+self.rate]
            norm = np.linalg.norm(x) * np.linalg.norm(y)
            if norm > 1e-8 and hit.get("polarity",1) * np.dot(x, y) >= .32 * norm:
                support += 1
        return hit if support >= 2 else None

