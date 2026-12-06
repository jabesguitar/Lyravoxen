# Lyravoxen AI Lyrics Sync Engine — weighted completion checklist

Updated: 2026-12-06
Branch: `feature/ai-lyrics-sync-engine`
Scope: Windows Desktop only. `main` read-only; Android/APK untouched.

This is the calculation source. Weights total exactly 100 points. Partial credit is awarded only for code present and connected to a real path; validation credit requires actual Windows CI evidence.

| Work package | Weight | Earned | Evidence / remaining work |
|---|---:|---:|---|
| Shared coordinator, deduplication, priority queue and bounded workers | 14 | 14 | Live/next/requests/remote routes, deduplication, promotion, bounded workers and reference-counted queued cancellation |
| Offline/Hybrid/Online policy and local-first lyric discovery | 7 | 7 | Persisted mode, strict Offline path and current library lyrics overriding stale cache |
| Persistent preparation cache and provenance | 7 | 7 | Atomic JSON cache keyed by video, mode and engine version, source and expiry |
| Per-song status feed and Windows UI surfaces | 7 | 7 | Per-track status feed, 250-item retention, live alignment and profile-save stages |
| Local audio-content fingerprint | 11 | 7 | Gain-normalized decoded MP3/WAV identity, file metadata invalidation and serialized fingerprint jobs; arrangement-invariant matching remains |
| Safe Validated profile application | 9 | 6 | Exact composition + local audio hash + lyrics revision + Validated + confidence gate; broader YouTube/alternate-arrangement matching remains |
| Sung-word alignment | 19 | 9 | Whisper token timestamps, supplied-lyric prompt, ordered fuzzy word matching and NeedsReview draft persistence; true music-aware forced alignment remains |
| Whisper model lifecycle manager | 6 | 6 | Consent, byte/percent progress, cancellation, retry, pinned model source, size and SHA-256 verification |
| All entry routes and remote/queue/history/library integration | 6 | 3 | Major Windows paths share preparation; complete local/remote parity and route audit remain |
| Playback clock, seek/pause, projection and Holyrics integration | 4 | 2 | Legacy cue projection and exact local profile reuse; full word-level playback highlighting and end-to-end clock tests remain |
| Windows build, automated execution and acceptance matrix | 10 | 8 | Windows build, tests, portable ZIP and installer passed in CI; two points reserved for final real-PC/live/projection acceptance |
| **TOTAL** | **100** | **76** | **24 weighted points remain** |

## Current percentage

- Implementation and CI coverage: **76%**
- Remaining weighted work: **24%**
- This is the weighted AI synchronization engine scope only, not the percentage of the entire Lyravoxen application.

## Calculation correction

A previous progress table used category weights totaling 108 instead of 100 and therefore overstated the percentage as 82%. That figure is superseded. The weights above have been normalized and sum exactly 100; the corrected score is 76%.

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

- Windows CI #1676 completed build, regression tests, portable ZIP and installer successfully.
- Windows CI #1678 completed build and tests after shared-cancellation work.
- Windows CI #1679 completed successfully after fingerprint-worker serialization.
- Windows CI #1683 passed build and tests for per-track alignment/profile-save status publication.
- CI runs #1685/#1686 validate subsequent local fingerprint cache and lyric-prompt changes; check the branch's latest Actions run before treating the very latest HEAD as fully green.
- No local .NET SDK is available in the chat environment; compilation/test claims refer to Windows GitHub Actions.
- Two validation points remain reserved for final manual Windows playback, physical audio capture and Holyrics/projection acceptance.
