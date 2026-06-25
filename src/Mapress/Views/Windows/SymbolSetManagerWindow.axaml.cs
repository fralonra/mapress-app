using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels.Windows;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views.Windows;

public partial class SymbolSetManagerWindow : ReactiveWindow<SymbolSetManagerWindowViewModel>
{
    public SymbolSetManagerWindow()
    {
        InitializeComponent();

        ViewModel = new SymbolSetManagerWindowViewModel();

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