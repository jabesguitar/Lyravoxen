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

    [StructLayout(LayoutKind.Sequential)]
    private struct FlashWindowInfo
    {
        public uint cbSize;
        public IntPtr hwnd;
        public uint dwFlags;
        public uint uCount;
        public uint dwTimeout;
    }

    [DllImport("user32.dll")]
    private static extern bool FlashWindowEx(ref FlashWindowInfo pwfi);
    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);
    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

    private const uint FlashStop = 0;
    private const uint GwOwner = 4;
    private const uint GaRootOwner = 3;

    private static void ClearFlashOnHandle(IntPtr handle, HashSet<IntPtr> visited, ref int cleared)
    {
        if (handle == IntPtr.Zero || !visited.Add(handle)) return;
        var info = new FlashWindowInfo
        {
            cbSize = (uint)Marshal.SizeOf<FlashWindowInfo>(),
            hwnd = handle,
            dwFlags = FlashStop,
            uCount = 0,
            dwTimeout = 0
        };
        FlashWindowEx(ref info);
        cleared++;
    }

    /// <summary>
    /// Interrompe o alerta laranja piscante do Holyrics (incluindo o processo javaw.exe dono das
    /// janelas SunAwtFrame/SunAwtDialog e seus root owners) na barra de tarefas sem roubar foco
    /// nem alterar a ordem Z ou a janela de projeção.
    /// </summary>
    public static int StopFlashingHolyricsWindows()
    {
        var cleared = 0;
        try
        {
            var holyricsPids = new HashSet<uint>();
            var allWindows = new List<(IntPtr Handle, uint Pid, string Title)>();

            EnumWindows((handle, _) =>
            {
                GetWindowThreadProcessId(handle, out var pid);
                var title = new StringBuilder(256);
                GetWindowText(handle, title, title.Capacity);
                var text = title.ToString();
                allWindows.Add((handle, pid, text));
                if (pid != 0 && (text.Contains("Holyrics", StringComparison.OrdinalIgnoreCase) || IsQuickPresentationTitle(text)))
                    holyricsPids.Add(pid);
                return true;
            }, IntPtr.Zero);

            try
            {
                foreach (var p in System.Diagnostics.Process.GetProcessesByName("Holyrics"))
                {
                    try { holyricsPids.Add((uint)p.Id); }
                    finally { p.Dispose(); }
                }
            }
            catch { }

            var visited = new HashSet<IntPtr>();
            foreach (var (handle, pid, text) in allWindows)
            {
                if (!holyricsPids.Contains(pid) &&
                    !text.Contains("Holyrics", StringComparison.OrdinalIgnoreCase) &&
                    !IsQuickPresentationTitle(text))
                    continue;

                ClearFlashOnHandle(handle, visited, ref cleared);
                var owner = GetWindow(handle, GwOwner);
                if (owner != IntPtr.Zero) ClearFlashOnHandle(owner, visited, ref cleared);
                var rootOwner = GetAncestor(handle, GaRootOwner);
                if (rootOwner != IntPtr.Zero) ClearFlashOnHandle(rootOwner, visited, ref cleared);
            }
        }
        catch { }
        return cleared;
    }
}
