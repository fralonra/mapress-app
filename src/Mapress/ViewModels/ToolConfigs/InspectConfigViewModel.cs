using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class InspectConfigViewModel : ToolConfigViewModelBase<InspectTool>
{
    [Reactive] private bool _inspected;

    [Reactive] private double _value;
    [Reactive] private Point _position;

    public InspectConfigViewModel() : base(InspectTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var inspector = RasterInspectorService.Current;

        var inspectedPipeline = inspector.WhenAnyValue(x => x.Inspected)
            .Subscribe(value => Inspected = value);
        var positionPipeline = inspector.WhenAnyValue(x => x.Position)
            .Subscribe(value => Position = value);
        var valuePipeline = inspector.WhenAnyValue(x => x.Value)
            .Subscribe(value => Value = value);
        this.WhenActivated(d =>
        {
            inspectedPipeline.DisposeWith(d);
            positionPipeline.DisposeWith(d);
            valuePipeline.DisposeWith(d);
        });
    }
}