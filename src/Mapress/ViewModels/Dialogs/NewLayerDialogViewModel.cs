using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Dialogs;

public partial class NewLayerDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "New Layer";

    private readonly ObservableCollection<PaletteModel> _palettes;
    public ReadOnlyObservableCollection<PaletteModel> Palettes { get; }

    [Reactive] private PaletteModel _selectedPalette;

    public NewLayerDialogViewModel()
    {
        _palettes = new ObservableCollection<PaletteModel>(
            PaletteService.Current.List().Select(x => x.Value)
        );
        Palettes = new(_palettes);

        Trace.Assert(Palettes.Count > 0, "No usable palettes found");

        SelectedPalette = Palettes.First();
    }
}