namespace Lyravoxen.Services;

/// <summary>Prevents failed library loads from overwriting recoverable user data.</summary>
internal static class LibraryPersistenceSafetyPolicy
{
    internal static bool ShouldAllowSave(bool libraryLoadFailed) => !libraryLoadFailed;

    internal static bool ShouldRotateBackup(bool primaryExists, bool primaryIsValid) =>
        primaryExists && primaryIsValid;
}
