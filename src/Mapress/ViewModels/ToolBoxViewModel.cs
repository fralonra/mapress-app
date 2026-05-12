using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ToolBoxViewModel : ViewModelBase
{
    private readonly ToolService _data = ToolService.Current;

    private readonly ReadOnlyObservableCollection<ToolBase> _tools;
    public ReadOnlyObservableCollection<ToolBase> Tools => _tools;

    public ToolBoxViewModel()
    {
        _data.AddTools(
        [
            new SelectTool(),
            new ZoomTool(),
        ]);

        _data.Tools
            .ToObservableChangeSet()
            .Filter(tool => tool is ToolBase)
            .Transform(tool => (ToolBase)tool)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _tools)
            .Subscribe();
    }

    private void PropChanged(object? sender, PropertyChangedEventArgs e)
    {
    }

    [ReactiveCommand]
    private void ActivateTool(ToolBase tool)
    {
        if (tool.IsActivated)
        {
            return;
        }

        if (_data.Tool is ToolBase prevTool)
        {
            prevTool.IsActivated = false;
        }

        tool.IsActivated = true;
        _data.Tool = tool;
    }
}