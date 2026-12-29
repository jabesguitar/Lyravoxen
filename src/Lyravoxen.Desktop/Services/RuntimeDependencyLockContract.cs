using System.IO;
using System.Security.Cryptography;

namespace Lyravoxen.Services;

public static class RuntimeDependencyLockContract
{
    public static string ComputeSha256(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    public static bool IsVerified(string lockPath, string snapshotPath, string expectedLockSha256, string expectedSnapshotSha256)
    {
        try
        {
            return File.Exists(lockPath) &&
                File.Exists(snapshotPath) &&
                !string.IsNullOrWhiteSpace(expectedLockSha256) &&
                !string.IsNullOrWhiteSpace(expectedSnapshotSha256) &&
                string.Equals(ComputeSha256(lockPath), expectedLockSha256, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(ComputeSha256(snapshotPath), expectedSnapshotSha256, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }
}
