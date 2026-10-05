using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class RationalizeDialog : ReactiveWindow<RationalizeDialogViewModel>
{
    public RationalizeDialog(Guid documentId, ulong layerId)
    {
        InitializeComponent();

        ViewModel = new RationalizeDialogViewModel(documentId, layerId);

        this.WhenActivated(d =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input ? ViewModel.GetParameters() : null);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(d);
        });
    }
}