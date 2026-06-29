using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class PaletteManagerWindow : ReactiveWindow<PaletteManagerWindowViewModel>
{
    public PaletteManagerWindow()
    {
        InitializeComponent();

        ViewModel = new PaletteManagerWindowViewModel();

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