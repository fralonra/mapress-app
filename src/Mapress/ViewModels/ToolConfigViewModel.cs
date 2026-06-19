using System;
using System.Reactive.Disposables.Fluent;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ToolConfigViewModel : ViewModelBase
{
    [Reactive] private string _name = string.Empty;
    [Reactive] private Control? _content;

    public ToolConfigViewModel()
    {
        var toolPipeline = ToolService.Current
            .WhenAnyValue(x => x.Tool)
            .Subscribe(value =>
            {
                if (value is ToolBase tool)
                {
                    Name = tool.Name;
                    Content = ToolService.Current.GetConfig(tool.Name);
                }
                else
                {
                    Name = string.Empty;
                    Content = null;
                }
            });
        this.WhenActivated(d => toolPipeline.DisposeWith(d));
    }
}