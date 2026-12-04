using System;
using System.Reactive.Linq;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BucketFillConfigViewModel : ToolConfigViewModelBase<BucketFillTool>
{
    private IDisposable? _palettePipeline;

    [Reactive] private double _threshold;
    [Reactive] private double _thresholdMax = 1000;
    [Reactive] private double _thresholdMin = 0;
    [Reactive] private double _value;

    [Reactive] private PaletteViewModel _palette;

    public BucketFillConfigViewModel() : base(BucketFillTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.Threshold)
            .Skip(1)
            .Subscribe(value => _tool.Threshole = value);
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
        var thresholdPipeline = _tool.WhenAnyValue(x => x.Threshole)
            .Subscribe(value => Threshold = value);
        var valuePipeline = _tool.WhenAnyValue(x => x.Value)
            .Subscribe(value => Value = value);

        Disposables.Add(layerPipeline);
        Disposables.Add(thresholdPipeline);
        Disposables.Add(valuePipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _palettePipeline?.Dispose();
    }
}