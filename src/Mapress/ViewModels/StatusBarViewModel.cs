using System;
using System.ComponentModel;
using Avalonia;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class StatusBarViewModel : ViewModelBase
{
    [Reactive] private string? _appTips;

    [Reactive] private string _cursor = string.Empty;
    [Reactive] private string _zoom = "100%";

    public StatusBarViewModel()
    {
        SharedInfoService.Current.PropertyChanged += SharedInfoPropChanged;
    }

    private void SharedInfoPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        var sharedInfo = SharedInfoService.Current;
        switch (e.PropertyName)
        {
            case nameof(SharedInfoService.AppTips):
                AppTips = sharedInfo.AppTips;
                break;
            case nameof(SharedInfoService.CanvasPointerPosition):
                if (sharedInfo.CanvasPointerPosition is Point position)
                {
                    var x = Math.Round(position.X);
                    var y = Math.Round(position.Y);
                    Cursor = $"({x},{y})".ToString();
                }
                else
                {
                    Cursor = string.Empty;
                }
                break;
            case nameof(SharedInfoService.CanvasScale):
                Zoom = $"{sharedInfo.CanvasScale * 100:0}%".ToString();
                break;
        }
    }
}
