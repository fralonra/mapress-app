using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum MainWindowTabId
{
    Project,
    Canvas,
    Settings,
}

public sealed class MainWindowTabViewModel(MainWindowTabId id, string header, ViewModelBase vm) : TabViewModel<MainWindowTabId>(id, header, vm)
{
}

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly NavigationContext<ViewModelBase, MainWindowTabId> _navigation;

    [Reactive] private int _activedTabIndex;

    public ObservableCollection<MainWindowTabViewModel> Tabs { get; } =
    [
        new MainWindowTabViewModel(MainWindowTabId.Project, "Project", new ProjectViewModel(new ProjectModel(new Project()))),
        new MainWindowTabViewModel(MainWindowTabId.Canvas, "Canvas", new CanvasViewModel()),
    ];

    public MainWindowViewModel()
    {
        var tabs = Tabs.Select(tab => new NavigationTab<ViewModelBase, MainWindowTabId>(tab.Id, tab.Header, tab.ViewModel));

        _navigation = new NavigationContext<ViewModelBase, MainWindowTabId>(tabs);
        _navigation.PropChanged += TabChanged;

        NavigationService<ViewModelBase>.Current.RegisterContext(_navigation);

        ActivedTabIndex = _navigation.CurrentIndex;

        this.WhenAnyValue(x => x.ActivedTabIndex)
            .Subscribe(value => _navigation.CurrentIndex = value);
    }

    private void TabChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(NavigationContext<ViewModelBase, MainWindowTabId>.CurrentIndex):
                ActivedTabIndex = _navigation.CurrentIndex;
                break;
        }
    }
}

