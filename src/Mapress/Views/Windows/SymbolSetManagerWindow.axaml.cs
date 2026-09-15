using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class SymbolSetManagerWindow : ReactiveWindow<SymbolSetManagerWindowViewModel>
{
    public SymbolSetManagerWindow()
    {
        InitializeComponent();

        SymbolSetList.PointerPressed += OnSymbolSetListPointerPressed;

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

    private void OnSymbolSetListPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var listbox = (ListBox)sender!;

        var clickedElement = listbox.InputHitTest(e.GetPosition(listbox));
        if (clickedElement is null)
        {
            listbox.SelectedItem = null;
        }
    }
}