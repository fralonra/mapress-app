using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BrushConfigViewModel : ToolConfigViewModelBase<BrushTool>
{
    private IDisposable? _palettePipeline;

    [Reactive] private BrushViewModel _brush;

    [Reactive] private double _size;
    [Reactive] private double _sizeMax = 100;
    [Reactive] private double _sizeMin = 1;
    [Reactive] private double _value;

    [Reactive] private PaletteViewModel _palette;

    public BrushConfigViewModel() : base(BrushTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        Brush = BrushSelect.LastBrush ?? BrushService.Current.List.First();

        this.WhenAnyValue(x => x.Brush)
            .Subscribe(value =>
            {
                _tool.Brush = value.Data;
                BrushSelect.LastBrush = value;
            });
        this.WhenAnyValue(x => x.Size)
            .Skip(1)
            .Subscribe(value => _tool.Size = value);
        this.WhenAnyValue(x => x.Value)
            .Skip(1)
            .Subscribe(value => _tool.Value = value);

        var layerPipeline = WorkspaceService.Current
           .WhenAnyValue(x => x.CurrentLayer)
           .Subscribe(value =>
           {
               _palettePipeline?.Dispose();
               _palettePipeline = null;

               if (value is RasterLayerModel model)
               {
                   _palettePipeline = model.WhenAnyValue(x => x.PaletteId)
                       .Subscribe(value =>
                       {
                           Palette = new PaletteViewModel(value);
                       });
               }
           });
        var sizePipeline = _tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => Size = value);
        var valuePipeline = _tool.WhenAnyValue(x => x.Value)
            .Subscribe(value => Value = value);

        Disposables.Add(layerPipeline);
        Disposables.Add(sizePipeline);
        Disposables.Add(valuePipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _palettePipeline?.Dispose();
    }
}