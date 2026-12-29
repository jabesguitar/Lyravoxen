using System.IO;
using System.Net.Http;

namespace Lyravoxen.Services;

public sealed record OfflineAiCapabilityItem(string Name, bool Ready, string Detail);
public sealed record OfflineAiCapabilitySnapshot(
    string DataRoot,
    HardwareCapabilityProfile Hardware,
    IReadOnlyList<OfflineAiCapabilityItem> Capabilities,
    DateTimeOffset CheckedAtUtc)
{
    public int ReadyCount => Capabilities.Count(item => item.Ready);
    public int TotalCount => Capabilities.Count;
    public bool HasOfflineChat => Capabilities.Any(item => item.Name == "Chat local" && item.Ready);
    public bool HasOfflineImage => Capabilities.Any(item => item.Name == "Geração de imagens" && item.Ready);
    public bool HasOfflineVideo => Capabilities.Any(item => item.Name == "Geração de vídeos" && item.Ready);
}

/// <summary>
/// Inspects only installed local runtimes and loopback services. It does not access the internet,
/// download models, launch processes, or claim that a capability works unless its local prerequisites exist.
/// </summary>
public static class OfflineAiCapabilityService
{
    public static async Task<OfflineAiCapabilitySnapshot> InspectAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var hardware = HardwareCapabilityService.GetLocalProfile();
        var root = WhisperXSetupService.DataRoot;
        var items = new List<OfflineAiCapabilityItem>();

        var chatRuntime = Path.Combine(root, "llama.cpp", "llama-server.exe");
        var chatModels = Path.Combine(root, "LocalAiModels", "Chat");
        var hasChatModel = Directory.Exists(chatModels) &&
            Directory.EnumerateFiles(chatModels, "*.gguf", SearchOption.TopDirectoryOnly).Any();
        var chatReady = File.Exists(chatRuntime) && hasChatModel;
        items.Add(new OfflineAiCapabilityItem("Chat local", chatReady,
            chatReady ? "Runtime llama-server e modelo GGUF encontrados. Ainda requer teste de inferência." :
            "Não instalado: requer llama-server.exe e pelo menos um modelo GGUF em LocalAiModels/Chat."));

        var whisperReady = WhisperXSetupService.IsPrepared;
        items.Add(new OfflineAiCapabilityItem("Reconhecimento/alinhamento de áudio", whisperReady,
            whisperReady ? "Ambiente WhisperX e modelo PT verificados localmente." :
            "WhisperX PT-BR não está preparado/verificado neste computador."));

        var turboReady = TurboLyricsSetupService.IsPrepared;
        items.Add(new OfflineAiCapabilityItem("Alinhamento CTC PT-BR", turboReady,
            turboReady ? "Turbo Lyrics e dependências verificadas localmente." :
            "Turbo Lyrics não está preparado. Depende do modelo PT-BR já instalado pelo WhisperX."));

        var mvt = await new MVocalToolkitClient().CheckAsync(token).ConfigureAwait(false);
        var mvtReady = mvt.Available && mvt.PortugueseModels.Any(model => model.Installed);
        items.Add(new OfflineAiCapabilityItem("mVocalToolkit", mvtReady,
            mvtReady ? "Serviço local ativo e modelo Portuguese instalado." :
            mvt.Message + (mvt.Available ? " Nenhum modelo Portuguese instalado foi confirmado." : "")));

        var comfy = await ComfyUiLocalService.CheckAsync(token: token).ConfigureAwait(false);
        var imageReady = false;
        var imageDetail = "ComfyUI local indisponível; nenhum gerador de imagem pode ser usado offline.";
        if (comfy.Available)
        {
            try
            {
                var checkpoints = await ComfyUiLocalService.GetCheckpointNamesAsync(token).ConfigureAwait(false);
                imageReady = checkpoints.Count > 0;
                imageDetail = imageReady
                    ? "ComfyUI ativo e pelo menos um checkpoint instalado. Geração ainda precisa de teste de workflow/output."
                    : "ComfyUI ativo, mas nenhum checkpoint de imagem foi encontrado.";
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
            {
                imageDetail = "ComfyUI respondeu, mas não foi possível verificar checkpoints: " + ex.Message;
            }
        }
        items.Add(new OfflineAiCapabilityItem("Geração de imagens", imageReady, imageDetail));

        var video = await ComfyUiLocalService.CheckWanModelsAsync(token).ConfigureAwait(false);
        items.Add(new OfflineAiCapabilityItem("Geração de vídeos", video.Available,
            video.Available ? video.Message :
            "Pacote Wan local não está completo. " + video.Message));

        return new OfflineAiCapabilitySnapshot(root, hardware, items, DateTimeOffset.UtcNow);
    }
}
