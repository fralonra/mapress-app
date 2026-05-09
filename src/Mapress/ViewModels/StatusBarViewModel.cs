using System.ComponentModel;
using Avalonia.Threading;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum StatusBarKind
{
    Idle,
    Canvas,
}

public partial class StatusBarViewModel : ViewModelBase
{
    [Reactive] private StatusBarKind _kind = StatusBarKind.Idle;

    [Reactive] private string _zoom = "100%";
    [Reactive] private string _cursor = "(0, 0)";

    public StatusBarViewModel()
    {
        SharedInfoService.Current.PropChanged += SharedInfoPropChanged;

        // TODO: it's ugly
        Dispatcher.UIThread.Post(() =>
        {
            NavigationService<ViewModelBase>.Current.GetContext<MainWindowTabId>()!.PropChanged += MainWindowTabPropChanged;
        }, DispatcherPriority.Background);
    }

    private void MainWindowTabPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        var navigation = NavigationService<ViewModelBase>.Current.GetContext<MainWindowTabId>();
        if (navigation is null)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(NavigationContext<ViewModelBase, MainWindowTabId>.CurrentIndex):
                var prevKind = _kind;

                var current_tab = navigation.CurrentTab;
                if (current_tab is null)
                {
                    _kind = StatusBarKind.Idle;
                }
                else if (current_tab.Id == MainWindowTabId.Canvas)
                {
                    _kind = StatusBarKind.Canvas;
                }
                else
                {
                    _kind = StatusBarKind.Idle;
                }

                if (prevKind != _kind)
                {
                    this.RaisePropertyChanged(nameof(Kind));
                }
                break;
        }
    }

    private void SharedInfoPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        var shared_info = SharedInfoService.Current;
        switch (e.PropertyName)
        {
            case nameof(SharedInfoService.CanvasScale):
                Zoom = $"{shared_info.CanvasScale * 100:0}%".ToString();
                break;
        }
    }
}
