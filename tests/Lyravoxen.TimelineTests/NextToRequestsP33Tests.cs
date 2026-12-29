using Lyravoxen;
using Lyravoxen.Services;

// V438-P33: "Enviar p/ Pedidos" da aba Próxima Música, atalho "Pedidos Online"
// e cartões mais achatados da janela Pedidos. Dados sintéticos; não grava pedidos.json.
static class NextToRequestsP33Tests
{
    public static void Run(Action<bool, string> check)
    {
        var now = new DateTime(2026, 12, 27, 21, 0, 0);

        // 1. Link, VideoId exato (maiúsculas/minúsculas), título e intérprete preservados.
        var url = "https://www.youtube.com/watch?v=VBeW9KIuwjs";
        var r1 = NextToRequestsTransfer.Build(url, "  Não Me   Deixe Esquecer ", "Artista Teste", new List<SongRequest>(), now);
        check(r1.Outcome == NextToRequestsTransfer.Outcome.Added && r1.Request is not null,
            "V438-P33 Teste 1 envia a próxima música para Pedidos");
        check(r1.Request?.Url == url && YouTubeLink.TryGetVideoId(r1.Request?.Url) == "VBeW9KIuwjs",
            "V438-P33 Teste 1 preserva o link e o VideoId exato");
        check(r1.Request?.Name == "Não Me Deixe Esquecer" && r1.Request?.SubmittedName == "Não Me Deixe Esquecer" &&
              r1.Request?.Artist == "Artista Teste" && r1.Request?.Group == "Próxima Música" && r1.Request?.ReceivedAt == now,
            "V438-P33 Teste 1 preserva título e intérprete limpos");
        check(r1.Message.Contains("Pedidos") && r1.Message.Contains("Baixar offline"),
            "V438-P33 Teste 1 aviso orienta usar Baixar offline em Pedidos");

        // 2. Link curto youtu.be mantém o texto exato e o VideoId com caixa diferente.
        var shortUrl = "https://youtu.be/k6x4xk2XtsY?t=10";
        var r2 = NextToRequestsTransfer.Build(shortUrl, "", "", new List<SongRequest>(), now);
        check(r2.Outcome == NextToRequestsTransfer.Outcome.Added && r2.Request?.Url == shortUrl &&
              YouTubeLink.TryGetVideoId(r2.Request?.Url) == "k6x4xk2XtsY",
            "V438-P33 Teste 2 mantém link curto e VideoId exato");

        // 3. Entrada vazia ou inválida é ignorada.
        foreach (var empty in new string?[] { null, "", "   ", "não é link", "file:///C:/musica.mp3" })
        {
            var r = NextToRequestsTransfer.Build(empty, "Título", "Artista", new List<SongRequest>(), now);
            check(r.Outcome == NextToRequestsTransfer.Outcome.Empty && r.Request is null && r.Message.Length > 0,
                "V438-P33 Teste 3 ignora entrada vazia ou inválida: [" + (empty ?? "null") + "]");
        }

        // 4. Não duplica: mesmo VideoId em outro formato de link, ou mesmo link.
        var existing = new List<SongRequest> { r1.Request! };
        var dup = NextToRequestsTransfer.Build("https://youtu.be/VBeW9KIuwjs", "Outro", "", existing, now);
        check(dup.Outcome == NextToRequestsTransfer.Outcome.Duplicate && ReferenceEquals(dup.Request, r1.Request),
            "V438-P33 Teste 4 não duplica o mesmo VideoId já em Pedidos");
        var dupCase = NextToRequestsTransfer.Build("https://www.youtube.com/watch?v=VBeW9KIuwjS", "Outro", "", existing, now);
        check(dupCase.Outcome == NextToRequestsTransfer.Outcome.Added,
            "V438-P33 Teste 4 VideoId com caixa diferente é outro vídeo e não é tratado como repetido");
        var dupShort = NextToRequestsTransfer.Build(shortUrl, "", "", new List<SongRequest> { r2.Request! }, now);
        check(dupShort.Outcome == NextToRequestsTransfer.Outcome.Duplicate,
            "V438-P33 Teste 4 não duplica o mesmo link");

        // 5. Escolha da origem: próxima preparada, depois offline com link, depois vídeo aberto na aba.
        check(NextToRequestsTransfer.ChooseSourceUrl(url, null, "https://www.youtube.com/watch?v=BRWscNJ8SSo") == url,
            "V438-P33 Teste 5 usa a próxima preparada");
        check(NextToRequestsTransfer.ChooseSourceUrl(null, "https://www.youtube.com/watch?v=LQTGoAQFgwI", null) == "https://www.youtube.com/watch?v=LQTGoAQFgwI",
            "V438-P33 Teste 5 usa o link da próxima offline quando existe");
        check(NextToRequestsTransfer.ChooseSourceUrl(null, @"C:\Musicas\faixa.m4a", "https://www.youtube.com/watch?v=BRWscNJ8SSo") == "https://www.youtube.com/watch?v=BRWscNJ8SSo",
            "V438-P33 Teste 5 caminho local não vira pedido; usa o vídeo aberto");
        check(NextToRequestsTransfer.ChooseSourceUrl(null, null, "https://www.youtube.com/results?search_query=louvor") == "",
            "V438-P33 Teste 5 página de resultados não é enviada");

        // 6. Compatível com o Baixar offline: o pedido guarda um link do YouTube reconhecível.
        check(YouTubeLink.TryGetVideoId(r1.Request?.Url) is not null && string.IsNullOrWhiteSpace(r1.Request?.OfflineLocalPath),
            "V438-P33 Teste 6 pedido enviado é um link do YouTube sem cópia offline prévia");

        // 7. XAML e Ajuda.
        var root = FindRoot();
        check(root != null, "V438-P33 Teste 7 localiza a cópia de trabalho");
        if (root == null) return;
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var xaml = File.ReadAllText(Path.Combine(desktop, "MainWindow.xaml"));
        var code = File.ReadAllText(Path.Combine(desktop, "MainWindow.xaml.cs"));
        var requests = File.ReadAllText(Path.Combine(desktop, "MainWindow.Requests.cs"));
        var help = File.ReadAllText(Path.Combine(desktop, "MainWindow.Help.cs"));
        check(xaml.Contains("Content=\"📥 Pedidos Online\" Tag=\"pedidosonline\" Click=\"OpenQuickSite_Click\""),
            "V438-P33 Teste 7 atalho Pedidos Online usa o mesmo mecanismo dos atalhos Google/Letras/YouTube");
        check(xaml.IndexOf("Tag=\"pedidosonline\"", StringComparison.Ordinal) > xaml.IndexOf("Tag=\"letras\" Click=\"OpenQuickSite_Click\"", StringComparison.Ordinal),
            "V438-P33 Teste 7 atalho Pedidos Online fica junto dos atalhos existentes");
        check(code.Contains("\"pedidosonline\" => Lyravoxen.Services.NextToRequestsTransfer.OnlineRequestsUrl") &&
              NextToRequestsTransfer.OnlineRequestsUrl == "https://lyravoxen-pedidos.ferkt319.workers.dev/",
            "V438-P33 Teste 7 Pedidos Online abre o endereço do site de pedidos");
        check(xaml.Contains("Content=\"📥 Enviar p/ Pedidos\" Click=\"SendNextToRequests_Click\"") &&
              requests.Contains("private async void SendNextToRequests_Click("),
            "V438-P33 Teste 7 botão Enviar p/ Pedidos existe e tem ação");
        check(xaml.Contains("Content=\"⬇") || requests.Contains("RequestButton(\"⬇ Baixar offline\", () => ImportOfflineForRequest(item))"),
            "V438-P33 Teste 7 Baixar offline continua no cartão de Pedidos");
        check(requests.Contains("RequestButton(\"⬇ Baixar offline\", () => ImportOfflineForRequest(item))") &&
              requests.Contains("RequestButton(\"▶ Preparar próxima\"") &&
              requests.Contains("RequestButton(\"Abrir link\"") &&
              (requests.Contains("RequestButton(\"Descartar pedido\"") || requests.Contains("RequestButton(\"Descartar\", () => RemoveRequest(item))")),
            "V438-P33 Teste 7 todos os botões do cartão continuam presentes");
        check(requests.Contains("CompactPair(\"INTÉRPRETE:\"") && requests.Contains("CompactPair(\"PEDIDO POR:\"") &&
              requests.Contains("Padding = new Thickness(5, 3, 5, 3)"),
            "V438-P33 Teste 7 cartões de Pedidos usam o layout achatado");
        check(help.Contains("Enviar p/ Pedidos") && help.Contains("Pedidos Online") && help.Contains("mais achatados"),
            "V438-P33 Teste 7 Ajuda explica o botão, o atalho e os cartões achatados");
        var sendBody = requests.Substring(requests.IndexOf("private async void SendNextToRequests_Click(", StringComparison.Ordinal));
        sendBody = sendBody.Substring(0, sendBody.IndexOf("private void RemoveRequest", StringComparison.Ordinal));
        check(!sendBody.Contains("_nextVideoUrl =") && !sendBody.Contains("RemoveRequest(") && !sendBody.Contains("Project"),
            "V438-P33 Teste 7 enviar para Pedidos não altera a próxima nem remove pedidos");
    }

    private static string? FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Lyravoxen.Desktop", "Services", "SyncCascadeShadowTracker.cs")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
