using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class SymbolEditorWindow : ReactiveWindow<SymbolEditorWindowViewModel>
{
    public SymbolEditorWindow(Guid symbolSetId, ulong symbolId)
    {
        InitializeComponent();

        ViewModel = new SymbolEditorWindowViewModel(symbolSetId, symbolId);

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