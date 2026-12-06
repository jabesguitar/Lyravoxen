# Lyravoxen AI Lyrics Sync Engine — weighted completion checklist

Updated: 2026-12-06
Branch: `feature/ai-lyrics-sync-engine`
Scope: Windows Desktop only. `main` read-only; Android/APK untouched.

This checklist is the calculation source for the engine's implementation percentage. Weights total exactly 100 points. Partial credit is awarded only for code present and connected to a real path; test execution is tracked separately and is not implied by source presence.

| Work package | Weight | Earned | Evidence / remaining work |
|---|---:|---:|---|
| Shared coordinator, deduplication, priority queue and bounded workers | 14 | 14 | Implemented in live/next/requests/remote queue; scheduler, promotion, deduplication and cancellation regression tests pass in Windows CI |
| Offline/Hybrid/Online policy and local-first lyric discovery | 8 | 8 | Persisted mode and strict Offline path are implemented |
| Persistent preparation cache and provenance | 8 | 8 | Atomic JSON cache keyed by video, mode and engine version |
| Per-song status feed and Windows UI surfaces | 8 | 8 | Events feed Ao Vivo, Próxima Música and request-card refresh/state |
| Local audio-content fingerprint | 12 | 8 | Decoded MP3/WAV fingerprint with RMS/gain normalization, file metadata invalidation and serialized worker is persisted and used for local profile matching; tempo/key-invariant arrangement matching remains |
| Safe Validated profile application | 10 | 7 | Exact composition + local audio hash + lyrics revision + Validated + confidence gate; applies only when no existing cues would be overwritten |
| Sung-word alignment | 20 | 8 | Whisper.net experimental token timestamps, ordered fuzzy word matching and NeedsReview draft persistence are implemented. True forced alignment against a supplied lyric and music-aware robustness remain |
| Whisper model lifecycle manager | 7 | 7 | Explicit consent, byte/percent progress, cancellation, retry, pinned v4 source, exact size and SHA-256 verification |

| All entry routes and remote/queue/history/library integration | 7 | 4 | Major Windows paths already route through preparation; complete route audit and local/remote parity remain |
| Playback clock, seek/pause, projection and Holyrics integration | 4 | 2 | Legacy cue projection adapter and exact local profile reuse exist; full word-cue playback clock integration remains |
| Windows build, automated execution and acceptance matrix | 10 | 8 | Windows build, automated tests, portable ZIP and installer succeeded in CI run #1676; current code also passed build/tests in #1678, with latest fingerprint-worker commit #1679 still running. Two points reserved for manual live Windows/device acceptance |
| **TOTAL** | **100** | **82** | **18 weighted points remain** |

## Current percentage

- Implementation coverage: **82%**
- Remaining implementation/validation work: **18%**
- Windows build, tests, portable ZIP and installer: **8/10 points**; run #1676 completed successfully. Latest commits continue through CI run #1679.
- This is the weighted engine scope only, not the percentage of the entire Lyravoxen application.
- Word-level draft timestamps are still not a validated forced alignment; all such profiles remain NeedsReview until reviewed and matched to an exact recording fingerprint.

## Important interpretation

The local audio fingerprint is a SHA-256 identity of normalized decoded audio content. It helps recognize the same local recording despite gain changes and avoids applying a profile to a different file. It is not Chromaprint, does not identify alternate performances, and is not invariant to pitch or tempo changes. Those capabilities belong to the remaining arrangement-analysis work.

A profile is auto-applied to local playback only if:
1. The profile is `Validated`.
2. Composition key matches.
3. Decoded local audio-content fingerprint matches exactly.
4. Lyrics revision hash matches exactly.
5. Confidence is at least 0.90.
6. No saved/manual cue set is already present.

The engine does not mark new analyses as Validated automatically.

## Evidence status

- Source changes are committed to the feature branch.
- Regression cases were added and executed in Windows CI for status feed, audio fingerprint, cache, profile gates, word alignment, cancellation and offline precedence.
- CI run #1676 completed successfully including build, tests, portable ZIP and Windows installer.
- CI run #1678 passed build and tests after shared-cancellation changes; CI run #1679 validates the latest fingerprint-worker serialization commit.
- The local environment has no .NET SDK, so no local build is claimed; validation comes from the Windows GitHub Actions runner.
- Two weighted points remain reserved for manual live Windows/device, audio-capture and projection acceptance.
