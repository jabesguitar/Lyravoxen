# JABESENGINE — occurrence transfer qualification (2026-12-16)

## Verified technical evidence

- [Discontinuous real-backing experiment](https://github.com/jabesguitar/Lyravoxen/actions/runs/49916219975), 5256cd2: 24 anchors, 12 of 14 windows mapped, two rejected; 0 incorrect accepts, 0 removed-region accepts, 0 unsafe interval accepts. On the accepted windows, fixed-offset baseline mean error 3333.333 ms; occurrence-local mean/max error 0 ms. Input was a real same-session backing with controlled edits, not independent lyric ground truth.
- [Reusable candidate](https://github.com/jabesguitar/Lyravoxen/blob/218ae0d2f136050b97b588a8560fa8dda7c46f23/tools/jabesengine/candidates/DiscontinuousOccurrenceTransfer.cs), isolated source. [Cross-platform validation](https://github.com/jabesguitar/Lyravoxen/actions/runs/49916668121): Windows 2022, Windows 2025, Ubuntu; 19/19 guards on each (57 executions, 19 distinct cases). Diagnostic only, immutable snapshot, occurrence identity, no extrapolation or gap bridging.
- [Original application media matrix](https://github.com/jabesguitar/Lyravoxen/actions/runs/49916387400): all four host/format combinations (Windows 2022/2025, WAV/MP3) failed with HRESULT 0xC00D11BA in independent WPF control AND unchanged published Lyravoxen. No observed playback clock. Microsoft identifies NS_E_WMP_AUDIO_HW_PROBLEM: https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-erref/705fb797-2175-4a90-b5a3-3918024b10b8 . Do not count this as YouTube error 150 or infer a product-only regression. Require audio-capable host before repeating native media acceptance.
- [Full candidate WPF build](https://github.com/jabesguitar/Lyravoxen/actions/runs/49917150197): Windows 2022/2025, in progress at checkpoint. Candidate only, player unchanged, no activation or release.

## Acceptance boundaries

No production integration or new user-facing release. No independent phrase-alignment acceptance. Keep previously validated times, original playback, and projection. The component must be qualified in the actual binary and connected to the diagnostic pipeline before automatic usage can be considered; never treat laboratory metrics as whole-product accuracy.
