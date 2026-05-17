using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using DynamicData;
using DynamicData.Binding;
using Mapress.Services;
using Mapress.Tools;
using Mapress.ViewModels.ToolConfigs;
using Mapress.Views.ToolConfigs;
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

        var tools = new List<(string, UserControl)>
        {
            (ZoomTool.ToolKey, new ZoomConfig())
        };

        foreach (var (key, view) in tools)
        {
            _data.RegisterConfig(key, view);
        }

        _data.Tools
            .ToObservableChangeSet()
            .Filter(tool => tool is ToolBase)
            .Transform(tool => (ToolBase)tool)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _tools)
            .Subscribe();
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
        tool.OnActivated();
        _data.Tool = tool;
    }
}