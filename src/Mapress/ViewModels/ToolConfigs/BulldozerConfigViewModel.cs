using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BulldozerConfigViewModel : ToolConfigViewModelBase<BulldozerTool>
{
    [Reactive] private BrushViewModel _brush;

    [Reactive] private double _size;
    [Reactive] private double _sizeMax = 100;
    [Reactive] private double _sizeMin = 1;

    public BulldozerConfigViewModel() : base(BulldozerTool.ToolKey)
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

        var sizePipeline = _tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => Size = value);

        Disposables.Add(sizePipeline);
    }
}