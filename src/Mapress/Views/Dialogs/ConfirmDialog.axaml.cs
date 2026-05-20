using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels.Dialogs;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views.Dialogs;

public partial class ConfirmDialog : ReactiveWindow<ConfirmDialogViewModel>
{
    public ConfirmDialog()
    {
        InitializeComponent();
    }

    public ConfirmDialog(string message) : this()
    {
        ViewModel = new ConfirmDialogViewModel
        {
            Message = message
        };

        this.WhenActivated(disposables =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(disposables);
        });
    }
}