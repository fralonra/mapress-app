using System;
using System.Reactive.Disposables;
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

        var vmPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                ViewModel?.Dispose();

                if (value is Guid id)
                {
                    ViewModel = new LayersViewModel(id);
                }
                else
                {
                    ViewModel = null;
                }
            });
        this.WhenActivated(d =>
        {
            Disposable
                .Create(() => ViewModel?.Dispose())
                .DisposeWith(d);

            vmPipeline.DisposeWith(d);
        });
    }
}