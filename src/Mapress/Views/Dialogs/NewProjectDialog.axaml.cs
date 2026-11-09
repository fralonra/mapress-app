using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class NewProjectDialog : ReactiveWindow<NewProjectDialogViewModel>
{
    public NewProjectDialog()
    {
        InitializeComponent();

        ViewModel = new NewProjectDialogViewModel();

        this.WhenActivated(d =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input ? ViewModel.GetParameter() : null);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(d);
        });
    }
}