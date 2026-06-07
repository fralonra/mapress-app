using System.ComponentModel;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ToolConfigViewModel : ViewModelBase
{
    [Reactive] private string _name = string.Empty;
    [Reactive] private Control? _content;

    public ToolConfigViewModel()
    {
        ToolService.Current.PropertyChanged += ToolPropChanged;
    }

    private void ToolPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        var service = ToolService.Current;
        switch (e.PropertyName)
        {
            case nameof(ToolService.Tool):
                if (service.Tool is ToolBase tool)
                {
                    Name = tool.Name;
                    Content = service.GetConfig(tool.Name);
                }
                else
                {
                    Name = string.Empty;
                    Content = null;
                }
                break;
        }
    }
}