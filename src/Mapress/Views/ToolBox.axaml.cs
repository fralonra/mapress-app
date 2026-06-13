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

        if (DataNotifierService.Current.CurrentDocumentId is Guid id)
        {
            ViewModel = new ToolBoxViewModel(id);
        }

        this.WhenActivated(d =>
        {
            DataNotifierService.Current
                .WhenAnyValue(x => x.CurrentDocumentId)
                .Subscribe(value =>
                {
                    Serilog.Log.Debug($"id {value}");
                    if (value is Guid id)
                    {
                        ViewModel = new ToolBoxViewModel(id);
                    }
                    else
                    {
                        ViewModel = null;
                    }
                })
                .DisposeWith(d);
        });
    }
}