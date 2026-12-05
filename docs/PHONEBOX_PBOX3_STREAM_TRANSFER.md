# PhoneBox PBOX-3A — bounded streaming transfer and integrity

Status: implementation slice; catalog, TTL integration and SAF destination transaction remain pending.

- Copy uses a fixed 64 KiB buffer; it never materializes the whole file in memory.
- Computes SHA-256 incrementally while streaming.
- Optional maximum byte limit is checked before writing an overflowing chunk.
- Cancellation aborts without returning a success result.
- Optional expected SHA-256 verification rejects mismatched content.
- Caller must write to a temporary app-owned destination and publish it only after successful completion; providers that cannot atomically rename need a provider-specific transaction strategy.
- Never delete or mutate the source. A partial destination after error/cancellation must be discarded by the caller.
- No background scan, broad storage permission, network upload, root or Shizuku.

Not yet included: PhoneBox content catalog, duplicate policy, pin/protect flag, OfflineLibrary TTL integration, expiry cleanup and SAF copy orchestration. Those remain PBOX-3B.
