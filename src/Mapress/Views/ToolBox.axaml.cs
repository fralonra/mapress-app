using System;
using System.Reactive.Disposables.Fluent;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ToolBox : ReactiveUserControl<ToolBoxViewModel>
{
    public ToolBox()
    {
        InitializeComponent();

        var pipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                if (value is Guid id)
                {
                    ViewModel = new ToolBoxViewModel(id);
                }
                else
                {
                    ViewModel = null;
                }
            });
        this.WhenActivated(d => pipeline.DisposeWith(d));
    }
}