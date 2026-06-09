using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.ToolConfigs;

public partial class BucketFillConfigViewModel : ToolConfigViewModelBase<BucketFillTool>
{
    [Reactive] private double _threshold;
    [Reactive] private double _thresholdMax = 1000;
    [Reactive] private double _thresholdMin = 0;
    [Reactive] private double _value;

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

        var thresholdPipeline = _tool.WhenAnyValue(x => x.Threshole)
            .Subscribe(value => Threshold = value);
        var valuePipeline = _tool.WhenAnyValue(x => x.Value)
            .Subscribe(value => Value = value);
        this.WhenActivated(d =>
        {
            thresholdPipeline.DisposeWith(d);
            valuePipeline.DisposeWith(d);
        });
    }
}