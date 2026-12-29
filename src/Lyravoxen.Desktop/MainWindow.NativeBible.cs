using System.IO;
using System.Windows;
using Lyravoxen.Integration;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private IReadOnlyList<HolyricsClient.BibleVersionInfo>? _lastBibleHolyricsVersions;
    private IReadOnlyList<NativeBibleInstalledEdition> _nativeBibleEditions = Array.Empty<NativeBibleInstalledEdition>();
    private NativeBibleEditionStore? _nativeBibleStore;
    private NativeBibleInstalledEdition? _nativeBibleActiveEdition;
    private NativeBibleEditionPackage? _nativeBiblePackage;
    private int _nativeBibleRefreshRevision;

    private static NativeBibleEditionStore? OpenNativeBibleHostStore() =>
        NativeBibleEditionStore.OpenHostProvisioned(
            Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData, "Lyravoxen", "BibleEditions"),
            Path.Combine(AppContext.BaseDirectory, "BibleTrust", "approved-publishers.json"));

    private static string NativeBibleEditionTitle(NativeBibleInstalledEdition edition)
    {
        var name = edition.EditionId switch
        {
            "arc-2009" => "Almeida Revista e Corrigida (ARC)",
            "acf-2011" => "Almeida Corrigida Fiel (ACF)",
            "ara-1993" => "Almeida Revista e Atualizada (ARA)",
            "ara-strong" => "Almeida Revista e Atualizada com Strong",
            "nvi" => "Nova Versão Internacional (NVI)",
            "nvt" => "Nova Versão Transformadora (NVT)",
            "kja" => "King James Atualizada (KJA)",
            "bkj-1611" => "King James Fiel (1611)",
            "naa-2017" => "Nova Almeida Atualizada (NAA)",
            _ => edition.EditionId
        };
        return name + " · " + edition.Revision + " — nativa";
    }

    private async Task RefreshNativeBibleCatalogAsync(bool showStatus)
    {
        var revision = Interlocked.Increment(ref _nativeBibleRefreshRevision);
        try
        {
            var result = await Task.Run(() =>
            {
                var store = OpenNativeBibleHostStore();
                return (Store: store, Catalog: store?.ListInstalled(DateTimeOffset.UtcNow));
            });
            if (revision != _nativeBibleRefreshRevision) return;
            var previousId = (BibleSourceBox.SelectedItem as BibleSourceOption)?.Id;
            var selection = SelectedBibleVerses();
            _nativeBibleStore = result.Store;
            _nativeBibleEditions = result.Catalog?.Editions ?? Array.Empty<NativeBibleInstalledEdition>();
            // Explicit refresh rechecks trust/expiry before another projection.
            _nativeBibleActiveEdition = null;
            _nativeBiblePackage = null;
            RebuildBibleSources(null);
            if (BibleSourceBox.SelectedItem is BibleSourceOption { NativeInstallationId: not null } selected &&
                selected.Id == previousId)
                await ReloadBibleChapterTextAsync(selection.FirstOrDefault()?.Number,
                    selection.Count > 1 ? (int?)selection[^1].Number : null);
            if (showStatus)
                SetBibleStatus(result.Store is null
                    ? "Nenhuma autorização editorial confiável configurada. Nenhuma edição nativa foi habilitada."
                    : _nativeBibleEditions.Count + " edições nativas verificadas; " + (result.Catalog?.RejectedCount ?? 0) + " rejeitadas.");
        }
        catch (Exception ex)
        {
            if (revision != _nativeBibleRefreshRevision) return;
            _nativeBibleStore = null;
            _nativeBibleEditions = Array.Empty<NativeBibleInstalledEdition>();
            _nativeBiblePackage = null;
            _nativeBibleActiveEdition = null;
            RebuildBibleSources(null);
            if (showStatus) SetBibleStatus("Catálogo nativo indisponível: " + ex.Message, true);
            else AppLog.Error("Falha ao abrir catálogo bíblico autorizado.", ex);
        }
    }

    private async void ImportNativeBible_Click(object sender, RoutedEventArgs e)
    {
        ImportNativeBibleButton.IsEnabled = false;
        try
        {
            var store = await Task.Run(OpenNativeBibleHostStore);
            if (store is null)
            {
                SetBibleStatus("Nenhuma autorização editorial confiável configurada. Não é possível importar uma tradução protegida.", true);
                return;
            }
            var package = new Microsoft.Win32.OpenFileDialog { Title = "Pacote bíblico autorizado", Filter = "Pacote JSON (*.json)|*.json" };
            if (package.ShowDialog(this) != true) return;
            var approval = new Microsoft.Win32.OpenFileDialog { Title = "Autorização editorial assinada", Filter = "Autorização JSON (*.json)|*.json" };
            if (approval.ShowDialog(this) != true) return;
            var installed = await Task.Run(() => store.InstallFromFiles(package.FileName, approval.FileName, DateTimeOffset.UtcNow));
            await RefreshNativeBibleCatalogAsync(showStatus: true);
            SetBibleStatus("Edição verificada e instalada: " + installed.EditionId + " · " + installed.Revision + ". Selecione-a na lista.", true);
        }
        catch (Exception ex) { SetBibleStatus("Importação recusada; edições anteriores preservadas: " + ex.Message, true); }
        finally { ImportNativeBibleButton.IsEnabled = true; }
    }

    private async Task LoadNativeBibleChapterAsync(BibleSourceOption source, BibleBookInfo book, int chapter,
        int requestId, int? selectVerseStart, int? selectVerseEnd)
    {
        try
        {
            var installationId = source.NativeInstallationId!;
            var store = _nativeBibleStore ?? throw new InvalidDataException("Catálogo nativo indisponível.");
            if (_nativeBibleActiveEdition?.InstallationId != installationId || _nativeBiblePackage is null ||
                _nativeBibleActiveEdition.AuthorizationExpiresAtUtc <= DateTimeOffset.UtcNow)
            {
                var result = await Task.Run(() => store.Open(installationId, DateTimeOffset.UtcNow));
                if (requestId != _bibleLoadVersion || !ReferenceEquals(store, _nativeBibleStore)) return;
                _nativeBibleActiveEdition = result.Edition;
                _nativeBiblePackage = result.Package;
            }
            if (requestId != _bibleLoadVersion) return;
            var verses = _nativeBiblePackage.GetChapter(book.Number, chapter)
                .Select(verse => new BibleVerseItem(chapter, verse.Number, verse.Text)).ToList();
            if (verses.Count == 0) throw new InvalidDataException("Capítulo indisponível nesta edição.");
            _bibleUiUpdating = true;
            try
            {
                _bibleVerses = verses;
                BibleVersesList.ItemsSource = verses;
                BibleReadingList.ItemsSource = verses;
            }
            finally { _bibleUiUpdating = false; }
            BibleCopyrightText.Text = _nativeBiblePackage.Copyright;
            if (selectVerseStart.HasValue) SelectBibleVerses(selectVerseStart.Value, selectVerseEnd);
            else UpdateBiblePreview();
            if (!selectVerseStart.HasValue || SelectedBibleVerses().Count > 0)
                SetBibleStatus(book.Name + " " + chapter + " · " + verses.Count + " versículos · edição nativa " + _nativeBibleActiveEdition!.Revision);
        }
        catch (Exception ex)
        {
            if (requestId != _bibleLoadVersion) return;
            _nativeBiblePackage = null;
            _nativeBibleActiveEdition = null;
            SetBibleStatus("Edição nativa indisponível; nenhuma outra tradução foi utilizada: " + ex.Message, true);
        }
    }

    private bool TryGetNativeBibleProjection(BibleSourceOption source, BibleReference reference,
        IReadOnlyList<BibleVerseItem> selected, out string text, out string credit)
    {
        text = credit = "";
        if (_nativeBibleActiveEdition is null || _nativeBiblePackage is null ||
            _nativeBibleActiveEdition.InstallationId != source.NativeInstallationId ||
            _nativeBibleActiveEdition.AuthorizationExpiresAtUtc <= DateTimeOffset.UtcNow ||
            !reference.VerseStart.HasValue ||
            !_nativeBiblePackage.TryGetRange(reference.Book.Number, reference.Chapter, reference.VerseStart.Value,
                reference.VerseEnd ?? reference.VerseStart.Value, out var exact) ||
            exact.Count != selected.Count ||
            !exact.Select(verse => (verse.Number, verse.Text)).SequenceEqual(selected.Select(verse => (verse.Number, verse.Text))))
            return false;
        text = string.Join(" ", exact.Select(verse => exact.Count > 1 ? verse.Number + " " + verse.Text : verse.Text));
        credit = _nativeBiblePackage.Copyright;
        return true;
    }
}
