using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.ToolConfigs;

public partial class BrushConfigViewModel : ToolConfigViewModelBase<BrushTool>
{
    [Reactive] private double _size;
    [Reactive] private double _sizeMax = 100;
    [Reactive] private double _sizeMin = 1;
    [Reactive] private double _value;

    public BrushConfigViewModel() : base(BrushTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.Size)
            .Skip(1)
            .Subscribe(value => _tool.Size = value);
        this.WhenAnyValue(x => x.Value)
            .Skip(1)
            .Subscribe(value => _tool.Value = value);

        var sizePipeline = _tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => Size = value);
        var valuePipeline = _tool.WhenAnyValue(x => x.Value)
            .Subscribe(value => Value = value);
        this.WhenActivated(d =>
        {
            sizePipeline.DisposeWith(d);
            valuePipeline.DisposeWith(d);
        });
    }
}