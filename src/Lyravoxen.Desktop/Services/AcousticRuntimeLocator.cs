using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Portable local runtime for the field-test candidate. An explicit
/// operator configuration takes precedence, including an explicit disable.
/// Never downloads or installs a dependency from inside the application.</summary>
internal static class AcousticRuntimeLocator
{
    internal static string? Resolve(string dataDirectory,string appDirectory)
    {
        string script=Path.Combine(appDirectory,"ai","acoustic-worker","blind_phrase_draft.py");
        if(!File.Exists(script))return null;
        string config=Path.Combine(dataDirectory,"acoustic-worker.json");
        if(!File.Exists(config))
        {
            string bundled=Path.Combine(appDirectory,"ai","acoustic-worker","runtime","python.exe");
            return File.Exists(bundled)?bundled:null;
        }
        if(new FileInfo(config).Length>65536)return null;
        using var doc=JsonDocument.Parse(File.ReadAllText(config));
        if(!doc.RootElement.GetProperty("enabled").GetBoolean())return null;
        string? python=doc.RootElement.GetProperty("pythonExecutable").GetString();
        return !string.IsNullOrWhiteSpace(python)&&Path.IsPathFullyQualified(python)&&File.Exists(python)?python:null;
    }
}
