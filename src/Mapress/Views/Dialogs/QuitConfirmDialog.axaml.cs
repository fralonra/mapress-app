using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class QuitConfirmDialog : ReactiveWindow<QuitConfirmDialogViewModel>
{
    public QuitConfirmDialog()
    {
        InitializeComponent();

        ViewModel = new QuitConfirmDialogViewModel();

        this.WhenActivated(d =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(d);
        });
    }
}