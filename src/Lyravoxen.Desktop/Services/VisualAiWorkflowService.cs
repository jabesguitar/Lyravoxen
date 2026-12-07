using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

public enum VisualAiTask { TextToImage, ImageToImage, TextToVideo, ImageToVideo }

public sealed record VisualAiWorkflow(
    int SchemaVersion, string Kind, string Id, string Title, VisualAiTask Task,
    string Engine, string ModelId, string Prompt, string NegativePrompt,
    int Width, int Height, int Steps, int? Seed = null);

public sealed record VisualAiWorkflowResult(bool Success, string Message, VisualAiWorkflow? Workflow);

/// <summary>Safe Lyravoxen workflow data. Import never executes arbitrary API graphs or commands.</summary>
public static class VisualAiWorkflowService
{
    private const int CurrentSchemaVersion = 1;
    private const string ExpectedKind = "lyravoxen.visual-workflow";
    private const string Engine = "comfyui-local";
    private const int MaximumJsonBytes = 256 * 1024;
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true, WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string WorkflowDirectory => Path.Combine(VisualAiRuntimeService.DataRoot, "workflows");

    public static VisualAiWorkflow CreateDefault(VisualAiTask task) => new(
        CurrentSchemaVersion, ExpectedKind,
        task switch { VisualAiTask.TextToImage => "image-basic", VisualAiTask.ImageToImage => "image-edit", VisualAiTask.TextToVideo => "video-basic", _ => "video-from-image" },
        task switch { VisualAiTask.TextToImage => "Imagem — criação por texto", VisualAiTask.ImageToImage => "Imagem — edição por referência", VisualAiTask.TextToVideo => "Vídeo — criação por texto", _ => "Vídeo — animar imagem" },
        task, Engine,
        task is VisualAiTask.TextToVideo or VisualAiTask.ImageToVideo ? "wan2.2-ti2v-5b" : "flux2-klein-4b",
        "", "", 1024, task is VisualAiTask.TextToVideo or VisualAiTask.ImageToVideo ? 576 : 1024, 20);

    public static VisualAiWorkflowResult Validate(VisualAiWorkflow? flow)
    {
        if (flow is null) return new(false, "O JSON não contém um fluxo reconhecível.", null);
        if (flow.SchemaVersion != CurrentSchemaVersion) return new(false, "Versão não compatível; atualize o Lyravoxen.", null);
        if (flow.Kind != ExpectedKind) return new(false, "Este JSON não é um fluxo do Lyravoxen.", null);
        if (flow.Engine != Engine) return new(false, "Motor não permitido para este fluxo.", null);
        if (string.IsNullOrWhiteSpace(flow.Id) || flow.Id.Length > 64 || flow.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_'))
            return new(false, "Identificador de fluxo inválido.", null);
        if (string.IsNullOrWhiteSpace(flow.Title) || flow.Title.Length > 120) return new(false, "Nome de fluxo inválido.", null);
        if (flow.Prompt is null || flow.NegativePrompt is null || flow.Prompt.Length > 8000 || flow.NegativePrompt.Length > 4000) return new(false, "Texto acima do limite permitido.", null);
        if (flow.Width is < 256 or > 2048 || flow.Height is < 256 or > 2048 || flow.Width % 64 != 0 || flow.Height % 64 != 0)
            return new(false, "Resolução deve ser 256–2048 px e múltipla de 64.", null);
        if (flow.Steps is < 1 or > 80) return new(false, "Número de etapas inválido.", null);
        if (!Enum.IsDefined(flow.Task)) return new(false, "Tipo de tarefa desconhecido.", null);
        var expectedModel = flow.Task is VisualAiTask.TextToVideo or VisualAiTask.ImageToVideo ? "wan2.2-ti2v-5b" : "flux2-klein-4b";
        if (flow.ModelId != expectedModel) return new(false, "Modelo não permitido para a tarefa selecionada.", null);
        if ((flow.Task is VisualAiTask.TextToVideo or VisualAiTask.ImageToVideo) && (flow.Width > 1280 || flow.Height > 720))
            return new(false, "Perfil inicial de vídeo limitado a 1280×720.", null);
        return new(true, "Fluxo validado. Nenhum caminho ou comando externo será executado.", flow);
    }

    public static async Task<VisualAiWorkflowResult> ImportAsync(string path, CancellationToken token = default)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists) return new(false, "Arquivo não encontrado.", null);
            if (info.Length <= 0 || info.Length > MaximumJsonBytes) return new(false, "JSON vazio ou maior que 256 KB.", null);
            await using var stream = info.OpenRead();
            return Validate(await JsonSerializer.DeserializeAsync<VisualAiWorkflow>(stream, Options, token));
        }
        catch (OperationCanceledException) { throw; }
        catch (JsonException) { return new(false, "O conteúdo JSON não é válido.", null); }
        catch (IOException ex) { return new(false, "Não foi possível ler o arquivo: " + ex.Message, null); }
    }

    public static async Task ExportAsync(VisualAiWorkflow flow, string path, CancellationToken token = default)
    {
        var valid = Validate(flow);
        if (!valid.Success || valid.Workflow is null) throw new InvalidDataException(valid.Message);
        var fullPath = Path.GetFullPath(path);
        var folder = Path.GetDirectoryName(fullPath) ?? throw new InvalidOperationException("Pasta inválida.");
        Directory.CreateDirectory(folder);
        var temp = fullPath + ".tmp";
        try
        {
            await using (var stream = File.Create(temp))
                await JsonSerializer.SerializeAsync(stream, flow, Options, token);
            File.Move(temp, fullPath, overwrite: true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
