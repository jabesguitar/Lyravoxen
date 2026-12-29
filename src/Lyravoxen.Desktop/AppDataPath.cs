using System.IO;

namespace Lyravoxen;

/// <summary>
/// Provides the normal per-user app-data directory and an opt-in base path for
/// isolated desktop test runs. With no environment override, behavior is
/// identical to the installed application.
/// </summary>
internal static class AppDataPath
{
    internal static string LocalApplicationData
    {
        get
        {
            var isolatedBase = Environment.GetEnvironmentVariable("LYRAVOXEN_APPDATA_BASE");
            return string.IsNullOrWhiteSpace(isolatedBase)
                ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                : Path.GetFullPath(isolatedBase);
        }
    }
}
