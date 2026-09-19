using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolEditorWindowViewModel : ViewModelBase
{
    private Symbol _originalData;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    [Reactive] private SymbolViewModel _data;
    [Reactive] private IImage? _thumbnail;

    public SymbolEditorWindowViewModel(Guid symbolSetId, ulong symbolId)
    {
        _originalData = SymbolSetService.Current.Get(symbolSetId)!.GetSymbol(symbolId)!;

        ResetData();

        Data.WhenAnyValue(x => x.Thumbnail)
            .Subscribe(value => Thumbnail = value);
    }

    private void ResetData()
    {
        var data = BackendMethods.CloneSymbol(_originalData);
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
    private void AddElement()
    {
        Data.AddElement();
    }

    [ReactiveCommand]
    private async Task CancelAsync()
    {
        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private async Task ConfirmAsync()
    {
        if (BackendMethods.IsSymbolsEqual(_originalData, Data.Data.Data))
        {
            var symbolSet = SymbolSetService.Current.Get(Data.SymbolSetId)!;
            symbolSet.SetSymbol(Data.SymbolId, Data.Data.Data);
        }

        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private void Reset()
    {
        ResetData();
    }

    [ReactiveCommand]
    private void UpdateThumbnail()
    {
        Data.UpdateThumbnail();
    }
}