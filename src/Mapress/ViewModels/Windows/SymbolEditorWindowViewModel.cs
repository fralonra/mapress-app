using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolEditorWindowViewModel : ViewModelBase
{
    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    public SymbolViewModel Data { get; }

    public SymbolEditorWindowViewModel(Guid symbolSetId, ulong symbolId)
    {
        var data = SymbolSetService.Current.Get(symbolSetId)!.GetSymbol(symbolId)!;
        if (data.IsBlock())
        {
            Data = new BlockSymbolViewModel(new BlockSymbolModel(data));
        }
        else if (data.IsLine())
        {
            Data = new LineSymbolViewModel(new LineSymbolModel(data));
        }
        else if (data.IsPoint())
        {
            Data = new PointSymbolViewModel(new PointSymbolModel(data));
        }
        else
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }
    }

    [ReactiveCommand]
    private async Task CancelAsync()
    {
        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private async Task ConfirmAsync()
    {
        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private async Task ResetAsync()
    {
        await CloseInteraction.Handle(Unit.Default);
    }
}