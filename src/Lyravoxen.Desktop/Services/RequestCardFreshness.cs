namespace Lyravoxen.Services;

internal enum RequestCardFreshnessKind
{
    Active,
    Expired
}

/// <summary>Cores (hex) do cartão de Pedidos conforme a validade do pedido.</summary>
internal sealed record RequestCardFreshnessStyle(
    RequestCardFreshnessKind Kind,
    string Badge,
    string Background,
    string Border,
    string HoverBackground,
    string HoverBorder,
    string BadgeBackground,
    string BadgeForeground)
{
    public bool IsExpired => Kind == RequestCardFreshnessKind.Expired;
}

/// <summary>
/// V438-P34: classifica um pedido como ATIVO (recebido hoje / dentro da validade) ou EXPIRADO
/// (recebido em um dia local anterior). O aplicativo não tem uma validade própria para o pedido
/// em si (OfflineExpiresAt vale só para a cópia offline baixada), então a regra é o dia local:
/// ativo quando a data local de recebimento é hoje ou posterior; expirado quando é anterior a hoje.
/// Classe pura, sem WPF, para poder ser testada.
/// </summary>
internal static class RequestCardFreshness
{
    // Verde discreto sobre o azul-marinho, com texto claro legível.
    public const string ActiveBackground = "#0E3A2E";
    public const string ActiveBorder = "#3FBF8A";
    public const string ActiveHoverBackground = "#155240";
    public const string ActiveHoverBorder = "#7BE3B4";
    public const string ActiveBadgeBackground = "#176B4D";
    public const string ActiveBadgeForeground = "#D9FFEE";

    // Vermelho discreto sobre o azul-marinho, com texto claro legível.
    public const string ExpiredBackground = "#3B1F2A";
    public const string ExpiredBorder = "#D06A78";
    public const string ExpiredHoverBackground = "#522A38";
    public const string ExpiredHoverBorder = "#F09AA6";
    public const string ExpiredBadgeBackground = "#7A2E3C";
    public const string ExpiredBadgeForeground = "#FFE3E7";

    public const string ActiveTodayBadge = "ATIVO · HOJE";
    public const string ActiveBadge = "ATIVO";
    public const string ExpiredBadge = "EXPIRADO";

    /// <summary>
    /// Converte o horário de recebimento para a data do calendário local.
    /// UTC é convertido para o fuso local; Local e Unspecified já representam o horário local
    /// (ReceivedAt é gravado com DateTime.Now).
    /// </summary>
    public static DateTime LocalCalendarDate(DateTime receivedAt) =>
        receivedAt.Kind == DateTimeKind.Utc ? receivedAt.ToLocalTime().Date : receivedAt.Date;

    /// <summary>Sem data, data padrão (0001-01-01) ou anterior ao ano 2000: horário não confiável.</summary>
    public static bool IsMissingOrInvalid(DateTime? receivedAt) =>
        !receivedAt.HasValue || receivedAt.Value == default || receivedAt.Value.Year < 2000;

    public static RequestCardFreshnessStyle Classify(DateTime? receivedAt, DateTime today)
    {
        // Horário ausente ou inválido: não marcar como expirado por engano; fica ATIVO (sem "HOJE").
        if (IsMissingOrInvalid(receivedAt)) return Active(ActiveBadge);

        var receivedDay = LocalCalendarDate(receivedAt!.Value);
        var todayDay = today.Kind == DateTimeKind.Utc ? today.ToLocalTime().Date : today.Date;
        if (receivedDay < todayDay) return Expired();
        return Active(receivedDay == todayDay ? ActiveTodayBadge : ActiveBadge);
    }

    private static RequestCardFreshnessStyle Active(string badge) => new(
        RequestCardFreshnessKind.Active, badge,
        ActiveBackground, ActiveBorder, ActiveHoverBackground, ActiveHoverBorder,
        ActiveBadgeBackground, ActiveBadgeForeground);

    private static RequestCardFreshnessStyle Expired() => new(
        RequestCardFreshnessKind.Expired, ExpiredBadge,
        ExpiredBackground, ExpiredBorder, ExpiredHoverBackground, ExpiredHoverBorder,
        ExpiredBadgeBackground, ExpiredBadgeForeground);
}
