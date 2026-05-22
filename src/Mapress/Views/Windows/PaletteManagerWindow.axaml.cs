using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels.Windows;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views.Windows;

public partial class PaletteManagerWindow : ReactiveWindow<PaletteManagerWindowViewModel>
{
    public PaletteManagerWindow()
    {
        InitializeComponent();

        ViewModel = new PaletteManagerWindowViewModel();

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