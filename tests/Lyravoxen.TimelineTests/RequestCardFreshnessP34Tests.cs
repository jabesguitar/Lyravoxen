using Lyravoxen.Services;

// V438-P34: cartões de Pedidos mais compactos e coloridos por validade
// (verde = ativo/hoje, vermelho = expirado). Dados sintéticos; não grava pedidos.json.
static class RequestCardFreshnessP34Tests
{
    public static void Run(Action<bool, string> check)
    {
        var today = new DateTime(2026, 12, 27);

        // 1. Recebido hoje: ativo.
        var morning = RequestCardFreshness.Classify(new DateTime(2026, 12, 27, 0, 0, 0), today);
        var night = RequestCardFreshness.Classify(new DateTime(2026, 12, 27, 23, 59, 59), today);
        check(!morning.IsExpired && morning.Badge == "ATIVO · HOJE", "V438-P34 Teste 1 pedido recebido hoje à 00:00 é ATIVO · HOJE");
        check(!night.IsExpired && night.Badge == "ATIVO · HOJE", "V438-P34 Teste 1 pedido recebido hoje às 23:59 é ATIVO · HOJE");

        // 2. Recebido ontem (mesmo 23:59): expirado.
        var yesterday = RequestCardFreshness.Classify(new DateTime(2026, 12, 26, 23, 59, 59), today);
        var old = RequestCardFreshness.Classify(new DateTime(2026, 12, 6, 22, 39, 0), today);
        check(yesterday.IsExpired && yesterday.Badge == "EXPIRADO", "V438-P34 Teste 2 pedido de ontem 23:59 é EXPIRADO");
        check(old.IsExpired && old.Badge == "EXPIRADO", "V438-P34 Teste 2 pedido de 06/12 é EXPIRADO em 27/12");

        // 3. Data futura / dentro da validade: ativo.
        var future = RequestCardFreshness.Classify(new DateTime(2026, 12, 28, 8, 0, 0), today);
        check(!future.IsExpired && future.Badge == "ATIVO", "V438-P34 Teste 3 pedido com data futura fica ATIVO");

        // 4. Horário ausente ou inválido: fallback ATIVO (não marca expirado por engano).
        foreach (var missing in new DateTime?[] { null, default(DateTime), new DateTime(1999, 12, 31) })
        {
            var style = RequestCardFreshness.Classify(missing, today);
            check(!style.IsExpired && style.Badge == "ATIVO",
                "V438-P34 Teste 4 horário ausente/inválido usa fallback ATIVO: [" + (missing?.ToString("yyyy-MM-dd") ?? "null") + "]");
        }

        // 5. Fuso: UTC é convertido para o dia local; Local/Unspecified mantêm o dia gravado.
        var unspecifiedLate = new DateTime(2026, 12, 26, 22, 39, 0, DateTimeKind.Unspecified);
        check(RequestCardFreshness.LocalCalendarDate(unspecifiedLate) == new DateTime(2026, 12, 26),
            "V438-P34 Teste 5 horário sem fuso (como gravado) mantém o dia local");
        var utc = new DateTime(2026, 12, 27, 1, 30, 0, DateTimeKind.Utc);
        check(RequestCardFreshness.LocalCalendarDate(utc) == utc.ToLocalTime().Date,
            "V438-P34 Teste 5 horário UTC é convertido para o dia local");

        // 6. Paleta: verde e vermelho distintos e discretos.
        var active = RequestCardFreshness.Classify(today.AddHours(10), today);
        check(active.Background != yesterday.Background && active.Border != yesterday.Border &&
              active.BadgeBackground != yesterday.BadgeBackground,
            "V438-P34 Teste 6 ativo e expirado usam cores diferentes");
        check(IsGreenish(active.Background) && IsGreenish(active.Border) && IsGreenish(active.BadgeBackground),
            "V438-P34 Teste 6 cartão ativo é esverdeado");
        check(IsReddish(yesterday.Background) && IsReddish(yesterday.Border) && IsReddish(yesterday.BadgeBackground),
            "V438-P34 Teste 6 cartão expirado é avermelhado");
        check(IsDark(active.Background) && IsDark(yesterday.Background) && IsLight(active.BadgeForeground) && IsLight(yesterday.BadgeForeground),
            "V438-P34 Teste 6 fundos escuros e texto do selo claro (legível)");

        // 7. Código da janela Pedidos e Ajuda.
        var root = FindRoot();
        check(root != null, "V438-P34 Teste 7 localiza a cópia de trabalho");
        if (root == null) return;
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var requests = File.ReadAllText(Path.Combine(desktop, "MainWindow.Requests.cs"));
        var help = File.ReadAllText(Path.Combine(desktop, "MainWindow.Help.cs"));
        check(requests.Contains("RequestCardFreshness.Classify(request.ReceivedAt, DateTime.Today)"),
            "V438-P34 Teste 7 cartão usa a classificação de validade");
        check(requests.Contains("FreshnessDay = DateTime.Today"),
            "V438-P34 Teste 7 virada do dia atualiza a cor dos cartões");
        check(requests.Contains("freshnessHeader.Badge") && requests.Contains("Tag = \"ArrivalNumber\""),
            "V438-P34 Teste 7 selo ATIVO/EXPIRADO fica na linha do número do pedido");
        check(requests.Contains("RequestButton(\"▶ Preparar próxima\"") &&
              requests.Contains("RequestButton(\"⬇ Baixar offline\", () => ImportOfflineForRequest(item))") &&
              requests.Contains("RequestButton(\"Abrir link\"") &&
              requests.Contains("RequestButton(\"Descartar\", () => RemoveRequest(item))") &&
              requests.Contains("Header = \"🔎 Buscar ou preparar letra\""),
            "V438-P34 Teste 7 todos os botões do cartão continuam presentes");
        check(requests.Contains("discardButton.ToolTip = \"Descartar pedido\";"),
            "V438-P34 Teste 7 Descartar mantém a explicação Descartar pedido na dica");
        check(help.Contains("EXPIRADO") && help.Contains("ATIVO · HOJE") && help.Contains("avermelhad") && help.Contains("esverdeado"),
            "V438-P34 Teste 7 Ajuda explica os cartões verdes (ativos) e vermelhos (expirados)");
    }

    private static (int R, int G, int B) Rgb(string hex) =>
        (Convert.ToInt32(hex.Substring(1, 2), 16), Convert.ToInt32(hex.Substring(3, 2), 16), Convert.ToInt32(hex.Substring(5, 2), 16));

    private static bool IsGreenish(string hex) { var c = Rgb(hex); return c.G > c.R + 20 && c.G > c.B; }
    private static bool IsReddish(string hex) { var c = Rgb(hex); return c.R > c.G + 20 && c.R > c.B; }
    private static bool IsDark(string hex) { var c = Rgb(hex); return (c.R + c.G + c.B) / 3 < 90; }
    private static bool IsLight(string hex) { var c = Rgb(hex); return (c.R + c.G + c.B) / 3 > 190; }

    private static string? FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Lyravoxen.Desktop", "MainWindow.Requests.cs"))) return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
