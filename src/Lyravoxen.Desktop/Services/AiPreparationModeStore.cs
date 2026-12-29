using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Persists the automatic AI preparation mode for this Windows user.</summary>
internal static class AiPreparationModeStore
{
    private static readonly string FilePath = Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "ai-preparation-mode.json");

    public static AiPreparationMode Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return AiPreparationMode.Hybrid;
            var value = JsonSerializer.Deserialize<string>(File.ReadAllText(FilePath));
            return Enum.TryParse<AiPreparationMode>(value, ignoreCase: true, out var mode) && Enum.IsDefined(mode)
                ? mode
                : AiPreparationMode.Hybrid;
        }
        catch
        {
            return AiPreparationMode.Hybrid;
        }
    }

    public static void Save(AiPreparationMode mode)
    {
        var directory = Path.GetDirectoryName(FilePath)!;
        Directory.CreateDirectory(directory);
        var temporary = FilePath + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(mode.ToString()));
            File.Move(temporary, FilePath, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch { }
        }
    }
}
