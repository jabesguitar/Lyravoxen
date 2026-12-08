using System.Runtime.InteropServices;
using System.Text;

namespace Lyravoxen.Services;

/// <summary>Controle nativo das janelas auxiliares do Holyrics sem tocar na janela principal.</summary>
internal static class NativeWindows
{
    private delegate bool EnumProc(IntPtr handle, IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumProc callback, IntPtr parameter);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr handle, StringBuilder text, int maxCount);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr handle);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr handle, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr handle, uint message, IntPtr wParam, IntPtr lParam);

    private static readonly IntPtr HwndBottom = new(1);
    private const uint NoSize = 0x0001, NoMove = 0x0002, NoActivate = 0x0010, WmClose = 0x0010;
    private static bool IsQuickPresentationTitle(string title) =>
        title.Contains("Apresentação Rápida", StringComparison.OrdinalIgnoreCase) ||
        title.Contains("Quick Presentation", StringComparison.OrdinalIgnoreCase);

    /// <summary>Envia WM_CLOSE a todas as janelas rápidas visíveis, sem fechar a janela principal.</summary>
    public static int CloseQuickPresentationWindows()
    {
        var requested = 0;
        EnumWindows((handle, _) =>
        {
            if (!IsWindowVisible(handle)) return true;
            var title = new StringBuilder(512);
            GetWindowText(handle, title, title.Capacity);
            if (IsQuickPresentationTitle(title.ToString()) && PostMessage(handle, WmClose, IntPtr.Zero, IntPtr.Zero)) requested++;
            return true;
        }, IntPtr.Zero);
        return requested;
    }

    public static int CountQuickPresentationWindows()
    {
        var count = 0;
        EnumWindows((handle, _) =>
        {
            if (!IsWindowVisible(handle)) return true;
            var title = new StringBuilder(512);
            GetWindowText(handle, title, title.Capacity);
            if (IsQuickPresentationTitle(title.ToString())) count++;
            return true;
        }, IntPtr.Zero);
        return count;
    }

    /// <summary>Manda para o fundo as janelas visíveis cujo título contém o texto.</summary>
    public static int SendToBack(string titlePart)
    {
        var found = 0;
        EnumWindows((handle, _) =>
        {
            if (!IsWindowVisible(handle)) return true;
            var text = new StringBuilder(256);
            GetWindowText(handle, text, text.Capacity);
            if (text.ToString().Contains(titlePart, StringComparison.OrdinalIgnoreCase))
            {
                SetWindowPos(handle, HwndBottom, 0, 0, 0, 0, NoSize | NoMove | NoActivate);
                found++;
            }
            return true;
        }, IntPtr.Zero);
        return found;
    }
}
