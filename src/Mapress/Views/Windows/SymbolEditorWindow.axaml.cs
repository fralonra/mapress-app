using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.Backend;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class SymbolEditorWindow : ReactiveWindow<SymbolEditorWindowViewModel>
{
    public SymbolEditorWindow(Symbol symbol)
    {
        Initialize(symbol);
    }

    public SymbolEditorWindow(Guid symbolSetId, ulong symbolId)
    {
        var symbol = SymbolSetService.Current.Get(symbolSetId)!.GetSymbol(symbolId)!;
        Initialize(symbol);
    }

    private void Initialize(Symbol symbol)
    {
        InitializeComponent();

        ViewModel = new SymbolEditorWindowViewModel(symbol);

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