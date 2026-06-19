using System;
using System.Reactive.Disposables.Fluent;
using Avalonia;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class StatusBarViewModel : ViewModelBase
{
    [Reactive] private string? _appTips;

    [Reactive] private string _cursor = string.Empty;
    [Reactive] private string _zoom = "100%";

    public StatusBarViewModel()
    {
        var cursorPipeline = SharedInfoService.Current
            .WhenAnyValue(x => x.CanvasPointerPosition)
            .Subscribe(value =>
            {
                if (value is Point position)
                {
                    var x = Math.Round(position.X);
                    var y = Math.Round(position.Y);
                    Cursor = $"({x},{y})".ToString();
                }
                else
                {
                    Cursor = string.Empty;
                }
            });
        var tipsPipeline = SharedInfoService.Current
            .WhenAnyValue(x => x.AppTips)
            .Subscribe(value => AppTips = value);
        var zoomPipeline = SharedInfoService.Current
            .WhenAnyValue(x => x.CanvasScale)
            .Subscribe(value => Zoom = $"{value * 100:0}%".ToString());
        this.WhenActivated(d =>
       {
           cursorPipeline.DisposeWith(d);
           tipsPipeline.DisposeWith(d);
           zoomPipeline.DisposeWith(d);
       });
    }
}
