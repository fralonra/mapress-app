using System;
using System.Reactive.Disposables.Fluent;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LayersPanel : ReactiveUserControl<LayersViewModel>
{
    public LayersPanel()
    {
        InitializeComponent();

        if (DataNotifierService.Current.CurrentDocumentId is Guid id)
        {
            ViewModel = new LayersViewModel(id);
        }

        this.WhenActivated(d =>
        {
            DataNotifierService.Current
                .WhenAnyValue(x => x.CurrentDocumentId)
                .Subscribe(value =>
                {
                    if (value is Guid id)
                    {
                        ViewModel = new LayersViewModel(id);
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