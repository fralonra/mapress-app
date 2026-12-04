using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public record RationalizeParameter(
    double? Max,
    double? Min,
    double Value
);

public partial class RationalizeItemViewModel : ViewModelBase
{
    public double? Max { get; }
    public double? Min { get; }
    public SolidColorBrush Color { get; }

    [Reactive] private double _value;

    public RationalizeItemViewModel(double? max, double? min, double value, Avalonia.Media.Color color)
    {
        Max = max;
        Min = min;
        Value = value;
        Color = new SolidColorBrush(color);
    }

    public static List<RationalizeItemViewModel> BuildListFromPalette(PaletteModel palette)
    {
        List<RationalizeItemViewModel> list = [];

        var bands = palette.Bands();
        var isos = palette.IsoLines();
        for (var i = 0; i < bands.Length; i++)
        {
            var band = bands[i];
            if (band is not Band.Color color)
            {
                throw new ApplicationException("Only color bands are supoorted");
            }

            double? max = i == bands.Length - 1 ? null : isos[i].Value;
            double? min = i == 0 ? null : isos[i - 1].Value;
            double value = (min, max) switch
            {
                (null, null) => 0,
                (null, double n) => n - 1,
                (double m, null) => m,
                (double m, double n) => (m + n) * 0.5
            };

            var item = new RationalizeItemViewModel(max, min, value, Utils.ToColor(color.V1));
            list.Add(item);
        }

        return list;
    }
}

public partial class RationalizeDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Rationalize Raster Layer";

    private readonly LayerModel _data;

    public List<RationalizeItemViewModel> Items { get; private set; }

    [Reactive] private PaletteModel _selectedPalette;

    public RationalizeDialogViewModel(Guid documentId, ulong layerId)
    {
        _data = LayerService.Current.Get(documentId, layerId)!;

        if (_data is not RasterLayerModel model)
        {
            throw new ApplicationException($"Only raster layer can be rationalized. Document id: {documentId}. Layer id: {layerId}");
        }

        var palette = PaletteService.Current.Get(model.PaletteId)!;
        Items = RationalizeItemViewModel.BuildListFromPalette(palette);
    }

    public RationalizeParameter[] GetParameters()
    {
        return [.. Items.Select(x => new RationalizeParameter(x.Max, x.Min, x.Value))];
    }

    [ReactiveCommand]
    protected override async Task ConfirmAsync()
    {
        HashSet<double> valueMap = [];
        foreach (var item in Items)
        {
            if (!valueMap.Add(item.Value))
            {
                var window = LifetimeService.Current.MainWindow!;
                var dialog = new ConfirmDialog($"Duplicated values found: {item.Value}");

                await dialog.ShowDialog<bool?>(window);
                return;
            }
        }

        await base.ConfirmAsync();
    }
}