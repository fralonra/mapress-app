using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.ToolConfigs;

public partial class BulldozerConfigViewModel : ToolConfigViewModelBase<BulldozerTool>
{
    [Reactive] private double _size;
    [Reactive] private double _sizeMax = 100;
    [Reactive] private double _sizeMin = 1;

    public BulldozerConfigViewModel() : base(BulldozerTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.Size)
            .Skip(1)
            .Subscribe(value => _tool.Size = value);

        var sizePipeline = _tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => Size = value);
        this.WhenActivated(d => sizePipeline.DisposeWith(d));
    }
}