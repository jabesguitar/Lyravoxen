using System.Windows;

namespace Lyravoxen;

public partial class MainWindow
{
    private void OpenMusicalAiMenu_Click(object sender, RoutedEventArgs e)
    {
        if (GeminiLiveSyncButton.ContextMenu is not { } menu) return;
        menu.PlacementTarget = GeminiLiveSyncButton;
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    private void OpenAiQuickPanel_Click(object sender, RoutedEventArgs e) => OpenAiStudioWorkspace();

    private void OpenEngineUpdates_Click(object sender, RoutedEventArgs e) => OpenAiStudioWorkspace("updates");
}
