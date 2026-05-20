using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels.Dialogs;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views.Dialogs;

public partial class NewLayerDialog : ReactiveWindow<NewLayerDialogViewModel>
{
    public NewLayerDialog()
    {
        InitializeComponent();

        ViewModel = new NewLayerDialogViewModel();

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