using System.ComponentModel;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class StatusBarViewModel : ViewModelBase
{
    [Reactive] private string? _appTips = string.Empty;
    [Reactive] private string _zoom = "100%";
    [Reactive] private string _cursor = "(0, 0)";

    public StatusBarViewModel()
    {
        SharedInfoService.Current.PropChanged += SharedInfoPropChanged;
    }

    private void SharedInfoPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        var sharedInfo = SharedInfoService.Current;
        switch (e.PropertyName)
        {
            case nameof(SharedInfoService.AppTips):
                AppTips = sharedInfo.AppTips;
                break;
            case nameof(SharedInfoService.CanvasScale):
                Zoom = $"{sharedInfo.CanvasScale * 100:0}%".ToString();
                break;
        }
    }
}
